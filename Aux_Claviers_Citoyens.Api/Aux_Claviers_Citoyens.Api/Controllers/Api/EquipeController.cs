using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aux_Claviers_Citoyens.Api.Controllers.Api;

[ApiController]
[Route("api/tournois/{idTournoi}/equipes")]
public class EquipeController(EquipeModel equipeModel) : ControllerBase
{

    // Returns the collection as JSON.
    [HttpGet]
    public async Task<IActionResult> GetEquipesByTournoiAsync(string idTournoi)
    {
        var equipes = await equipeModel.GetEquipesByTournoiAsync(idTournoi);
        if (!equipes.IsSuccess)
        {
            return OperationError(equipes.ErrorCode, "Une erreur inattendue est survenue lors de la récupération des équipes.");
        }
        return Ok(equipes.Data);

    }
    // Returns the requested record as JSON.
    [HttpGet("{idEquipe}")]
    public async Task<IActionResult> GetEquipeByIdAsync(string idTournoi, string idEquipe)
    {
        var equpeDetail = await equipeModel.GetEquipeByIdAsync(idTournoi, idEquipe);
        if (!equpeDetail.IsSuccess)
        {
            return OperationError(equpeDetail.ErrorCode, "Une erreur inattendue est survenue lors de la récupération de l'équipe.");
        }
        return Ok(equpeDetail.Data);
    }
    // Creates the requested records for an administrator.
    [Authorize(Roles = "Administrateur")]
    [HttpPost]
    public async Task<IActionResult> CreateEquipeAsync(string idTournoi, CreateEquipeDto request)
    {
        var equipeCreate = await equipeModel.CreateEquipeAsync(idTournoi, request);
        if (!equipeCreate.IsSuccess)
        {
            return OperationError(equipeCreate.ErrorCode, "Une erreur inattendue est survenue lors de la création de l'équipe.");
        }
        return Created(
            $"/api/tournois/{equipeCreate.Data!.Id_tournoi}/equipes/{equipeCreate.Data!.Id_equipe}",
            equipeCreate.Data
        );
    }

    // Updates the requested record and returns the API result.
    [Authorize(Roles = "Administrateur")]
    [HttpPatch("{idEquipe}")]
    public async Task<IActionResult> UpdateEquipeAsync(string idTournoi, string idEquipe, UpdateEquipeDto request)
    {
        var updateEquipe = await equipeModel.UpdateEquipeAsync(idTournoi, idEquipe, request);
        if (!updateEquipe.IsSuccess)
        {
            if (updateEquipe.ErrorCode == "EquipeNameExists")
                return Conflict("Une autre équipe porte déjà ce nom dans ce tournoi.");
            return OperationError(updateEquipe.ErrorCode, "Une erreur inattendue est survenue lors de la modification de l'équipe.");
        }
        return Ok(updateEquipe.Data);
    }

    // Deletes the requested record when allowed.
    [Authorize(Roles = "Administrateur")]
    [HttpDelete("{idEquipe}")]
    public async Task<IActionResult> DeleteEquipeAsync(string idTournoi, string idEquipe)
    {
        var deleteEquipe = await equipeModel.DeleteEquipeAsync(idTournoi, idEquipe);
        if (!deleteEquipe.IsSuccess)
        {
            return OperationError(deleteEquipe.ErrorCode, "Une erreur inattendue est survenue lors de la suppression de l'équipe.");
        }
        return Ok("L'équipe a été supprimée avec succès");
    }
    [Authorize(Roles = "Administrateur")]
    [HttpPost("{idEquipe}/joueurs/{idJoueur}")]

    public async Task<IActionResult> AddJoueurToEquipeAsync(string idTournoi, string idEquipe, int idJoueur)
    {
        var addJoueur = await equipeModel.AddJoueurToEquipeAsync(idTournoi, idEquipe, idJoueur);
        if (!addJoueur.IsSuccess)
        {
            return OperationError(addJoueur.ErrorCode, "Une erreur inattendue est survenue lors de l'ajout du joueur à l'équipe.");
        }
        return Ok(addJoueur.Data);
    }

    // Updates the roster and returns the team details.
    [Authorize(Roles = "Administrateur")]
    [HttpDelete("{idEquipe}/joueurs/{idJoueur}")]
    public async Task<IActionResult> RemoveJoueurFromEquipeAsync(string idTournoi, string idEquipe, int idJoueur)
    {
        var removeJoueur = await equipeModel.RemoveJoueurFromEquipeAsync(idTournoi, idEquipe, idJoueur);
        if (!removeJoueur.IsSuccess)
        {
            return OperationError(removeJoueur.ErrorCode, "Une erreur inattendue est survenue lors du retrait du joueur de l'équipe.");
        }
        return Ok(removeJoueur.Data);
    }

    private IActionResult OperationError(string? code, string unexpected)
    {
        var message = EquipeModel.ErrorMessage(code);
        return code switch
        {
            "InvalidTournamentId" or "InvalidEquipeId" or "EmptyEquipeName" or "EquipeNameTooLong" or "EmptyImage" or "ImageTooLong" or "NoFieldsToUpdate" or "InvalidJoueurId" => BadRequest(message),
            "TournoiNotFound" or "EquipeNotFound" or "JoueurNotFound" or "JoueurNotInEquipe" => NotFound(message),
            "TournamentRegistrationClosed" or "EquipeNameExists" or "TournamentCapacityReached" or "EquipeUsedByMatchs" or "JoueurAlreadyRegisteredInTournoi" => Conflict(message),
            _ => StatusCode(500, unexpected)
        };
    }
}
