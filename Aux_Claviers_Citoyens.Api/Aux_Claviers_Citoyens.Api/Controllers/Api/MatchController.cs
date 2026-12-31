using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aux_Claviers_Citoyens.Api.Controllers.Api;

[ApiController]
[Route("api/tournois/{idTournoi}/matchs")]
public class MatchController(MatchModel matchModel) : ControllerBase
{

    // Returns the collection as JSON.
    [HttpGet]
    public async Task<IActionResult> GetMatchsByTournoiAsync(string idTournoi)
    {
        var matchs = await matchModel.GetMatchsByTournoiAsync(idTournoi);
        if (!matchs.IsSuccess)
        {
            return OperationError(matchs.ErrorCode, "Une erreur inattendue est survenue lors de la récupération des matchs.");
        }
        return Ok(matchs.Data);
    }

    // Returns the requested record as JSON.
    [HttpGet("{idMatch}")]
    public async Task<IActionResult> GetMatchByIdAsync(string idTournoi, int idMatch)
    {
        var match = await matchModel.GetMatchByIdAsync(idTournoi, idMatch);
        if (!match.IsSuccess)
        {
            return OperationError(match.ErrorCode, "Une erreur inattendue est survenue lors de la récupération du match.");
        }
        return Ok(match.Data);
    }

    // Creates the requested records for an administrator.
    [Authorize(Roles = "Administrateur")]
    [HttpPost("/api/tournois/{idTournoi}/rounds/{idRound}/matchs")]
    public async Task<IActionResult> CreateMatchAsync(string idTournoi, int idRound, CreateMatchDto request)
    {
        var matchCreate = await matchModel.CreateMatchAsync(idTournoi, idRound, request);
        if (!matchCreate.IsSuccess)
        {
            return OperationError(matchCreate.ErrorCode, "Une erreur inattendue est survenue lors de la création du match.");
        }
        return Ok(matchCreate.Data);
    }

    // Creates the requested records for an administrator.
    [Authorize(Roles = "Administrateur")]
    [HttpPost("/api/tournois/{idTournoi}/rounds/{idRound}/matchs/batch")]
    public async Task<IActionResult> CreateMatchsAsync(string idTournoi, int idRound, List<CreateMatchDto> request)
    {
        var createMatch = await matchModel.CreateMatchsAsync(idTournoi, idRound, request);
        if (!createMatch.IsSuccess)
        {
            if (createMatch.ErrorCode == "InvalidMatchNumber")
                return BadRequest("Chaque match doit être renseigné avec un numéro supérieur à zéro.");
            return OperationError(createMatch.ErrorCode, "Une erreur inattendue est survenue lors de la création des matchs.");
        }
        return Ok(createMatch.Data);
    }

    // Deletes the requested record when allowed.
    [Authorize(Roles = "Administrateur")]
    [HttpDelete("/api/tournois/{idTournoi}/rounds/{idRound}/matchs/{idMatch}")]
    public async Task<IActionResult> DeleteMatchAsync(string idTournoi, int idRound, int idMatch)
    {
        var matchDelete = await matchModel.DeleteMatchAsync(idTournoi, idRound, idMatch);
        if (!matchDelete.IsSuccess)
        {
            if (matchDelete.ErrorCode == "MatchNotFound")
                return NotFound("Le match demandé est introuvable dans ce round.");
            return OperationError(matchDelete.ErrorCode, "Une erreur inattendue est survenue lors de la suppression du match.");
        }
        return Ok(matchDelete.Data);
    }

    [Authorize(Roles = "Administrateur")]
    [HttpPatch("{idMatch}/equipes/{idEquipe}/score")]

    public async Task<IActionResult> UpdateScoreAsync(string idTournoi, int idMatch, string idEquipe, UpdateScoreDto request)
    {
        var updateScore = await matchModel.UpdateScoreAsync(idTournoi, idMatch, idEquipe, request);

        if (!updateScore.IsSuccess)
        {
            if (updateScore.ErrorCode == "InvalidEquipeId")
                return BadRequest("L'identifiant de l'équipe est invalide.");
            return OperationError(updateScore.ErrorCode, "Une erreur inattendue est survenue lors de la modification du score.");
        }
        return Ok("Le score de l'équipe a été mis à jour avec succès");
    }

    private IActionResult OperationError(string? code, string unexpected)
    {
        var message = MatchModel.ErrorMessage(code);
        return code switch
        {
            "InvalidTournamentId" or "InvalidMatchId" or "InvalidRoundId" or "InvalidMatchNumber" or "InvalidEquipeCount" or "InvalidEquipeId" or "DuplicateEquipe" or "EmptyMatchsList" or "DuplicateMatchNumber" or "InvalidScore" => BadRequest(message),
            "TournoiNotFound" or "MatchNotFound" or "RoundNotFound" or "EquipeNotFound" or "EquipeNotInMatch" => NotFound(message),
            "MatchNumberAlreadyExists" or "TournamentNotInProgress" => Conflict(message),
            _ => StatusCode(500, unexpected)
        };
    }
}
