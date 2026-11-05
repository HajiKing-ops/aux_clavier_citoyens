# Aux Claviers Citoyens

Aux Claviers Citoyens is a C# ASP.NET Core API for an esports tournament management application, developed in the context of a French **BTS SIO, SLAM option** educational project.

The repository currently provides authentication and user-management code, tournament data-access scaffolding, and models for teams, players, games, rounds, matches, and events. It is a **work in progress**: tournament and team management are not operational APIs, and known defects affect some user-management flows. It should not be treated as production-ready.

This README describes the checked-in source. The application was not built, started, or tested during this documentation review; HTTP responses below describe code paths rather than verified runtime results.

## 1. Project objectives

The application aims to centralize esports tournament information: games, tournament schedules and status, participating teams and players, rounds, matches, and scores. Its current development work also covers account management and authenticated access.

The implemented foundation demonstrates ASP.NET Core controllers, dependency injection, asynchronous Entity Framework Core queries, DTO mapping, password hashing, JWT claims, and a gradual separation of HTTP, business, and persistence responsibilities.

**Specification availability:** the original *Cahier des charges développement – Aux Claviers Citoyens* is not present in the current repository. Consequently, its API contracts, tournament constraints, team sizes, player eligibility rules, and authentication requirements cannot be compared reliably against this implementation. The status descriptions below classify source code, not compliance with an unavailable specification.

## 2. Technology stack

Versions are taken from [the project file](Aux_Claviers_Citoyens.Api/Aux_Claviers_Citoyens.Api/Aux_Claviers_Citoyens.Api.csproj).

| Technology | Repository evidence |
| --- | --- |
| C# / .NET | Target framework `net10.0`; nullable reference types and implicit usings enabled. No explicit C# language version or `global.json` SDK pin. |
| ASP.NET Core Web API | `Microsoft.NET.Sdk.Web`, attribute-routed controllers, authentication/authorization middleware, built-in DI. |
| JWT bearer authentication | `Microsoft.AspNetCore.Authentication.JwtBearer` **10.0.12**. |
| OpenAPI | `Microsoft.AspNetCore.OpenApi` **10.0.12**; document mapping enabled only in Development. No Swagger UI configuration. |
| Entity Framework Core / MySQL | `Pomelo.EntityFrameworkCore.MySql` **9.0.0**; EF Core is used through the provider dependency, without a separate direct EF Core package version declaration. |
| Legacy cookie package | `Microsoft.Owin.Security.Cookies` **4.2.3** is referenced, but no OWIN cookie authentication setup is present. |
| Cryptography | Built-in `System.Security.Cryptography`: PBKDF2-SHA256 passwords, HMAC-SHA256 JWT signing, SHA-256 refresh-token hashing. |
| Solution format | Visual Studio-style `.slnx` solution containing one API project. |

The MySQL server version is not pinned: `ServerVersion.AutoDetect(connectionString)` determines it from the configured server. Package restore, dependency compatibility, and build success have not been verified by this review.

## 3. Application architecture

The application is **partially layered**, rather than uniformly following a controller/service/repository architecture.

```mermaid
flowchart TD
    U[UtilisateurController] --> US[IUtilisateurService / UtilisateurService]
    US --> UR[IUtilisateurRepository / UtilisateurRepository]
    UR --> DB[AppDbContext]
    U --> CU[ICurrentUserService / CurrentUserService]
    A[AuthController] --> DB
    A --> RS[IRoleService / RoleService]
    RS --> DB
    DB --> EF[EF Core / Pomelo]
    EF --> MYSQL[(MySQL)]
    TC[TournoisController: unfinished]
    TC -. missing integration .-> TS[ITournoiService / TournoiService]
    TS --> TR[ITournoiRepository / TournoiRepository]
    TR --> DB
    TEAM[TeamController: no actions] -. injected context only .-> DB
```

Solid arrows show source-level calls or dependencies. Dashed arrows identify missing integration or an unused injected dependency, rather than working request flows.

### Responsibilities and current boundaries

- **Controllers** bind HTTP requests and select status codes. `UtilisateurController` delegates persistence-related work to its service, although it also injects an unused repository. `AuthController` performs login/logout orchestration and database reads/writes directly.
- **Services** implement user creation, updates, lookup, duplicate-email checks, password hashing, and DTO mapping. `CurrentUserService` reads claims without querying the database. `RoleService` queries `AppDbContext` directly and resolves the `Utilisateur.role` column; it does not use separate role tables.
- **Repositories** contain user persistence and tournament-list queries. The user update repository saves an entity already tracked by the same scoped context; it does not attach or update a detached entity itself.
- **DTOs** separate user API input/output from entities. User responses omit password hashes and roles; login has a separate role-bearing response. `TournoiResponseDto` exists, but `CreateTournoi` is empty.
- **EF Core** maps entities using attributes and one fluent composite-key configuration. No explicit relationship configuration or navigation properties are present.

In [Program.cs](Aux_Claviers_Citoyens.Api/Aux_Claviers_Citoyens.Api/Program.cs), the role, current-user, user-service, and user-repository interfaces are registered as scoped services, along with `AppDbContext`. **`ITournoiService` and `ITournoiRepository` are not registered**, and `TournoisController` does not inject or call them.

Most types use the `Aux_Claviers_Citoyens.Api` namespace hierarchy. An exception is `AuthController`, declared under `Microsoft.AspNetCore.Identity.Data`; this does not constitute a complete ASP.NET Core Identity integration.

### Results and error handling

`ServiceResult<T>` contains `IsSuccess`, nullable `Data`, and nullable `ErrorCode`. User controllers translate codes such as `EmailAlreadyExists`, `UserNotFound`, `InvalidPassword`, `InvalidInput`, and `invalidId` into HTTP responses. This wrapper is internal; the API returns DTOs or error messages, not a consistent `ServiceResult<T>` JSON envelope.

Errors are a mixture of empty responses and plain message strings. `[ApiController]` also supplies framework binding/validation behavior. No application-wide exception handler, custom exception middleware, or uniform error contract is configured. Database exceptions and malformed stored password hashes are not explicitly handled.

## 4. Repository structure

```text
.
├── README.md
├── .gitignore
└── Aux_Claviers_Citoyens.Api/
    ├── Aux_Claviers_Citoyens.Api.slnx
    └── Aux_Claviers_Citoyens.Api/
        ├── Aux_Claviers_Citoyens.Api.csproj
        ├── Aux_Claviers_Citoyens.Api.http
        ├── Program.cs
        ├── appsettings.json
        ├── appsettings.Development.json
        ├── Controllers/       # Authentication, users, tournament stub, team shell
        ├── Data/             # AppDbContext
        ├── DTOs/             # Request/response models and current-user information
        ├── Helpers/          # JwtHelper and PasswordHelper
        ├── Interface/        # Service and repository contracts
        ├── Models/           # Twelve EF entity classes
        ├── Properties/       # launchSettings.json
        ├── Repository/       # User and tournament persistence
        ├── Results/          # ServiceResult<T>
        └── Services/         # User, current-user, role, and tournament services
```

Some tournament filenames contain a space before `.cs`, including `ITournoiService .cs`, `ITournoiRepository .cs`, `TournoiRepository .cs`, and `TournoiResponseDto .cs`. Their type names do not contain that space. `RoleService` is in `Services/RolesService.cs`, and `CurrentUSerInfo` is the exact type spelling in `DTOs/CurrentUserInfo.cs`.

There is no frontend project, test project, Docker configuration, CI workflow, EF migration directory, or current database initialization script. Comments refer to a Flutter client, but its source is absent. The `.http` file still requests `/weatherforecast/`, for which there is no controller. Git history records removal of an obsolete SQL backup; it is not a supported initialization procedure.

## 5. Main features

| Domain | Present in source | Current limits |
| --- | --- | --- |
| Authentication | Email/password login, role lookup, JWT issuance, HttpOnly cookies, hashed refresh-token storage, logout revocation. | No refresh endpoint or token rotation; role and cookie issues described below. |
| Users | Administrator-restricted creation, lookup by ID, current-user lookup, partial profile/password updates. | Role mismatch blocks normal administrator creation; current-user extraction is defective. No public registration or user deletion endpoint. |
| Tournaments | Entity, response DTO, asynchronous list repository and service. | Controller listing returns `null`; service/repository are disconnected and unregistered. Creation is a no-op; no update/delete or individual lookup action. |
| Teams | `Equipe` entity and an injectable controller shell. | No team actions, service, or repository; no team business constraints. |
| Players | `Joueurs` and membership entity `l_appartenance`. | No player endpoints, membership workflow, eligibility checks, or user/player association. |
| Games | `Jeu` entity and game identifier fields in other models. | No game endpoints or game/tournament validation. |
| Rounds and matches | `Round`, `Matchs`, and `Participer` models, including a per-participation score field. | No scheduling, bracket generation, results entry, winner calculation, or score-processing logic. |
| Events | `Evenement` and `Proposer`, including a game-points field. | No event endpoints or event/game management rules. |

Tournament status is stored as an `int`; there is no status enum, documented value mapping, or transition validation. Dates and identifiers are represented in models without corresponding scheduling or association rules.

## 6. Authentication and authorization

### Login and session handling

`POST /api/login` looks up `Utilisateur` by email, verifies its password hash, resolves its role, and creates an access JWT plus a random refresh token. Login returns user ID, email, and role; token values are delivered in cookies rather than the JSON response.

| Item | Implementation |
| --- | --- |
| JWT claims | `ClaimTypes.NameIdentifier` = user ID; `ClaimTypes.Role` = resolved role; `ClaimTypes.Name` = email. |
| JWT signing/validation | HMAC-SHA256; issuer, audience, signing key, and lifetime validated; zero clock skew. |
| Access lifetime | JWT uses `Jwt:ExpireMinutes`; checked-in value is `15`. The access cookie independently expires after a hard-coded 15 minutes. |
| Refresh token | 64 cryptographically random bytes encoded as Base64; only its SHA-256 hash is persisted. Database record and cookie expire after seven days. |
| Cookies | `AccessToken` and `RefreshToken`; both `HttpOnly=true`, `SameSite=Strict`, **`Secure=false`**. |
| Token extraction | JWT bearer middleware reads `AccessToken` from cookies. Standard bearer-header handling remains available when no cookie token is supplied. |
| Logout | Reads the refresh cookie, hashes it, rejects missing/unknown/revoked tokens, sets `RevokedAt`, deletes both cookies, and saves changes. |

This is JWT bearer authentication with manual cookie transport, not an ASP.NET cookie-authentication ticket/session scheme. Logout does not invalidate an already copied access JWT before its expiration. It also does not explicitly reject a refresh record based on `ExpiresAt`.

There is **no refresh route**. Fields such as `ReplacedByTokenHash`, a locally generated unused `tokenFamilyId`, and the unused `HashFingerprint` helper do not provide refresh rotation, reuse detection, or fingerprint enforcement.

### Roles and current-user lookup

`RoleService` accepts only `Admin`, `Joueur`, and `Visiteur`; other values return no role and cause login to return `404`. User creation instead requires `[Authorize(Roles = "Administrateur")]`. Therefore, tokens issued by this login flow do not satisfy the creation policy. Newly created users also receive no role assignment in `UtilisateurService`; a database default, if any, is not documented.

The other user actions require `[Authorize]`. Lookup by ID permits any authenticated caller and returns that user's ID, name, and email, without ownership or administrator checks. Authentication and tournament controllers have no `[Authorize]` attributes; logout relies on possession of the refresh cookie.

**Known current-user defect:** `CurrentUserService.GetCurrentUser` constructs `ServiceResult<CurrentUSerInfo>` but never constructs its `Data` object before assigning `Data.Role` and `Data.UserId`. Valid claims therefore reach a null dereference. This affects `/api/utilisateur/me` and `/api/utilisateur/update`; their service implementations exist, but these HTTP flows should not be described as working.

### Password handling

`PasswordHelper` uses PBKDF2-SHA256 with a 16-byte random salt, 100,000 iterations, and a 48-byte derived hash. Salt and hash are concatenated and Base64 encoded for storage. Creation and password updates require 8–48 characters. A password update does not request the previous password or revoke existing tokens. Hash verification uses a manual byte comparison rather than a dedicated constant-time comparison and does not validate malformed stored hash input before decoding/copying.

## 7. Database architecture

[AppDbContext.cs](Aux_Claviers_Citoyens.Api/Aux_Claviers_Citoyens.Api/Data/AppDbContext.cs) exposes twelve `DbSet` properties. Table/column names, maximum string lengths, and keys are specified with model attributes. The sole fluent configuration is `HasKey(r => new { r.Id_joueurs, r.Id_equipe })` for `l_appartenance`.

| Entity / table | Configured primary key | Other significant columns |
| --- | --- | --- |
| `Utilisateur` / `utilisateur` | `Id` (`int`) | `email`, `nom`, `Pwd`, `role` |
| `RefreshToken` / `RefreshToken` | `Id_RefreshToken` (`int`) | `TokenHash`, timestamps, `ReplacedByTokenHash`, `Id` |
| `Tournoi` / `tournoi` | `Id_tournoi` (`string`, max 36) | `nom_tournoi`, integer status, nullable start/end dates, `Id_jeu` |
| `Equipe` / `equipe` | `Id_equipe` (`string`, max 36) | Name, image URL, `point_equipe`, `Id_tournoi` |
| `Joueurs` / `joueurs` | `Id_joueurs` (`int`) | `pseudo`, avatar URL |
| `l_appartenance` / `l_appartenance` | Composite: `Id_joueurs`, `Id_equipe` | Membership identifier pair |
| `Jeu` / `jeu` | `Id_jeu` (`string`, max 36) | Title, image URL |
| `Round` / `round` | `id` (`int`) | `numero_round`, `Id_tournoi` |
| `Matchs` / `matchs` | `Id_match` (`int`) | `numero_match`, `Id` (`int`, target not configured) |
| `Participer` / `participer` | **`Id_equipe` only** | `Id_match`, `score` |
| `Evenement` / `evenement` | `Id_evenement` (`int`) | `libelle` |
| `Proposer` / `proposer` | **`Id_jeu` only** | `Id_evenement`, `point_jeu` |

### Relationships and schema limitations

The models contain scalar identifiers representing intended associations: tournament/game, team/tournament, round/tournament, player/team membership, team/match participation, game/event proposals, and refresh-token/user. **No navigation properties, `[ForeignKey]` declarations, or `HasOne`/`HasMany` mappings establish these as EF relationships.** Their database foreign keys and cardinalities cannot be verified from this repository. In particular, `Matchs.Id` has no explicit target, and no field links `Joueurs` to `Utilisateur`.

The membership composite key distinguishes player/team pairs, but no service enforces team capacity or limits a player's memberships. The participation key permits only one record per team in EF's model, regardless of match; the proposal key permits only one record per game, regardless of event. These are not composite keys in the current code.

There are no configured unique email/token-hash indexes, explicit cascade rules, seeds, EF migrations, `Database.Migrate`, or `EnsureCreated` calls. An external database may have additional constraints, but its current schema is not included. String identifiers are not generated by application code. No authoritative schema creation or first-administrator provisioning procedure is documented.

## 8. API documentation

All controller routes below come from the current source. Successful responses assume the request reaches the relevant code branch, with valid configuration and database schema. Binding failures can also produce framework `400` responses; protected routes can produce `401` or `403` before controller execution.

### Explicit HTTP actions

| Method | Route | Purpose / request | Authorization | Source-level success | Important errors / limitations |
| --- | --- | --- | --- | --- | --- |
| `POST` | `/api/login` | JSON `email`, `pwd`; authenticate an existing account. | Public | `200`: `{ id, email, role }` plus authentication cookies. | `400`: blank credentials or missing stored hash; `401`: unknown user or wrong password; `404`: unresolved role. Malformed hashes can throw. |
| `POST` | `/api/logout` | No body; requires `RefreshToken` cookie. | No `[Authorize]`; refresh-cookie check in action | `200`: logout message; revokes refresh record and deletes cookies. | `400`: missing refresh cookie; `401`: unknown or revoked refresh token. |
| `POST` | `/api/utilisateur` | JSON `nom`, `email`, `pwd`; create a user. | Role **`Administrateur`** | `201`: `{ id, email, nom }`. | `400`: blank input or password outside 8–48 characters; `409`: email already exists. Login issues different role names; no role is assigned to the new user. |
| `PUT` | `/api/utilisateur/update` | JSON with one or more of `nom`, `email`, `pwd`; update the caller. | Authenticated | Intended `200`: `{ id, email, nom }`. | `400`: empty update, invalid password, or missing user; `409`: duplicate email; `401`: invalid claims. **Current-user null dereference blocks valid-claims flow.** |
| `GET` | `/api/utilisateur/me` | No body; retrieve caller profile. | Authenticated | Intended `200`: `{ id, email, nom }`. | `400`: invalid ID; `404`: missing user; `401`: invalid claims. **Same current-user defect.** |
| `GET` | `/api/utilisateur/{id}` | Integer ID; retrieve another or the same user's profile. | Authenticated | `200`: `{ id, email, nom }`. | `400`: nonpositive/invalid ID; `404`: missing user. No per-user access restriction. |
| `GET` | `/api/tournois` | Intended tournament listing; no body. | Public | **No implemented success response:** `GetAll()` returns `null`. | Does not call the existing tournament service or repository; runtime failure expected. |

### Unfinished actions and absent routes

`TournoisController.CreateTournoi()` is a public method with no HTTP verb attribute or action-specific route. It inherits the controller's `/api/tournois` route without a method restriction and merely returns an empty `Ok()`; it does not accept a creation DTO or save a tournament. Its overlap with `GetAll` is a routing/API-description concern. It is not a verified `POST` creation contract, and there is no `/api/tournois/CreateTournoi` route attribute.

`TeamController` declares `/api/team` but has **no actions**, so the prefix alone provides no team endpoint. There are no refresh, public registration, user deletion, game, player, round, match, event, or complete tournament CRUD endpoints.

### Request shapes

With default ASP.NET Core JSON options, examples use camel-case JSON properties. These are request illustrations, not requests executed during this review.

Login:

```json
{
  "email": "player@example.invalid",
  "pwd": "<existing-account-password>"
}
```

User creation, subject to the role-policy blocker:

```json
{
  "nom": "Example Player",
  "email": "player@example.invalid",
  "pwd": "<password-of-8-to-48-characters>"
}
```

Profile update, subject to the current-user blocker:

```json
{
  "nom": "Updated Display Name"
}
```

Name and email values are trimmed during creation/update. Email format is not validated, and entity maximum lengths are not mirrored by DTO validation attributes. Omitting `pwd` during an update retains the existing hash; providing a non-null blank password is rejected. User responses never include `Pwd`.

### OpenAPI

`AddOpenApi()` is registered and `MapOpenApi()` is called only in Development. With its default mapping, the document is expected at `/openapi/v1.json`. No interactive Swagger UI is installed/configured. Document generation has not been verified, especially with the methodless tournament action described above.

## 9. Getting started

### Prerequisites

- A .NET SDK capable of targeting **.NET 10** and restoring the exact package versions declared in the project file.
- A reachable MySQL server compatible with the selected Pomelo provider. The required server version is not documented.
- An existing database whose schema matches the models, including refresh-token storage, plus a suitably restricted application account.
- Existing user data and a usable role for login. There is no working first-administrator bootstrap procedure in the repository.
- Optionally, Visual Studio with .NET 10 support to open the `.slnx` solution.

Schema provisioning is a prerequisite that this repository does not currently explain. No migration, seed, or backup-import command is provided here because there is no current authoritative initialization artifact.

## 10. Configuration

Configuration is read from the API project's `appsettings.json`, optional environment-specific settings, and standard ASP.NET Core configuration providers. `appsettings.Development.json` currently contains logging settings only. A `.env` file is ignored by Git, but no `.env` loader is configured.

| Configuration key | Purpose |
| --- | --- |
| `ConnectionStrings:DefaultConnection` | MySQL connection string used by `AppDbContext` and server-version autodetection. |
| `Jwt:Key` | Secret HMAC signing key; provide a strong private value suitable for HS256. |
| `Jwt:Issuer` | Expected issuer used both when issuing and validating JWTs. |
| `Jwt:Audience` | Expected audience used both when issuing and validating JWTs. |
| `Jwt:ExpireMinutes` | Integer JWT lifetime; the cookie lifetime remains hard-coded separately. |
| `Logging:LogLevel` | ASP.NET Core logging thresholds. |
| `AllowedHosts` | Host filtering configuration; checked-in value is `*`. |

The tracked configuration contains a populated signing key and database connection settings. Their values are intentionally omitted from this README. Treat the signing key as exposed and replace it before relying on the application.

For a local PowerShell session, replace **every placeholder** before using these environment overrides. These assignments are examples for a developer; they were not executed during the review and do not create configuration files:

```powershell
$env:ConnectionStrings__DefaultConnection = 'Server=<mysql-host>;Port=<mysql-port>;Database=<database-name>;User=<database-user>;Password=<database-password>;'
$env:Jwt__Key = '<strong-private-signing-key>'
$env:Jwt__Issuer = '<local-issuer>'
$env:Jwt__Audience = '<local-audience>'
$env:Jwt__ExpireMinutes = '15'
```

The `AllowFlutterWeb` CORS policy calls `WithOrigins()` with no origins and does not call `AllowCredentials()`. Despite its name/comment, it does not currently configure credentialed requests from a separate Flutter web origin. This cannot be resolved through the configuration keys above alone.

## 11. Running the application locally

The following commands reflect the actual project layout but are **unverified setup instructions**. Run them only after supplying private configuration and a matching database. Existing implementation defects remain applicable.

From the repository root, in the same PowerShell session as the environment overrides:

```powershell
Set-Location './Aux_Claviers_Citoyens.Api/Aux_Claviers_Citoyens.Api'
dotnet restore './Aux_Claviers_Citoyens.Api.csproj'
dotnet run --project './Aux_Claviers_Citoyens.Api.csproj' --launch-profile https
```

The checked-in [launch settings](Aux_Claviers_Citoyens.Api/Aux_Claviers_Citoyens.Api/Properties/launchSettings.json) define:

| Profile | URLs | Environment |
| --- | --- | --- |
| `https` | `https://localhost:7021` and `http://localhost:5174` | Development |
| `http` | `http://localhost:5174` | Development |

The HTTPS profile requires a usable local ASP.NET Core development certificate. The application enables HTTPS redirection. In Development, the expected OpenAPI URL for the HTTPS profile is `https://localhost:7021/openapi/v1.json`, subject to the generation limitations above. No browser is launched automatically.

Startup does not create or migrate the database. Server-version autodetection requires a reachable database server when the context options are initialized. Configuration, connectivity, schema, and startup success have not been verified.

## 12. Project implementation status

**Implemented** means substantive source code exists, not that an end-to-end test passed. **Partially implemented** means code/scaffolding exists with essential gaps or blockers. **Not implemented** means no workflow implementation was found.

| Capability | Classification | Evidence / remaining gap |
| --- | --- | --- |
| Password hashing and verification | Implemented | PBKDF2 helper used by login and user writes; verification hardening remains. |
| Login and JWT validation | Implemented | Login action, JWT helper, middleware, claims, and cookies; role/configuration prerequisites apply. |
| Logout | Implemented | Refresh-hash lookup, revocation timestamp, cookie deletion; copied access tokens retain their lifetime. |
| Refreshing/rotating tokens | Partially implemented | Token issuance, persistence, and replacement field exist; no refresh action or rotation/reuse logic. |
| User creation / role assignment | Partially implemented | Controller/service/repository exist; administrator role mismatch and omitted role assignment remain. |
| Authenticated user lookup by ID | Implemented | Service validation, repository lookup, response DTO; available to all authenticated callers. |
| Current-user profile retrieval | Partially implemented | Action and lookup service exist; claim-result initialization defect blocks the flow. |
| Profile and password updates | Partially implemented | Validation, hashing, and tracked-entity save exist; same current-user blocker. |
| Tournament listing | Partially implemented | Repository and DTO-mapping service exist; controller returns `null`, DI wiring absent. |
| Tournament creation | Partially implemented | Empty input DTO and no-op public controller method; no validation or persistence. |
| Tournament lookup by ID, update, deletion, status transitions | Not implemented | No corresponding workflow/actions. |
| Team, player, and membership management | Partially implemented | Entities and team controller shell only; no HTTP workflows or business constraints. |
| Games, rounds, matches, scores, events | Partially implemented | Data models only; no management, scheduling, scoring, or results workflows. |
| Database provisioning | Not implemented | No current migrations, initialization script, seeds, or automatic initialization. |
| Automated tests and frontend | Not implemented in this repository | No test or frontend project found. |

These classifications cannot be presented as a requirements acceptance matrix because the cahier des charges is unavailable.

## 13. Remaining development work

1. Initialize the current-user result data and align administrator role names and account-role assignment; define a first-administrator provisioning process.
2. Connect/register tournament services and repositories, give actions explicit HTTP contracts, and implement creation, lookup, update, deletion, and status/date rules.
3. Specify and implement team/player constraints, membership, game associations, round/match scheduling, scoring, and results workflows.
4. Define authoritative database relationships, suitable association keys, unique constraints, and a reproducible schema/provisioning process.
5. Complete refresh-token renewal, rotation/reuse handling, expiry enforcement, and token revocation policies.
6. Standardize DTO validation, exception handling, and API error responses; address cookie, CORS, access-control, and secret-management issues.
7. Add meaningful automated coverage and verify restore, build, startup, and documented HTTP contracts. Replace the stale `.http` example and validate OpenAPI generation.
8. Restore the original specification to enable an evidence-based requirements comparison.

These items describe future work; none was implemented as part of creating this README.

## 14. Security considerations

- **Signing-key exposure:** a populated JWT key is tracked in configuration. Replace it, keep private values outside version control, and review repository history when assessing exposure.
- **Cookie transport:** both cookies explicitly use `Secure=false`. HttpOnly prevents direct script reads but does not provide secure transport or replace a deliberate CSRF strategy. `SameSite=Strict` exists; no explicit anti-forgery setup is present.
- **Authorization:** the administrator role mismatch, missing role assignment, and unrestricted authenticated profile-by-ID access need review against the actual intended policy.
- **Session lifecycle:** no refresh endpoint or rotation exists. Password changes and logout do not revoke already issued access JWTs; logout does not check refresh expiry.
- **Validation and persistence:** duplicate-email checking is an application-level query without a configured unique index. Concurrent writes can race. DTOs lack email-format and maximum-length validation matching the models.
- **Password verification:** malformed stored hashes can throw, and the comparison does not use a dedicated constant-time API. Password changes do not verify the previous password.
- **Browser integration:** the empty-origin CORS policy does not enable the credentialed cross-origin client described in comments.
- **Operational controls:** no explicit login rate limiting, global exception-response policy, or deployed-environment security configuration is demonstrated.

These are findings from source inspection, not results of a penetration test or a complete security audit.

## 15. Educational context

Aux Claviers Citoyens is presented as a BTS SIO SLAM project focused on application development and data management. The current repository illustrates both implemented foundations and an ongoing architectural refactor. Its educational context is provided by the project brief; the original specification and assessment criteria are absent from the checkout.

No license or contributor attribution file was found. This README does not infer authorship, licensing terms, deployment targets, or assessment outcomes.

## 16. Documentation verification scope

This documentation was checked against project/dependency declarations, all controllers, services, interfaces, repositories, DTOs, entities, helpers, context mappings, configuration structure, launch profiles, and selected Git history. Secret values and historical SQL backup contents were not reproduced.

Only the root `README.md` was created. No source/configuration changes, dependency installation, restore/build/test execution, application startup, database operations, staging, commits, or pushes were performed as part of this review.
