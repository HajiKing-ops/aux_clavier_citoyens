using System.Security.Claims;
using Aux_Claviers_Citoyens.Api.Data;
using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Helpers;
using Aux_Claviers_Citoyens.Api.Models.Entities;
using Aux_Claviers_Citoyens.Api.Results;
using Microsoft.EntityFrameworkCore;

namespace Aux_Claviers_Citoyens.Api.Models;

public class AuthModel(AppDbContext context, IConfiguration configuration)
{
    public const string AccessTokenCookie = "AccessToken";
    public const string RefreshTokenCookie = "RefreshToken";

    // Checks the credentials and stores the hashed refresh token.
    public async Task<OperationResult<Session>> LoginAsync(LoginRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Pwd))
            return new() { ErrorCode = "MissingCredentials" };

        var user = await context.Utilisateur.FirstOrDefaultAsync(u => u.email == request.Email);
        if (user == null)
            return new() { ErrorCode = "InvalidCredentials" };

        if (string.IsNullOrWhiteSpace(user.Pwd))
            return new() { ErrorCode = "MissingCredentials" };

        if (!PasswordHelper.VerifyPassword(user.Pwd, request.Pwd))
            return new() { ErrorCode = "InvalidCredentials" };

        var role = user.role switch
        {
            "Admin" => "Administrateur",
            "Joueur" => "Joueur",
            "Visiteur" => "Visiteur",
            _ => null
        };

        if (role == null)
            return new() { ErrorCode = "InvalidRole" };

        var (tokenHash, accessToken, refreshToken) =
            JwtHelper.CreateTokens(configuration, user.Id, role, user.email!);

        context.RefreshToken.Add(new RefreshToken
        {
            TokenHash = tokenHash,
            Id = user.Id,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        });
        await context.SaveChangesAsync();

        var profile = new LoginResponseDto { Id = user.Id, Email = user.email!, Role = role };
        return new() { IsSuccess = true, Data = new Session(profile, accessToken, refreshToken) };
    }

    // Revokes the refresh token associated with the current session.
    public async Task<OperationResult> LogoutAsync(string? refreshToken)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
            return new() { ErrorCode = "MissingToken" };

        var tokenHash = JwtHelper.HashRefreshToken(refreshToken);
        var token = await context.RefreshToken.FirstOrDefaultAsync(r => r.TokenHash == tokenHash);
        if (token == null)
            return new() { ErrorCode = "InvalidToken" };

        if (token.RevokedAt != null)
            return new() { ErrorCode = "RevokedToken" };

        token.RevokedAt = DateTime.UtcNow;
        await context.SaveChangesAsync();
        return new() { IsSuccess = true };
    }

    // Reads the authenticated account ID only when the token also contains a role.
    public static bool TryGetUserId(ClaimsPrincipal user, out int id)
    {
        return int.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out id)
            && !string.IsNullOrWhiteSpace(user.FindFirstValue(ClaimTypes.Role));
    }

    public static string ErrorMessage(string? code) => code switch
    {
        "MissingCredentials" => "L'adresse e-mail et le mot de passe sont obligatoires.",
        "InvalidCredentials" => "L'adresse e-mail ou le mot de passe est incorrect.",
        "InvalidRole" => "Aucun rôle valide n'est associé à ce compte.",
        "MissingToken" => "Le jeton de renouvellement est manquant.",
        "InvalidToken" => "Le jeton de renouvellement est invalide.",
        "RevokedToken" => "Le jeton de renouvellement a été révoqué.",
        _ => "Une erreur inattendue est survenue."
    };

    public sealed class Session(LoginResponseDto profile, string accessToken, string refreshToken)
    {
        public LoginResponseDto Profile { get; } = profile;
        public string AccessToken { get; } = accessToken;
        public string RefreshToken { get; } = refreshToken;
    }
}
