import argparse
import importlib.util
from html import unescape
import json
import re
import secrets
import subprocess
import time
from http.cookiejar import CookieJar
from pathlib import Path
from urllib.error import HTTPError, URLError
from urllib.parse import urlencode, urlparse
from urllib.request import HTTPCookieProcessor, Request, build_opener

parser = argparse.ArgumentParser(description="Run against a disposable Compose project only.")
parser.add_argument("project")
parser.add_argument("env_file", type=Path)
parser.add_argument("url")
parser.add_argument("--browser", action="store_true")
parser.add_argument("--artifacts", type=Path)
args = parser.parse_args()
if not re.fullmatch(r"akc-mvc-[0-9a-f]{8}", args.project):
    parser.error("Use a fresh Compose project whose name starts with akc-mvc-.")

if urlparse(args.url).hostname != "127.0.0.1":
    parser.error("Use a loopback URL for the disposable Compose project.")
if args.env_file.name != "test.env" or args.env_file.parent.name != args.project:
    parser.error("Start the suite with Invoke-MvcRegression.ps1.")

ROOT = Path(__file__).resolve().parents[1]
bootstrap = ROOT / "database/bootstrap-admin.py"
spec = importlib.util.spec_from_file_location("bootstrap", bootstrap)
admin_setup = importlib.util.module_from_spec(spec)
spec.loader.exec_module(admin_setup)
password = secrets.token_hex(16)
admin_email = "admin@example.test"
assert admin_setup.initialize_admin(args.project, args.env_file.resolve(), admin_email, "Admin test", password)
admin_cookies = CookieJar()
admin = build_opener(HTTPCookieProcessor(admin_cookies))
visitor = build_opener(HTTPCookieProcessor(CookieJar()))
anonymous = build_opener()
passed = 0


def check(label, method, path, status, data=None, client=admin, verify=None, form=False, extra_headers=None):
    headers = extra_headers or {}
    payload = None
    if data is not None:
        headers["Content-Type"] = "application/x-www-form-urlencoded" if form else "application/json"
        payload = (urlencode(data) if form else json.dumps(data)).encode()
    request = Request(args.url + path, payload, headers, method=method)
    try:
        response = client.open(request, timeout=15)
    except HTTPError as error:
        response = error
    with response:
        payload = response.read().decode()
        if response.headers.get_content_type().endswith("json") and payload:
            payload = json.loads(payload)
        assert response.code == status, f"{label}: expected {status}, received {response.code}"
        assert verify is None or verify(payload, response.headers), f"{label}: unexpected response"
    record(label)
    return payload


def record(label):
    global passed
    passed += 1
    print(f"PASS {label}")


def compose(*command, override=None, sql=None):
    cmd = ["docker", "compose", "-p", args.project, "--env-file", ".env", "--env-file", str(args.env_file.resolve())]
    if override is not None:
        cmd.extend(["-f", "compose.yaml", "-f", str(override)])
    result = subprocess.run(cmd + list(command), cwd=ROOT, input=sql,
                            encoding="utf-8", capture_output=True, timeout=120)
    assert result.returncode == 0, f"Compose command failed: {command[0]}"
    return result.stdout.strip()


def db_admin(sql):
    # Uses the socket of the test container selected by the unique Compose project.
    return compose("exec", "-T", "db", "sh", "-ec",
                   'MYSQL_PWD="$MARIADB_ROOT_PASSWORD" exec mariadb --protocol=socket -uroot --batch --skip-column-names',
                   sql=sql)


def wait_for_application():
    deadline = time.monotonic() + 30
    while time.monotonic() < deadline:
        try:
            with anonymous.open(args.url + "/api/jeux", timeout=3) as response:
                if response.code == 200:
                    return
        except (URLError, TimeoutError, ConnectionError):
            time.sleep(0.5)
    raise AssertionError("The test application did not become ready.")


def fields(*keys):
    return lambda body, _: set(body) == set(keys)


def created(path, key, *keys):
    return lambda body, headers: fields(key, *keys)(body, headers) and headers["Location"].endswith(path + str(body[key]))


def french(fragment):
    return lambda body, _: fragment in unescape(body)


game = {"titre_jeu": "Course E6", "url_image_jeu": "https://example.test/jeu.png"}
check("Anonymous list of games", "GET", "/api/jeux", 200, client=anonymous, verify=lambda b, _: b == [])
check("Empty game catalog gives a French message", "GET", "/jeux", 200, client=anonymous, verify=french("Aucun jeu dans le catalogue."))
check("Anonymous writes denied", "POST", "/api/jeux", 401, game, anonymous)
check("Missing login fields", "POST", "/api/login", 400, {})
check("Wrong credentials", "POST", "/api/login", 401, {"email": admin_email, "pwd": "wrong"})
check("Login and response contract", "POST", "/api/login", 200,
      {"email": admin_email, "pwd": password}, verify=fields("id", "email", "role"))
check("Current account", "GET", "/api/utilisateur/me", 200, verify=fields("id", "email", "nom"))
access_token = next(cookie.value for cookie in admin_cookies if cookie.name == "AccessToken")
check("Bearer authentication without cookies", "GET", "/api/utilisateur/me", 200, client=anonymous,
      extra_headers={"Authorization": f"Bearer {access_token}"}, verify=fields("id", "email", "nom"))
visitor_email = "visiteur@example.test"
account = {"email": visitor_email, "nom": "Visiteur test", "pwd": password}
user = check("Create visitor", "POST", "/api/utilisateur", 201, account, verify=fields("id", "email", "nom"))
check("Duplicate email", "POST", "/api/utilisateur", 409, account, verify=french("déjà utilisée"))
check("Login as visitor", "POST", "/api/login", 200, account, visitor,
      verify=lambda b, _: b["role"] == "Visiteur")
check("Visitor writes denied", "POST", "/api/jeux", 403, game, visitor)
check("Visitor can update own account", "PUT", "/api/utilisateur/update", 200,
      {"nom": "Visiteur E6"}, visitor, verify=lambda b, _: b["nom"] == "Visiteur E6")
check("Read account by ID", "GET", f"/api/utilisateur/{user['id']}", 200, client=visitor,
      verify=lambda b, _: b["nom"] == "Visiteur E6")
game_id = check("Create game and Location", "POST", "/api/jeux", 201, game,
                verify=created("/api/jeux/", "id_jeu", "titre_jeu", "url_image_jeu"))["id_jeu"]
game_path = f"/api/jeux/{game_id}"
check("Duplicate game", "POST", "/api/jeux", 409, game)
check("Invalid game ID", "GET", "/api/jeux/invalide", 400)
check("Read game", "GET", game_path, 200, client=anonymous)
check("Update game", "PATCH", game_path, 200, {"titre_jeu": "Course E6 modifiée"},
      verify=lambda b, _: b["titre_jeu"] == "Course E6 modifiée")
check("List players", "GET", "/api/joueurs", 200, client=anonymous)
player_id = check("Create player and Location", "POST", "/api/joueurs", 201, {"pseudo": "Pilote"},
                  verify=created("/api/joueurs/", "id_joueurs", "pseudo", "url_avatar"))["id_joueurs"]
player = f"/api/joueurs/{player_id}"
check("Read player", "GET", player, 200, client=anonymous)
check("Update player", "PATCH", player, 200, {"pseudo": "Pilote E6"})
check("Duplicate player", "POST", "/api/joueurs", 409, {"pseudo": "Pilote E6"})
check("List tournaments", "GET", "/api/tournois", 200, client=anonymous)
tournament = {"nom_tournoi": "Coupe E6", "id_jeu": game_id, "nombre_equipes": 2}
check("Capacity below minimum", "POST", "/api/tournois", 400, {**tournament, "nombre_equipes": 1})
tournament_id = check("Create tournament", "POST", "/api/tournois", 201, tournament)["id_tournoi"]
base = f"/api/tournois/{tournament_id}"
check("Read tournament", "GET", base, 200, client=anonymous, verify=lambda b, _: b["nombre_equipes_max"] == 2)
check("Update tournament name", "PATCH", base, 200, {"nom_tournoi": "Coupe E6 modifiée"})
check("Game deletion blocked by tournament", "DELETE", game_path, 409)
teams = base + "/equipes"
team_a = check("Create first team", "POST", teams, 201,
               {"nom_equipe": "Bleu", "url_image_equipe": game["url_image_jeu"]})["id_equipe"]
team_b = check("Create second team", "POST", teams, 201,
               {"nom_equipe": "Or", "url_image_equipe": game["url_image_jeu"]})["id_equipe"]
check("Tournament capacity enforced", "POST", teams, 409,
      {"nom_equipe": "Vert", "url_image_equipe": game["url_image_jeu"]}, verify=french("nombre maximal"))
check("List teams", "GET", teams, 200, client=anonymous, verify=lambda b, _: len(b) == 2)
team_path = teams + "/" + team_a
membership = team_path + f"/joueurs/{player_id}"
check("Rename team", "PATCH", team_path, 200, {"nom_equipe": "Bleu E6"})
check("Add to roster", "POST", membership, 200, verify=lambda b, _: b["joueurs"][0]["id_joueurs"] == player_id)
check("Public team roster", "GET", team_path, 200, client=anonymous, verify=lambda b, _: len(b["joueurs"]) == 1)
check("Duplicate registration across teams", "POST", f"{teams}/{team_b}/joueurs/{player_id}", 409,
      verify=french("déjà à une équipe"))
check("Player deletion blocked by roster", "DELETE", player, 409)
check("Remove from roster", "DELETE", membership, 200, verify=lambda b, _: b["joueurs"] == [])
check("Delete unused player", "DELETE", player, 204)
rounds = base + "/rounds"
round_id = check("Batch create rounds", "POST", rounds, 200, [{"numero_round": 1},{"numero_round": 2}])["rounds"][0]["id"]
check("List rounds", "GET", rounds, 200, client=anonymous, verify=lambda b, _: len(b) == 2)
round_path = rounds + "/" + str(round_id)
check("Read round", "GET", round_path, 200, client=anonymous)
check("Duplicate round blocked", "POST", rounds, 409, [{"numero_round": 1}])
match = {"numeroMatch": 1, "equipes": [team_a, team_b]}
match_id = check("Create single match", "POST", round_path + "/matchs", 200, match)["matchs"][0]
matches = base + "/matchs"
score_path = f"{matches}/{match_id}/equipes/{team_a}/score"
check("Score blocked before tournament starts", "PATCH", score_path, 409, {"score": 9})
# Deny only participation inserts so the first save can succeed before the second fails.
assert db_admin("SELECT SCHEMA_NAME FROM INFORMATION_SCHEMA.SCHEMATA WHERE SCHEMA_NAME = 'akcmvctest';") == "akcmvctest"
db_admin("GRANT INSERT ON akcmvctest.matchs TO 'akcmvctest'@'%'; "
         "REVOKE INSERT ON akcmvctest.* FROM 'akcmvctest'@'%';")
next_match_id = "SELECT AUTO_INCREMENT FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'akcmvctest' AND TABLE_NAME = 'matchs';"
before_batch = int(db_admin(next_match_id))
try:
    # Reconnect pooled sessions after the database-level permission change.
    compose("restart", "api")
    wait_for_application()
    check("Database failure during match batch", "POST", round_path + "/matchs/batch", 500,
          [{**match, "numeroMatch": 8}, {**match, "numeroMatch": 9}])
finally:
    db_admin("GRANT INSERT ON akcmvctest.* TO 'akcmvctest'@'%'; "
             "REVOKE INSERT ON akcmvctest.matchs FROM 'akcmvctest'@'%';")
    compose("restart", "api")
    wait_for_application()
check("Transaction rolled back both match rows after a database failure", "GET", matches, 200,
      verify=lambda b, _: [m["idMatch"] for m in b] == [match_id])
assert int(db_admin(next_match_id)) >= before_batch + 2
record("Database generated IDs before rolling back the failed batch")

check("Create match batch", "POST", round_path + "/matchs/batch", 200,
      [{**match, "numeroMatch": 2}, {**match, "numeroMatch": 3}], verify=lambda b, _: len(b["matchs"]) == 3)
check("Reject entire invalid batch", "POST", round_path + "/matchs/batch", 409,
      [{**match, "numeroMatch": 4}, match])
check("Invalid batch left no partial matches", "GET", matches, 200, verify=lambda b, _: len(b) == 3)
check("Round deletion blocked by matches", "DELETE", round_path, 409)
check("Team deletion blocked by matches", "DELETE", team_path, 409)
check("Start tournament", "PATCH", base, 200, {"status_tournoi": 1},
      verify=lambda b, _: b["status_tournoi"] == 1 and b["date_debut"])
check("Score validation", "PATCH", score_path, 400, {"score": -1})
check("Score update", "PATCH", score_path, 200, {"score": 9}, verify=french("mis à jour"))
check("Read match scores", "GET", f"{matches}/{match_id}", 200, client=anonymous,
      verify=lambda b, _: [e["score"] for e in b["equipes"] if e["idEquipe"] == team_a] == [9])
check("Score isolated to one match", "GET", matches, 200, client=anonymous,
      verify=lambda b, _: all(e["score"] == 0 for m in b if m["idMatch"] != match_id for e in m["equipes"]))
TOKEN_PATTERN = r'name="__RequestVerificationToken"[^>]+value="([^"]+)"'


def check_public_pages():
    for label, path, text in [
        ("Public home", "/", "Aux Claviers"),
        ("Game catalog", "/jeux", "Course E6"),
        ("Game details", game_path[4:], "Course E6"),
        ("Player catalog", "/joueurs", "Joueurs"),
        ("Tournament catalog", "/tournois", "Coupe E6"),
        ("Tournament details", base[4:], "Équipes inscrites"),
        ("Tournament teams", teams[4:], "Bleu E6"),
        ("Team roster page with no players", team_path[4:], "Aucun joueur dans cette équipe."),
        ("Tournament rounds", rounds[4:], "Manche 1"),
        ("Round details", round_path[4:], "Match 1"),
        ("Tournament scores", matches[4:], "Bleu E6"),
        ("Match details", f"{matches[4:]}/{match_id}", "9"),
        ("Missing web page", "/page-inconnue", "introuvable"),
    ]:
        check(label, "GET", path, 404 if path == "/page-inconnue" else 200, client=anonymous, verify=french(text))
    check("Static stylesheet", "GET", "/css/site.css", 200, client=anonymous, verify=french(".hero"))
    browser = build_opener(HTTPCookieProcessor(CookieJar()))
    page = check("Anonymous profile prompts login", "GET", "/compte", 200, client=browser, verify=french("Connexion"))
    token = re.search(TOKEN_PATTERN, page).group(1)
    check("Login form requires anti-forgery", "POST", "/connexion", 400, {"Email": visitor_email, "Pwd": password}, browser,
          verify=french("formulaire a expiré"), form=True)
    check("Login form rejects invalid credentials in French", "POST", "/connexion", 200,
          {"Email": visitor_email, "Pwd": "invalid", "__RequestVerificationToken": token}, browser,
          verify=french("mot de passe est incorrect"), form=True)
    check("Web login returns to the local profile", "POST", "/connexion", 200,
          {"Email": visitor_email, "Pwd": password, "returnUrl": "/compte", "__RequestVerificationToken": token}, browser,
          verify=french("Visiteur E6"), form=True)
    page = check("Open profile editor", "GET", "/compte/modifier", 200, client=browser, verify=french("Nouveau mot de passe"))
    token = re.search(TOKEN_PATTERN, page).group(1)
    check("Update own profile via HTML", "POST", "/compte/modifier", 200,
          {"nom": "Profil depuis Razor", "__RequestVerificationToken": token}, browser,
          verify=french("Votre profil a été mis à jour"), form=True)
    check("Lookup based on actual user ID", "GET", f"/compte/rechercher?id={user['id']}", 200, client=browser,
          verify=french("Profil depuis Razor"))
    check("Web logout requires anti-forgery", "POST", "/deconnexion", 400, {}, browser, form=True)
    check("Web logout", "POST", "/deconnexion", 200, {"__RequestVerificationToken": token}, browser,
          verify=french("Vous êtes déconnecté"), form=True)
    check("Web logout cleared authentication", "GET", "/compte", 200, client=browser, verify=french("Connexion"))

def check_admin_pages():
    def get_form(path, label, expected):
        page = check(label, "GET", path, 200, verify=french(expected))
        return re.search(TOKEN_PATTERN, page).group(1)

    def form_post(label, path, values, expected, status=200, client=admin):
        return check(label, "POST", path, status, values, client, verify=french(expected), form=True)

    check("Anonymous administration redirects to login", "GET", "/administration", 200, client=anonymous, verify=french("Connexion"))
    check("Visitor cannot open administration", "GET", "/administration/jeux", 403, client=visitor, verify=french("droits nécessaires"))
    check("Admin dashboard", "GET", "/administration", 200, verify=french("Créer un compte visiteur"))
    web_game = "/administration/jeux"
    token = get_form(web_game, "Admin game form", "Ajouter un jeu")
    image = {"url_image_jeu": game["url_image_jeu"]}
    form_post("Reject forged game form", web_game + "/creer", {"titre_jeu": "Interdit", **image, "__RequestVerificationToken": "invalid"},
              "formulaire a expiré", 400)
    form_post("Reject visitor submitting an admin form", web_game + "/creer",
              {"titre_jeu": "Interdit", **image, "__RequestVerificationToken": token},
              "droits nécessaires", 403, visitor)
    form_post("Game form validates on the server", web_game + "/creer",
              {"titre_jeu": "   ", **image, "__RequestVerificationToken": token},
              "Le titre du jeu ne peut pas être vide")
    form_post("Create game via HTML", web_game + "/creer",
              {"titre_jeu": "Jeu depuis Razor", **image, "__RequestVerificationToken": token}, "Le jeu a été créé")
    created_game = next(g for g in check("HTML-created game is visible to the API", "GET", "/api/jeux", 200,
                                       verify=lambda b, _: any(g["titre_jeu"] == "Jeu depuis Razor" for g in b))
                        if g["titre_jeu"] == "Jeu depuis Razor")
    web_game_id = created_game["id_jeu"]
    token = get_form(f"{web_game}/{web_game_id}/modifier", "Admin game edit form", "Modifier le jeu")
    form_post("Edit game via HTML", f"{web_game}/{web_game_id}/modifier",
              {"titre_jeu": "Jeu Razor modifié", **image, "__RequestVerificationToken": token}, "Le jeu a été modifié")
    form_post("Game form honors deletion restriction", f"{web_game}/{game_id}/supprimer",
              {"__RequestVerificationToken": token}, "associé à un ou plusieurs tournois")
    form_post("Delete game via HTML", f"{web_game}/{web_game_id}/supprimer",
              {"__RequestVerificationToken": token}, "Le jeu a été supprimé")

    player_web = "/administration/joueurs"
    token = get_form(player_web, "Admin player form", "Ajouter un joueur")
    form_post("Create player via HTML", player_web + "/creer",
              {"pseudo": "<b>Joueur web</b>", "url_avatar": game["url_image_jeu"], "__RequestVerificationToken": token},
              "Le joueur a été créé")
    new_players = check("List the HTML-created player via API", "GET", "/api/joueurs", 200,
                        verify=lambda b, _: any(p["pseudo"] == "<b>Joueur web</b>" for p in b))
    web_player_id = next(p["id_joueurs"] for p in new_players if p["pseudo"] == "<b>Joueur web</b>")
    check("Player text is HTML-encoded", "GET", f"/joueurs/{web_player_id}", 200, client=anonymous,
          verify=lambda b, _: "&lt;b&gt;Joueur web&lt;/b&gt;" in b and "<b>Joueur web</b>" not in b)
    token = get_form(f"{player_web}/{web_player_id}/modifier", "Open player edit form", "Modifier le joueur")
    form_post("Edit player and clear avatar via HTML", f"{player_web}/{web_player_id}/modifier",
              {"pseudo": "Joueur Razor", "url_avatar": "", "__RequestVerificationToken": token}, "Le joueur a été modifié")
    check("Player avatar is cleared in MariaDB", "GET", f"/api/joueurs/{web_player_id}", 200,
          verify=lambda b, _: b["url_avatar"] is None)

    admin_tournaments = "/administration/tournois"
    token = get_form(admin_tournaments, "Admin tournament form", "Créer un tournoi")
    tournament_form = {"nom_tournoi": "Tournoi Razor", "Id_jeu": game_id, "__RequestVerificationToken": token}
    form_post("Tournament capacity validated in HTML form", admin_tournaments + "/creer",
              {**tournament_form, "nombre_equipes": 1}, "au moins deux équipes")
    form_post("Create tournament via HTML", admin_tournaments + "/creer",
              {**tournament_form, "nombre_equipes": 2}, "Le tournoi a été créé")
    new_tournaments = check("Read tournament created via HTML", "GET", "/api/tournois", 200,
                            verify=lambda b, _: any(t["nom_tournoi"] == "Tournoi Razor" for t in b))
    web_tournament = next(t["id_tournoi"] for t in new_tournaments if t["nom_tournoi"] == "Tournoi Razor")
    api_web_tournament = "/api/tournois/" + web_tournament
    admin_tournament = f"{admin_tournaments}/{web_tournament}"
    token = get_form(admin_tournament, "Admin tournament detail", "Gérer les manches et matchs")
    form_post("Edit tournament via HTML", admin_tournament + "/modifier",
              {**tournament_form, "nom_tournoi": "Tournoi Razor modifié"}, "Le tournoi a été modifié")
    form_post("Invalid tournament transition via HTML", admin_tournament + "/statut",
              {"statut": 2, "__RequestVerificationToken": token}, "changement de statut du tournoi est interdit")
    admin_teams = admin_tournament + "/equipes"
    token = get_form(admin_teams, "Admin team list and registration", "Inscrire une équipe")
    team_form = {"url_image_equipe": game["url_image_jeu"], "__RequestVerificationToken": token}
    form_post("Register team A via HTML", admin_teams + "/creer", {**team_form, "nom_equipe": "Razor A"}, "L'équipe a été créée")
    form_post("Register team B via HTML", admin_teams + "/creer", {**team_form, "nom_equipe": "Razor B"}, "L'équipe a été créée")
    form_post("Capacity limit via HTML", admin_teams + "/creer", {**team_form, "nom_equipe": "Razor C"}, "nombre maximal")
    created_teams = check("Teams created by forms are visible to the API", "GET", api_web_tournament + "/equipes", 200,
                          verify=lambda b, _: {e["nom_equipe"] for e in b} == {"Razor A", "Razor B"})
    web_team_a = next(e["id_equipe"] for e in created_teams if e["nom_equipe"] == "Razor A")
    web_team_b = next(e["id_equipe"] for e in created_teams if e["nom_equipe"] == "Razor B")
    token = get_form(f"{admin_teams}/{web_team_a}", "Admin team roster", "Joueur à ajouter")
    member_form = {"idJoueur": web_player_id, "__RequestVerificationToken": token}
    form_post("Add roster member via HTML", f"{admin_teams}/{web_team_a}/joueurs/ajouter", member_form, "ajouté à l'équipe")
    form_post("Reject duplicate registration via HTML", f"{admin_teams}/{web_team_b}/joueurs/ajouter",
              member_form, "appartient déjà à une équipe")
    form_post("Rename team via HTML", f"{admin_teams}/{web_team_a}/modifier",
              {"nom_equipe": "Équipe Razor A", "__RequestVerificationToken": token}, "L'équipe a été renommée")
    form_post("Remove player from roster via HTML", f"{admin_teams}/{web_team_a}/joueurs/{web_player_id}/retirer",
              {"__RequestVerificationToken": token}, "retiré de l'équipe")
    form_post("Delete unregistered player via HTML", f"{player_web}/{web_player_id}/supprimer",
              {"__RequestVerificationToken": token}, "Le joueur a été supprimé")

    admin_rounds = admin_tournament + "/manches"
    token = get_form(admin_rounds, "Admin round list", "Créer des manches")
    form_post("Create rounds via HTML", admin_rounds + "/creer",
              {"numeros": "1, 2", "__RequestVerificationToken": token}, "Les manches ont été créées")
    created_rounds = check("HTML-created rounds visible to API", "GET", api_web_tournament + "/rounds", 200,
                           verify=lambda b, _: [r["numero_round"] for r in b] == [1, 2])
    web_round_id, empty_round_id = (r["id"] for r in created_rounds)
    admin_matches = f"{admin_rounds}/{web_round_id}/matchs"
    token = get_form(admin_matches, "Admin match creation form", "Programmer des matchs")
    first = {"lignes[0].Numero": 1, "lignes[0].Equipe1": web_team_a, "lignes[0].Equipe2": web_team_b,
             "__RequestVerificationToken": token}
    form_post("Create single match via HTML", admin_matches + "/creer", first, "Les matchs ont été enregistrés")
    batch = {**first, "lignes[0].Numero": 2, "lignes[1].Numero": 3,
             "lignes[1].Equipe1": web_team_a, "lignes[1].Equipe2": web_team_b}
    form_post("Create batch matches via HTML", admin_matches + "/creer", batch, "Les matchs ont été enregistrés")
    created_matches = check("All HTML-created matches visible to the API", "GET", api_web_tournament + "/matchs", 200,
                            verify=lambda b, _: {m["numeroMatch"] for m in b} == {1, 2, 3})
    web_match_id = next(m["idMatch"] for m in created_matches if m["numeroMatch"] == 1)
    form_post("Start tournament via HTML", admin_tournament + "/statut", {"statut": 1, "__RequestVerificationToken": token},
              "Le statut a été mis à jour")
    form_post("Update one team's match score via HTML", f"{admin_tournament}/matchs/{web_match_id}/score",
              {"idRound": web_round_id, "idEquipe": web_team_a, "score": 17, "__RequestVerificationToken": token},
              "Le score a été mis à jour")
    check("Score change persisted and other matches remained independent", "GET", api_web_tournament + "/matchs", 200,
          verify=lambda b, _: [e["score"] for m in sorted(b, key=lambda match: match["numeroMatch"])
                               for e in m["equipes"] if e["idEquipe"] == web_team_a] == [17, 0, 0])

    for item in created_matches:
        form_post("Delete scheduled match via HTML", f"{admin_matches}/{item['idMatch']}/supprimer",
                  {"__RequestVerificationToken": token}, "Le match a été supprimé")
    form_post("Delete empty round via HTML", f"{admin_rounds}/{empty_round_id}/supprimer",
              {"__RequestVerificationToken": token}, "La manche a été supprimée")
    form_post("Delete team via HTML", f"{admin_teams}/{web_team_a}/supprimer",
              {"__RequestVerificationToken": token}, "L'équipe a été supprimée")
    form_post("Finish tournament via HTML", admin_tournament + "/statut", {"statut": 2, "__RequestVerificationToken": token},
              "Le statut a été mis à jour")
    check("Finished status is shown on the public page", "GET", api_web_tournament[4:], 200, client=anonymous,
          verify=french("Terminé"))
    form_post("Delete tournament via HTML", admin_tournament + "/supprimer",
              {"__RequestVerificationToken": token}, "Le tournoi a été supprimé")

    token = get_form("/administration/comptes/creer", "Admin visitor creation form", "Créer un compte visiteur")
    form_post("Create visitor via HTML", "/administration/comptes/creer",
              {"nom": "Compte Razor", "email": "compte-razor@example.test", "pwd": password,
               "__RequestVerificationToken": token}, "Le compte visiteur a été créé")
    new_visitor = build_opener(HTTPCookieProcessor(CookieJar()))
    check("HTML-created account has visitor role", "POST", "/api/login", 200,
          {"email": "compte-razor@example.test", "pwd": password}, new_visitor, verify=lambda b, _: b["role"] == "Visiteur")


check_public_pages()
check_admin_pages()

compose("restart", "db", "api")
compose("up", "-d", "--wait", "--wait-timeout", "90")
wait_for_application()
record("Compose restarted the disposable database and application")
check("Persisted score and tournament after container restart", "GET", f"{matches}/{match_id}", 200,
      verify=lambda b, _: any(e["idEquipe"] == team_a and e["score"] == 9 for e in b["equipes"]))
check("OpenAPI is unavailable in the Production profile", "GET", "/openapi/v1.json", 404, client=anonymous)
override = args.env_file.with_name("development.yaml")
override.write_text("services:\n  api:\n    environment:\n      ASPNETCORE_ENVIRONMENT: Development\n", encoding="utf-8")
try:
    compose("up", "-d", "--wait", "--wait-timeout", "90", "api", override=override)
    wait_for_application()
    check("Development serves the OpenAPI contract", "GET", "/openapi/v1.json", 200, client=anonymous,
          verify=lambda b, _: "/api/login" in b["paths"] and all(p.startswith("/api/") for p in b["paths"])
          and sum(len(methods) for methods in b["paths"].values()) == 38)
finally:
    compose("up", "-d", "--wait", "--wait-timeout", "90", "api")
    wait_for_application()
    override.unlink(missing_ok=True)

if args.browser:
    from mvc_browser import check_browser
    long_name = "Tournoi" + "W" * 43
    check("Prepare a tournament with a 50-character name", "PATCH", base, 200, {"nom_tournoi": long_name})
    check_browser(args.url, args.artifacts, admin_email, password, tournament_id, long_name, round_id, team_a, team_b, record)

check("Delete match", "DELETE", f"{round_path}/matchs/{match_id}", 200)
empty_round = next(r["id"] for r in check("Find empty round", "GET", rounds, 200) if not r["matchs"])
check("Delete empty round", "DELETE", f"{rounds}/{empty_round}", 200)
check("Finish tournament", "PATCH", base, 200, {"status_tournoi": 2})
check("Reject reopening a finished tournament", "PATCH", base, 409, {"status_tournoi": 1})
check("Delete tournament with dependencies", "DELETE", base, 200)
check("Tournament gone", "GET", base, 404)
check("Delete unreferenced game", "DELETE", game_path, 204)
check("API logout", "POST", "/api/logout", 200, client=visitor, verify=french("deconnecte"))
check("Logged out visitor denied", "GET", "/api/utilisateur/me", 401, client=visitor)
check("Logout without cookie", "POST", "/api/logout", 400, client=anonymous)
print(f"{passed} checks passed")
