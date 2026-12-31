using Aux_Claviers_Citoyens.Api.Data;
using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Helpers;
using Aux_Claviers_Citoyens.Api.Models.Entities;
using Aux_Claviers_Citoyens.Api.Results;
using Microsoft.EntityFrameworkCore;

namespace Aux_Claviers_Citoyens.Api.Models;

public class UtilisateurModel(AppDbContext context)
{
    // Creates a visitor account using the existing password hash format.
    public async Task<OperationResult<UtilisateurResponseDto>> CreateUtilisateurAsync(CreateUtilisateurDto request)
    {
        if (string.IsNullOrWhiteSpace(request.nom) || string.IsNullOrWhiteSpace(request.email)
            || string.IsNullOrWhiteSpace(request.pwd))
            return new() { ErrorCode = "MissingFields" };

        if (request.pwd.Length is < 8 or > 48)
            return new() { ErrorCode = "PasswordLength" };

        var lengthError = GetProfileLengthError(request.email, request.nom);
        if (lengthError != null)
            return new() { ErrorCode = lengthError };

        var email = request.email.Trim();
        if (await context.Utilisateur.AnyAsync(u => u.email == email))
            return new() { ErrorCode = "EmailAlreadyExists" };

        var utilisateur = new Utilisateur
        {
            nom = request.nom.Trim(),
            email = email,
            Pwd = PasswordHelper.HashPassword(request.pwd),
            role = "Visiteur"
        };

        context.Utilisateur.Add(utilisateur);
        await context.SaveChangesAsync();
        return new() { IsSuccess = true, Data = ToResponse(utilisateur) };
    }

    // Applies the supplied changes to the authenticated user's account.
    public async Task<OperationResult<UtilisateurResponseDto>> UpdateUtilisateurAsync(UpdateUtilisateurDto request, int idUtilisateur)
    {
        if (string.IsNullOrWhiteSpace(request.email) && string.IsNullOrWhiteSpace(request.nom)
            && string.IsNullOrWhiteSpace(request.pwd))
            return new() { ErrorCode = "InvalidInput" };

        var lengthError = GetProfileLengthError(request.email, request.nom);
        if (lengthError != null)
            return new() { ErrorCode = lengthError };

        var utilisateur = await context.Utilisateur.FirstOrDefaultAsync(u => u.Id == idUtilisateur);
        if (utilisateur == null)
            return new() { ErrorCode = "UserNotFound" };

        var email = request.email?.Trim();
        if (!string.IsNullOrEmpty(email) && !string.Equals(email, utilisateur.email, StringComparison.OrdinalIgnoreCase)
            && await context.Utilisateur.AnyAsync(u => u.email == email))
            return new() { ErrorCode = "EmailAlreadyExists" };

        if (request.pwd != null && (string.IsNullOrWhiteSpace(request.pwd) || request.pwd.Length is < 8 or > 48))
            return new() { ErrorCode = "InvalidPassword" };

        if (!string.IsNullOrEmpty(email))
            utilisateur.email = email;
        if (!string.IsNullOrWhiteSpace(request.nom))
            utilisateur.nom = request.nom.Trim();
        if (request.pwd != null)
            utilisateur.Pwd = PasswordHelper.HashPassword(request.pwd);

        await context.SaveChangesAsync();
        return new() { IsSuccess = true, Data = ToResponse(utilisateur) };
    }

    // Returns a public profile DTO without password or token data.
    public async Task<OperationResult<UtilisateurResponseDto>> GetUtilisateurByIdAsync(int id)
    {
        if (id <= 0)
            return new() { ErrorCode = "invalidId" };

        var utilisateur = await context.Utilisateur.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
        return utilisateur == null
            ? new() { ErrorCode = "UserNotFound" }
            : new() { IsSuccess = true, Data = ToResponse(utilisateur) };
    }

    public static string ErrorMessage(string? code) => code switch
    {
        "MissingFields" => "Le nom, l'adresse e-mail et le mot de passe sont obligatoires.",
        "PasswordLength" => "Le mot de passe doit comporter entre 8 et 48 caractères.",
        "InvalidPassword" => "Le mot de passe doit comporter entre 8 et 48 caractères et contenir au moins un caractère autre qu'un espace.",
        "EmailAlreadyExists" => "Cette adresse e-mail est déjà utilisée.",
        "InvalidInput" => "Au moins un champ doit être renseigné pour effectuer la modification.",
        "UserNotFound" => "L'utilisateur demandé est introuvable.",
        "invalidId" => "L'identifiant de l'utilisateur est invalide.",
        "EmailTooLong" => $"L'adresse e-mail ne doit pas dépasser {Utilisateur.MaxEmailLength} caractères.",
        "UserNameTooLong" => $"Le nom de l'utilisateur ne doit pas dépasser {Utilisateur.MaxNameLength} caractères.",
        _ => "Une erreur inattendue est survenue."
    };

    // Checks the normalized lengths against the existing database columns.
    private static string? GetProfileLengthError(string? email, string? nom)
    {
        if (email?.Trim().Length > Utilisateur.MaxEmailLength)
            return "EmailTooLong";
        if (nom?.Trim().Length > Utilisateur.MaxNameLength)
            return "UserNameTooLong";
        return null;
    }

    private static UtilisateurResponseDto ToResponse(Utilisateur utilisateur) => new()
    {
        id = utilisateur.Id,
        nom = utilisateur.nom,
        email = utilisateur.email
    };
}
