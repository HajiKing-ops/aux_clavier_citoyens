using Aux_Claviers_Citoyens.Api.Data;
using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Enums;
using Aux_Claviers_Citoyens.Api.Models.Entities;
using Aux_Claviers_Citoyens.Api.Results;
using Microsoft.EntityFrameworkCore;

namespace Aux_Claviers_Citoyens.Api.Models;

public class MatchModel(AppDbContext context, TournoiModel tournois, RoundModel rounds, EquipeModel equipes)
{
    // Lists matches and each team's score within the requested tournament.
    public async Task<OperationResult<List<MatchResponseDto>>> GetMatchsByTournoiAsync(string idTournoi)
    {
        if (!Guid.TryParse(idTournoi, out _))
            return new() { ErrorCode = "InvalidTournamentId" };
        if (!await context.Tournoi.AnyAsync(t => t.Id_tournoi == idTournoi))
            return new() { ErrorCode = "TournoiNotFound" };

        var matchs = await QueryMatchs(idTournoi).ToListAsync();
        var result = new List<MatchResponseDto>();
        foreach (var match in matchs)
            result.Add(await BuildResponseAsync(match));

        return new() { IsSuccess = true, Data = result };
    }

    // Retrieves one match and its scores by tournament and match ID.
    public async Task<OperationResult<MatchResponseDto>> GetMatchByIdAsync(string idTournoi, int idMatch)
    {
        if (!Guid.TryParse(idTournoi, out _))
            return new() { ErrorCode = "InvalidTournamentId" };
        if (idMatch <= 0)
            return new() { ErrorCode = "InvalidMatchId" };
        if (!await context.Tournoi.AnyAsync(t => t.Id_tournoi == idTournoi))
            return new() { ErrorCode = "TournoiNotFound" };

        var match = await QueryMatchs(idTournoi).FirstOrDefaultAsync(m => m.Id_match == idMatch);
        if (match == null)
            return new() { ErrorCode = "MatchNotFound" };

        return new() { IsSuccess = true, Data = await BuildResponseAsync(match) };
    }

    // Uses the same validation and transaction for a single match.
    public Task<OperationResult<RoundResponseDto>> CreateMatchAsync(string idTournoi, int idRound, CreateMatchDto request) =>
        CreateMatchsAsync(idTournoi, idRound, [request]);

    // Validates the whole batch before saving matches and team participation.
    public async Task<OperationResult<RoundResponseDto>> CreateMatchsAsync(string idTournoi, int idRound, List<CreateMatchDto> request)
    {
        if (!Guid.TryParse(idTournoi, out _))
            return new() { ErrorCode = "InvalidTournamentId" };
        if (idRound <= 0)
            return new() { ErrorCode = "InvalidRoundId" };
        if (request == null || request.Count == 0)
            return new() { ErrorCode = "EmptyMatchsList" };
        if (ValidateBatch(request) is { } validationError)
            return new() { ErrorCode = validationError };
        if (!await context.Tournoi.AnyAsync(t => t.Id_tournoi == idTournoi))
            return new() { ErrorCode = "TournoiNotFound" };

        var round = await rounds.FindEntityAsync(idTournoi, idRound);
        if (round == null)
            return new() { ErrorCode = "RoundNotFound" };

        var matchs = new List<(Matchs Match, List<string> IdEquipes)>();
        foreach (var item in request)
        {
            if (await context.Matchs.AnyAsync(m => m.Id == idRound && m.numero_match == item.numeroMatch))
                return new() { ErrorCode = "MatchNumberAlreadyExists" };

            foreach (var idEquipe in item.equipes)
            {
                if (await equipes.FindEntityAsync(idTournoi, idEquipe) == null)
                    return new() { ErrorCode = "EquipeNotFound" };
            }

            var match = new Matchs { Id = idRound, numero_match = item.numeroMatch };
            matchs.Add((match, item.equipes));
        }

        await SaveMatchBatchAsync(matchs);
        return new() { IsSuccess = true, Data = await rounds.BuildResponseAsync(round) };
    }

    // Deletes a match and its scores only from the specified round.
    public async Task<OperationResult<RoundResponseDto>> DeleteMatchAsync(string idTournoi, int idRound, int idMatch)
    {
        if (!Guid.TryParse(idTournoi, out _))
            return new() { ErrorCode = "InvalidTournamentId" };
        if (idRound <= 0)
            return new() { ErrorCode = "InvalidRoundId" };
        if (idMatch <= 0)
            return new() { ErrorCode = "InvalidMatchId" };
        if (!await context.Tournoi.AnyAsync(t => t.Id_tournoi == idTournoi))
            return new() { ErrorCode = "TournoiNotFound" };

        var round = await rounds.FindEntityAsync(idTournoi, idRound);
        if (round == null)
            return new() { ErrorCode = "RoundNotFound" };

        var match = await context.Matchs.FirstOrDefaultAsync(m => m.Id == idRound && m.Id_match == idMatch);
        if (match == null)
            return new() { ErrorCode = "MatchNotFound" };

        var participations = await context.Participer.Where(p => p.Id_match == idMatch).ToListAsync();
        context.Participer.RemoveRange(participations);
        context.Matchs.Remove(match);
        await context.SaveChangesAsync();
        return new() { IsSuccess = true, Data = await rounds.BuildResponseAsync(round) };
    }

    // Updates one participation score while the tournament is in progress.
    public async Task<OperationResult> UpdateScoreAsync(string idTournoi, int idMatch, string idEquipe, UpdateScoreDto request)
    {
        if (!Guid.TryParse(idTournoi, out _))
            return new() { ErrorCode = "InvalidTournamentId" };
        if (idMatch <= 0)
            return new() { ErrorCode = "InvalidMatchId" };
        if (!Guid.TryParse(idEquipe, out _))
            return new() { ErrorCode = "InvalidEquipeId" };
        if (request.score is not int score || score < 0)
            return new() { ErrorCode = "InvalidScore" };

        var tournoi = await tournois.FindEntityAsync(idTournoi);
        if (tournoi == null)
            return new() { ErrorCode = "TournoiNotFound" };
        if (tournoi.status_tournoi != StatutTournoi.EnCours)
            return new() { ErrorCode = "TournamentNotInProgress" };
        if (!await QueryMatchs(idTournoi).AnyAsync(m => m.Id_match == idMatch))
            return new() { ErrorCode = "MatchNotFound" };

        // Both key fields identify the score independently of other matches.
        var participation = await context.Participer
            .FirstOrDefaultAsync(p => p.Id_match == idMatch && p.Id_equipe == idEquipe);
        if (participation == null)
            return new() { ErrorCode = "EquipeNotInMatch" };

        participation.score = score;
        await context.SaveChangesAsync();
        return new() { IsSuccess = true };
    }

    // Checks match numbers and verifies that every match contains two distinct team IDs.
    private static string? ValidateBatch(List<CreateMatchDto> request)
    {
        if (request.Any(m => m == null || m.numeroMatch <= 0))
            return "InvalidMatchNumber";
        if (request.Select(m => m.numeroMatch).Distinct().Count() != request.Count)
            return "DuplicateMatchNumber";
        if (request.Any(m => m.equipes == null || m.equipes.Count != 2))
            return "InvalidEquipeCount";
        if (request.Any(m => m.equipes.Any(id => !Guid.TryParse(id, out _))))
            return "InvalidEquipeId";
        if (request.Any(m => Guid.Parse(m.equipes[0]) == Guid.Parse(m.equipes[1])))
            return "DuplicateEquipe";
        return null;
    }

    // Saves generated match IDs and their participation rows atomically.
    private async Task SaveMatchBatchAsync(List<(Matchs Match, List<string> IdEquipes)> matchs)
    {
        await using var transaction = await context.Database.BeginTransactionAsync();
        context.Matchs.AddRange(matchs.Select(m => m.Match));
        await context.SaveChangesAsync();

        foreach (var item in matchs)
        {
            foreach (var idEquipe in item.IdEquipes)
            {
                context.Participer.Add(new Participer { Id_match = item.Match.Id_match, Id_equipe = idEquipe, score = 0 });
            }
        }

        await context.SaveChangesAsync();
        await transaction.CommitAsync();
    }

    private IQueryable<Matchs> QueryMatchs(string idTournoi) =>
        from round in context.Round
        join match in context.Matchs on round.id equals match.Id
        where round.Id_tournoi == idTournoi
        select match;

    private async Task<MatchResponseDto> BuildResponseAsync(Matchs match) => new()
    {
        idMatch = match.Id_match,
        numeroMatch = match.numero_match,
        idRound = match.Id,
        equipes = await context.Participer.Where(p => p.Id_match == match.Id_match)
            .Select(p => new MatchEquipeDto { idEquipe = p.Id_equipe, score = p.score }).ToListAsync()
    };

    public static string ErrorMessage(string? code) => code switch
    {
        "InvalidTournamentId" => "L'identifiant du tournoi est invalide.",
        "TournoiNotFound" => "Le tournoi demandé est introuvable.",
        "InvalidMatchId" => "L'identifiant du match est invalide.",
        "MatchNotFound" => "Le match demandé est introuvable dans ce tournoi.",
        "InvalidRoundId" => "L'identifiant du round est invalide.",
        "InvalidMatchNumber" => "Le numéro du match doit être supérieur à zéro.",
        "InvalidEquipeCount" => "Un match doit opposer exactement deux équipes.",
        "InvalidEquipeId" => "L'identifiant d'une équipe est invalide.",
        "DuplicateEquipe" => "Les deux équipes doivent être différentes.",
        "EmptyMatchsList" => "La liste des matchs ne peut pas être vide.",
        "DuplicateMatchNumber" => "La liste contient des numéros de match en double.",
        "RoundNotFound" => "Le round demandé est introuvable dans ce tournoi.",
        "MatchNumberAlreadyExists" => "Un match porte déjà ce numéro dans ce round.",
        "EquipeNotFound" => "Au moins une des équipes demandées est introuvable dans ce tournoi.",
        "InvalidScore" => "Le score doit être renseigné et supérieur ou égal à zéro.",
        "TournamentNotInProgress" => "Le score ne peut être modifié que lorsque le tournoi est en cours.",
        "EquipeNotInMatch" => "Cette équipe ne participe pas à ce match.",
        _ => "Une erreur inattendue est survenue."
    };
}
