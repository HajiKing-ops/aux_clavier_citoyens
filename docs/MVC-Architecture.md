# Architecture MVC d’Aux Claviers Citoyens

## Les trois responsabilités

| Partie | Rôle dans le projet |
| --- | --- |
| **Modèle** | Les classes `Models/*Model.cs` vérifient les données et les règles métier. Elles interrogent MariaDB avec EF Core, enregistrent les opérations et produisent des DTO. `MatchModel.UpdateScoreAsync`, par exemple, modifie le score d’une seule participation quand le tournoi est en cours. |
| **Contrôleur** | Les contrôleurs récupèrent les paramètres de la requête, vérifient les permissions par attribut et appellent le Modèle. Ils choisissent une vue, une redirection, un code HTTP ou une réponse JSON. |
| **Vue** | Les fichiers `.cshtml` présentent le résultat avec Razor et HTML. Ils définissent les liens, les formulaires et les messages affichés. Leur directive `@model` indique le type transmis par le contrôleur. |

Les entités de `Models/Entities/` représentent les lignes en base. Les DTO de `DTOs/` représentent les entrées et les réponses transportées entre le navigateur, l’API et les Modèles. Cette distinction permet par exemple de limiter `UtilisateurResponseDto` à l’identifiant, au nom et à l’adresse e-mail.

## Arborescence

```text
.
├── .env et .env.compose.example
├── .gitignore
├── README.md
├── compose.yaml
├── database/
│   ├── init.sql
│   └── bootstrap-admin.py
├── docs/
│   ├── deployment.md
│   ├── MVC-Architecture.md
│   └── Guide-Maintenance-E6.md
├── tests/
│   ├── Invoke-MvcRegression.ps1
│   ├── mvc_regression.py
│   └── mvc_browser.py
└── Aux_Claviers_Citoyens.Api/
    ├── Aux_Claviers_Citoyens.Api.slnx
    └── Aux_Claviers_Citoyens.Api/
        ├── Aux_Claviers_Citoyens.Api.csproj
        ├── Aux_Claviers_Citoyens.Api.http
        ├── appsettings*.json
        ├── Dockerfile et .dockerignore
        ├── Properties/launchSettings.json
        ├── Program.cs
        ├── Controllers/
        │   ├── Api/                # Routes REST historiques
        │   ├── Web/                # Pages publiques, compte et administration
        │   └── AuthCookies.cs
        ├── Models/
        │   ├── Entities/          # Douze entités EF Core
        │   ├── AuthModel.cs
        │   ├── UtilisateurModel.cs
        │   ├── JeuModel.cs
        │   ├── JoueurModel.cs
        │   ├── TournoiModel.cs
        │   ├── EquipeModel.cs
        │   ├── RoundModel.cs
        │   ├── MatchModel.cs
        │   └── AffichageMatchs.cs
        ├── Views/
        │   ├── _ViewImports.cshtml et _ViewStart.cshtml
        │   ├── Shared/            # Layout, statuts, images et erreurs
        │   ├── Home/, Auth/, Utilisateur/
        │   ├── Jeu/, Joueur/, Tournoi/, Equipe/, Round/, Match/
        │   └── Admin/, AdminJeu/, AdminJoueur/, AdminTournoi/,
        │       AdminEquipe/, AdminRound/, AdminMatch/
        ├── Data/AppDbContext.cs
        ├── DTOs/
        ├── Enums/StatutTournoi.cs
        ├── Helpers/               # Hachage des mots de passe et JWT
        ├── Results/OperationResult.cs
        └── wwwroot/
            ├── css/site.css
            └── js/administration.js
```

Le CSS, le JavaScript des formulaires d’administration et les images référencées par URL sont utilisés par les mêmes vues pour mobile et ordinateur. Les pages sont rendues côté serveur. Les catalogues et les écrans de consultation fonctionnent avec des liens HTML et des lectures en base.

## Parcours d’une requête

```mermaid
flowchart LR
    Client["Navigateur ou client API"] --> Pipeline["Routage et contrôle d’accès"]
    Pipeline --> Controleur["Contrôleur Web ou API"]
    Controleur --> Modele["Modèle du domaine"]
    Modele <-->|"EF Core"| DB[("MariaDB")]
    Modele -->|"DTO et résultat"| Controleur
    Controleur -->|"Vue Razor, redirection ou JSON"| Client
```

### Consulter un tournoi

1. Le navigateur demande `GET /tournois/{idTournoi}`. Le routage appelle `Details` dans [Controllers/Web/TournoiController.cs](../Aux_Claviers_Citoyens.Api/Aux_Claviers_Citoyens.Api/Controllers/Web/TournoiController.cs).
2. L’action appelle `GetTournoiByIdAsync` dans [Models/TournoiModel.cs](../Aux_Claviers_Citoyens.Api/Aux_Claviers_Citoyens.Api/Models/TournoiModel.cs). Le Modèle valide l’identifiant, puis projette le tournoi et le titre de son jeu dans un `TournoiResponseDto`.
3. L’action reçoit un `OperationResult<TournoiResponseDto>`. En cas de succès, `View(result.Data)` transmet le DTO à [Views/Tournoi/Details.cshtml](../Aux_Claviers_Citoyens.Api/Aux_Claviers_Citoyens.Api/Views/Tournoi/Details.cshtml). Razor affiche par exemple `@Model.nom_tournoi` en encodant le texte.
4. Le contrôleur REST [Controllers/Api/TournoisController.cs](../Aux_Claviers_Citoyens.Api/Aux_Claviers_Citoyens.Api/Controllers/Api/TournoisController.cs) appelle la même méthode et renvoie le DTO en JSON quand un client demande `GET /api/tournois/{idTournoi}`.

### Enregistrer un score

1. La page [Views/AdminMatch/Index.cshtml](../Aux_Claviers_Citoyens.Api/Aux_Claviers_Citoyens.Api/Views/AdminMatch/Index.cshtml) envoie un POST qui contient le score, l’identifiant de l’équipe, l’identifiant de la manche pour le retour et le jeton anti-forgery.
2. [AdminMatchController.Score](../Aux_Claviers_Citoyens.Api/Aux_Claviers_Citoyens.Api/Controllers/Web/AdminMatchController.cs) vérifie que la saisie est convertible en entier. `UpdateScoreAsync` dans [MatchModel.cs](../Aux_Claviers_Citoyens.Api/Aux_Claviers_Citoyens.Api/Models/MatchModel.cs) vérifie les identifiants, la valeur du score, le statut du tournoi et la participation de l’équipe à ce match.
3. Le Modèle enregistre la ligne `participer` identifiée par la paire équipe et match. Le contrôleur place le message en `TempData` puis redirige vers les matchs de la manche. Le layout affiche le retour après la redirection.

## Connexion à MariaDB et intégrité

[Program.cs](../Aux_Claviers_Citoyens.Api/Aux_Claviers_Citoyens.Api/Program.cs) configure le fournisseur Pomelo et enregistre le contexte et les Modèles avec une durée de vie `Scoped`. Les Modèles résolus dans une requête partagent le même contexte. [AppDbContext.cs](../Aux_Claviers_Citoyens.Api/Aux_Claviers_Citoyens.Api/Data/AppDbContext.cs) déclare les ensembles EF Core, les relations et les clés composites de `l_appartenance`, `participer` et `proposer`. Le SQL utilisé pour une nouvelle base se trouve dans [database/init.sql](../database/init.sql).

`TournoiModel.DeleteTournoiAsync` supprime les participations et appartenances avant leurs références dans une seule transaction. `MatchModel.SaveMatchBatchAsync` enregistre d’abord les matchs pour obtenir leurs identifiants, puis leurs participations, avant de valider la transaction. La base conserve les contraintes d’origine. La lecture de `status_tournoi` traite le `TINYINT(1)` comme un nombre pour distinguer les valeurs 0, 1 et 2.

## Authentification et autorisation

- `AuthModel.LoginAsync` vérifie le hachage du mot de passe, traduit le rôle stocké `Admin` en rôle applicatif `Administrateur` et enregistre le hachage du jeton de renouvellement. `AuthCookies` transmet les jetons dans des cookies `HttpOnly` et `SameSite=Strict`. La connexion web en HTTPS ajoute l’attribut `Secure`.
- Les clients API peuvent utiliser le cookie `AccessToken` ou l’en-tête `Authorization: Bearer`. Les routes API protégées continuent à renvoyer les statuts 401 et 403. Le site redirige un visiteur anonyme vers `/connexion` et affiche une erreur 403 en cas de droits insuffisants.
- Le contrôleur web de compte exige une identité authentifiée et hérite de `WebController`. Les contrôleurs d’administration héritent de `AdminWebController`, qui exige le rôle `Administrateur`. `WebController` applique la validation anti-forgery aux requêtes qui modifient l’état.
- La déconnexion supprime les cookies et révoque le jeton de renouvellement lorsqu’il existe. La durée de validité du JWT d’accès est gérée indépendamment, conformément au comportement existant.

## Passage de l’ancienne architecture à MVC

L’API passait par `Controller → Service → Repository → AppDbContext`. Chaque domaine disposait de classes et d’interfaces distinctes pour le service et le dépôt, et les actions d’authentification interrogeaient le contexte directement. Le projet utilise désormais `Controller → Model → AppDbContext`. Les lectures et écritures EF ainsi que les validations se trouvent dans le Modèle de chaque domaine. Les contrôleurs REST gardent leurs contrats et les contrôleurs web appellent ces mêmes Modèles. Le schéma, les règles de résultats et les données de déploiement restent utilisables avec le nouveau code.

Les limites connues et les cas vérifiés figurent dans le [README](../README.md). Pour modifier une page ou une règle pendant l’épreuve, utilisez le [guide de maintenance E6](Guide-Maintenance-E6.md).
