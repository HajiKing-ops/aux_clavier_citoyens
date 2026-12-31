# Guide de maintenance E6

## Se repérer dans le projet

Ouvrez la solution `Aux_Claviers_Citoyens.Api/Aux_Claviers_Citoyens.Api.slnx`. Les chemins du tableau sont relatifs au dossier du projet C#.

| Tâche | Modèle | Contrôleur web | Vue |
| --- | --- | --- | --- |
| Modifier un jeu | `Models/JeuModel.cs` | `Controllers/Web/AdminJeuController.cs` | `Views/AdminJeu/Modifier.cshtml` |
| Changer le statut d’un tournoi | `Models/TournoiModel.cs` | `Controllers/Web/AdminTournoiController.cs` | `Views/AdminTournoi/Gerer.cshtml` |
| Ajouter un joueur à une équipe | `Models/EquipeModel.cs` | `Controllers/Web/AdminEquipeController.cs` | `Views/AdminEquipe/Gerer.cshtml` |
| Enregistrer un score | `Models/MatchModel.cs` | `Controllers/Web/AdminMatchController.cs` | `Views/AdminMatch/Index.cshtml` |

1. Repérez la page et son URL. Par exemple, `/administration/jeux/{idJeu}/modifier` correspond aux deux actions `Modifier` dans `AdminJeuController`.
2. L’attribut `[HttpGet]` permet d’ouvrir le formulaire. L’attribut `[HttpPost]` correspond à son envoi.
3. Suivez `asp-action="Modifier"` dans la vue, puis `jeux.UpdateJeuAsync(request, idJeu)` dans le contrôleur. La méthode appelée contient la validation et la sauvegarde.
4. Si la consigne concerne aussi l’API, ouvrez le contrôleur du même domaine dans `Controllers/Api/` et vérifiez le code HTTP attendu.

## Ajouter une validation métier

Prenez la règle de titre existante dans `JeuModel.ValidateTitle`. Les actions de création et de modification appellent déjà cette méthode.

1. Ajoutez la condition demandée dans `ValidateTitle`, après la vérification d’un titre vide. Pour un exercice demandant un minimum de trois caractères, vérifiez la longueur à cet endroit et retournez un code d’erreur dédié.
2. Associez ce code à un texte français dans `JeuModel.ErrorMessage`. Le formulaire réutilise cette méthode pour afficher le message.
3. Ajoutez le code au groupe `BadRequest` de `JeuController.OperationError` côté API.
4. Soumettez une création et une modification avec un titre trop court, puis avec un titre valable. Vérifiez le message français, le statut API 400 pour la saisie refusée et la valeur conservée en base après le refus.

## Modifier un formulaire

1. Dans `Views/AdminTournoi/Index.cshtml`, repérez le formulaire `asp-action="Creer"` et le champ `nombre_equipes`.
2. Pour rendre l’aide plus précise, ajoutez un paragraphe après le champ et liez-le à l’entrée avec `aria-describedby`.
3. Conservez `name="nombre_equipes"` pour que la valeur arrive dans `CreateTournoiDto.nombre_equipes`. La règle minimale se trouve dans `TournoiModel.CreateTournoiAsync`. Si la consigne change cette règle, adaptez la méthode du Modèle et synchronisez l’attribut `min` de la vue.
4. Conservez `method="post"` et le Tag Helper `asp-action`. Il génère l’adresse du formulaire et le jeton anti-forgery attendu par le contrôleur web. Ouvrez la page actualisée avant de tester.

## Afficher un champ supplémentaire

La date de début est déjà chargée par `TournoiModel.QueryTournois`, et elle est disponible dans `TournoiResponseDto.date_debut`.

1. Ouvrez `Views/Shared/_Tournois.cshtml`, utilisée par l’accueil et la liste des tournois.
2. Dans la boucle `foreach`, à côté de la capacité, affichez `tournoi.date_debut` si elle a une valeur.

   ```cshtml
   @if (tournoi.date_debut is DateTime debut)
   {
       <p>Début (UTC) · @debut.ToString("dd/MM/yyyy HH:mm")</p>
   }
   ```

3. Vérifiez l’affichage d’un tournoi planifié et d’un tournoi démarré. Si la donnée demandée manque dans un autre DTO, vérifiez d’abord qu’elle existe dans l’entité ou dans une relation, puis ajoutez-la à la projection destinée à la vue. Examinez les réponses REST avant de modifier un DTO aussi utilisé par l’API.

## Créer une action et une vue

Prenez comme modèle l’action publique `JeuController.Details` et sa vue `Views/Jeu/Details.cshtml`.

1. Choisissez le contrôleur du domaine, un nom d’action et un segment `[HttpGet]` disponible sous sa route. Pour une page de détail, déclarez l’identifiant attendu dans la route et dans la signature.
2. Dans l’action, injectez le Modèle via le constructeur. Suivez le parcours de `Details(string idJeu)`, qui appelle `GetJeuByIdAsync`, transmet le DTO avec `View(result.Data)` en cas de succès et utilise `ResourceError` pour une ressource absente ou un identifiant invalide.
3. Créez `Views/<NomDuContrôleur>/<NomDeLAction>.cshtml` et commencez par `@model` suivi du type retourné. Utilisez `@Model` pour afficher les champs. Le layout est déjà choisi dans `Views/_ViewStart.cshtml`.
4. Ajoutez un lien en reprenant le modèle de `Views/Jeu/Index.cshtml`. Renseignez `asp-action` et le paramètre `asp-route-...` qui correspond exactement au nom de votre paramètre.
5. Pour une action qui change l’état, ajoutez un POST et un formulaire. Placez la vérification métier dans le Modèle. Utilisez un contrôleur web protégé par le rôle approprié et testez l’accès avec un visiteur.

## Modifier une requête

1. Pour le tri des manches, ouvrez `RoundModel.ListRoundsAsync`. La requête filtre par `Id_tournoi`, trie sur `numero_round`, puis appelle `ToListAsync`.
2. Modifiez le tri ou le filtre demandé avant la matérialisation de la liste. Conservez le filtre sur le tournoi. Vérifiez quel autre appel utilise cette méthode, notamment le retour API après création ou suppression d’une manche.
3. Préparez deux tournois et des manches créées dans un ordre différent. Vérifiez le résultat sur `/tournois/{idTournoi}/rounds` et sur `/api/tournois/{idTournoi}/rounds`.

## Diagnostiquer une erreur

1. Reproduisez le problème dans l’environnement de démonstration. Notez l’URL, la méthode, les données non sensibles et le message affiché.
2. Pour un refus d’accès, vérifiez le compte et le rôle. Un refus de formulaire qui mentionne son expiration se teste en rechargeant la page. Pour un refus métier, lisez le texte de la méthode `ErrorMessage`, puis cherchez le code correspondant dans le Modèle.
3. Posez un point d’arrêt dans l’action POST et à l’endroit où le Modèle retourne ce code. Par exemple, pour une inscription en double, suivez `AdminEquipeController.AjouterJoueur` puis `EquipeModel.AddJoueurToEquipeAsync`.
4. Si EF signale un problème d’intégrité, repérez les clés et relations dans `Data/AppDbContext.cs` et `database/init.sql`. Vérifiez les données du projet d’essai, puis consultez `docker compose @stack logs --tail 100 api db` avec les paramètres de ce projet. Gardez les mots de passe et les jetons hors du journal et des captures.
5. Après la correction, répétez le scénario qui échouait et un scénario valide de la même opération.

## Construire, tester et commiter

Depuis la racine du dépôt, compilez d’abord la solution.

```powershell
dotnet build .\Aux_Claviers_Citoyens.Api\Aux_Claviers_Citoyens.Api.slnx
```

Lancez l’application en suivant le [guide de déploiement](deployment.md). Vous pouvez ensuite vérifier le parcours web manuellement et lancer les tests isolés.

```powershell
pwsh -File .\tests\Invoke-MvcRegression.ps1
```

Ajoutez `-Browser` pour exécuter les vérifications Chrome et prendre des captures si Playwright et Chrome sont installés. Le script crée un projet Compose et un volume dédiés aux données de test.

Examinez ensuite le diff et ajoutez au commit les fichiers liés à la modification. Cet exemple correspond à l’exercice de validation sur le titre du jeu.

```powershell
git branch --show-current
git status --short
git diff --check
git diff
$app = 'Aux_Claviers_Citoyens.Api/Aux_Claviers_Citoyens.Api'
git add -- "$app/Models/JeuModel.cs" "$app/Controllers/Api/JeuController.cs"
git diff --cached --check
git diff --cached
git commit -m "fix(jeux): enforce game title validation"
git status --short
```
