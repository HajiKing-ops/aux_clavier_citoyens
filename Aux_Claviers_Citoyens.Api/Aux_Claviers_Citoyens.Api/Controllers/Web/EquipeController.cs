using Aux_Claviers_Citoyens.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace Aux_Claviers_Citoyens.Api.Controllers.Web;

[Route("tournois/{idTournoi}/equipes")]
public class EquipeController(EquipeModel equipes) : WebController
{
    // Displays the teams entered in a tournament.
    [HttpGet]
    public async Task<IActionResult> Index(string idTournoi)
    {
        var result = await equipes.GetEquipesByTournoiAsync(idTournoi);
        if (!result.IsSuccess)
            return ResourceError(result.ErrorCode, EquipeModel.ErrorMessage(result.ErrorCode));

        ViewData["IdTournoi"] = idTournoi;
        return View(result.Data!.OrderBy(e => e.nom_equipe).ToList());
    }

    // Displays a team and its player roster.
    [HttpGet("{idEquipe}")]
    public async Task<IActionResult> Details(string idTournoi, string idEquipe)
    {
        var result = await equipes.GetEquipeByIdAsync(idTournoi, idEquipe);
        return result.IsSuccess ? View(result.Data) : ResourceError(result.ErrorCode, EquipeModel.ErrorMessage(result.ErrorCode));
    }
}
