using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aux_Claviers_Citoyens.Api.Controllers.Web;

[Authorize]
[ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
[Route("compte")]
public class UtilisateurController(UtilisateurModel utilisateurs) : WebController
{
    // Displays the authenticated user's profile.
    [HttpGet]
    public async Task<IActionResult> Profil()
    {
        if (!AuthModel.TryGetUserId(User, out var id))
            return Challenge();

        var result = await utilisateurs.GetUtilisateurByIdAsync(id);
        return result.IsSuccess ? View(result.Data) : ResourceError(result.ErrorCode, UtilisateurModel.ErrorMessage(result.ErrorCode));
    }

    // Opens the user's own edit form with the current profile fields.
    [HttpGet("modifier")]
    public async Task<IActionResult> Modifier()
    {
        if (!AuthModel.TryGetUserId(User, out var id))
            return Challenge();

        var result = await utilisateurs.GetUtilisateurByIdAsync(id);
        if (!result.IsSuccess)
            return ResourceError(result.ErrorCode, UtilisateurModel.ErrorMessage(result.ErrorCode));

        return View(new UpdateUtilisateurDto { nom = result.Data!.nom, email = result.Data.email });
    }

    // Saves the authenticated user's changes without including the password in the response.
    [HttpPost("modifier")]
    public async Task<IActionResult> Modifier(UpdateUtilisateurDto request)
    {
        if (!AuthModel.TryGetUserId(User, out var id))
            return Challenge();

        var result = await utilisateurs.UpdateUtilisateurAsync(request, id);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, UtilisateurModel.ErrorMessage(result.ErrorCode));
            return View(new UpdateUtilisateurDto { nom = request.nom, email = request.email });
        }

        TempData["Succes"] = "Votre profil a été mis à jour.";
        return RedirectToAction(nameof(Profil));
    }

    // Looks up a profile by ID for an authenticated user.
    [HttpGet("rechercher")]
    public async Task<IActionResult> Rechercher(int? id)
    {
        if (!ModelState.IsValid)
            return ResourceError("invalidId", UtilisateurModel.ErrorMessage("invalidId"));
        if (id == null)
            return View();

        var result = await utilisateurs.GetUtilisateurByIdAsync(id.Value);
        if (!result.IsSuccess)
            ModelState.AddModelError(string.Empty, UtilisateurModel.ErrorMessage(result.ErrorCode));
        return View(result.Data);
    }
}
