using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace Aux_Claviers_Citoyens.Api.Controllers.Web;

[Route("administration/jeux")]
public class AdminJeuController(JeuModel jeux) : AdminWebController
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var result = await jeux.GetAllJeuxAsync();
        return View(result.Data!.OrderBy(j => j.titre_jeu).ToList());
    }

    // Adds a game to the public catalog.
    [HttpPost("creer")]
    public async Task<IActionResult> Creer(CreateJeuDto request)
    {
        var result = await jeux.CreateJeuAsync(request);
        Feedback(result.IsSuccess, result.IsSuccess ? "Le jeu a été créé." : JeuModel.ErrorMessage(result.ErrorCode));
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("{idJeu}/modifier")]
    public async Task<IActionResult> Modifier(string idJeu)
    {
        var result = await jeux.GetJeuByIdAsync(idJeu);
        return result.IsSuccess ? View(result.Data) : ResourceError(result.ErrorCode, JeuModel.ErrorMessage(result.ErrorCode));
    }

    // Updates the title and image shown in the catalog.
    [HttpPost("{idJeu}/modifier")]
    public async Task<IActionResult> Modifier([FromRoute] string idJeu, UpdateJeuDto request)
    {
        request.titre_jeu ??= "";
        request.url_image_jeu ??= "";
        var result = await jeux.UpdateJeuAsync(request, idJeu);
        Feedback(result.IsSuccess, result.IsSuccess ? "Le jeu a été modifié." : JeuModel.ErrorMessage(result.ErrorCode));
        return result.IsSuccess ? RedirectToAction(nameof(Index)) : RedirectToAction(nameof(Modifier), new { idJeu });
    }

    // Delegates deletion and its tournament dependency check to the model.
    [HttpPost("{idJeu}/supprimer")]
    public async Task<IActionResult> Supprimer([FromRoute] string idJeu)
    {
        var result = await jeux.DeleteJeuAsync(idJeu);
        Feedback(result.IsSuccess, result.IsSuccess ? "Le jeu a été supprimé." : JeuModel.ErrorMessage(result.ErrorCode));
        return RedirectToAction(nameof(Index));
    }
}
