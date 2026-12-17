using System.Globalization;
using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aux_Claviers_Citoyens.Api.Controllers
{
    [ApiController]
    [Route("api/jeux")]
    public class JeuController : ControllerBase
    {
        private readonly IJeuService _jeuService;
        public JeuController(IJeuService jeuService)
        {
            _jeuService = jeuService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllJeuxAsync()
        {
            var listJeu = await _jeuService.GetAllJeuxAsync();
            return Ok(listJeu.Data);
        }

        [HttpGet("{idJeu}")]
        public async Task<IActionResult> GetJeuByIdAsync(string idJeu)
        {
            var jeu = await _jeuService.GetJeuByIdAsync(idJeu);
            if(!jeu.IsSuccess)
            {
                if(jeu.ErrorCode == "InvalidJeuId")
                {
                    return BadRequest("InvalidJeuId");
                }
                if(jeu.ErrorCode == "NoGame")
                {
                    return NotFound("There is no game");
                }
                return StatusCode(500,"Unexpected error while retrieving game");
            }
            return Ok(jeu.Data);
        }
        [Authorize(Roles = "Administrateur")]
        [HttpPost]
        public async Task<IActionResult> CreateJeuAsync(CreateJeuDto request)
        {
            var jeuCree = await _jeuService.CreateJeuAsync(request);
            if (!jeuCree.IsSuccess)
            {
                if(jeuCree.ErrorCode == "titreEmpty")
                {
                    return BadRequest("titre est vide");
                }
                if(jeuCree.ErrorCode == "imageEmpty")
                {
                    return BadRequest("img est vide");
                }
                if(jeuCree.ErrorCode == "GameExists")
                {
                    return BadRequest("jeu deja exists");
                }
                return StatusCode(500, "Unexpected error while retrieving tournament");
            }
            return Created(
                $"/api/tournois/{jeuCree.Data!.Id_jeu}",
                jeuCree.Data
            );
        }

        [Authorize(Roles = "Administrateur")]
        [HttpPatch]
        public async Task<IActionResult> UpdateJeuAsync(UpdateJeuDto request)
        {
            var jeu = await _jeuService.GetJeuByIdAsync(request.Id_jeu);
            if(!jeu.IsSuccess)
            {
                if(jeu.ErrorCode == "InvalidJeuId")
                {
                    return BadRequest("InvalidJeuId");
                }
                if(jeu.ErrorCode == "GameNotExists")
                {
                    return NotFound("jeu n'exists pas");
                }
                return StatusCode(500,"Unexpected error while retrieving game");
            }
            
            return Ok(jeu);
        }

    }
}