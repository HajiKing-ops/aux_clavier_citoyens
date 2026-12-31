using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Models;
using Aux_Claviers_Citoyens.Api.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aux_Claviers_Citoyens.Api.Controllers.Api;

[ApiController]
[Route("api/utilisateur")]
public class UtilisateurController(UtilisateurModel utilisateurs) : ControllerBase
{
    // Provisions a visitor account for an administrator.
    [Authorize(Roles = "Administrateur")]
    [HttpPost]
    public async Task<IActionResult> CreateUtilisateur(CreateUtilisateurDto request)
    {
        var result = await utilisateurs.CreateUtilisateurAsync(request);
        return result.IsSuccess ? StatusCode(201, result.Data) : ProfileError(result);
    }

    // Updates only the account identified by the current token.
    [Authorize]
    [HttpPut("update")]
    public async Task<IActionResult> UpdateUtilisateur(UpdateUtilisateurDto request)
    {
        if (!AuthModel.TryGetUserId(User, out var id))
            return Unauthorized("L'identité de l'utilisateur n'a pas pu être vérifiée.");

        var result = await utilisateurs.UpdateUtilisateurAsync(request, id);
        return result.IsSuccess ? Ok(result.Data) : ProfileError(result);
    }

    // Looks up the current user's profile.
    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> CurrentUtilisateur()
    {
        if (!AuthModel.TryGetUserId(User, out var id))
            return Unauthorized("L'identité de l'utilisateur n'a pas pu être vérifiée.");

        return await FindUtilisateurById(id);
    }

    // Looks up a profile by ID for an authenticated caller.
    [Authorize]
    [HttpGet("{id}")]
    public async Task<IActionResult> FindUtilisateurById(int id)
    {
        var result = await utilisateurs.GetUtilisateurByIdAsync(id);
        return result.IsSuccess ? Ok(result.Data) : ProfileError(result);
    }

    private IActionResult ProfileError(OperationResult<UtilisateurResponseDto> result)
    {
        var message = UtilisateurModel.ErrorMessage(result.ErrorCode);
        return result.ErrorCode switch
        {
            "UserNotFound" => NotFound(message),
            "EmailAlreadyExists" => Conflict(message),
            _ => BadRequest(message)
        };
    }
}
