using Aux_Claviers_Citoyens.Api.Data;
using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Enums;
using Aux_Claviers_Citoyens.Api.Models.Entities;
using Aux_Claviers_Citoyens.Api.Results;
using Microsoft.EntityFrameworkCore;

namespace Aux_Claviers_Citoyens.Api.Models;

public class EquipeModel(AppDbContext context, TournoiModel tournois)
{
    // Lists teams registered for an existing tournament.
    public async Task<OperationResult<List<EquipeResponseDto>>> GetEquipesByTournoiAsync(string idTournoi)
    {
        if (!Guid.TryParse(idTournoi, out _))
            return new() { ErrorCode = "InvalidTournamentId" };
        if (!await context.Tournoi.AnyAsync(t => t.Id_tournoi == idTournoi))
            return new() { ErrorCode = "TournoiNotFound" };

        var equipes = await context.Equipe.AsNoTracking().Where(e => e.Id_tournoi == idTournoi).ToListAsync();
        return new() { IsSuccess = true, Data = equipes.Select(ToResponse).ToList() };
    }

    // Retrieves a team and its roster within the requested tournament.
    public async Task<OperationResult<EquipeDetailsDto>> GetEquipeByIdAsync(string idTournoi, string idEquipe)
    {
        if (ValidateIds(idTournoi, idEquipe) is { } error)
            return new() { ErrorCode = error };
        var result = await FindEquipeAsync(idTournoi, idEquipe);
        if (!result.IsSuccess)
            return new() { ErrorCode = result.ErrorCode };

        return new() { IsSuccess = true, Data = await BuildEquipeDetailsAsync(result.Data!) };
    }

    // Registers a team while registration is open and capacity remains available.
    public async Task<OperationResult<EquipeResponseDto>> CreateEquipeAsync(string idTournoi, CreateEquipeDto request)
    {
        if (!Guid.TryParse(idTournoi, out _))
            return new() { ErrorCode = "InvalidTournamentId" };
        if (ValidateName(request.nom_equipe) is { } error)
            return new() { ErrorCode = error };
        if (string.IsNullOrWhiteSpace(request.url_image_equipe))
            return new() { ErrorCode = "EmptyImage" };
        if (request.url_image_equipe.Length > 256)
            return new() { ErrorCode = "ImageTooLong" };

        var tournoi = await tournois.FindEntityAsync(idTournoi);
        if (tournoi == null)
            return new() { ErrorCode = "TournoiNotFound" };
        if (tournoi.status_tournoi != StatutTournoi.Planifie)
            return new() { ErrorCode = "TournamentRegistrationClosed" };

        var equipes = context.Equipe.Where(e => e.Id_tournoi == idTournoi);
        if (await equipes.AnyAsync(e => e.nom_equipe == request.nom_equipe))
            return new() { ErrorCode = "EquipeNameExists" };
        if (await equipes.CountAsync() >= tournoi.nombre_equipes_max)
            return new() { ErrorCode = "TournamentCapacityReached" };

        var equipe = new Equipe
        {
            Id_equipe = Guid.NewGuid().ToString(),
            nom_equipe = request.nom_equipe,
            url_image_equipe = request.url_image_equipe,
            Id_tournoi = idTournoi
        };
        context.Equipe.Add(equipe);
        await context.SaveChangesAsync();
        return new() { IsSuccess = true, Data = ToResponse(equipe) };
    }

    // Renames a team while keeping names unique within the tournament.
    public async Task<OperationResult<EquipeResponseDto>> UpdateEquipeAsync(string idTournoi, string idEquipe, UpdateEquipeDto request)
    {
        if (ValidateIds(idTournoi, idEquipe) is { } idError)
            return new() { ErrorCode = idError };
        if (request.nom_equipe == null)
            return new() { ErrorCode = "NoFieldsToUpdate" };
        if (ValidateName(request.nom_equipe) is { } nameError)
            return new() { ErrorCode = nameError };

        var result = await FindEquipeAsync(idTournoi, idEquipe);
        if (!result.IsSuccess)
            return new() { ErrorCode = result.ErrorCode };
        if (await context.Equipe.AnyAsync(e => e.Id_tournoi == idTournoi && e.Id_equipe != idEquipe && e.nom_equipe == request.nom_equipe))
            return new() { ErrorCode = "EquipeNameExists" };

        var equipe = result.Data!;
        equipe.nom_equipe = request.nom_equipe;
        await context.SaveChangesAsync();
        return new() { IsSuccess = true, Data = ToResponse(equipe) };
    }

    // Removes an unused team and its roster links in one save.
    public async Task<OperationResult> DeleteEquipeAsync(string idTournoi, string idEquipe)
    {
        if (ValidateIds(idTournoi, idEquipe) is { } error)
            return new() { ErrorCode = error };
        var result = await FindEquipeAsync(idTournoi, idEquipe);
        if (!result.IsSuccess)
            return new() { ErrorCode = result.ErrorCode };
        if (await context.Participer.AnyAsync(p => p.Id_equipe == idEquipe))
            return new() { ErrorCode = "EquipeUsedByMatchs" };

        var appartenances = await context.l_appartenance.Where(a => a.Id_equipe == idEquipe).ToListAsync();
        context.l_appartenance.RemoveRange(appartenances);
        context.Equipe.Remove(result.Data!);
        await context.SaveChangesAsync();
        return new() { IsSuccess = true };
    }

    // Adds a player only if the player has no team in this tournament.
    public async Task<OperationResult<EquipeDetailsDto>> AddJoueurToEquipeAsync(string idTournoi, string idEquipe, int idJoueur)
    {
        var result = await FindEquipeForMembershipAsync(idTournoi, idEquipe, idJoueur);
        if (!result.IsSuccess)
            return new() { ErrorCode = result.ErrorCode };

        var inscriptions = from appartenance in context.l_appartenance
                           join equipe in context.Equipe on appartenance.Id_equipe equals equipe.Id_equipe
                           where appartenance.Id_joueurs == idJoueur && equipe.Id_tournoi == idTournoi
                           select appartenance;
        if (await inscriptions.AnyAsync())
            return new() { ErrorCode = "JoueurAlreadyRegisteredInTournoi" };

        context.l_appartenance.Add(new l_appartenance { Id_equipe = idEquipe, Id_joueurs = idJoueur });
        await context.SaveChangesAsync();
        return new() { IsSuccess = true, Data = await BuildEquipeDetailsAsync(result.Data!) };
    }

    // Removes the requested player's link to the team.
    public async Task<OperationResult<EquipeDetailsDto>> RemoveJoueurFromEquipeAsync(string idTournoi, string idEquipe, int idJoueur)
    {
        var result = await FindEquipeForMembershipAsync(idTournoi, idEquipe, idJoueur);
        if (!result.IsSuccess)
            return new() { ErrorCode = result.ErrorCode };

        var appartenance = await context.l_appartenance
            .FirstOrDefaultAsync(a => a.Id_equipe == idEquipe && a.Id_joueurs == idJoueur);
        if (appartenance == null)
            return new() { ErrorCode = "JoueurNotInEquipe" };

        context.l_appartenance.Remove(appartenance);
        await context.SaveChangesAsync();
        return new() { IsSuccess = true, Data = await BuildEquipeDetailsAsync(result.Data!) };
    }

    internal Task<Equipe?> FindEntityAsync(string idTournoi, string idEquipe) =>
        context.Equipe.FirstOrDefaultAsync(e => e.Id_tournoi == idTournoi && e.Id_equipe == idEquipe);

    private async Task<OperationResult<Equipe>> FindEquipeAsync(string idTournoi, string idEquipe)
    {
        if (!await context.Tournoi.AnyAsync(t => t.Id_tournoi == idTournoi))
            return new() { ErrorCode = "TournoiNotFound" };

        var equipe = await FindEntityAsync(idTournoi, idEquipe);
        return equipe == null ? new() { ErrorCode = "EquipeNotFound" } : new() { IsSuccess = true, Data = equipe };
    }

    private async Task<OperationResult<Equipe>> FindEquipeForMembershipAsync(string idTournoi, string idEquipe, int idJoueur)
    {
        if (ValidateIds(idTournoi, idEquipe) is { } error)
            return new() { ErrorCode = error };
        if (idJoueur <= 0)
            return new() { ErrorCode = "InvalidJoueurId" };

        var result = await FindEquipeAsync(idTournoi, idEquipe);
        if (!result.IsSuccess)
            return result;
        if (!await context.Joueurs.AnyAsync(j => j.Id_joueurs == idJoueur))
            return new() { ErrorCode = "JoueurNotFound" };
        return result;
    }

    // Joins membership links to players to build a team roster.
    private async Task<EquipeDetailsDto> BuildEquipeDetailsAsync(Equipe equipe)
    {
        var joueurs = await (from appartenance in context.l_appartenance
                             join joueur in context.Joueurs on appartenance.Id_joueurs equals joueur.Id_joueurs
                             where appartenance.Id_equipe == equipe.Id_equipe
                             select joueur).ToListAsync();
        return new EquipeDetailsDto
        {
            Id_equipe = equipe.Id_equipe,
            Id_tournoi = equipe.Id_tournoi,
            nom_equipe = equipe.nom_equipe,
            url_image_equipe = equipe.url_image_equipe,
            point_equipe = equipe.point_equipe,
            joueurs = joueurs.Select(JoueurModel.ToResponse).ToList()
        };
    }

    private static string? ValidateIds(string idTournoi, string idEquipe)
    {
        if (!Guid.TryParse(idTournoi, out _))
            return "InvalidTournamentId";
        return Guid.TryParse(idEquipe, out _) ? null : "InvalidEquipeId";
    }

    private static string? ValidateName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return "EmptyEquipeName";
        return name.Length > 50 ? "EquipeNameTooLong" : null;
    }

    private static EquipeResponseDto ToResponse(Equipe equipe) => new()
    {
        Id_equipe = equipe.Id_equipe,
        Id_tournoi = equipe.Id_tournoi,
        nom_equipe = equipe.nom_equipe,
        url_image_equipe = equipe.url_image_equipe,
        point_equipe = equipe.point_equipe
    };

    public static string ErrorMessage(string? code) => code switch
    {
        "InvalidTournamentId" => "L'identifiant du tournoi est invalide.",
        "TournoiNotFound" => "Le tournoi demandé est introuvable.",
        "InvalidEquipeId" => "L'identifiant de l'équipe est invalide.",
        "EquipeNotFound" => "L'équipe demandée est introuvable dans ce tournoi.",
        "EmptyEquipeName" => "Le nom de l'équipe ne peut pas être vide.",
        "EquipeNameTooLong" => "Le nom de l'équipe ne doit pas dépasser 50 caractères.",
        "EmptyImage" => "L'URL de l'image ne peut pas être vide.",
        "ImageTooLong" => "L'URL de l'image ne doit pas dépasser 256 caractères.",
        "TournamentRegistrationClosed" => "Les inscriptions à ce tournoi sont fermées.",
        "EquipeNameExists" => "Une équipe porte déjà ce nom dans ce tournoi.",
        "TournamentCapacityReached" => "Le nombre maximal d'équipes autorisées dans ce tournoi est atteint.",
        "NoFieldsToUpdate" => "Le nouveau nom de l'équipe doit être renseigné.",
        "EquipeUsedByMatchs" => "Impossible de supprimer cette équipe, car elle est associée à un ou plusieurs matchs.",
        "InvalidJoueurId" => "L'identifiant du joueur est invalide.",
        "JoueurNotFound" => "Le joueur demandé est introuvable.",
        "JoueurAlreadyRegisteredInTournoi" => "Ce joueur appartient déjà à une équipe dans ce tournoi.",
        "JoueurNotInEquipe" => "Ce joueur n'appartient pas à cette équipe.",
        _ => "Une erreur inattendue est survenue."
    };
}
