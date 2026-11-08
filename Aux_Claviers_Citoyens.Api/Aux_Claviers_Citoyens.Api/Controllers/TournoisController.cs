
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
                    return BadRequest("EmptyFields");
                }
                if(result.ErrorCode == "TournamentNameTooLong")
                {
                    return BadRequest("TournamentNameTooLong");
                }
                if(result.ErrorCode == "GameDoesn'tExist")
                {
                    return NotFound("GameDoesn'tExist");
                }
                if(result.ErrorCode == "NumberEquipeLessThan2")
                {
                    return BadRequest("NumberEquipeLessThan2");
                }
                if (result.ErrorCode == "GameNameNotFound")
                {
                    return StatusCode(500, "Unable to retrieve game information");
                }
                return StatusCode(500, "Unexpected tournament creation error");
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
                    return BadRequest("InvalidTournamentId");
                }
                if(tournoi.ErrorCode == "NoFieldsToUpdate")
                {
                    return BadRequest("NoFieldsToUpdate");
                }
                if(tournoi.ErrorCode == "TournoiNotFound")
                {
                    return NotFound("TournoiNotFound");
                }
                if(tournoi.ErrorCode == "TournamentNameTooLong")
                {
                    return BadRequest("TournamentNameTooLong");
                }
                if(tournoi.ErrorCode == "InvalidTournamentName")
                {
                    return BadRequest("InvalidTournamentName");
                }
                if(tournoi.ErrorCode == "InvalidGameId")
                {
                    return BadRequest("InvalidGameId");
                }
                if(tournoi.ErrorCode == "GameNotFound")
                {
                    return NotFound("GameNotFound");
                }
                if(tournoi.ErrorCode == "GameNameNotFound")
                {
                    return StatusCode(500, "GameNameNotFound");
                }
                if(tournoi.ErrorCode == "InvalidTournamentStatus")
                {
                    return BadRequest("InvalidTournamentStatus");
                }
                if(tournoi.ErrorCode == "InvalidStatusTransition")
                {
                    return Conflict("InvalidStatusTransition");
                }

                return StatusCode(500, "Unexpected error while updating tournament");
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
                    return BadRequest("InvalidTournamentId");
                }

                if (result.ErrorCode == "TournoiNotFound")
                {
                    return NotFound("TournoiNotFound");
                }

                return StatusCode(500, "Unexpected error while retrieving tournament");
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
                    return BadRequest("InvalidTournamentId");
                }
                if(deleted.ErrorCode == "TournoiNotFound")
                {
                    return NotFound("TournoiNotFound");
                }
                return StatusCode(500, "Unexpected error while deleting tournament");
            }
            return Ok(deleted.Data);
        }
    }
}
