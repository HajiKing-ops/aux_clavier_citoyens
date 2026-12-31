using Aux_Claviers_Citoyens.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace Aux_Claviers_Citoyens.Api.Controllers.Web;

[Route("tournois")]
public class TournoiController(TournoiModel tournois) : WebController
{
    // Displays tournaments together with their games and status.
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var result = await tournois.GetAllTournoisAsync();
        return View(result.Data!.OrderBy(t => t.nom_tournoi).ToList());
    }

    // Displays the tournament and links to its competition records.
    [HttpGet("{idTournoi}")]
    public async Task<IActionResult> Details(string idTournoi)
    {
        var result = await tournois.GetTournoiByIdAsync(idTournoi);
        return result.IsSuccess ? View(result.Data) : ResourceError(result.ErrorCode, TournoiModel.ErrorMessage(result.ErrorCode));
    }
}
