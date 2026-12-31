using Aux_Claviers_Citoyens.Api.Models;

namespace Aux_Claviers_Citoyens.Api.Controllers;

internal static class AuthCookies
{
    // Sends the tokens in cookies inaccessible to browser scripts.
    public static void Set(HttpResponse response, AuthModel.Session session, bool secure)
    {
        response.Cookies.Append(AuthModel.AccessTokenCookie, session.AccessToken,
            Options(DateTimeOffset.UtcNow.AddMinutes(15), secure));
        response.Cookies.Append(AuthModel.RefreshTokenCookie, session.RefreshToken,
            Options(DateTimeOffset.UtcNow.AddDays(7), secure));
    }

    // Removes both authentication cookies from the browser.
    public static void Clear(HttpResponse response)
    {
        response.Cookies.Delete(AuthModel.AccessTokenCookie);
        response.Cookies.Delete(AuthModel.RefreshTokenCookie);
    }

    private static CookieOptions Options(DateTimeOffset expires, bool secure) => new()
    {
        HttpOnly = true,
        Secure = secure,
        SameSite = SameSiteMode.Strict,
        Expires = expires
    };
}
