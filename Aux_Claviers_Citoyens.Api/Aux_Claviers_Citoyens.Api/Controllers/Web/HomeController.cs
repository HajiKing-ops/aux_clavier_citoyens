using Aux_Claviers_Citoyens.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace Aux_Claviers_Citoyens.Api.Controllers.Web;

public class HomeController(TournoiModel tournois) : WebController
{
    // Shows the tournament catalog entry point and up to three tournaments.
    [HttpGet("/")]
    public async Task<IActionResult> Index()
    {
        var result = await tournois.GetAllTournoisAsync();
        return View(result.Data!.OrderBy(t => t.nom_tournoi).Take(3).ToList());
    }

    // Renders browser error responses in French.
    [IgnoreAntiforgeryToken]
    [Route("/erreur/{code:int}")]
    public IActionResult Erreur(int code)
    {
        Response.StatusCode = code is >= 400 and <= 599 ? code : 404;
        var message = code switch
        {
            400 => "La demande est invalide ou le formulaire a expiré. Rechargez la page et réessayez.",
            401 => "Connectez-vous pour accéder à cette page.",
            403 => "Vous n'avez pas les droits nécessaires pour accéder à cette page.",
            404 => "La page demandée est introuvable.",
            _ => "Une erreur inattendue est survenue."
        };
        return View("~/Views/Shared/Erreur.cshtml", message);
    }
}
