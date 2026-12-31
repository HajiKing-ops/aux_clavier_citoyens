using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace Aux_Claviers_Citoyens.Api.Controllers.Web;

[Route("administration")]
public class AdminController(UtilisateurModel utilisateurs) : AdminWebController
{
    // Opens the links to the existing management operations.
    [HttpGet]
    public IActionResult Index() => View();

    [HttpGet("comptes/creer")]
    public IActionResult CreerCompte() => View(new CreateUtilisateurDto());

    // Creates a visitor account and clears the password from the rendered form.
    [HttpPost("comptes/creer")]
    public async Task<IActionResult> CreerCompte(CreateUtilisateurDto request)
    {
        var result = await utilisateurs.CreateUtilisateurAsync(request);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, UtilisateurModel.ErrorMessage(result.ErrorCode));
            return View(new CreateUtilisateurDto { nom = request.nom, email = request.email });
        }

        Feedback(true, "Le compte visiteur a été créé.");
        return RedirectToAction(nameof(CreerCompte));
    }
}
