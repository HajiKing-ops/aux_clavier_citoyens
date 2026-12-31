using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace Aux_Claviers_Citoyens.Api.Controllers.Web;

[Route("tournois/{idTournoi}/matchs")]
public class MatchController(MatchModel matchs, EquipeModel equipes, RoundModel rounds) : WebController
{
    // Displays tournament matches with their team names and scores.
    [HttpGet]
    public async Task<IActionResult> Index(string idTournoi)
    {
        var result = await matchs.GetMatchsByTournoiAsync(idTournoi);
        if (!result.IsSuccess)
            return ResourceError(result.ErrorCode, MatchModel.ErrorMessage(result.ErrorCode));

        return View(await BuildPageAsync(idTournoi, result.Data!));
    }

    // Displays the selected match and score for each participating team.
    [HttpGet("{idMatch:int}")]
    public async Task<IActionResult> Details(string idTournoi, int idMatch)
    {
        var result = await matchs.GetMatchByIdAsync(idTournoi, idMatch);
        if (!result.IsSuccess)
            return ResourceError(result.ErrorCode, MatchModel.ErrorMessage(result.ErrorCode));

        return View(await BuildPageAsync(idTournoi, [result.Data!]));
    }

    private async Task<AffichageMatchs> BuildPageAsync(string idTournoi, List<MatchResponseDto> matches)
    {
        var teams = await equipes.GetEquipesByTournoiAsync(idTournoi);
        var tournamentRounds = await rounds.GetRoundsByTournoiAsync(idTournoi);
        return new AffichageMatchs(idTournoi, matches, teams.Data ?? [], tournamentRounds.Data ?? []);
    }
}
