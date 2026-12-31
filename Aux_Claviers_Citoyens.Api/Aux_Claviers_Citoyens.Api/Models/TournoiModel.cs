using Aux_Claviers_Citoyens.Api.Data;
using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Enums;
using Aux_Claviers_Citoyens.Api.Models.Entities;
using Aux_Claviers_Citoyens.Api.Results;
using Microsoft.EntityFrameworkCore;

namespace Aux_Claviers_Citoyens.Api.Models;

public class TournoiModel(AppDbContext context)
{
    // Lists tournaments with the title of each associated game.
    public async Task<OperationResult<List<TournoiResponseDto>>> GetAllTournoisAsync()
    {
        return new() { IsSuccess = true, Data = await QueryTournois().ToListAsync() };
    }

    // Finds a tournament with its game and current status.
    public async Task<OperationResult<TournoiResponseDto>> GetTournoiByIdAsync(string idTournoi)
    {
        if (!Guid.TryParse(idTournoi, out _))
            return new() { ErrorCode = "InvalidTournamentId" };

        var tournoi = await QueryTournois().FirstOrDefaultAsync(t => t.Id_tournoi == idTournoi);
        return tournoi == null ? new() { ErrorCode = "TournoiNotFound" } : new() { IsSuccess = true, Data = tournoi };
    }

    // Creates a planned tournament with a capacity of two teams or more.
    public async Task<OperationResult<TournoiResponseDto>> CreateTournoiAsync(CreateTournoiDto request)
    {
        if (string.IsNullOrWhiteSpace(request.nom_tournoi) || string.IsNullOrWhiteSpace(request.Id_jeu))
            return new() { ErrorCode = "EmptyFields" };
        if (request.nom_tournoi.Length > 50)
            return new() { ErrorCode = "TournamentNameTooLong" };
        if (request.nombre_equipes < 2)
            return new() { ErrorCode = "NumberEquipeLessThan2" };
        if (!Guid.TryParse(request.Id_jeu, out _))
            return new() { ErrorCode = "InvalidGameId" };

        var jeu = await context.Jeu.AsNoTracking().FirstOrDefaultAsync(j => j.Id_jeu == request.Id_jeu);
        if (jeu == null)
            return new() { ErrorCode = "GameDoesn'tExist" };
        if (string.IsNullOrWhiteSpace(jeu.titre_jeu))
            return new() { ErrorCode = "GameNameNotFound" };

        var tournoi = new Tournoi
        {
            Id_tournoi = Guid.NewGuid().ToString(),
            nom_tournoi = request.nom_tournoi,
            Id_jeu = request.Id_jeu,
            nombre_equipes_max = request.nombre_equipes,
            status_tournoi = StatutTournoi.Planifie
        };
        context.Tournoi.Add(tournoi);
        await context.SaveChangesAsync();
        return new() { IsSuccess = true, Data = ToResponse(tournoi, jeu.titre_jeu) };
    }

    // Updates the supplied fields and records dates when the status advances.
    public async Task<OperationResult<TournoiResponseDto>> UpdateTournoiAsync(string idTournoi, UpdateTournoiDto request)
    {
        if (!Guid.TryParse(idTournoi, out _))
            return new() { ErrorCode = "InvalidTournamentId" };
        if (request.nom_tournoi == null && request.Id_jeu == null && request.status_tournoi == null)
            return new() { ErrorCode = "NoFieldsToUpdate" };

        var tournoi = await FindEntityAsync(idTournoi);
        if (tournoi == null)
            return new() { ErrorCode = "TournoiNotFound" };
        if (request.nom_tournoi?.Length > 50)
            return new() { ErrorCode = "TournamentNameTooLong" };
        if (request.nom_tournoi != null && string.IsNullOrWhiteSpace(request.nom_tournoi))
            return new() { ErrorCode = "InvalidTournamentName" };

        var idJeu = request.Id_jeu ?? tournoi.Id_jeu;
        if (string.IsNullOrWhiteSpace(idJeu))
            return new() { ErrorCode = "InvalidGameId" };

        var jeu = await context.Jeu.AsNoTracking().FirstOrDefaultAsync(j => j.Id_jeu == idJeu);
        if (jeu == null)
            return new() { ErrorCode = "GameNotFound" };
        if (string.IsNullOrWhiteSpace(jeu.titre_jeu))
            return new() { ErrorCode = "GameNameNotFound" };

        if (request.status_tournoi is { } statut)
        {
            if (!Enum.IsDefined(statut))
                return new() { ErrorCode = "InvalidTournamentStatus" };

            // An unchanged status or the next lifecycle step is allowed.
            if (statut != tournoi.status_tournoi)
            {
                if (tournoi.status_tournoi == StatutTournoi.Planifie && statut == StatutTournoi.EnCours)
                    tournoi.date_debut = DateTime.UtcNow;
                else if (tournoi.status_tournoi == StatutTournoi.EnCours && statut == StatutTournoi.Termine)
                    tournoi.date_fin = DateTime.UtcNow;
                else
                    return new() { ErrorCode = "InvalidStatusTransition" };

                tournoi.status_tournoi = statut;
            }
        }

        tournoi.nom_tournoi = request.nom_tournoi ?? tournoi.nom_tournoi;
        tournoi.Id_jeu = idJeu;
        await context.SaveChangesAsync();
        return new() { IsSuccess = true, Data = ToResponse(tournoi, jeu.titre_jeu) };
    }

    // Deletes the tournament and its dependent records in a single transaction.
    public async Task<OperationResult<string>> DeleteTournoiAsync(string idTournoi)
    {
        if (!Guid.TryParse(idTournoi, out _))
            return new() { ErrorCode = "InvalidTournamentId" };

        var tournoi = await FindEntityAsync(idTournoi);
        if (tournoi == null)
            return new() { ErrorCode = "TournoiNotFound" };

        await using var transaction = await context.Database.BeginTransactionAsync();
        var equipes = await context.Equipe.Where(e => e.Id_tournoi == idTournoi).ToListAsync();
        var rounds = await context.Round.Where(r => r.Id_tournoi == idTournoi).ToListAsync();
        var idsEquipes = equipes.Select(e => e.Id_equipe).ToList();
        var idsRounds = rounds.Select(r => r.id).ToList();
        var matchs = await context.Matchs.Where(m => idsRounds.Contains(m.Id)).ToListAsync();
        var idsMatchs = matchs.Select(m => m.Id_match).ToList();

        // Remove memberships and scores before their referenced teams or matches.
        var participations = await context.Participer
            .Where(p => idsMatchs.Contains(p.Id_match) || idsEquipes.Contains(p.Id_equipe)).ToListAsync();
        var appartenances = await context.l_appartenance
            .Where(a => idsEquipes.Contains(a.Id_equipe)).ToListAsync();

        context.Participer.RemoveRange(participations);
        context.l_appartenance.RemoveRange(appartenances);
        await context.SaveChangesAsync();

        context.Matchs.RemoveRange(matchs);
        await context.SaveChangesAsync();

        context.Round.RemoveRange(rounds);
        context.Equipe.RemoveRange(equipes);
        await context.SaveChangesAsync();

        context.Tournoi.Remove(tournoi);
        await context.SaveChangesAsync();
        await transaction.CommitAsync();
        return new() { IsSuccess = true, Data = "Tournament deleted successfully" };
    }

    internal Task<Tournoi?> FindEntityAsync(string idTournoi) =>
        context.Tournoi.FirstOrDefaultAsync(t => t.Id_tournoi == idTournoi);

    // Projects only the fields needed by public tournament listings and details.
    private IQueryable<TournoiResponseDto> QueryTournois() =>
        from tournoi in context.Tournoi
        join jeu in context.Jeu on tournoi.Id_jeu equals jeu.Id_jeu
        select new TournoiResponseDto
        {
            Id_tournoi = tournoi.Id_tournoi,
            nom_tournoi = tournoi.nom_tournoi,
            Id_jeu = tournoi.Id_jeu,
            titre_jeu = jeu.titre_jeu,
            nombre_equipes_max = tournoi.nombre_equipes_max,
            status_tournoi = tournoi.status_tournoi,
            date_debut = tournoi.date_debut,
            date_fin = tournoi.date_fin
        };

    private static TournoiResponseDto ToResponse(Tournoi tournoi, string titreJeu) => new()
    {
        Id_tournoi = tournoi.Id_tournoi,
        nom_tournoi = tournoi.nom_tournoi,
        Id_jeu = tournoi.Id_jeu,
        titre_jeu = titreJeu,
        nombre_equipes_max = tournoi.nombre_equipes_max,
        status_tournoi = tournoi.status_tournoi,
        date_debut = tournoi.date_debut,
        date_fin = tournoi.date_fin
    };

    public static string ErrorMessage(string? code) => code switch
    {
        "EmptyFields" => "Le nom du tournoi et l'identifiant du jeu sont obligatoires.",
        "TournamentNameTooLong" => "Le nom du tournoi ne doit pas dépasser 50 caractères.",
        "InvalidGameId" => "L'identifiant du jeu est invalide.",
        "GameDoesn'tExist" => "Le jeu demandé est introuvable.",
        "NumberEquipeLessThan2" => "Le tournoi doit autoriser au moins deux équipes.",
        "InvalidTournamentId" => "L'identifiant du tournoi est invalide.",
        "NoFieldsToUpdate" => "Au moins un champ doit être renseigné pour effectuer la modification.",
        "TournoiNotFound" => "Le tournoi demandé est introuvable.",
        "InvalidTournamentName" => "Le nom du tournoi ne peut pas être vide.",
        "GameNotFound" => "Le jeu demandé est introuvable.",
        "InvalidTournamentStatus" => "Le statut du tournoi est invalide.",
        "InvalidStatusTransition" => "Ce changement de statut du tournoi est interdit.",
        _ => "Une erreur inattendue est survenue."
    };
}
