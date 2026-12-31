using Aux_Claviers_Citoyens.Api.Data;
using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Models.Entities;
using Aux_Claviers_Citoyens.Api.Results;
using Microsoft.EntityFrameworkCore;

namespace Aux_Claviers_Citoyens.Api.Models;

public class RoundModel(AppDbContext context, TournoiModel tournois)
{
    // Lists the rounds of an existing tournament in round-number order.
    public async Task<OperationResult<List<RoundResponseDto>>> GetRoundsByTournoiAsync(string idTournoi)
    {
        if (!Guid.TryParse(idTournoi, out _))
            return new() { ErrorCode = "InvalidTournamentId" };
        if (!await context.Tournoi.AnyAsync(t => t.Id_tournoi == idTournoi))
            return new() { ErrorCode = "TournoiNotFound" };

        return new() { IsSuccess = true, Data = await ListRoundsAsync(idTournoi) };
    }

    // Retrieves a round only if it belongs to the requested tournament.
    public async Task<OperationResult<RoundResponseDto>> GetRoundByIdAsync(string idTournoi, int idRound)
    {
        if (!Guid.TryParse(idTournoi, out _))
            return new() { ErrorCode = "InvalidTournamentId" };
        if (idRound <= 0)
            return new() { ErrorCode = "InvalidRoundId" };
        if (!await context.Tournoi.AnyAsync(t => t.Id_tournoi == idTournoi))
            return new() { ErrorCode = "TournoiNotFound" };

        var round = await FindEntityAsync(idTournoi, idRound);
        if (round == null)
            return new() { ErrorCode = "RoundNotFound" };

        return new() { IsSuccess = true, Data = await BuildResponseAsync(round) };
    }

    // Creates the rounds together after validating all requested numbers.
    public async Task<OperationResult<TournoiDetailsDto>> CreateRoundsAsync(string idTournoi, List<CreateRoundDto> request)
    {
        if (!Guid.TryParse(idTournoi, out _))
            return new() { ErrorCode = "InvalidTournamentId" };
        if (request == null || request.Count == 0)
            return new() { ErrorCode = "EmptyRoundsList" };

        var tournoi = (await tournois.GetTournoiByIdAsync(idTournoi)).Data;
        if (tournoi == null)
            return new() { ErrorCode = "TournoiNotFound" };
        if (request.Any(r => r == null || r.numero_round <= 0))
            return new() { ErrorCode = "InvalidRoundNumber" };

        var numeros = request.Select(r => r.numero_round).ToList();
        if (numeros.Distinct().Count() != numeros.Count)
            return new() { ErrorCode = "DuplicateRoundNumber" };
        if (await context.Round.AnyAsync(r => r.Id_tournoi == idTournoi && numeros.Contains(r.numero_round)))
            return new() { ErrorCode = "RoundNumberAlreadyExists" };

        foreach (var numero in numeros)
            context.Round.Add(new Round { Id_tournoi = idTournoi, numero_round = numero });

        await context.SaveChangesAsync();
        return new() { IsSuccess = true, Data = await BuildTournoiDetailsAsync(tournoi) };
    }

    // Deletes a round only when it contains no matches.
    public async Task<OperationResult<TournoiDetailsDto>> DeleteRoundAsync(string idTournoi, int idRound)
    {
        if (!Guid.TryParse(idTournoi, out _))
            return new() { ErrorCode = "InvalidTournamentId" };
        if (idRound <= 0)
            return new() { ErrorCode = "InvalidRoundId" };

        var tournoi = (await tournois.GetTournoiByIdAsync(idTournoi)).Data;
        if (tournoi == null)
            return new() { ErrorCode = "TournoiNotFound" };

        var round = await FindEntityAsync(idTournoi, idRound);
        if (round == null)
            return new() { ErrorCode = "RoundNotFound" };
        if (await context.Matchs.AnyAsync(m => m.Id == idRound))
            return new() { ErrorCode = "RoundUsedByMatchs" };

        context.Round.Remove(round);
        await context.SaveChangesAsync();
        return new() { IsSuccess = true, Data = await BuildTournoiDetailsAsync(tournoi) };
    }

    internal Task<Round?> FindEntityAsync(string idTournoi, int idRound) =>
        context.Round.FirstOrDefaultAsync(r => r.Id_tournoi == idTournoi && r.id == idRound);

    // Adds the associated match IDs to the round response.
    internal async Task<RoundResponseDto> BuildResponseAsync(Round round) => new()
    {
        id = round.id,
        Id_tournoi = round.Id_tournoi,
        numero_round = round.numero_round,
        matchs = await context.Matchs.Where(m => m.Id == round.id).Select(m => m.Id_match).ToListAsync()
    };

    private async Task<List<RoundResponseDto>> ListRoundsAsync(string idTournoi)
    {
        var rounds = await context.Round.Where(r => r.Id_tournoi == idTournoi).OrderBy(r => r.numero_round).ToListAsync();
        var result = new List<RoundResponseDto>();
        foreach (var round in rounds)
            result.Add(await BuildResponseAsync(round));
        return result;
    }

    private async Task<TournoiDetailsDto> BuildTournoiDetailsAsync(TournoiResponseDto tournoi) => new()
    {
        Id_tournoi = tournoi.Id_tournoi,
        nom_tournoi = tournoi.nom_tournoi,
        status_tournoi = tournoi.status_tournoi,
        date_debut = tournoi.date_debut,
        date_fin = tournoi.date_fin,
        nombre_equipes_max = tournoi.nombre_equipes_max,
        Id_jeu = tournoi.Id_jeu,
        titre_jeu = tournoi.titre_jeu,
        rounds = await ListRoundsAsync(tournoi.Id_tournoi!)
    };

    public static string ErrorMessage(string? code) => code switch
    {
        "InvalidTournamentId" => "L'identifiant du tournoi est invalide.",
        "TournoiNotFound" => "Le tournoi demandé est introuvable.",
        "InvalidRoundId" => "L'identifiant du round est invalide.",
        "RoundNotFound" => "Le round demandé est introuvable dans ce tournoi.",
        "EmptyRoundsList" => "La liste des rounds ne peut pas être vide.",
        "InvalidRoundNumber" => "Le numéro de chaque round doit être supérieur à zéro.",
        "DuplicateRoundNumber" => "La liste contient des numéros de round en double.",
        "RoundNumberAlreadyExists" => "Au moins un round porte déjà l'un de ces numéros dans ce tournoi.",
        "RoundUsedByMatchs" => "Impossible de supprimer ce round, car il contient un ou plusieurs matchs.",
        _ => "Une erreur inattendue est survenue."
    };
}
