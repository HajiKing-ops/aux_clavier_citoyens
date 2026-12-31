using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace Aux_Claviers_Citoyens.Api.Controllers.Web;

[Route("administration/tournois/{idTournoi}/manches")]
public class AdminRoundController(RoundModel rounds) : AdminWebController
{
    [HttpGet]
    public async Task<IActionResult> Index(string idTournoi)
    {
        var result = await rounds.GetRoundsByTournoiAsync(idTournoi);
        if (!result.IsSuccess)
            return ResourceError(result.ErrorCode, RoundModel.ErrorMessage(result.ErrorCode));

        ViewData["IdTournoi"] = idTournoi;
        return View(result.Data);
    }

    // Converts the submitted number list to the existing batch request.
    [HttpPost("creer")]
    public async Task<IActionResult> Creer([FromRoute] string idTournoi, string? numeros)
    {
        var request = new List<CreateRoundDto>();
        var champs = (numeros ?? "").Split([',', ' ', '\n', '\r', '\t'], StringSplitOptions.RemoveEmptyEntries);
        foreach (var champ in champs)
        {
            if (!int.TryParse(champ, out var numero))
            {
                InvalidForm();
                return RedirectToAction(nameof(Index), new { idTournoi });
            }
            request.Add(new CreateRoundDto { numero_round = numero });
        }

        var result = await rounds.CreateRoundsAsync(idTournoi, request);
        Feedback(result.IsSuccess, result.IsSuccess ? "Les manches ont été créées." : RoundModel.ErrorMessage(result.ErrorCode));
        return RedirectToAction(nameof(Index), new { idTournoi });
    }

    // Delegates deletion and its match dependency check to the model.
    [HttpPost("{idRound:int}/supprimer")]
    public async Task<IActionResult> Supprimer([FromRoute] string idTournoi, [FromRoute] int idRound)
    {
        var result = await rounds.DeleteRoundAsync(idTournoi, idRound);
        Feedback(result.IsSuccess, result.IsSuccess ? "La manche a été supprimée." : RoundModel.ErrorMessage(result.ErrorCode));
        return RedirectToAction(nameof(Index), new { idTournoi });
    }
}
