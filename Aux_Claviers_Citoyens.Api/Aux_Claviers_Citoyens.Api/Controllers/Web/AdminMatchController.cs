using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace Aux_Claviers_Citoyens.Api.Controllers.Web;

[Route("administration/tournois/{idTournoi}/manches/{idRound:int}/matchs")]
public class AdminMatchController(MatchModel matchs, RoundModel rounds, EquipeModel equipes) : AdminWebController
{
    // Displays the selected round's matches and the teams available to schedule.
    [HttpGet]
    public async Task<IActionResult> Index(string idTournoi, int idRound)
    {
        var round = await rounds.GetRoundByIdAsync(idTournoi, idRound);
        if (!round.IsSuccess)
            return ResourceError(round.ErrorCode, RoundModel.ErrorMessage(round.ErrorCode));

        var matches = await matchs.GetMatchsByTournoiAsync(idTournoi);
        var teams = await equipes.GetEquipesByTournoiAsync(idTournoi);
        ViewData["Matchs"] = matches.Data?.Where(m => m.idRound == idRound).OrderBy(m => m.numeroMatch).ToList() ?? [];
        ViewData["Equipes"] = teams.Data?.OrderBy(e => e.nom_equipe).ToList() ?? [];
        return View(round.Data);
    }

    // Binds one or more match rows and calls the existing creation operations.
    [HttpPost("creer")]
    public async Task<IActionResult> Creer([FromRoute] string idTournoi, [FromRoute] int idRound, List<LigneMatch> lignes)
    {
        if (!ModelState.IsValid)
        {
            InvalidForm();
            return RedirectToAction(nameof(Index), new { idTournoi, idRound });
        }

        var request = lignes.Select(ligne => new CreateMatchDto
        {
            numeroMatch = ligne.Numero,
            equipes = [ligne.Equipe1 ?? "", ligne.Equipe2 ?? ""]
        }).ToList();
        var result = request.Count == 1
            ? await matchs.CreateMatchAsync(idTournoi, idRound, request[0])
            : await matchs.CreateMatchsAsync(idTournoi, idRound, request);

        Feedback(result.IsSuccess, result.IsSuccess ? "Les matchs ont été enregistrés." : MatchModel.ErrorMessage(result.ErrorCode));
        return RedirectToAction(nameof(Index), new { idTournoi, idRound });
    }

    // Removes a match from the selected round.
    [HttpPost("{idMatch:int}/supprimer")]
    public async Task<IActionResult> Supprimer([FromRoute] string idTournoi, [FromRoute] int idRound, [FromRoute] int idMatch)
    {
        var result = await matchs.DeleteMatchAsync(idTournoi, idRound, idMatch);
        Feedback(result.IsSuccess, result.IsSuccess ? "Le match a été supprimé." : MatchModel.ErrorMessage(result.ErrorCode));
        return RedirectToAction(nameof(Index), new { idTournoi, idRound });
    }

    // Updates the score of one participating team in the tournament.
    [HttpPost("/administration/tournois/{idTournoi}/matchs/{idMatch:int}/score")]
    public async Task<IActionResult> Score([FromRoute] string idTournoi, [FromRoute] int idMatch, [FromForm] int idRound, string idEquipe, UpdateScoreDto request)
    {
        if (!ModelState.IsValid)
        {
            InvalidForm();
            return RedirectToAction(nameof(Index), new { idTournoi, idRound });
        }

        var result = await matchs.UpdateScoreAsync(idTournoi, idMatch, idEquipe, request);
        Feedback(result.IsSuccess, result.IsSuccess ? "Le score a été mis à jour." : MatchModel.ErrorMessage(result.ErrorCode));
        return RedirectToAction(nameof(Index), new { idTournoi, idRound });
    }

    public class LigneMatch
    {
        public int Numero { get; set; }
        public string? Equipe1 { get; set; }
        public string? Equipe2 { get; set; }
    }
}
