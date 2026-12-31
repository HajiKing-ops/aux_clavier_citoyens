using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aux_Claviers_Citoyens.Api.Controllers.Api;

[ApiController]
[Route("api/jeux")]
public class JeuController(JeuModel jeuModel) : ControllerBase
{

    // Returns the collection as JSON.
    [HttpGet]
    public async Task<IActionResult> GetAllJeuxAsync()
    {
        var listJeu = await jeuModel.GetAllJeuxAsync();
        return Ok(listJeu.Data);
    }

    // Returns the requested record as JSON.
    [HttpGet("{idJeu}")]
    public async Task<IActionResult> GetJeuByIdAsync(string idJeu)
    {
        var jeu = await jeuModel.GetJeuByIdAsync(idJeu);
        if (!jeu.IsSuccess)
        {
            return OperationError(jeu.ErrorCode, "Une erreur inattendue est survenue lors de la récupération du jeu.");
        }
        return Ok(jeu.Data);
    }
    // Creates the requested records for an administrator.
    [Authorize(Roles = "Administrateur")]
    [HttpPost]
    public async Task<IActionResult> CreateJeuAsync(CreateJeuDto request)
    {
        var jeuCree = await jeuModel.CreateJeuAsync(request);
        if (!jeuCree.IsSuccess)
        {
            return OperationError(jeuCree.ErrorCode, "Une erreur inattendue est survenue lors de la création du jeu.");
        }
        return Created(
            $"/api/jeux/{jeuCree.Data!.Id_jeu}",
            jeuCree.Data
        );
    }

    // Updates the requested record and returns the API result.
    [Authorize(Roles = "Administrateur")]
    [HttpPatch("{idJeu}")]
    public async Task<IActionResult> UpdateJeuAsync(UpdateJeuDto request, string idJeu)
    {
        var jeu = await jeuModel.UpdateJeuAsync(request, idJeu);
        if (!jeu.IsSuccess)
        {
            return OperationError(jeu.ErrorCode, "Une erreur inattendue est survenue lors de la modification du jeu.");
        }
        return Ok(jeu.Data);
    }
    // Deletes the requested record when allowed.
    [Authorize(Roles = "Administrateur")]
    [HttpDelete("{idJeu}")]
    public async Task<IActionResult> DeleteJeuAsync(string idJeu)
    {
        var deleteJeu = await jeuModel.DeleteJeuAsync(idJeu);
        if (!deleteJeu.IsSuccess)
        {
            return OperationError(deleteJeu.ErrorCode, "Une erreur inattendue est survenue lors de la suppression du jeu.");
        }
        return NoContent();
    }

    private IActionResult OperationError(string? code, string unexpected)
    {
        var message = JeuModel.ErrorMessage(code);
        return code switch
        {
            "InvalidJeuId" or "titreEmpty" or "imageEmpty" or "MaxTitre" or "maxImage" or "NoFieldsToUpdate" => BadRequest(message),
            "NoGame" or "GameNotExists" => NotFound(message),
            "GameExists" or "GameTitleExists" or "IsUsedByTournois" => Conflict(message),
            _ => StatusCode(500, unexpected)
        };
    }
}
