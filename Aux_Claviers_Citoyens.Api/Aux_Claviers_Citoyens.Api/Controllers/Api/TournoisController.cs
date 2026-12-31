using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aux_Claviers_Citoyens.Api.Controllers.Api;

[ApiController]
[Route("api/tournois")]
public class TournoisController(TournoiModel tournoiModel) : ControllerBase
{

    // Returns the collection as JSON.
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var listtournoi = await tournoiModel.GetAllTournoisAsync();
        return Ok(listtournoi.Data);
    }
    // Creates the requested records for an administrator.
    [Authorize(Roles = "Administrateur")]
    [HttpPost]
    public async Task<IActionResult> CreateTournoi(CreateTournoiDto request)
    {
        var result = await tournoiModel.CreateTournoiAsync(request);
        if (!result.IsSuccess)
        {
            return OperationError(result.ErrorCode, "Une erreur inattendue est survenue lors de la création du tournoi.");
        }
        return Created(
            $"/api/tournois/{result.Data!.Id_tournoi}",
            result.Data
        );

    }

    // Updates the requested record and returns the API result.
    [Authorize(Roles = "Administrateur")]
    [HttpPatch("{idTournoi}")]
    public async Task<IActionResult> UpdateTournoi(string idTournoi, [FromBody] UpdateTournoiDto request)
    {
        var tournoi = await tournoiModel.UpdateTournoiAsync(idTournoi, request);
        if (!tournoi.IsSuccess)
        {
            return OperationError(tournoi.ErrorCode, "Une erreur inattendue est survenue lors de la modification du tournoi.");
        }
        return Ok(tournoi.Data);
    }
    // Returns the requested record as JSON.
    [HttpGet("{idTournoi}")]
    public async Task<IActionResult> GetTournoiById(string idTournoi)
    {
        var result = await tournoiModel.GetTournoiByIdAsync(idTournoi);

        if (!result.IsSuccess)
        {
            return OperationError(result.ErrorCode, "Une erreur inattendue est survenue lors de la récupération du tournoi.");
        }

        return Ok(result.Data);
    }

    // Deletes the requested record when allowed.
    [Authorize(Roles = "Administrateur")]
    [HttpDelete("{idTournoi}")]
    public async Task<IActionResult> DeleteTournoi(string idTournoi)
    {
        var deleted = await tournoiModel.DeleteTournoiAsync(idTournoi);
        if (!deleted.IsSuccess)
        {
            return OperationError(deleted.ErrorCode, "Une erreur inattendue est survenue lors de la suppression du tournoi.");
        }
        return Ok(deleted.Data);
    }

    private IActionResult OperationError(string? code, string unexpected)
    {
        var message = TournoiModel.ErrorMessage(code);
        return code switch
        {
            "EmptyFields" or "TournamentNameTooLong" or "InvalidGameId" or "NumberEquipeLessThan2" or "InvalidTournamentId" or "NoFieldsToUpdate" or "InvalidTournamentName" or "InvalidTournamentStatus" => BadRequest(message),
            "GameDoesn'tExist" or "TournoiNotFound" or "GameNotFound" => NotFound(message),
            "InvalidStatusTransition" => Conflict(message),
            _ => StatusCode(500, unexpected)
        };
    }
}
