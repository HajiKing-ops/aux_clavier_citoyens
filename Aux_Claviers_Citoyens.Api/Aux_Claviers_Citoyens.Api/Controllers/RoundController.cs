using Aux_Claviers_Citoyens.Api.Interface;
using Aux_Claviers_Citoyens.Api.DTOs;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Authorization;

namespace Aux_Claviers_Citoyens.Api.Controllers
{
    [ApiController]
    [Route("api/tournois/{idTournoi}/rounds")]
    public class RoundController : ControllerBase
    {
        private readonly IRoundService _roundService;

        public RoundController(IRoundService roundService)
        {
            _roundService = roundService;
        }

        [HttpGet]
        public async Task<IActionResult> GetRoundsByTournoiAsync(string idTournoi)
        {
            var rounds = await _roundService.GetRoundsByTournoiAsync(idTournoi);
            if(!rounds.IsSuccess)
            {
                if(rounds.ErrorCode == "InvalidTournamentId")
                {
                    return BadRequest("L'identifiant du tournoi est invalide.");
                }
                if(rounds.ErrorCode == "TournoiNotFound")
                {
                    return NotFound("Le tournoi demandé est introuvable.");
                }
                return StatusCode(500, "Une erreur inattendue est survenue lors de la récupération des rounds.");
            }
            return Ok(rounds.Data);
        }
        [HttpGet("{idRound}")]
        public async Task<IActionResult> GetRoundByIdAsync(string idTournoi, int idRound)
        {
            var round = await _roundService.GetRoundByIdAsync(idTournoi, idRound);
            if(!round.IsSuccess)
            {
                if(round.ErrorCode == "InvalidTournamentId")
                {
                    return BadRequest("L'identifiant du tournoi est invalide.");
                }
                if(round.ErrorCode == "InvalidRoundId")
                {
                    return BadRequest("L'identifiant du round est invalide.");
                }
                if(round.ErrorCode == "TournoiNotFound")
                {
                    return NotFound("Le tournoi demandé est introuvable.");
                }
                if(round.ErrorCode == "RoundNotFound")
                {
                    return NotFound("Le round demandé est introuvable dans ce tournoi.");
                }
                return StatusCode(500, "Une erreur inattendue est survenue lors de la récupération du round.");
            }
            return Ok(round.Data);
        }

        [Authorize(Roles = "Administrateur")]
        [HttpPost]
        public async Task<IActionResult> CreateRoundsAsync(string idTournoi, List<CreateRoundDto> request)
        {
            var roundCreate = await _roundService.CreateRoundsAsync(idTournoi, request);
            if(!roundCreate.IsSuccess)
            {
                if(roundCreate.ErrorCode == "InvalidTournamentId")
                {
                    return BadRequest("L'identifiant du tournoi est invalide.");
                }
                if(roundCreate.ErrorCode == "EmptyRoundsList")
                {
                    return BadRequest("La liste des rounds ne peut pas être vide.");
                }
                if(roundCreate.ErrorCode == "InvalidRoundNumber")
                {
                    return BadRequest("Le numéro de chaque round doit être supérieur à zéro.");
                }
                if(roundCreate.ErrorCode == "DuplicateRoundNumber")
                {
                    return BadRequest("La liste contient des numéros de round en double.");
                }
                if(roundCreate.ErrorCode == "TournoiNotFound")
                {
                    return NotFound("Le tournoi demandé est introuvable.");
                }
                if(roundCreate.ErrorCode == "RoundNumberAlreadyExists")
                {
                    return Conflict("Au moins un round porte déjà l'un de ces numéros dans ce tournoi.");
                }
                return StatusCode(500, "Une erreur inattendue est survenue lors de la création des rounds.");
            }
            return Ok(roundCreate.Data);
        }

        [Authorize(Roles = "Administrateur")]
        [HttpDelete("{idRound}")]
        public async Task<IActionResult> DeleteRoundAsync(string idTournoi, int idRound)
        {
            var roundDelete = await _roundService.DeleteRoundAsync(idTournoi, idRound);
            if(!roundDelete.IsSuccess)
            {
                if(roundDelete.ErrorCode == "InvalidTournamentId")
                {
                    return BadRequest("L'identifiant du tournoi est invalide.");
                }
                if(roundDelete.ErrorCode == "InvalidRoundId")
                {
                    return BadRequest("L'identifiant du round est invalide.");
                }
                if(roundDelete.ErrorCode == "TournoiNotFound")
                {
                    return NotFound("Le tournoi demandé est introuvable.");
                }
                if(roundDelete.ErrorCode == "RoundNotFound")
                {
                    return NotFound("Le round demandé est introuvable dans ce tournoi.");
                }
                if(roundDelete.ErrorCode == "RoundUsedByMatchs")
                {
                    return Conflict("Impossible de supprimer ce round, car il contient un ou plusieurs matchs.");
                }
                return StatusCode(500, "Une erreur inattendue est survenue lors de la suppression du round.");
            }
            return Ok(roundDelete.Data);
        }

    }
}