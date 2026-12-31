# Aux Claviers Citoyens

Aux Claviers Citoyens is an esports tournament application for the BTS SIO SLAM E6 examination. The project implements the existing competition workflows from the *Cahier des charges développement – Aux Claviers Citoyens v2.2* with an ASP.NET Core MVC website and the original REST API.

## Features

| Module | What you can do |
| --- | --- |
| Public website | Browse games, players, tournaments, team rosters, rounds, matches and scores in French. |
| Accounts | Sign in, sign out, view or edit your profile and look up accounts by ID. Administrators can create visitor accounts. |
| Games and players | Create, edit and delete games and players, subject to tournament and roster dependencies. |
| Tournaments | Manage tournament details, set the team capacity at creation and advance the status from planned to in progress to finished. |
| Teams and rosters | Register and rename teams, manage their players and delete teams without matches. |
| Rounds and matches | Create rounds, schedule single or batch matches, update the score of a participating team and delete matches or empty rounds. |

## Architecture

Both controller families call the same scoped Models. A Model owns the EF Core queries, business rules and writes for its domain. It returns DTOs and an operation result. A web controller renders a Razor view or redirects with feedback. An API controller translates the result to the original HTTP status and JSON or text body.

```mermaid
flowchart LR
    Browser["Browser"] --> Web["MVC web controllers"]
    Client["API client"] --> Api["REST controllers"]
    Web --> Models["Domain Models"]
    Api --> Models
    Models --> DbContext["AppDbContext and EF Core"]
    DbContext --> MariaDB[("MariaDB")]
    Web --> Views["French Razor Views"]
```

| Path | Contents |
| --- | --- |
| `Aux_Claviers_Citoyens.Api/Aux_Claviers_Citoyens.Api/` | The single ASP.NET Core `net10.0` project, including `Program.cs`, the Dockerfile and the folders below. |
| `Controllers/Api/` and `Controllers/Web/` | Existing REST endpoints, public pages, account pages and protected administration. |
| `Models/` and `Models/Entities/` | Eight domain Models, the match display data type and the EF Core entities. |
| `Views/` | Public, account and administration pages plus `Shared/_Layout.cshtml` and shared partials. |
| `Data/`, `DTOs/`, `Results/`, `Helpers/`, `Enums/` | Database mapping, transport objects, operation results, authentication helpers and tournament statuses. |
| `wwwroot/` | Site stylesheet and vanilla JavaScript for administrative match rows and confirmations. Images use URLs stored with game, team and player records. |
| `database/`, `compose.yaml` | MariaDB schema, initial administrator provisioning and the isolated service/volume configuration. |
| `tests/` | Isolated Compose regression suite with optional real-browser checks. |
| `docs/` | [Deployment](docs/deployment.md), [MVC architecture](docs/MVC-Architecture.md) and [E6 maintenance guide](docs/Guide-Maintenance-E6.md). |

The project targets .NET 10 and uses EF Core 9 through the Pomelo MariaDB provider. The deployment pins MariaDB 11.4 and the .NET SDK and runtime images. Version declarations are in the [project file](Aux_Claviers_Citoyens.Api/Aux_Claviers_Citoyens.Api/Aux_Claviers_Citoyens.Api.csproj) and [Compose configuration](compose.yaml).

## Database architecture

[database/init.sql](database/init.sql) is the initialization schema for a fresh Compose volume. It defines 12 InnoDB tables using `utf8mb4` and `utf8mb4_general_ci`. It creates the schema without seeding accounts or tournament data. The API generates UUIDs for games, tournaments, and teams. MariaDB generates integer IDs for users, players, events, rounds, matches, and refresh-token records.

```mermaid
erDiagram
    utilisateur ||..o{ refreshtoken : "owns"
    jeu ||..o{ tournoi : "is played in"
    tournoi ||..o{ round : "has"
    tournoi ||..o{ equipe : "registers"
    round ||..o{ matchs : "schedules"
    joueurs ||--o{ l_appartenance : "has memberships"
    equipe ||--o{ l_appartenance : "has members"
    equipe ||--o{ participer : "has match entries"
    matchs ||--o{ participer : "has team entries"
    jeu ||--o{ proposer : "defines point rules"
    evenement ||--o{ proposer : "appears in point rules"
```

| Table | Primary key | Foreign keys and constraints |
| --- | --- | --- |
| `utilisateur` | `Id` | Unique `email`, required password hash and role, nullable `nom`. |
| `refreshtoken` | `Id_RefreshToken` | `Id` references `utilisateur.Id`. `TokenHash` is unique. The row also stores timestamps and optional revocation data. |
| `jeu` | `Id_jeu` | Unique `titre_jeu`, required image URL. |
| `tournoi` | `Id_tournoi` | `Id_jeu` references `jeu`. Stores status, start/end timestamps, and maximum team capacity, with a database default of two. |
| `joueurs` | `Id_joueurs` | Unique `pseudo`, optional avatar URL. The player entity is separate from the user account. |
| `equipe` | `Id_equipe` | `Id_tournoi` references `tournoi`. Unique `(Id_tournoi, nom_equipe)`. Stores `point_equipe`. |
| `l_appartenance` | `(Id_joueurs, Id_equipe)` | Both columns are FKs to the player and team tables. The composite key prevents duplicate membership of the same pair. |
| `round` | `id` | `Id_tournoi` references `tournoi`. Unique `(Id_tournoi, numero_round)`. |
| `matchs` | `Id_match` | `id` references `round.id`. Unique `(id, numero_match)`. |
| `participer` | `(Id_equipe, Id_match)` | Both columns are FKs to `equipe` and `matchs`. The score belongs to the team–match pair. |
| `evenement` | `Id_evenement` | Stores an event label. |
| `proposer` | `(Id_jeu, Id_evenement)` | Both columns are FKs to `jeu` and `evenement`. `point_jeu` is the point value of that event for that game. |

The schema uses restrictive foreign keys. Repositories handle dependent deletions in the required order. For example, deleting a match removes its participation rows and preserves teams, players, and their memberships. Batch match creation and tournament deletion use explicit transactions.

**Match scores and tournament points.** `participer.score` is the result recorded for one team in one match. A match creation request must name exactly two distinct teams, and their initial scores are zero. `equipe.point_equipe` represents tournament points, and `proposer.point_jeu` models game-specific event values. Updating a match score does not award points or compute rankings.

## REST API

The default Compose base URL is `http://127.0.0.1:8080`. The tables list the exact controller routes. **Public** routes allow anonymous access. **Authenticated** routes require an access token. **Admin** routes require the `Administrateur` role. Protected routes can return `401` at authentication and admin routes can return `403` for an authenticated caller without the role. The tables list normal successes and relevant caller errors. Unexpected failures can produce `500`.

Game, tournament, and team IDs are UUIDs. User, player, round, and match identifiers are integers. Requests containing the wrong JSON shape or a nonnumeric integer route parameter can return `400` during model binding. Explicit controller error messages are in French. Framework-generated validation responses can have a different format.

### Authentication and users

| Method | Route | Access | Purpose and responses |
| --- | --- | --- | --- |
| POST | `/api/login` | Public | Accepts `email` and `pwd`. `200` with ID, email, role, and cookies. `400` for missing input or password data, `401` for failed credentials, `404` if the account has no recognized role. |
| POST | `/api/logout` | Refresh cookie | Revokes the stored refresh token and clears the cookies on success. `200` with a message, `400` for a missing cookie, `401` for an invalid or revoked token. |
| POST | `/api/utilisateur` | Admin | Creates a visitor account from `nom`, `email`, and `pwd`. `201` with profile, `400` for invalid fields, `409` for a duplicate email. |
| PUT | `/api/utilisateur/update` | Authenticated | Updates your own `nom`, `email`, or `pwd`. `200` with profile, `400` for invalid input, `404` if the account is gone, `409` for an email already in use. |
| GET | `/api/utilisateur/me` | Authenticated | Returns the current ID, email, and name. `200`, `400` for an invalid ID in the identity, `404` for a missing account. |
| GET | `/api/utilisateur/{id}` | Authenticated | Looks up an account by ID and returns ID, email, and name. `200`, `400` for an invalid ID, `404` for a missing account. |

### Games

| Method | Route | Access | Purpose and responses |
| --- | --- | --- | --- |
| GET | `/api/jeux` | Public | Lists games. `200` with an array. |
| GET | `/api/jeux/{idJeu}` | Public | Retrieves one game. `200`, `400` for an invalid ID, `404` if missing. |
| POST | `/api/jeux` | Admin | Creates a game from `titre_jeu` and `url_image_jeu`. `201` with game and `Location`, `400` for invalid fields, `409` for a duplicate title. |
| PATCH | `/api/jeux/{idJeu}` | Admin | Changes the title or image URL. `200` with game, `400` for invalid input, `404` if missing, `409` for a duplicate title. |
| DELETE | `/api/jeux/{idJeu}` | Admin | Deletes an unreferenced game. `204`, `400` for an invalid ID, `404` if missing, `409` if a tournament references it. |

### Tournaments

| Method | Route | Access | Purpose and responses |
| --- | --- | --- | --- |
| GET | `/api/tournois` | Public | Lists tournaments and their games. `200` with an array. |
| GET | `/api/tournois/{idTournoi}` | Public | Retrieves tournament details and game information. `200`, `400` for an invalid ID, `404` if missing. |
| POST | `/api/tournois` | Admin | Creates a planned tournament from `nom_tournoi`, `id_jeu`, and `nombre_equipes` of at least two. `201` with details, `400` for invalid input, `404` if the game is missing. |
| PATCH | `/api/tournois/{idTournoi}` | Admin | Updates `nom_tournoi`, `id_jeu`, or `status_tournoi`. `200` with details, `400` for invalid input, `404` for a missing tournament or game, `409` for an invalid transition. |
| DELETE | `/api/tournois/{idTournoi}` | Admin | Deletes a tournament and its dependent competition records. `200` with a confirmation message, `400` for an invalid ID, `404` if missing. |

The status values are `0` planned, `1` in progress, and `2` finished. An update may keep the same status or move one step forward. Starting and finishing set the corresponding UTC timestamps. The creation payload supplies the capacity. The current update payload covers the name, game, and status.

### Players

| Method | Route | Access | Purpose and responses |
| --- | --- | --- | --- |
| GET | `/api/joueurs` | Public | Lists players. `200` with an array. |
| GET | `/api/joueurs/{IdJoueur}` | Public | Retrieves one player. `200`, `400` for an invalid ID, `404` if missing. |
| POST | `/api/joueurs` | Admin | Creates a player from `pseudo` and optional `url_avatar`. `201` with player, `400` for invalid fields, `409` for an existing pseudonym. |
| PATCH | `/api/joueurs/{idJoueur}` | Admin | Changes the pseudonym or avatar. `200` with player, `400` for invalid input, `404` if missing, `409` for an existing pseudonym. |
| DELETE | `/api/joueurs/{idJoueur}` | Admin | Deletes a player without team memberships. `204`, `400` for an invalid ID, `404` if missing, `409` if still on a team. |

### Teams and memberships

| Method | Route | Access | Purpose and responses |
| --- | --- | --- | --- |
| GET | `/api/tournois/{idTournoi}/equipes` | Public | Lists teams in the tournament. `200`, `400` for an invalid ID, `404` if the tournament is missing. |
| GET | `/api/tournois/{idTournoi}/equipes/{idEquipe}` | Public | Gets a team and its `joueurs` roster. `200`, `400` for invalid IDs, `404` if the team is outside the tournament or the resource is missing. |
| POST | `/api/tournois/{idTournoi}/equipes` | Admin | Registers a team from `nom_equipe` and `url_image_equipe`. `201`, `400` for invalid input, `404` for a missing tournament, `409` for a duplicate name, closed registration, or full capacity. |
| PATCH | `/api/tournois/{idTournoi}/equipes/{idEquipe}` | Admin | Renames a team. `200` with team, `400` for invalid input, `404` if missing or outside the tournament, `409` for an existing name in that tournament. |
| DELETE | `/api/tournois/{idTournoi}/equipes/{idEquipe}` | Admin | Removes a team and its roster links when no match references it. `200` with a message, `400` for invalid IDs, `404` for a missing resource, `409` if a match references it. |
| POST | `/api/tournois/{idTournoi}/equipes/{idEquipe}/joueurs/{idJoueur}` | Admin | Adds a player and returns the updated team and roster. `200`, `400` for invalid IDs, `404` for a missing or out-of-scope resource, `409` if the player already belongs to a team in this tournament. |
| DELETE | `/api/tournois/{idTournoi}/equipes/{idEquipe}/joueurs/{idJoueur}` | Admin | Removes the membership and returns the updated team and roster. `200`, `400` for invalid IDs, `404` for a missing resource or membership. |

Team registration is allowed in the planned state. The membership check is scoped to the tournament, so the same player can join a team in another tournament.

### Rounds

| Method | Route | Access | Purpose and responses |
| --- | --- | --- | --- |
| GET | `/api/tournois/{idTournoi}/rounds` | Public | Lists rounds with their match IDs. `200`, `400` for an invalid ID, `404` if the tournament is missing. |
| GET | `/api/tournois/{idTournoi}/rounds/{idRound}` | Public | Gets one round and its match IDs. `200`, `400` for invalid IDs, `404` for a missing or out-of-scope round. |
| POST | `/api/tournois/{idTournoi}/rounds` | Admin | Accepts a nonempty array of objects with positive `numero_round` values. `200` with the tournament and its rounds, `400` for invalid or duplicate input numbers, `404` if the tournament is missing, `409` for a number already in use. |
| DELETE | `/api/tournois/{idTournoi}/rounds/{idRound}` | Admin | Deletes an empty round. `200` with the tournament and remaining rounds, `400` for invalid IDs, `404` for a missing or out-of-scope round, `409` if it contains matches. |

### Matches and scores

| Method | Route | Access | Purpose and responses |
| --- | --- | --- | --- |
| GET | `/api/tournois/{idTournoi}/matchs` | Public | Lists tournament matches, participating team IDs and scores. `200`, `400` for an invalid ID, `404` if the tournament is missing. |
| GET | `/api/tournois/{idTournoi}/matchs/{idMatch}` | Public | Gets match details and scores. `200`, `400` for invalid IDs, `404` for a missing or out-of-scope match. |
| POST | `/api/tournois/{idTournoi}/rounds/{idRound}/matchs` | Admin | Creates one match from `numeroMatch` and `equipes`. `200` with the round and its match IDs, `400` for invalid input, `404` for missing or out-of-scope resources, `409` for a match number already used in the round. |
| POST | `/api/tournois/{idTournoi}/rounds/{idRound}/matchs/batch` | Admin | Creates a nonempty array of matches in one transaction. `200` with the round and its match IDs, `400` for invalid entries or duplicate input numbers, `404` for missing or out-of-scope resources, `409` for a number already used in the round. |
| DELETE | `/api/tournois/{idTournoi}/rounds/{idRound}/matchs/{idMatch}` | Admin | Removes the match and its participations. `200` with the round and its match IDs, `400` for invalid IDs, `404` if a resource is missing or the match is outside the round. |
| PATCH | `/api/tournois/{idTournoi}/matchs/{idMatch}/equipes/{idEquipe}/score` | Admin | Sets a nonnegative integer `score` for a participating team. `200` with a message, `400` for invalid input, `404` for a missing resource or participation, `409` if the tournament is outside the in-progress state. |

In Development, the application also exposes the generated document at `GET /openapi/v1.json`. A successful request returns `200`. The shipped Compose profile runs in Production and does not map that endpoint.

### Request and response examples

The examples use synthetic data. Use the actual IDs returned by your API. For protected requests, keep the cookies issued by login in your HTTP client.

**Log in** with `POST /api/login` and `Content-Type: application/json`.

```json
{
  "email": "admin@example.invalid",
  "pwd": "<your administrator password>"
}
```

A successful login returns `200 OK`, sets the authentication cookies, and produces a body like this.

```json
{
  "id": 1,
  "email": "admin@example.invalid",
  "role": "Administrateur"
}
```

**Create a game** with `POST /api/jeux` as an administrator.

```json
{
  "titre_jeu": "Example Arena",
  "url_image_jeu": "https://example.invalid/arena.png"
}
```

The response is `201 Created` with a `Location` header such as `/api/jeux/12121212-1212-4212-8212-121212121212`.

```json
{
  "id_jeu": "12121212-1212-4212-8212-121212121212",
  "titre_jeu": "Example Arena",
  "url_image_jeu": "https://example.invalid/arena.png"
}
```

**Create a match** with `POST /api/tournois/11111111-1111-4111-8111-111111111111/rounds/7/matchs`. Both teams and the round must belong to that tournament.

```json
{
  "numeroMatch": 1,
  "equipes": [
    "22222222-2222-4222-8222-222222222222",
    "33333333-3333-4333-8333-333333333333"
  ]
}
```

The `200 OK` response describes the updated round. The `matchs` array contains match IDs.

```json
{
  "id": 7,
  "numero_round": 1,
  "id_tournoi": "11111111-1111-4111-8111-111111111111",
  "matchs": [19]
}
```

After starting the tournament with `PATCH /api/tournois/11111111-1111-4111-8111-111111111111` and `{"status_tournoi": 1}`, send `{"score": 7}` to `PATCH /api/tournois/11111111-1111-4111-8111-111111111111/matchs/19/equipes/22222222-2222-4222-8222-222222222222/score`. The successful response is `200 OK` with the string body `Le score de l'équipe a été mis à jour avec succès`.

## Authentication and access

The website and API share account verification, role mapping and the existing password hash format. The login actions issue JWT access and refresh cookies. The database stores a hash of the refresh token. The API accepts either the access cookie or the `Authorization: Bearer` header and retains its 401 and 403 behavior.

The website redirects unauthenticated visitors to the French sign-in page when they visit a protected web route. Administration actions require `Administrateur` on the server. All state-changing HTML forms require an anti-forgery token. Logout clears the browser cookies and revokes the stored refresh token when present.

## Installation with Docker Compose

Install Docker with Compose and Python 3 for administrator provisioning. Run the following commands in PowerShell from the repository root.

1. Copy [.env.compose.example](.env.compose.example) to `.env.compose.local`. Set `MARIADB_ROOT_PASSWORD`, `MARIADB_PASSWORD` and `JWT_KEY` to distinct random values of at least 32 bytes encoded as hexadecimal. The [deployment guide](docs/deployment.md) includes a command to generate the file directly. Set `API_HOST_PORT` to an available port if 8080 is already in use.
2. Start the website and MariaDB on a new named Compose project. MariaDB initializes its schema only when the project's database volume is first created.

   ```powershell
   $project = 'aux-claviers-citoyens'
   $stack = @('-p', $project, '--env-file', '.env', '--env-file', '.env.compose.local')
   docker compose @stack config --quiet
   docker compose @stack up -d --build --wait --wait-timeout 120
   docker compose @stack ps
   ```

3. Provision the first administrator from an interactive terminal. The script asks for the email, name and a password of 16 to 48 characters.

   ```powershell
   python database/bootstrap-admin.py --project-name $project --env-file .env.compose.local
   ```

4. Open [the website](http://127.0.0.1:8080/) and sign in through **Se connecter**. Change the URL port if you overrode `API_HOST_PORT`. The same server exposes the REST API under `/api`.

Use `docker compose @stack stop` to stop the stack and `docker compose @stack start` to resume it. `docker compose @stack down` retains the named database volume.

### E6 demonstration

1. Open **Administration** and add a game and two players.
2. Create a tournament with a capacity of two teams. Open **Gérer les équipes**, register two teams and add a player to each team.
3. Open **Gérer les manches et matchs**, create a round and schedule two matches with different numbers. Use **Ajouter un autre match** to submit both matches together.
4. Set the tournament to **En cours**. Save one team's score in one match, then open the public **Matchs et scores** page to show the change and see that the other match retained its score.
5. Create a visitor account in **Administration**, sign out and sign in as that visitor to demonstrate the protected administration routes.

## Build and regression tests

Use the .NET 10 SDK or a newer SDK that supports `net10.0`. Run the following commands in PowerShell from the repository root.

```powershell
dotnet build .\Aux_Claviers_Citoyens.Api\Aux_Claviers_Citoyens.Api.slnx
pwsh -File .\tests\Invoke-MvcRegression.ps1
```

The regression runner generates its own secrets and uses a unique Compose project and database volume. It covers the API contracts, Razor flows, roles, anti-forgery validation, French messages, database rollback and persistence after restarting Compose. It briefly revokes write permission on its own database to verify a rollback after match IDs are generated. To include Chrome checks and screenshots at 390 × 844 and 1440 × 900, install Python Playwright and Google Chrome, then add `-Browser` to the script command.

The final migration run passed **167 checks**, including all 38 REST operations, protected Razor workflows and Chrome browser checks. The build completed with zero errors.

## Known limitations

- The application checks team capacity and duplicate membership before saving. Simultaneous requests may bypass those checks, and racing duplicates against a unique key can result in HTTP 500.
- The Compose profile binds to loopback over HTTP. The existing API cookies keep their original flags and JWT behavior. A signed access token remains usable until expiration even after logout. The application does not implement a token refresh endpoint.
- Event scoring and automatic rankings are outside the implemented competition rules. Match scores belong to individual team participations.
- The build still reports dependency advisories for `Microsoft.Bcl.Cryptography` 10.0.2 and `MySqlConnector` 2.4.0, plus existing warnings for the PBKDF2 constructor. [Microsoft .NET advisory](https://github.com/advisories/GHSA-jhxf-6qff-p2jg) · [MySqlConnector advisory](https://github.com/advisories/GHSA-473q-m89c-ghf8)
- The repository documents v2.2 requirements and prior audits in its history and application documentation. It does not include standalone copies of the brief or the audit reports.

The migration also corrected an existing status read error. MariaDB stores the value `2` for a finished tournament in `TINYINT(1)`. Reading the column as a number preserves that value and prevents reopening a finished tournament. The database schema is unchanged.
