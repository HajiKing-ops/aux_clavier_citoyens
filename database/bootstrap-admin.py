"""Create the first administrator on the selected Compose database."""
import argparse
import base64
import getpass
import hashlib
from pathlib import Path
import secrets
import subprocess
import sys


ROOT = Path(__file__).resolve().parents[1]


def sql_text(value):
    return "CONVERT(X'" + value.encode("utf-8").hex() + "' USING utf8mb4) COLLATE utf8mb4_general_ci"


def initialize_admin(project_name, env_file, email, name, password):
    if len(email) > 200 or email.count("@") != 1 or any(character.isspace() for character in email):
        raise ValueError("Saisissez une adresse e-mail valide de 200 caractères au maximum.")
    local_part, domain = email.split("@")
    if not local_part or not domain:
        raise ValueError("Saisissez une adresse e-mail valide.")
    if not 1 <= len(name) <= 60:
        raise ValueError("Le nom doit comporter entre 1 et 60 caractères.")
    if not 16 <= len(password) <= 48 or password.isspace():
        raise ValueError("Le mot de passe doit comporter entre 16 et 48 caractères.")

    # Format lu par PasswordHelper : sel (16 octets), puis PBKDF2-SHA256 (48 octets).
    salt = secrets.token_bytes(16)
    digest = hashlib.pbkdf2_hmac("sha256", password.encode("utf-8"), salt, 100000, 48)
    stored = base64.b64encode(salt + digest).decode("ascii")

    query = f"""INSERT INTO utilisateur (email, nom, Pwd, role)
SELECT {sql_text(email)}, {sql_text(name)}, {sql_text(stored)}, 'Admin'
FROM DUAL
WHERE NOT EXISTS (SELECT 1 FROM utilisateur WHERE role = 'Admin')
  AND NOT EXISTS (SELECT 1 FROM utilisateur WHERE email = {sql_text(email)});
SELECT ROW_COUNT();
"""
    docker_args = [
        "docker", "compose", "--project-name", project_name,
        "--env-file", ".env", "--env-file", str(env_file),
        "exec", "-T", "db", "sh", "-ec",
        'MYSQL_PWD="$MARIADB_ROOT_PASSWORD" exec mariadb --protocol=socket '
        '--user=root --database="$MARIADB_DATABASE" --batch --skip-column-names',
    ]
    completed = subprocess.run(
        docker_args, cwd=ROOT, input=query, encoding="utf-8", capture_output=True, timeout=30
    )
    if completed.returncode != 0:
        raise RuntimeError("Échec du provisionnement. Vérifiez le projet Compose, son fichier local et l’état de MariaDB.")
    return completed.stdout.strip() == "1"


def main():
    parser = argparse.ArgumentParser(description="Provisionner le premier administrateur du projet Compose.")
    parser.add_argument("--project-name", required=True, help="Nom du projet Compose à cibler.")
    parser.add_argument("--env-file", type=Path, default=Path(".env.compose.local"))
    args = parser.parse_args()
    if not sys.stdin.isatty():
        parser.exit(1, "Exécutez cette commande depuis un terminal interactif.\n")
    try:
        email = input("Adresse e-mail : ").strip()
        name = input("Nom : ").strip()
        password = getpass.getpass("Mot de passe : ")
        if password != getpass.getpass("Répétez le mot de passe : "):
            raise ValueError("Les mots de passe saisis sont différents.")
        if not initialize_admin(args.project_name, args.env_file.resolve(), email, name, password):
            raise ValueError("Un administrateur existe déjà ou cette adresse e-mail est déjà utilisée.")
    except (ValueError, RuntimeError) as error:
        parser.exit(1, str(error) + "\n")
    except (OSError, subprocess.TimeoutExpired, EOFError, KeyboardInterrupt):
        parser.exit(1, "Provisionnement interrompu ou Docker indisponible.\n")
    print("Premier administrateur créé.")


if __name__ == "__main__":
    main()
