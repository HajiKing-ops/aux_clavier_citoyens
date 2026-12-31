using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aux_Claviers_Citoyens.Api.Controllers.Api;

[ApiController]
[Route("api/tournois/{idTournoi}/rounds")]
public class RoundController(RoundModel roundModel) : ControllerBase
{

    // Returns the collection as JSON.
    [HttpGet]
    public async Task<IActionResult> GetRoundsByTournoiAsync(string idTournoi)
    {
        var rounds = await roundModel.GetRoundsByTournoiAsync(idTournoi);
        if (!rounds.IsSuccess)
        {
            return OperationError(rounds.ErrorCode, "Une erreur inattendue est survenue lors de la récupération des rounds.");
        }
        return Ok(rounds.Data);
    }
    // Returns the requested record as JSON.
    [HttpGet("{idRound}")]
    public async Task<IActionResult> GetRoundByIdAsync(string idTournoi, int idRound)
    {
        var round = await roundModel.GetRoundByIdAsync(idTournoi, idRound);
        if (!round.IsSuccess)
        {
            return OperationError(round.ErrorCode, "Une erreur inattendue est survenue lors de la récupération du round.");
        }
        return Ok(round.Data);
    }

    // Creates the requested records for an administrator.
    [Authorize(Roles = "Administrateur")]
    [HttpPost]
    public async Task<IActionResult> CreateRoundsAsync(string idTournoi, List<CreateRoundDto> request)
    {
        var roundCreate = await roundModel.CreateRoundsAsync(idTournoi, request);
        if (!roundCreate.IsSuccess)
        {
            return OperationError(roundCreate.ErrorCode, "Une erreur inattendue est survenue lors de la création des rounds.");
        }
        return Ok(roundCreate.Data);
    }

    // Deletes the requested record when allowed.
    [Authorize(Roles = "Administrateur")]
    [HttpDelete("{idRound}")]
    public async Task<IActionResult> DeleteRoundAsync(string idTournoi, int idRound)
    {
        var roundDelete = await roundModel.DeleteRoundAsync(idTournoi, idRound);
        if (!roundDelete.IsSuccess)
        {
            return OperationError(roundDelete.ErrorCode, "Une erreur inattendue est survenue lors de la suppression du round.");
        }
        return Ok(roundDelete.Data);
    }

    private IActionResult OperationError(string? code, string unexpected)
    {
        var message = RoundModel.ErrorMessage(code);
        return code switch
        {
            "InvalidTournamentId" or "InvalidRoundId" or "EmptyRoundsList" or "InvalidRoundNumber" or "DuplicateRoundNumber" => BadRequest(message),
            "TournoiNotFound" or "RoundNotFound" => NotFound(message),
            "RoundNumberAlreadyExists" or "RoundUsedByMatchs" => Conflict(message),
            _ => StatusCode(500, unexpected)
        };
    }
}
