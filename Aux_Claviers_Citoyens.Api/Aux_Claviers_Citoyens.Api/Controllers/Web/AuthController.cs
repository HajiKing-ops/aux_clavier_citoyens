using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace Aux_Claviers_Citoyens.Api.Controllers.Web;

[Route("connexion")]
public class AuthController(AuthModel auth) : WebController
{
    // Opens the sign-in form and keeps the requested local destination.
    [HttpGet]
    public IActionResult Connexion(string? returnUrl)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginRequestDto());
    }

    // Signs in with the same model and cookies as the REST API.
    [HttpPost]
    public async Task<IActionResult> Connexion(LoginRequestDto request, string? returnUrl)
    {
        var result = await auth.LoginAsync(request);
        if (!result.IsSuccess)
        {
            ViewData["ReturnUrl"] = returnUrl;
            ModelState.AddModelError(string.Empty, AuthModel.ErrorMessage(result.ErrorCode));
            return View(new LoginRequestDto { Email = request.Email });
        }

        AuthCookies.Set(Response, result.Data!, secure: Request.IsHttps);
        TempData["Succes"] = "Vous êtes connecté.";
        if (Url.IsLocalUrl(returnUrl))
            return LocalRedirect(returnUrl!);
        return RedirectToAction("Index", "Home");
    }

    // Ends the browser session even if its refresh cookie is already invalid.
    [HttpPost("/deconnexion")]
    public async Task<IActionResult> Deconnexion()
    {
        await auth.LogoutAsync(Request.Cookies[AuthModel.RefreshTokenCookie]);
        AuthCookies.Clear(Response);
        TempData["Succes"] = "Vous êtes déconnecté.";
        return RedirectToAction("Index", "Home");
    }
}
