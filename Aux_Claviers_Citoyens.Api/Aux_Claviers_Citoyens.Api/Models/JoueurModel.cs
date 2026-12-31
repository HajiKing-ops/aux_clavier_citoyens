using Aux_Claviers_Citoyens.Api.Data;
using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Models.Entities;
using Aux_Claviers_Citoyens.Api.Results;
using Microsoft.EntityFrameworkCore;

namespace Aux_Claviers_Citoyens.Api.Models;

public class JoueurModel(AppDbContext context)
{
    // Lists player profiles for the catalog and roster forms.
    public async Task<OperationResult<List<JoueurResponseDto>>> GetAllJoueursAsync()
    {
        var joueurs = await context.Joueurs.AsNoTracking().ToListAsync();
        return new() { IsSuccess = true, Data = joueurs.Select(ToResponse).ToList() };
    }

    // Returns a player profile by its identifier.
    public async Task<OperationResult<JoueurResponseDto>> GetJoueurByIdAsync(int idJoueur)
    {
        if (idJoueur <= 0)
            return new() { ErrorCode = "InvalidJoueurId" };

        var joueur = await context.Joueurs.AsNoTracking().FirstOrDefaultAsync(j => j.Id_joueurs == idJoueur);
        return joueur == null ? new() { ErrorCode = "JoueurNotFound" } : new() { IsSuccess = true, Data = ToResponse(joueur) };
    }

    // Creates a player with a unique pseudonym and optional avatar.
    public async Task<OperationResult<JoueurResponseDto>> CreateJoueurAsync(CreateJoueurDto request)
    {
        if (string.IsNullOrWhiteSpace(request.pseudo))
            return new() { ErrorCode = "EmptyPseudo" };
        if (request.pseudo.Length > 50)
            return new() { ErrorCode = "PseudoTooLong" };
        if (request.url_avatar?.Length > 255)
            return new() { ErrorCode = "AvatarTooLong" };
        if (await context.Joueurs.AnyAsync(j => j.pseudo == request.pseudo))
            return new() { ErrorCode = "PseudoExists" };

        var joueur = new Joueurs { pseudo = request.pseudo, url_avatar = request.url_avatar };
        context.Joueurs.Add(joueur);
        await context.SaveChangesAsync();
        return new() { IsSuccess = true, Data = ToResponse(joueur) };
    }

    // Updates the supplied fields and clears the avatar when it is an empty string.
    public async Task<OperationResult<JoueurResponseDto>> UpdateJoueurAsync(int idJoueur, UpdateJoueurDto request)
    {
        if (idJoueur <= 0)
            return new() { ErrorCode = "InvalidJoueurId" };
        if (request.pseudo == null && request.url_avatar == null)
            return new() { ErrorCode = "NoFieldsToUpdate" };

        var joueur = await context.Joueurs.FirstOrDefaultAsync(j => j.Id_joueurs == idJoueur);
        if (joueur == null)
            return new() { ErrorCode = "JoueurNotFound" };

        if (request.pseudo != null)
        {
            if (ValidatePseudo(request.pseudo) is { } error)
                return new() { ErrorCode = error };
            if (await context.Joueurs.AnyAsync(j => j.Id_joueurs != idJoueur && j.pseudo == request.pseudo))
                return new() { ErrorCode = "PseudoExists" };
        }
        if (request.url_avatar?.Length > 255)
            return new() { ErrorCode = "AvatarTooLong" };

        if (request.pseudo != null)
            joueur.pseudo = request.pseudo;
        if (request.url_avatar != null)
            joueur.url_avatar = request.url_avatar == "" ? null : request.url_avatar;

        await context.SaveChangesAsync();
        return new() { IsSuccess = true, Data = ToResponse(joueur) };
    }

    // Deletes a player only when no team roster references the player.
    public async Task<OperationResult> DeleteJoueurAsync(int idJoueur)
    {
        if (idJoueur <= 0)
            return new() { ErrorCode = "InvalidJoueurId" };

        var joueur = await context.Joueurs.FirstOrDefaultAsync(j => j.Id_joueurs == idJoueur);
        if (joueur == null)
            return new() { ErrorCode = "JoueurNotFound" };
        if (await context.l_appartenance.AnyAsync(a => a.Id_joueurs == idJoueur))
            return new() { ErrorCode = "JoueurBelongsToTeam" };

        context.Joueurs.Remove(joueur);
        await context.SaveChangesAsync();
        return new() { IsSuccess = true };
    }

    private static string? ValidatePseudo(string? pseudo)
    {
        if (pseudo?.Length > 50)
            return "PseudoTooLong";
        return string.IsNullOrWhiteSpace(pseudo) ? "EmptyPseudo" : null;
    }

    internal static JoueurResponseDto ToResponse(Joueurs joueur) => new()
    {
        Id_joueurs = joueur.Id_joueurs,
        pseudo = joueur.pseudo,
        url_avatar = joueur.url_avatar
    };

    public static string ErrorMessage(string? code) => code switch
    {
        "InvalidJoueurId" => "L'identifiant du joueur est invalide.",
        "JoueurNotFound" => "Le joueur demandé est introuvable.",
        "EmptyPseudo" => "Le pseudonyme ne peut pas être vide.",
        "PseudoExists" => "Ce pseudonyme est déjà utilisé.",
        "PseudoTooLong" => "Le pseudonyme ne doit pas dépasser 50 caractères.",
        "AvatarTooLong" => "L'URL de l'avatar ne doit pas dépasser 255 caractères.",
        "NoFieldsToUpdate" => "Au moins un champ doit être renseigné pour effectuer la modification.",
        "JoueurBelongsToTeam" => "Impossible de supprimer ce joueur, car il appartient à une ou plusieurs équipes.",
        _ => "Une erreur inattendue est survenue."
    };
}
