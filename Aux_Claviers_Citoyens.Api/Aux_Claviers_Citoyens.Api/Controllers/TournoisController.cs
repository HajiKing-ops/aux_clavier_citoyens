
using Microsoft.AspNetCore.Mvc;
using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Helpers;
using Aux_Claviers_Citoyens.Api.Interface;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using Aux_Claviers_Citoyens.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Aux_Claviers_Citoyens.Api.Results;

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
        // Retrieves a tournament by its identifier.
        // This endpoint is publicly accessible.
        [HttpGet("{idTournoi}")]
        public async Task<IActionResult> GetTournoiById(string idTournoi)
        {
            var tournoi =await _tournoiService.GetTournoiByIdAsync(idTournoi);
            if (!tournoi.IsSuccess)
            {
                if(tournoi.ErrorCode == "TournoiNotFound")
                {
                    return NotFound("Tournament not found");
                }
                if(tournoi.ErrorCode == "EmptyIdTournoi")
                {
                    return NotFound("Invalid tournament ID");
                }
                return StatusCode(500, "Unexpected error while retrieving tournament");
            }
            return Ok(tournoi.Data);
        }

        
    }
}
