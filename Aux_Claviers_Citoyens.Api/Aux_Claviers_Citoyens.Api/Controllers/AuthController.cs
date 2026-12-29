
using Microsoft.AspNetCore.Mvc;
using Aux_Claviers_Citoyens.Api.Data;
using Aux_Claviers_Citoyens.Api.Interface;
using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Helpers;
using Aux_Claviers_Citoyens.Api.Models;
namespace Microsoft.AspNetCore.Identity.Data;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;

[ApiController] // Enables model validation and smart binding 

[Route("api/")] // Base route for all endpoints in this controller
public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context; // Database context injected by DI
        private readonly IConfiguration _configuration;
        private readonly IRoleService _roleService;
        private const string AccessTokenCookieName = "AccessToken";
        private const string RefreshTokenCookieName = "RefreshToken";


    public AuthController(AppDbContext context, IRoleService roleService, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
        _roleService = roleService;
        _roleService = roleService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequestDto request)
    {
        var emailFromFlutter = request.Email;
        var pwdFromFlutter = request.Pwd;

        //Validate required login fileds
        if (string.IsNullOrWhiteSpace(emailFromFlutter) || string.IsNullOrWhiteSpace(pwdFromFlutter))
        {
            return BadRequest();
        }
        //find user with login
        var user = await _context.Utilisateur
            .FirstOrDefaultAsync(u => u.email == emailFromFlutter);
        //valid
        if (user == null)
        {
            return Unauthorized();
        }
        var hashpwd = user.Pwd;
        if (string.IsNullOrWhiteSpace(hashpwd))
        {
            return BadRequest();
        }

       
        bool ok = PasswordHelper.VerifyPassword(hashpwd, pwdFromFlutter);
        if (!ok)
        {
            return Unauthorized();
        }

        //Resolve the user's application role 
        var role = await _roleService.GetUserRoleAsync(user.Id);

        if (string.IsNullOrWhiteSpace(role))
        {
            return NotFound("Aucun rôle valide n'est associé à ce compte.");
        }
        var tokenFamilyId = Guid.NewGuid().ToString(); // create a new refresh token family identifier 

        var (refreshTokenHash, accessToken, refreshToken) = JwtHelper.CreateTokens(_configuration, user.Id, role, user.email!); // Create access and refresh tokens for the authenticated user

        // Store authentication values in HttpOnly cookies
        StoreAccessTokenCookie(accessToken);
        StoreRefreshTokenCookie(refreshToken);

        //Save only the hashed refresh token in the database
        var refreshTokenEntity = new RefreshToken()
        {
            TokenHash = refreshTokenHash,
            Id = user.Id,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            RevokedAt = null,
            ReplacedByTokenHash = null,

        };

        _context.RefreshToken.Add(refreshTokenEntity);
        await _context.SaveChangesAsync();

        var response = new LoginResponseDto
        {
           Id = user.Id,
           Email = user.email ?? string.Empty,
           Role = role,
        };

        return Ok(response);
    }


    [HttpPost("logout")]

    public async Task<IActionResult> Logout()
    {
        // Read the refresh token from the HttpOnly cookie
        var refreshToken = Request.Cookies[RefreshTokenCookieName];

        if (string.IsNullOrWhiteSpace(refreshToken))
        {
            return BadRequest("Le jeton de renouvellement est manquant.");
        }

        var refreshTokenHash = JwtHelper.HashRefreshToken(refreshToken); // Hash before database lookup

        // Find the active refresh token record
        var search = await _context.RefreshToken.FirstOrDefaultAsync(r => r.TokenHash == refreshTokenHash);

        if (search == null)
        {
            return Unauthorized("Le jeton de renouvellement est invalide.");
        }

        // Reject already revoked refresh tokens
        if (search.RevokedAt != null)
        {
            return Unauthorized("Le jeton de renouvellement a été révoqué.");
        }

        // Revoke the refresh  token and clear authentication cookies
        search.RevokedAt = DateTime.UtcNow;
        Response.Cookies.Delete(AccessTokenCookieName);
        Response.Cookies.Delete(RefreshTokenCookieName);


        await _context.SaveChangesAsync();
        return Ok("Vous etes deconnecte");

    }


    // Store the raw refresh token in an HttpOnly cookie

    private void StoreRefreshTokenCookie(string RefreshToken)
    {
        Response.Cookies.Append(RefreshTokenCookieName, RefreshToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = false,
            SameSite = SameSiteMode.Strict,
            Expires = DateTimeOffset.UtcNow.AddDays(7)
        });
    }
    // Store the access token in an HttpOnly cookie
    private void StoreAccessTokenCookie(string accessToken)
    {
        Response.Cookies.Append(AccessTokenCookieName, accessToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = false,
            SameSite = SameSiteMode.Strict,
            Expires = DateTimeOffset.UtcNow.AddMinutes(15)
        });
    }
  

}




