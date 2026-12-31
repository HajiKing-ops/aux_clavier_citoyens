using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Enums;
using Aux_Claviers_Citoyens.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace Aux_Claviers_Citoyens.Api.Controllers.Web;

[Route("administration/tournois")]
public class AdminTournoiController(TournoiModel tournois, JeuModel jeux) : AdminWebController
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var result = await tournois.GetAllTournoisAsync();
        await LoadJeuxAsync();
        return View(result.Data!.OrderBy(t => t.nom_tournoi).ToList());
    }

    // Creates a tournament with its initial game and capacity.
    [HttpPost("creer")]
    public async Task<IActionResult> Creer(CreateTournoiDto request)
    {
        if (!ModelState.IsValid)
        {
            InvalidForm();
            return RedirectToAction(nameof(Index));
        }

        var result = await tournois.CreateTournoiAsync(request);
        Feedback(result.IsSuccess, result.IsSuccess ? "Le tournoi a été créé." : TournoiModel.ErrorMessage(result.ErrorCode));
        return result.IsSuccess
            ? RedirectToAction(nameof(Gerer), new { idTournoi = result.Data!.Id_tournoi })
            : RedirectToAction(nameof(Index));
    }

    // Displays the administrative controls for one tournament.
    [HttpGet("{idTournoi}")]
    public async Task<IActionResult> Gerer(string idTournoi)
    {
        var result = await tournois.GetTournoiByIdAsync(idTournoi);
        if (!result.IsSuccess)
            return ResourceError(result.ErrorCode, TournoiModel.ErrorMessage(result.ErrorCode));

        await LoadJeuxAsync();
        return View(result.Data);
    }

    // Updates the tournament's name and game through the shared model.
    [HttpPost("{idTournoi}/modifier")]
    public async Task<IActionResult> Modifier([FromRoute] string idTournoi, UpdateTournoiDto request)
    {
        if (!ModelState.IsValid)
        {
            InvalidForm();
            return RedirectToAction(nameof(Gerer), new { idTournoi });
        }

        request.nom_tournoi ??= "";
        request.Id_jeu ??= "";
        var result = await tournois.UpdateTournoiAsync(idTournoi, request);
        Feedback(result.IsSuccess, result.IsSuccess ? "Le tournoi a été modifié." : TournoiModel.ErrorMessage(result.ErrorCode));
        return RedirectToAction(nameof(Gerer), new { idTournoi });
    }

    // Requests the status transition and leaves lifecycle validation to the model.
    [HttpPost("{idTournoi}/statut")]
    public async Task<IActionResult> Statut([FromRoute] string idTournoi, StatutTournoi? statut)
    {
        if (!ModelState.IsValid)
        {
            InvalidForm();
            return RedirectToAction(nameof(Gerer), new { idTournoi });
        }

        var result = await tournois.UpdateTournoiAsync(idTournoi, new UpdateTournoiDto { status_tournoi = statut });
        Feedback(result.IsSuccess, result.IsSuccess ? "Le statut a été mis à jour." : TournoiModel.ErrorMessage(result.ErrorCode));
        return RedirectToAction(nameof(Gerer), new { idTournoi });
    }

    // Delegates deletion of the tournament and its dependent records to the model.
    [HttpPost("{idTournoi}/supprimer")]
    public async Task<IActionResult> Supprimer([FromRoute] string idTournoi)
    {
        var result = await tournois.DeleteTournoiAsync(idTournoi);
        Feedback(result.IsSuccess, result.IsSuccess ? "Le tournoi a été supprimé." : TournoiModel.ErrorMessage(result.ErrorCode));
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadJeuxAsync()
    {
        var result = await jeux.GetAllJeuxAsync();
        ViewData["Jeux"] = result.Data!.OrderBy(j => j.titre_jeu).ToList();
    }
}
