using Aux_Claviers_Citoyens.Api.Interface;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Authorization;
using Aux_Claviers_Citoyens.Api.DTOs;

namespace Aux_Claviers_Citoyens.Api.Controllers 
{
    [ApiController]
    [Route("api/tournois/{idTournoi}/matchs")]
    public class MatchController : ControllerBase
    {
        
        private readonly IMatchService _matchService;
        public MatchController(IMatchService matchService)
        {
            _matchService = matchService;
        }

        [HttpGet]
        public async Task<IActionResult> GetMatchsByTournoiAsync(string idTournoi)
        {
            var matchs = await _matchService.GetMatchsByTournoiAsync(idTournoi);
            if(!matchs.IsSuccess)
            {
                if(matchs.ErrorCode == "InvalidTournamentId")
                {
                    return BadRequest("L'identifiant du tournoi est invalide.");
                }
                if(matchs.ErrorCode == "TournoiNotFound")
                {
                    return NotFound("Le tournoi demandé est introuvable.");
                }
                return StatusCode(500,"Une erreur inattendue est survenue lors de la récupération des matchs.");
            }
            return Ok(matchs.Data);
        }

        [HttpGet("{idMatch}")]
        public async Task<IActionResult> GetMatchByIdAsync(string idTournoi, int idMatch)
        {
            var match = await _matchService.GetMatchByIdAsync(idTournoi, idMatch);
            if(!match.IsSuccess)
            {
                if(match.ErrorCode == "InvalidTournamentId")
                {
                    return BadRequest("L'identifiant du tournoi est invalide.");
                }
                if(match.ErrorCode == "InvalidMatchId")
                {
                    return BadRequest("L'identifiant du match est invalide.");
                }
                if(match.ErrorCode == "TournoiNotFound")
                {
                    return NotFound("Le tournoi demandé est introuvable.");
                }
                if(match.ErrorCode == "MatchNotFound")
                {
                    return NotFound("Le match demandé est introuvable dans ce tournoi.");
                }
                return StatusCode(500,"Une erreur inattendue est survenue lors de la récupération du match.");
            }
            return Ok(match.Data);
        }

        [Authorize(Roles = "Administrateur")]
        [HttpPost("/api/tournois/{idTournoi}/rounds/{idRound}/matchs")]
        public async Task<IActionResult> CreateMatchAsync(string idTournoi, int idRound, CreateMatchDto request)
        {
            var matchCreate = await _matchService.CreateMatchAsync(idTournoi, idRound, request);
            if(!matchCreate.IsSuccess)
            {
                if(matchCreate.ErrorCode == "InvalidTournamentId")
                {
                    return BadRequest("L'identifiant du tournoi est invalide.");
                }
                if(matchCreate.ErrorCode == "InvalidRoundId")
                {
                    return BadRequest("L'identifiant du round est invalide.");
                }
                if(matchCreate.ErrorCode == "InvalidMatchNumber")
                {
                    return BadRequest("Le numéro du match doit être supérieur à zéro.");
                }
                if(matchCreate.ErrorCode == "InvalidEquipeCount")
                {
                    return BadRequest("Un match doit opposer exactement deux équipes.");
                }
                if(matchCreate.ErrorCode == "InvalidEquipeId")
                {
                    return BadRequest("L'identifiant d'une équipe est invalide.");
                }
                if(matchCreate.ErrorCode == "DuplicateEquipe")
                {
                    return BadRequest("Les deux équipes doivent être différentes.");
                }
                if(matchCreate.ErrorCode == "EmptyMatchsList")
                {
                    return BadRequest("La liste des matchs ne peut pas être vide.");
                }
                if(matchCreate.ErrorCode == "DuplicateMatchNumber")
                {
                    return BadRequest("La liste contient des numéros de match en double.");
                }
                if(matchCreate.ErrorCode == "TournoiNotFound")
                {
                    return NotFound("Le tournoi demandé est introuvable.");
                }
                if(matchCreate.ErrorCode == "RoundNotFound")
                {
                    return NotFound("Le round demandé est introuvable dans ce tournoi.");
                }
                if(matchCreate.ErrorCode == "MatchNumberAlreadyExists")
                {
                    return Conflict("Un match porte déjà ce numéro dans ce round.");
                }
                if(matchCreate.ErrorCode == "EquipeNotFound")
                {
                    return NotFound("Au moins une des équipes demandées est introuvable dans ce tournoi.");
                }
                return StatusCode(500,"Une erreur inattendue est survenue lors de la création du match.");
            }
            return Ok(matchCreate.Data);
        }

        [Authorize(Roles = "Administrateur")]
        [HttpPost("/api/tournois/{idTournoi}/rounds/{idRound}/matchs/batch")]
        public async Task<IActionResult> CreateMatchsAsync(string idTournoi, int idRound, List<CreateMatchDto> request)
        {
            var createMatch = await _matchService.CreateMatchsAsync(idTournoi, idRound, request);
            if(!createMatch.IsSuccess)
            {
                if(createMatch.ErrorCode == "InvalidTournamentId")
                {
                    return BadRequest("L'identifiant du tournoi est invalide.");
                }
                if(createMatch.ErrorCode == "InvalidRoundId")
                {
                    return BadRequest("L'identifiant du round est invalide.");
                }
                if(createMatch.ErrorCode == "InvalidMatchNumber")
                {
                    return BadRequest("Chaque match doit être renseigné avec un numéro supérieur à zéro.");
                }
                if(createMatch.ErrorCode == "InvalidEquipeCount")
                {
                    return BadRequest("Un match doit opposer exactement deux équipes.");
                }
                if(createMatch.ErrorCode == "InvalidEquipeId")
                {
                    return BadRequest("L'identifiant d'une équipe est invalide.");
                }
                if(createMatch.ErrorCode == "DuplicateEquipe")
                {
                    return BadRequest("Les deux équipes doivent être différentes.");
                }
                if(createMatch.ErrorCode == "TournoiNotFound")
                {
                    return NotFound("Le tournoi demandé est introuvable.");
                }
                if(createMatch.ErrorCode == "RoundNotFound")
                {
                    return NotFound("Le round demandé est introuvable dans ce tournoi.");
                }
                if(createMatch.ErrorCode == "MatchNumberAlreadyExists")
                {
                    return Conflict("Un match porte déjà ce numéro dans ce round.");
                }
                if(createMatch.ErrorCode == "EquipeNotFound")
                {
                    return NotFound("Au moins une des équipes demandées est introuvable dans ce tournoi.");
                }
                if(createMatch.ErrorCode == "EmptyMatchsList")
                {
                    return BadRequest("La liste des matchs ne peut pas être vide.");
                }
                if(createMatch.ErrorCode == "DuplicateMatchNumber")
                {
                    return BadRequest("La liste contient des numéros de match en double.");
                }

                return StatusCode(500,"Une erreur inattendue est survenue lors de la création des matchs.");
            }
            return Ok(createMatch.Data);
        }

        [Authorize(Roles = "Administrateur")]
        [HttpDelete("/api/tournois/{idTournoi}/rounds/{idRound}/matchs/{idMatch}")]
        public async Task<IActionResult> DeleteMatchAsync(string idTournoi, int idRound, int idMatch)
        {
            var matchDelete = await _matchService.DeleteMatchAsync(idTournoi,idRound, idMatch);
            if(!matchDelete.IsSuccess)
            {
                if(matchDelete.ErrorCode == "InvalidTournamentId")
                {
                    return BadRequest("L'identifiant du tournoi est invalide.");
                }
                if(matchDelete.ErrorCode == "InvalidRoundId")
                {
                    return BadRequest("L'identifiant du round est invalide.");
                }
                if(matchDelete.ErrorCode == "InvalidMatchId")
                {
                    return BadRequest("L'identifiant du match est invalide.");
                }
                if(matchDelete.ErrorCode == "TournoiNotFound")
                {
                    return NotFound("Le tournoi demandé est introuvable.");
                }
                if(matchDelete.ErrorCode == "RoundNotFound")
                {
                    return NotFound("Le round demandé est introuvable dans ce tournoi.");
                }
                if(matchDelete.ErrorCode == "MatchNotFound")
                {
                    return NotFound("Le match demandé est introuvable dans ce round.");
                }

                return StatusCode(500,"Une erreur inattendue est survenue lors de la suppression du match.");
            }
            return Ok(matchDelete.Data);
        }

        [Authorize(Roles = "Administrateur")]
        [HttpPatch("{idMatch}/equipes/{idEquipe}/score")]

        public async Task<IActionResult> UpdateScoreAsync(string idTournoi, int idMatch, string idEquipe, UpdateScoreDto request)
        {
            var updateScore = await _matchService.UpdateScoreAsync(idTournoi, idMatch, idEquipe, request);

            if(!updateScore.IsSuccess)
            {
                if(updateScore.ErrorCode == "InvalidTournamentId")
                {
                    return BadRequest("L'identifiant du tournoi est invalide.");
                }
                if(updateScore.ErrorCode == "InvalidMatchId")
                {
                    return BadRequest("L'identifiant du match est invalide.");
                }
                if(updateScore.ErrorCode == "InvalidEquipeId")
                {
                    return BadRequest("L'identifiant de l'équipe est invalide.");
                }
                if(updateScore.ErrorCode == "InvalidScore")
                {
                    return BadRequest("Le score doit être renseigné et supérieur ou égal à zéro.");
                }
                if(updateScore.ErrorCode == "TournoiNotFound")
                {
                    return NotFound("Le tournoi demandé est introuvable.");
                }
                if(updateScore.ErrorCode == "TournamentNotInProgress")
                {
                    return Conflict("Le score ne peut être modifié que lorsque le tournoi est en cours.");
                }
                if(updateScore.ErrorCode == "MatchNotFound")
                {
                    return NotFound("Le match demandé est introuvable dans ce tournoi.");
                }
                if(updateScore.ErrorCode == "EquipeNotInMatch")
                {
                    return NotFound("Cette équipe ne participe pas à ce match.");
                }

                return StatusCode(500,"Une erreur inattendue est survenue lors de la modification du score.");
            }
            return Ok("Le score de l'équipe a été mis à jour avec succès");
        }
    }

}