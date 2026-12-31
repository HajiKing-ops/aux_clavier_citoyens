using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace Aux_Claviers_Citoyens.Api.Controllers.Api;

[ApiController]
[Route("api/")]
public class AuthController(AuthModel auth) : ControllerBase
{
    // Authenticates the account and returns the legacy API profile.
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequestDto request)
    {
        var result = await auth.LoginAsync(request);
        if (result.IsSuccess)
        {
            AuthCookies.Set(Response, result.Data!, secure: false);
            return Ok(result.Data!.Profile);
        }

        return result.ErrorCode switch
        {
            "InvalidRole" => NotFound(AuthModel.ErrorMessage(result.ErrorCode)),
            "InvalidCredentials" => Unauthorized(),
            _ => BadRequest()
        };
    }

    // Revokes the caller's refresh token and clears the cookies on success.
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        var result = await auth.LogoutAsync(Request.Cookies[AuthModel.RefreshTokenCookie]);
        if (!result.IsSuccess)
        {
            var message = AuthModel.ErrorMessage(result.ErrorCode);
            return result.ErrorCode == "MissingToken" ? BadRequest(message) : Unauthorized(message);
        }

        AuthCookies.Clear(Response);
        return Ok("Vous etes deconnecte");
    }
}
