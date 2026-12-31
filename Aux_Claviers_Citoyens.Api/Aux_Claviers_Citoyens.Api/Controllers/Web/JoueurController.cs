using Aux_Claviers_Citoyens.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace Aux_Claviers_Citoyens.Api.Controllers.Web;

[Route("joueurs")]
public class JoueurController(JoueurModel joueurs) : WebController
{
    // Displays the public player list.
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var result = await joueurs.GetAllJoueursAsync();
        return View(result.Data!.OrderBy(j => j.pseudo).ToList());
    }

    // Displays a player's public profile.
    [HttpGet("{idJoueur:int}")]
    public async Task<IActionResult> Details(int idJoueur)
    {
        var result = await joueurs.GetJoueurByIdAsync(idJoueur);
        return result.IsSuccess ? View(result.Data) : ResourceError(result.ErrorCode, JoueurModel.ErrorMessage(result.ErrorCode));
    }
}
