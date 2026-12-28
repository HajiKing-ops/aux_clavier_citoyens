# Aux Claviers Citoyens

## 1. Project overview

Aux Claviers Citoyens is a BTS SIO SLAM educational project built around the *Cahier des charges développement – Aux Claviers Citoyens v2.2*. The brief calls for an esports tournament application that organizers can use to manage competitors, schedule matches, and record results. This repository provides the ASP.NET Core Web API, the MariaDB schema, and a Docker Compose deployment. Spectators can browse competition data. Administrators manage the competition and record each team's score.

## 2. Features

| Module | Implemented behavior |
| --- | --- |
| Authentication and users | Log in and out, look up user profiles, update your own profile or password, and let administrators provision visitor accounts. |
| Games | List, view, create, update, and delete game records. A tournament references one game. |
| Tournaments | Manage tournament details, team capacity, and the planned, in-progress, and finished lifecycle. |
| Players | Manage player profiles with a unique pseudonym and an optional avatar. Players can be reused across tournaments. |
| Teams and memberships | Register and rename tournament teams, add or remove players, and view team rosters. |
| Rounds | List and inspect rounds, create rounds in a batch, and delete empty rounds. |
| Matches and scores | List and inspect matches, create single or multiple matches within a round, delete matches, and record a score for each participating team. |

## 3. Technology stack

| Technology | Version or configuration |
| --- | --- |
| C# and ASP.NET Core Web API | `net10.0`, with nullable reference types and implicit usings enabled. The Docker build uses SDK `10.0.402` and ASP.NET Core Runtime `10.0.12`. |
| EF Core and MariaDB access | EF Core `9.0.0` and MySqlConnector `2.4.0` in the resolved build, through `Pomelo.EntityFrameworkCore.MySql` `9.0.0`. |
| Authentication and OpenAPI | `Microsoft.AspNetCore.Authentication.JwtBearer` and `Microsoft.AspNetCore.OpenApi`, both `10.0.12`. The project still references the legacy `Microsoft.Owin.Security.Cookies` `4.2.3` package. |
| Database | Official MariaDB `11.4` image pinned by digest. Integration tests used `11.4.13` with InnoDB and `utf8mb4_general_ci`. |
| Deployment | Docker Compose with a multi-stage Linux API image. Python 3 and its standard library are used for first-administrator provisioning. |

The declared versions are in the [project file](Aux_Claviers_Citoyens.Api/Aux_Claviers_Citoyens.Api/Aux_Claviers_Citoyens.Api.csproj). The pinned images are in the [Dockerfile](Aux_Claviers_Citoyens.Api/Aux_Claviers_Citoyens.Api/Dockerfile) and [Compose configuration](compose.yaml).

## 4. Software architecture

The main request path runs from a controller through a service and a repository to EF Core. [Program.cs](Aux_Claviers_Citoyens.Api/Aux_Claviers_Citoyens.Api/Program.cs) wires up authentication, authorization, controller routing, and scoped dependencies, including the MariaDB-backed `AppDbContext`.

```mermaid
flowchart LR
    Client["HTTP client"] --> Pipeline["ASP.NET Core middleware"]
    Pipeline --> Controller["Controllers"]
    Controller --> Service["Services via interfaces"]
    Service --> Repository["Repositories via interfaces"]
    Repository --> Context["AppDbContext / EF Core"]
    Context --> Database[("MariaDB")]
    Service --> Result["DTOs and ServiceResult"]
    Result --> Controller
    Controller -->|HTTP response| Client
    Pipeline -.->|Login and logout| Auth["AuthController and RoleService"]
    Auth --> Context
```

| Component | Responsibility |
| --- | --- |
| `Controllers/` | Define routes, receive inputs, apply authorization attributes, and translate operation results into HTTP statuses and response bodies. |
| `Services/` | Implement business validation and orchestration. Map persisted entities to response DTOs and coordinate calls to repositories. |
| `Repository/` | Implement async LINQ queries, persistence, and transactions for multi-step changes. |
| `Interface/` | Define the service and repository contracts registered with dependency injection. |
| `DTOs/` | Represent request and response shapes. Response DTOs omit stored passwords and token records. |
| `Models/` | Represent MariaDB entities and mapped columns. |
| `Results/` | `ServiceResult<T>` carries success, optional data, and an error code. `ServiceResult` is used for operations that do not return data. |
| `Data/AppDbContext.cs` | Exposes the 12 entity sets and defines composite keys and relationships through EF Core. |
| `Helpers/` and `Enums/` | Implement password hashing and JWT operations, and define the tournament status values. |

Authentication is an exception to the usual layering. The login and logout actions use `AppDbContext` directly, and role resolution uses a context query.

**Example request lifecycle.** On `PATCH /api/tournois/{idTournoi}/matchs/{idMatch}/equipes/{idEquipe}/score`, the middleware authenticates the JWT and checks the `Administrateur` role. `MatchController` binds the score DTO and calls `IMatchService`. `MatchService` validates the IDs and score, checks that the tournament is in progress, and resolves the match and team participation. `IMatchRepository` loads and saves that participation through EF Core. The controller maps the `ServiceResult` to an HTTP response, such as `200` on success, `404` for a missing participation, or `409` when the tournament is outside the scoring state.

## 5. Project structure

```text
.
├── .env                              # Shareable Compose defaults
├── .env.compose.example              # Template for private local settings
├── .gitignore
├── README.md
├── compose.yaml
├── database/
│   ├── bootstrap-admin.py
│   └── init.sql
├── docs/
│   └── deployment.md
└── Aux_Claviers_Citoyens.Api/
    ├── Aux_Claviers_Citoyens.Api.slnx
    └── Aux_Claviers_Citoyens.Api/
        ├── .dockerignore
        ├── Aux_Claviers_Citoyens.Api.csproj
        ├── Dockerfile
        ├── Program.cs
        ├── appsettings.json
        ├── appsettings.Development.json
        ├── Properties/
        ├── Controllers/
        ├── Services/
        ├── Repository/
        ├── Interface/
        ├── DTOs/
        ├── Models/
        ├── Results/
        ├── Data/
        ├── Helpers/
        └── Enums/
```

## 6. Database architecture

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

## 7. API documentation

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

## 8. Authentication and security

- **JWT and cookies.** Login issues an HMAC-SHA256 access JWT containing user ID, role, and email. The JWT bearer middleware checks the signing key, issuer, audience, and expiry with zero clock skew. It reads the token from the `AccessToken` cookie when present. Compose defaults the JWT lifetime to 15 minutes. The access cookie itself is fixed at 15 minutes. The refresh cookie and its database expiry are set to seven days. The two cookies use `HttpOnly` and `SameSite=Strict`. The database stores a SHA-256 hash of the random refresh token.
- **Passwords and roles.** The app stores salted PBKDF2-HMAC-SHA256 password hashes with 100,000 iterations. User creation and password changes enforce the 8–48 character range. The bootstrap script requires 16–48 characters. The database role `Admin` maps to the JWT role `Administrateur`. The other recognized roles are `Joueur` and `Visiteur`. Accounts created through the API receive `Visiteur`. Tournament data mutations require admin authorization, while authenticated users can update their own account.
- **Input and persistence.** ASP.NET Core handles binding and services check IDs, required fields, lengths, duplicates, ownership of nested resources, and score values. The user API checks required email fields and length, and media fields are checked for presence or length where required. General email and URL format validation is still pending. EF Core and Pomelo translate typed LINQ queries and parameterize variable inputs. The SQL schema adds foreign keys and uniqueness constraints.
- **Container isolation and configuration.** Compose uses a dedicated MariaDB account on the project network. The database has no published host port and the API process runs as a non-root user. Compose injects the connection string and JWT configuration through environment variables. Local appsettings and private exports are excluded from the Docker build.
- **Security gaps.** Both cookies currently omit `Secure`. Logout clears the cookies and revokes the refresh record, but an already issued access JWT remains valid until expiry. The API has no refresh endpoint, explicit antiforgery protection, or login rate limiting. The CORS policy configures neither a list of allowed origins nor credentialed cross-origin requests. Authenticated users can look up another account's email and name. Use deployment-specific secrets and never reuse values from the tracked local configuration.

## 9. Installation and deployment

Use Docker Desktop in Linux container mode or Docker Engine with Compose. The first build needs registry and NuGet access. Have an available host port and Python 3 for administrator provisioning.

1. Copy [.env.compose.example](.env.compose.example) to `.env.compose.local`. Set distinct `MARIADB_ROOT_PASSWORD`, `MARIADB_PASSWORD`, and `JWT_KEY` values using at least 32 random bytes each, encoded as hexadecimal. Override `API_HOST_PORT` if 8080 is occupied. Keep the local file private.
2. Run the following from the repository root in PowerShell. MariaDB imports [database/init.sql](database/init.sql) on a fresh volume, and Compose waits for database health before starting the API.

   ```powershell
   $project = 'aux-claviers-citoyens'
   $stack = @('-p', $project, '--env-file', '.env', '--env-file', '.env.compose.local')
   docker compose @stack config --quiet
   docker compose @stack up -d --build --wait --wait-timeout 120
   docker compose @stack ps
   ```

3. Provision the first administrator in an interactive terminal. Then check the public games endpoint. Use your selected port if you overrode the default.

   ```powershell
   python database/bootstrap-admin.py --project-name $project --env-file .env.compose.local
   Invoke-RestMethod 'http://127.0.0.1:8080/api/jeux'
   ```

4. Stop the containers with `docker compose @stack stop` or remove them with `docker compose @stack down`. Both commands keep the volume when used as shown. Run `up` with the same project name to reuse the database.

See the [deployment guide](docs/deployment.md) for secret generation, environment settings, logs, troubleshooting, and a separate fresh installation.

## 10. Testing and validation

| Evidence | What it covers |
| --- | --- |
| Pre-deployment audit | Source-level architecture, security and database review, requirements traceability against v2.2, and functional checks on disposable MariaDB. |
| Phase 1 remediation | Composite keys for participation and event rules, dependency-safe deletions, tracked player updates, default visitor role on user creation, and corrected validation responses. The report recorded 86 post-change checks, 85 of which were also run before the fixes, plus a separate EF model probe. |
| Docker integration report | **121 successful checks** across two isolated Compose projects. Covered image build, database startup and initialization, authentication and authorization, tournament workflows, French error messages, data retention after restart and container recreation, and setup on a fresh volume. |

These are recorded integration checks using synthetic data on disposable databases. The repository contains no automated unit test project. The Docker report recorded a successful `dotnet build` with 16 warnings.

## 11. Known limitations and future improvements

- **Points and ranking.** The schema defines events and per-game point values. Event management, awarding points, and calculating rankings are pending.
- **Concurrency.** Sequential validation checks enforce capacity and a single team membership per tournament. Concurrent requests can bypass those application-level checks. Database uniqueness constraints protect their declared keys, but some racing duplicates can still return `500` instead of `409`.
- **Authentication and production deployment.** The shipped profile serves HTTP on the host's loopback interface. Public deployment requires TLS, secure cookie settings, a deliberate session and revocation policy, and a review of CSRF, CORS, and profile exposure.
- **Dependencies.** The Docker build reported `NU1903` for `Microsoft.Bcl.Cryptography` `10.0.2` and `NU1902` for `MySqlConnector` `2.4.0`. It also reported legacy OWIN compatibility and obsolete PBKDF2 constructor warnings. [Microsoft .NET advisory](https://github.com/advisories/GHSA-jhxf-6qff-p2jg) · [MySqlConnector advisory](https://github.com/advisories/GHSA-473q-m89c-ghf8)
- **Differences from v2.2.** The brief describes a session created on the first API consultation, with authentication stored in that session. The implementation uses JWT cookies issued on login and administrator-only account creation. The API uses three numeric tournament states and ISO 8601 timestamps, while the brief describes a Boolean state and day/month/year dates. It generates round and match IDs on the server, and a round exposes its number and match IDs. The brief describes IDs in creation inputs and a name in the round list. Score updates require an in-progress tournament. There is no separate match state to enforce the brief's in-progress match condition.

## 12. Author and educational context

Aux Claviers Citoyens is an educational project for the French **BTS Services informatiques aux organisations**, **Solutions logicielles et applications métiers (SIO SLAM)** specialization. It applies API design, relational modeling, authorization, and container deployment to an esports tournament workflow. See the repository's Git history for contributor attribution.
