using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aux_Claviers_Citoyens.Api.Controllers.Web;

[Authorize(Roles = "Administrateur")]
[ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
public abstract class AdminWebController : WebController
{
    // Carries operation feedback across a redirect to the management page.
    protected void Feedback(bool success, string message)
    {
        TempData[success ? "Succes" : "Erreur"] = message;
    }

    protected void InvalidForm()
    {
        Feedback(false, "Vérifiez les valeurs saisies dans le formulaire.");
    }
}
