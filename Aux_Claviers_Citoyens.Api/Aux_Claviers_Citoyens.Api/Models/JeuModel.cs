using Aux_Claviers_Citoyens.Api.Data;
using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Models.Entities;
using Aux_Claviers_Citoyens.Api.Results;
using Microsoft.EntityFrameworkCore;

namespace Aux_Claviers_Citoyens.Api.Models;

public class JeuModel(AppDbContext context)
{
    // Lists games with the fields used by the catalog and API.
    public async Task<OperationResult<List<JeuResponseDto>>> GetAllJeuxAsync()
    {
        var jeux = await context.Jeu.AsNoTracking().ToListAsync();
        return new() { IsSuccess = true, Data = jeux.Select(ToResponse).ToList() };
    }

    // Finds one game by its identifier.
    public async Task<OperationResult<JeuResponseDto>> GetJeuByIdAsync(string idJeu)
    {
        if (!Guid.TryParse(idJeu, out _))
            return new() { ErrorCode = "InvalidJeuId" };

        var jeu = await context.Jeu.AsNoTracking().FirstOrDefaultAsync(j => j.Id_jeu == idJeu);
        return jeu == null ? new() { ErrorCode = "NoGame" } : new() { IsSuccess = true, Data = ToResponse(jeu) };
    }

    // Validates and saves a game with a unique title.
    public async Task<OperationResult<JeuResponseDto>> CreateJeuAsync(CreateJeuDto request)
    {
        var error = ValidateTitle(request.titre_jeu) ?? ValidateImage(request.url_image_jeu);
        if (error != null)
            return new() { ErrorCode = error };

        if (await context.Jeu.AnyAsync(j => j.titre_jeu == request.titre_jeu))
            return new() { ErrorCode = "GameExists" };

        var jeu = new Jeu
        {
            Id_jeu = Guid.NewGuid().ToString(),
            titre_jeu = request.titre_jeu,
            url_image_jeu = request.url_image_jeu
        };
        context.Jeu.Add(jeu);
        await context.SaveChangesAsync();
        return new() { IsSuccess = true, Data = ToResponse(jeu) };
    }

    // Changes the supplied fields while preserving title uniqueness.
    public async Task<OperationResult<JeuResponseDto>> UpdateJeuAsync(UpdateJeuDto request, string idJeu)
    {
        if (!Guid.TryParse(idJeu, out _))
            return new() { ErrorCode = "InvalidJeuId" };
        if (request.titre_jeu == null && request.url_image_jeu == null)
            return new() { ErrorCode = "NoFieldsToUpdate" };

        if (request.titre_jeu != null && ValidateTitle(request.titre_jeu) is { } titleError)
            return new() { ErrorCode = titleError };
        if (request.url_image_jeu != null && ValidateImage(request.url_image_jeu) is { } imageError)
            return new() { ErrorCode = imageError };

        var jeu = await context.Jeu.FirstOrDefaultAsync(j => j.Id_jeu == idJeu);
        if (jeu == null)
            return new() { ErrorCode = "GameNotExists" };

        if (request.titre_jeu != null)
        {
            if (await context.Jeu.AnyAsync(j => j.Id_jeu != idJeu && j.titre_jeu == request.titre_jeu))
                return new() { ErrorCode = "GameTitleExists" };

            jeu.titre_jeu = request.titre_jeu;
        }
        if (request.url_image_jeu != null)
            jeu.url_image_jeu = request.url_image_jeu;

        await context.SaveChangesAsync();
        return new() { IsSuccess = true, Data = ToResponse(jeu) };
    }

    // Removes an unused game and its event rules in one save.
    public async Task<OperationResult> DeleteJeuAsync(string idJeu)
    {
        if (!Guid.TryParse(idJeu, out _))
            return new() { ErrorCode = "InvalidJeuId" };

        var jeu = await context.Jeu.FirstOrDefaultAsync(j => j.Id_jeu == idJeu);
        if (jeu == null)
            return new() { ErrorCode = "GameNotExists" };
        if (await context.Tournoi.AnyAsync(t => t.Id_jeu == idJeu))
            return new() { ErrorCode = "IsUsedByTournois" };

        var regles = await context.Proposer.Where(p => p.Id_jeu == idJeu).ToListAsync();
        context.Proposer.RemoveRange(regles);
        context.Jeu.Remove(jeu);
        await context.SaveChangesAsync();
        return new() { IsSuccess = true };
    }

    private static string? ValidateTitle(string? title)
    {
        if (string.IsNullOrWhiteSpace(title))
            return "titreEmpty";
        return title.Length > 50 ? "MaxTitre" : null;
    }

    private static string? ValidateImage(string? image)
    {
        if (string.IsNullOrWhiteSpace(image))
            return "imageEmpty";
        return image.Length > 255 ? "maxImage" : null;
    }

    private static JeuResponseDto ToResponse(Jeu jeu) => new()
    {
        Id_jeu = jeu.Id_jeu,
        titre_jeu = jeu.titre_jeu,
        url_image_jeu = jeu.url_image_jeu
    };

    public static string ErrorMessage(string? code) => code switch
    {
        "InvalidJeuId" => "L'identifiant du jeu est invalide.",
        "NoGame" => "Le jeu demandé est introuvable.",
        "titreEmpty" => "Le titre du jeu ne peut pas être vide.",
        "imageEmpty" => "L'URL de l'image du jeu ne peut pas être vide.",
        "MaxTitre" => "Le titre du jeu ne doit pas dépasser 50 caractères.",
        "maxImage" => "L'URL de l'image du jeu ne doit pas dépasser 255 caractères.",
        "GameExists" => "Un jeu porte déjà ce titre.",
        "NoFieldsToUpdate" => "Au moins un champ doit être renseigné pour effectuer la modification.",
        "GameNotExists" => "Le jeu demandé est introuvable.",
        "GameTitleExists" => "Un autre jeu porte déjà ce titre.",
        "IsUsedByTournois" => "Impossible de supprimer ce jeu, car il est associé à un ou plusieurs tournois.",
        _ => "Une erreur inattendue est survenue."
    };
}
