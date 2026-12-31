using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace Aux_Claviers_Citoyens.Api.Controllers.Web;

[Route("administration/tournois/{idTournoi}/equipes")]
public class AdminEquipeController(EquipeModel equipes, JoueurModel joueurs) : AdminWebController
{
    [HttpGet]
    public async Task<IActionResult> Index(string idTournoi)
    {
        var result = await equipes.GetEquipesByTournoiAsync(idTournoi);
        if (!result.IsSuccess)
            return ResourceError(result.ErrorCode, EquipeModel.ErrorMessage(result.ErrorCode));

        ViewData["IdTournoi"] = idTournoi;
        return View(result.Data!.OrderBy(e => e.nom_equipe).ToList());
    }

    // Registers a team in an existing tournament.
    [HttpPost("creer")]
    public async Task<IActionResult> Creer([FromRoute] string idTournoi, CreateEquipeDto request)
    {
        var result = await equipes.CreateEquipeAsync(idTournoi, request);
        Feedback(result.IsSuccess, result.IsSuccess ? "L'équipe a été créée." : EquipeModel.ErrorMessage(result.ErrorCode));
        return RedirectToAction(nameof(Index), new { idTournoi });
    }

    // Opens the team's edit and roster management page.
    [HttpGet("{idEquipe}")]
    public async Task<IActionResult> Gerer(string idTournoi, string idEquipe)
    {
        var result = await equipes.GetEquipeByIdAsync(idTournoi, idEquipe);
        if (!result.IsSuccess)
            return ResourceError(result.ErrorCode, EquipeModel.ErrorMessage(result.ErrorCode));

        var catalogue = await joueurs.GetAllJoueursAsync();
        ViewData["Joueurs"] = catalogue.Data!.OrderBy(j => j.pseudo).ToList();
        return View(result.Data);
    }

    // Renames a team within its tournament.
    [HttpPost("{idEquipe}/modifier")]
    public async Task<IActionResult> Modifier([FromRoute] string idTournoi, [FromRoute] string idEquipe, UpdateEquipeDto request)
    {
        var result = await equipes.UpdateEquipeAsync(idTournoi, idEquipe, request);
        Feedback(result.IsSuccess, result.IsSuccess ? "L'équipe a été renommée." : EquipeModel.ErrorMessage(result.ErrorCode));
        return RedirectToAction(nameof(Gerer), new { idTournoi, idEquipe });
    }

    // Removes an unused team through the model's match dependency check.
    [HttpPost("{idEquipe}/supprimer")]
    public async Task<IActionResult> Supprimer([FromRoute] string idTournoi, [FromRoute] string idEquipe)
    {
        var result = await equipes.DeleteEquipeAsync(idTournoi, idEquipe);
        Feedback(result.IsSuccess, result.IsSuccess ? "L'équipe a été supprimée." : EquipeModel.ErrorMessage(result.ErrorCode));
        return RedirectToAction(nameof(Index), new { idTournoi });
    }

    // Adds the selected player through the tournament membership rule.
    [HttpPost("{idEquipe}/joueurs/ajouter")]
    public async Task<IActionResult> AjouterJoueur([FromRoute] string idTournoi, [FromRoute] string idEquipe, int idJoueur)
    {
        if (!ModelState.IsValid)
        {
            InvalidForm();
            return RedirectToAction(nameof(Gerer), new { idTournoi, idEquipe });
        }

        var result = await equipes.AddJoueurToEquipeAsync(idTournoi, idEquipe, idJoueur);
        Feedback(result.IsSuccess, result.IsSuccess ? "Le joueur a été ajouté à l'équipe." : EquipeModel.ErrorMessage(result.ErrorCode));
        return RedirectToAction(nameof(Gerer), new { idTournoi, idEquipe });
    }

    // Removes one player from the selected team.
    [HttpPost("{idEquipe}/joueurs/{idJoueur:int}/retirer")]
    public async Task<IActionResult> RetirerJoueur([FromRoute] string idTournoi, [FromRoute] string idEquipe, [FromRoute] int idJoueur)
    {
        var result = await equipes.RemoveJoueurFromEquipeAsync(idTournoi, idEquipe, idJoueur);
        Feedback(result.IsSuccess, result.IsSuccess ? "Le joueur a été retiré de l'équipe." : EquipeModel.ErrorMessage(result.ErrorCode));
        return RedirectToAction(nameof(Gerer), new { idTournoi, idEquipe });
    }
}
