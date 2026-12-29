
using Microsoft.AspNetCore.Mvc;
using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Interface;
using Microsoft.AspNetCore.Authorization;

namespace Aux_Claviers_Citoyens.Api.Controllers
{
    [ApiController] // Enables model validation and smart binding 

    [Route("api/tournois")] // Base route for all endpoints in this controller
    public class TournoisController : ControllerBase
    {
        
       
        private readonly ITournoiService _tournoiService;

        public TournoisController(ITournoiService tournoiService)
        {
            _tournoiService = tournoiService;

        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var listtournoi = await _tournoiService.GetAllTournoisAsync();
            return Ok(listtournoi.Data);
        }
        [Authorize(Roles ="Administrateur")]
        [HttpPost]
        // Creates a tournament for an authenticated administrator.
        // Converts service validation results into HTTP responses.
        public async Task<IActionResult> CreateTournoi(CreateTournoiDto request)
        {
            var result = await _tournoiService.CreateTournoiAsync(request);
            if (!result.IsSuccess)
            {
                if(result.ErrorCode == "EmptyFields")
                {
                    return BadRequest("Le nom du tournoi et l'identifiant du jeu sont obligatoires.");
                }
                if(result.ErrorCode == "TournamentNameTooLong")
                {
                    return BadRequest("Le nom du tournoi ne doit pas dépasser 50 caractères.");
                }
                if(result.ErrorCode == "InvalidGameId")
                {
                    return BadRequest("L'identifiant du jeu est invalide.");
                }
                if(result.ErrorCode == "GameDoesn'tExist")
                {
                    return NotFound("Le jeu demandé est introuvable.");
                }
                if(result.ErrorCode == "NumberEquipeLessThan2")
                {
                    return BadRequest("Le tournoi doit autoriser au moins deux équipes.");
                }
                if (result.ErrorCode == "GameNameNotFound")
                {
                    return StatusCode(500, "Une erreur inattendue est survenue lors de la création du tournoi.");
                }
                return StatusCode(500, "Une erreur inattendue est survenue lors de la création du tournoi.");
            }
            return Created(
                $"/api/tournois/{result.Data!.Id_tournoi}",
                result.Data
            );

        }
        
        // Updates selected tournament properties for an administrator.
        [Authorize(Roles = "Administrateur")]
        [HttpPatch("{idTournoi}")]
        public async Task<IActionResult> UpdateTournoi(string idTournoi,[FromBody] UpdateTournoiDto request)
        {
            var tournoi =await _tournoiService.UpdateTournoiAsync(idTournoi,request);
            if (!tournoi.IsSuccess)
            {
                if(tournoi.ErrorCode == "InvalidTournamentId")
                {
                    return BadRequest("L'identifiant du tournoi est invalide.");
                }
                if(tournoi.ErrorCode == "NoFieldsToUpdate")
                {
                    return BadRequest("Au moins un champ doit être renseigné pour effectuer la modification.");
                }
                if(tournoi.ErrorCode == "TournoiNotFound")
                {
                    return NotFound("Le tournoi demandé est introuvable.");
                }
                if(tournoi.ErrorCode == "TournamentNameTooLong")
                {
                    return BadRequest("Le nom du tournoi ne doit pas dépasser 50 caractères.");
                }
                if(tournoi.ErrorCode == "InvalidTournamentName")
                {
                    return BadRequest("Le nom du tournoi ne peut pas être vide.");
                }
                if(tournoi.ErrorCode == "InvalidGameId")
                {
                    return BadRequest("L'identifiant du jeu est invalide.");
                }
                if(tournoi.ErrorCode == "GameNotFound")
                {
                    return NotFound("Le jeu demandé est introuvable.");
                }
                if(tournoi.ErrorCode == "GameNameNotFound")
                {
                    return StatusCode(500, "Une erreur inattendue est survenue lors de la modification du tournoi.");
                }
                if(tournoi.ErrorCode == "InvalidTournamentStatus")
                {
                    return BadRequest("Le statut du tournoi est invalide.");
                }
                if(tournoi.ErrorCode == "InvalidStatusTransition")
                {
                    return Conflict("Ce changement de statut du tournoi est interdit.");
                }

                return StatusCode(500, "Une erreur inattendue est survenue lors de la modification du tournoi.");
            }
            return Ok(tournoi.Data);
        }
        // Retrieves one tournament by its ID.
        // Public endpoint: authentication is not required.
        [HttpGet("{idTournoi}")]
        public async Task<IActionResult> GetTournoiById(string idTournoi)
        {
            var result = await _tournoiService.GetTournoiByIdAsync(idTournoi);

            if (!result.IsSuccess)
            {
                if (result.ErrorCode == "InvalidTournamentId")
                {
                    return BadRequest("L'identifiant du tournoi est invalide.");
                }

                if (result.ErrorCode == "TournoiNotFound")
                {
                    return NotFound("Le tournoi demandé est introuvable.");
                }

                return StatusCode(500, "Une erreur inattendue est survenue lors de la récupération du tournoi.");
            }

            return Ok(result.Data);
        }

        [Authorize(Roles = "Administrateur")]
        [HttpDelete("{idTournoi}")]
        public async Task<IActionResult> DeleteTournoi( string idTournoi)
        {
            var deleted =await _tournoiService.DeleteTournoiAsync(idTournoi);
            if(!deleted.IsSuccess)
            {
                if(deleted.ErrorCode == "InvalidTournamentId")
                {
                    return BadRequest("L'identifiant du tournoi est invalide.");
                }
                if(deleted.ErrorCode == "TournoiNotFound")
                {
                    return NotFound("Le tournoi demandé est introuvable.");
                }
                return StatusCode(500, "Une erreur inattendue est survenue lors de la suppression du tournoi.");
            }
            return Ok(deleted.Data);
        }
    }
}
