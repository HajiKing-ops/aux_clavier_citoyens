using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aux_Claviers_Citoyens.Api.Controllers.Api;

[ApiController]
[Route("api/joueurs")]
public class JoueurController(JoueurModel joueurModel) : ControllerBase
{

    // Returns the collection as JSON.
    [HttpGet]
    public async Task<IActionResult> GetAllJoueursAsync()
    {
        var joueurs = await joueurModel.GetAllJoueursAsync();
        return Ok(joueurs.Data);
    }

    // Returns the requested record as JSON.
    [HttpGet("{IdJoueur}")]
    public async Task<IActionResult> GetJoueurByIdAsync(int IdJoueur)
    {
        var joueur = await joueurModel.GetJoueurByIdAsync(IdJoueur);
        if (!joueur.IsSuccess)
        {
            return OperationError(joueur.ErrorCode, "Une erreur inattendue est survenue lors de la récupération du joueur.");
        }
        return Ok(joueur.Data);
    }
    // Creates the requested records for an administrator.
    [Authorize(Roles = "Administrateur")]
    [HttpPost]
    public async Task<IActionResult> CreateJoueurAsync(CreateJoueurDto request)
    {
        var joueur = await joueurModel.CreateJoueurAsync(request);
        if (!joueur.IsSuccess)
        {
            return OperationError(joueur.ErrorCode, "Une erreur inattendue est survenue lors de la création du joueur.");
        }
        return Created(
            $"/api/joueurs/{joueur.Data!.Id_joueurs}",
            joueur.Data
        );
    }
    // Updates the requested record and returns the API result.
    [Authorize(Roles = "Administrateur")]
    [HttpPatch("{idJoueur}")]
    public async Task<IActionResult> UpdateJoueurAsync(int idJoueur, UpdateJoueurDto request)
    {
        var joueur = await joueurModel.UpdateJoueurAsync(idJoueur, request);
        if (!joueur.IsSuccess)
        {
            return OperationError(joueur.ErrorCode, "Une erreur inattendue est survenue lors de la modification du joueur.");
        }
        return Ok(joueur.Data);
    }

    // Deletes the requested record when allowed.
    [Authorize(Roles = "Administrateur")]
    [HttpDelete("{idJoueur}")]
    public async Task<IActionResult> DeleteJoueurAsync(int idJoueur)
    {
        var deleteJoueur = await joueurModel.DeleteJoueurAsync(idJoueur);
        if (!deleteJoueur.IsSuccess)
        {
            return OperationError(deleteJoueur.ErrorCode, "Une erreur inattendue est survenue lors de la suppression du joueur.");
        }
        return NoContent();
    }

    private IActionResult OperationError(string? code, string unexpected)
    {
        var message = JoueurModel.ErrorMessage(code);
        return code switch
        {
            "InvalidJoueurId" or "EmptyPseudo" or "PseudoTooLong" or "AvatarTooLong" or "NoFieldsToUpdate" => BadRequest(message),
            "JoueurNotFound" => NotFound(message),
            "PseudoExists" or "JoueurBelongsToTeam" => Conflict(message),
            _ => StatusCode(500, unexpected)
        };
    }
}
