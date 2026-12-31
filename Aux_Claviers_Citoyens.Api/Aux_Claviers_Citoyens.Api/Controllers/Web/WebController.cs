using Microsoft.AspNetCore.Mvc;

namespace Aux_Claviers_Citoyens.Api.Controllers.Web;

[AutoValidateAntiforgeryToken]
[ApiExplorerSettings(IgnoreApi = true)]
public abstract class WebController : Controller
{
    // Displays the model's message with the corresponding resource error status.
    protected IActionResult ResourceError(string? code, string message)
    {
        Response.StatusCode = code?.StartsWith("Invalid", StringComparison.OrdinalIgnoreCase) == true ? 400 : 404;
        return View("~/Views/Shared/Erreur.cshtml", message);
    }
}
