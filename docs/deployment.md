# Déployer Aux Claviers Citoyens avec Docker Compose

## Architecture

Compose lance deux services. Le service `api` héberge le site MVC et l’API REST. Il écoute sur le port 8080 du conteneur et publie le port hôte sur `127.0.0.1`. Il utilise le nom `db` pour joindre MariaDB sur le réseau du projet. MariaDB conserve ses données dans le volume nommé `db_data`, préfixé par le nom du projet Compose. Compose attend l’état `healthy` de MariaDB avant de démarrer l’application.

L’image de l’application restaure et publie le projet `net10.0` avec le SDK .NET 10, puis copie la publication dans une image ASP.NET Core 10 qui exécute l’application avec l’utilisateur non privilégié de l’image. Les fichiers de configuration locaux et les exports SQL sont exclus du contexte de build. Les trois images officielles sont fixées à une version et à un digest. [Ordre de démarrage Compose](https://docs.docker.com/compose/how-tos/startup-order/) · [Images .NET et port 8080](https://learn.microsoft.com/dotnet/core/compatibility/containers/8.0/aspnet-port)

## Prérequis

- Docker Desktop en mode conteneurs Linux ou Docker Engine avec le plugin Compose.
- Accès à Microsoft Container Registry, Docker Hub et NuGet pour le premier build.
- Un port TCP hôte libre. Le port par défaut est 8080.
- Python 3 pour provisionner le premier administrateur. Les commandes ci-dessous utilisent PowerShell 7 et sont lancées à la racine du dépôt.

    docker version
    docker compose version

## Configuration

`.env` contient les valeurs publiques. Créez `.env.compose.local` pour les valeurs propres à l’installation. Ne copiez aucune valeur de l’ancienne configuration locale ni d’un export.

| Variable Compose | Usage |
|---|---|
| `API_HOST_PORT` | Port HTTP hôte, par défaut 8080. |
| `MARIADB_DATABASE`, `MARIADB_USER` | Nom du schéma et compte SQL applicatif. |
| `MARIADB_ROOT_PASSWORD` | Mot de passe SQL du compte root local au conteneur MariaDB. |
| `MARIADB_PASSWORD` | Mot de passe SQL du compte dédié à l’API. |
| `JWT_KEY` | Clé privée de signature JWT. |
| `JWT_ISSUER`, `JWT_AUDIENCE`, `JWT_EXPIRE_MINUTES` | Paramètres de validation JWT et durée du jeton d’accès. |

Les trois secrets doivent être distincts. Utilisez des valeurs hexadécimales aléatoires de 32 octets ou plus. Ce format est compatible avec la chaîne de connexion construite dans Compose. Protégez le fichier local par les permissions du compte qui déploie et évitez d’imprimer une configuration Compose résolue.

Pour générer le fichier local une fois, sans afficher ses valeurs, exécutez les commandes suivantes. Le modèle `.env.compose.example` documente les mêmes champs pour une configuration manuelle.

    $localEnv = '.env.compose.local'
    if (Test-Path -LiteralPath $localEnv) { throw 'Le fichier local existe déjà.' }
    $values = foreach ($key in 'MARIADB_ROOT_PASSWORD','MARIADB_PASSWORD','JWT_KEY') {
        $bytes = [Security.Cryptography.RandomNumberGenerator]::GetBytes(32)
        "$key=$([Convert]::ToHexString($bytes).ToLowerInvariant())"
    }
    $values | Set-Content -LiteralPath $localEnv -Encoding utf8

Pour changer le port, ajoutez par exemple `API_HOST_PORT=18080` au fichier local. Ce deuxième fichier prévaut sur `.env`. Les variables déjà exportées dans le shell peuvent prendre la priorité, donc vérifiez leur provenance avant de lancer un deuxième environnement.

Compose injecte `ConnectionStrings__DefaultConnection`, `Jwt__Key`, `Jwt__Issuer`, `Jwt__Audience` et `Jwt__ExpireMinutes` dans l’API, via le fournisseur de configuration ASP.NET Core. L’option `Deployment__UseHttpsRedirection=false` sert au profil Docker HTTP sur boucle locale. En développement hors Docker, la redirection HTTPS garde son comportement par défaut. L’API lancée par Compose est en environnement Production et l’OpenAPI de développement reste désactivée. [Configuration ASP.NET Core](https://learn.microsoft.com/aspnet/core/fundamentals/configuration/?view=aspnetcore-10.0)

## Construire et démarrer

Choisissez un nom de projet propre à l’installation, puis gardez le même nom et les mêmes fichiers d’environnement pour toutes les commandes.

    $project = 'aux-claviers-citoyens'
    $stack = @('-p', $project, '--env-file', '.env', '--env-file', '.env.compose.local')
    docker compose @stack config --quiet
    docker compose @stack build
    docker compose @stack up -d --wait --wait-timeout 120
    docker compose @stack ps

Vérifiez que `db` est `healthy` et que `api` est démarré. Ouvrez [l’accueil du site](http://127.0.0.1:8080/) dans le navigateur, puis effectuez une lecture API qui interroge la base.

    Invoke-RestMethod 'http://127.0.0.1:8080/api/jeux'

Sur une installation fraîche, la liste est vide. Adaptez l’URL si vous avez changé le port hôte. Les routes publiques comprennent aussi `/api/tournois` et `/api/joueurs`.

## Initialisation MariaDB et premier administrateur

L’image officielle initialise le schéma et le compte SQL applicatif à la création du volume, puis exécute `database/init.sql` une fois. Le script crée les tables, PK, FK, index uniques et colonnes de l’export corrigé, dont `utilisateur.nom`. Il ne contient aucun enregistrement. La configuration serveur `lower_case_table_names=1` est fixée dès l’initialisation pour conserver la résolution des noms de tables entre Windows et Linux. Gardez cette valeur sur toute la durée de vie du volume. [Préparation du healthcheck MariaDB](https://mariadb.com/docs/server/server-management/automated-mariadb-deployment-and-administration/docker-and-mariadb/using-healthcheck-sh) · [Paramètres MariaDB](https://mariadb.com/docs/server/server-management/variables-and-modes/server-system-variables)

Lorsque MariaDB est saine et depuis un terminal interactif, lancez le provisionnement une fois.

    python database/bootstrap-admin.py --project-name $project --env-file .env.compose.local

Le script demande l’adresse e-mail, le nom et un mot de passe de 16 à 48 caractères avec confirmation masquée. Il produit un hachage salé dans le format déjà reconnu par l’API et insère le premier compte de rôle `Admin` via le socket local du conteneur MariaDB. Le mot de passe n’apparaît ni dans les arguments de commande ni dans le SQL transmis. Exécutez le provisionnement avec un seul opérateur. Si un administrateur existe déjà ou si l’e-mail est pris, le script conserve les comptes présents.

Sur le site, ouvrez **Se connecter** avec ce compte pour afficher le lien **Administration**. Pour un client REST, envoyez `POST /api/login` avec un corps JSON contenant `email` et `pwd`, puis conservez les cookies de réponse pour les appels protégés. Ce profil HTTP est prévu pour les accès locaux et les essais. Les limites de déploiement et les avertissements de dépendances figurent dans le [README](../README.md#known-limitations).

## Arrêter, redémarrer et consulter les journaux

    docker compose @stack logs --tail 100 api db
    docker compose @stack logs -f api
    docker compose @stack stop
    docker compose @stack start
    docker compose @stack restart
    docker compose @stack down
    docker compose @stack up -d --wait --wait-timeout 120

`down` sans option de suppression des volumes conserve le volume nommé. Lors d’une relance avec ce volume, MariaDB reprend les données et le compte existants. Un changement du fichier d’environnement peut nécessiter la recréation de l’API par `up -d`. Changer les valeurs MariaDB dans ce fichier ne reconfigure pas les comptes déjà présents dans le volume. Une rotation de ces identifiants demande une opération coordonnée et une sauvegarde indépendante du volume.

| Symptôme | Vérification |
|---|---|
| La publication de port échoue | Choisissez un autre `API_HOST_PORT` et relancez `up`. |
| Un secret est indiqué comme manquant | Vérifiez les deux options `--env-file`, le nom des variables et `docker compose @stack config --quiet`. |
| MariaDB reste en initialisation | Inspectez `docker compose @stack ps` puis `docker compose @stack logs --tail 100 db`. |
| API démarrée mais lecture indisponible | Consultez les logs API, l’état de MariaDB et la cohérence des identifiants avec le volume. |
| Échec de restauration NuGet | Vérifiez l’accès de Docker à NuGet. |
| Échec à la première connexion | Vérifiez que le premier administrateur a été créé pour ce projet et que le client conserve les cookies. |

## Reproduire sur une installation distincte

Gardez le déploiement courant en place. Choisissez un nouveau nom de projet, un port hôte libre et un nouveau fichier local ignoré, par exemple `.env.repro.local`. Générer ses trois secrets comme ci-dessus, sous ce nom, puis renseignez le port distinct. Les comptes SQL, conteneurs, réseau et volume sont alors indépendants.

    $repro = @('-p', 'aux-claviers-citoyens-repro', '--env-file', '.env', '--env-file', '.env.repro.local')
    docker compose @repro config --quiet
    docker compose @repro up -d --build --wait --wait-timeout 120
    docker compose @repro ps
    python database/bootstrap-admin.py --project-name aux-claviers-citoyens-repro --env-file .env.repro.local

Pour arrêter cette installation d’essai, exécutez `docker compose @repro down`. Elle pourra reprendre son volume plus tard. Pour un nouvel essai vide, attribuez un autre nom de projet et un autre port. Cette procédure ne réutilise ni un volume existant ni un export contenant des données.

Pour les vérifications automatisées, lancez `pwsh -File .\tests\Invoke-MvcRegression.ps1` depuis la racine. Le script crée un autre projet Compose et supprime ses propres conteneurs et son volume après les tests.
