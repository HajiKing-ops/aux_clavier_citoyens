using Aux_Claviers_Citoyens.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace Aux_Claviers_Citoyens.Api.Controllers.Web;

[Route("jeux")]
public class JeuController(JeuModel jeux) : WebController
{
    // Displays the game catalog.
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var result = await jeux.GetAllJeuxAsync();
        return View(result.Data!.OrderBy(j => j.titre_jeu).ToList());
    }

    // Displays the selected game's details.
    [HttpGet("{idJeu}")]
    public async Task<IActionResult> Details(string idJeu)
    {
        var result = await jeux.GetJeuByIdAsync(idJeu);
        return result.IsSuccess ? View(result.Data) : ResourceError(result.ErrorCode, JeuModel.ErrorMessage(result.ErrorCode));
    }
}
