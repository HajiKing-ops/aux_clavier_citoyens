using Aux_Claviers_Citoyens.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace Aux_Claviers_Citoyens.Api.Controllers.Web;

[Route("tournois/{idTournoi}/rounds")]
public class RoundController(RoundModel rounds, MatchModel matchs) : WebController
{
    // Displays the rounds and the number of matches in each.
    [HttpGet]
    public async Task<IActionResult> Index(string idTournoi)
    {
        var result = await rounds.GetRoundsByTournoiAsync(idTournoi);
        if (!result.IsSuccess)
            return ResourceError(result.ErrorCode, RoundModel.ErrorMessage(result.ErrorCode));

        ViewData["IdTournoi"] = idTournoi;
        return View(result.Data);
    }

    // Displays a round with links to its matches.
    [HttpGet("{idRound:int}")]
    public async Task<IActionResult> Details(string idTournoi, int idRound)
    {
        var result = await rounds.GetRoundByIdAsync(idTournoi, idRound);
        if (!result.IsSuccess)
            return ResourceError(result.ErrorCode, RoundModel.ErrorMessage(result.ErrorCode));

        var matches = await matchs.GetMatchsByTournoiAsync(idTournoi);
        ViewData["Matchs"] = matches.Data?.Where(m => m.idRound == idRound).OrderBy(m => m.numeroMatch).ToList() ?? [];
        return View(result.Data);
    }
}
