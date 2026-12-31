using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace Aux_Claviers_Citoyens.Api.Controllers.Web;

[Route("administration/joueurs")]
public class AdminJoueurController(JoueurModel joueurs) : AdminWebController
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var result = await joueurs.GetAllJoueursAsync();
        return View(result.Data!.OrderBy(j => j.pseudo).ToList());
    }

    // Registers a player for later selection in a team roster.
    [HttpPost("creer")]
    public async Task<IActionResult> Creer(CreateJoueurDto request)
    {
        var result = await joueurs.CreateJoueurAsync(request);
        Feedback(result.IsSuccess, result.IsSuccess ? "Le joueur a été créé." : JoueurModel.ErrorMessage(result.ErrorCode));
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("{idJoueur:int}/modifier")]
    public async Task<IActionResult> Modifier(int idJoueur)
    {
        var result = await joueurs.GetJoueurByIdAsync(idJoueur);
        return result.IsSuccess ? View(result.Data) : ResourceError(result.ErrorCode, JoueurModel.ErrorMessage(result.ErrorCode));
    }

    // Updates the player and passes an empty avatar string to remove it.
    [HttpPost("{idJoueur:int}/modifier")]
    public async Task<IActionResult> Modifier([FromRoute] int idJoueur, UpdateJoueurDto request)
    {
        request.pseudo ??= "";
        request.url_avatar ??= "";
        var result = await joueurs.UpdateJoueurAsync(idJoueur, request);
        Feedback(result.IsSuccess, result.IsSuccess ? "Le joueur a été modifié." : JoueurModel.ErrorMessage(result.ErrorCode));
        return result.IsSuccess ? RedirectToAction(nameof(Index)) : RedirectToAction(nameof(Modifier), new { idJoueur });
    }

    // Delegates deletion and its roster dependency check to the model.
    [HttpPost("{idJoueur:int}/supprimer")]
    public async Task<IActionResult> Supprimer([FromRoute] int idJoueur)
    {
        var result = await joueurs.DeleteJoueurAsync(idJoueur);
        Feedback(result.IsSuccess, result.IsSuccess ? "Le joueur a été supprimé." : JoueurModel.ErrorMessage(result.ErrorCode));
        return RedirectToAction(nameof(Index));
    }
}
