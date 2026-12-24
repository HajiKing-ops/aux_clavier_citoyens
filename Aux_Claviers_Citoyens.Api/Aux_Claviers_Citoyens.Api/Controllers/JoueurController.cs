
using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Aux_Claviers_Citoyens.Api.Controllers
{
    [ApiController]
    [Route("api/joueurs")]
    public class JoueurController : ControllerBase
    {
        private readonly IJoueurService _joueurService;
        public JoueurController(IJoueurService joueurService)
        {
            _joueurService = joueurService;
        }
 
        [HttpGet]
        public async Task<IActionResult> GetAllJoueursAsync()
        {
           var joueurs = await _joueurService.GetAllJoueursAsync();
           return Ok(joueurs.Data);
        }

        [HttpGet("{IdJoueur}")]
        public async Task<IActionResult> GetJoueurByIdAsync(int IdJoueur)
        {
            var joueur = await _joueurService.GetJoueurByIdAsync(IdJoueur);
            if(!joueur.IsSuccess)
            {
                if(joueur.ErrorCode == "InvalidJoueurId")
                {
                    return BadRequest("L'identifiant du joueur est invalide");
                }
                if(joueur.ErrorCode == "JoueurNotFound")
                {
                    return NotFound("Le joueur demandé est introuvable");
                }
                return StatusCode(500,"Unexpected error while retrieving joueur");

            }
            return Ok(joueur.Data);
        }
        [Authorize(Roles ="Administrateur")]
        [HttpPost]
        public async Task<IActionResult> CreateJoueurAsync(CreateJoueurDto request)
        {
            var joueur = await _joueurService.CreateJoueurAsync(request);
            if(!joueur.IsSuccess)
            {
                if(joueur.ErrorCode == "EmptyPseudo")
                {
                    return BadRequest("	Le pseudo ne peut pas être vide");
                }
                if(joueur.ErrorCode == "PseudoExists")
                {
                    return Conflict("Ce pseudo est déjà utilisé");
                }
                if(joueur.ErrorCode == "PseudoTooLong")
                {
                    return BadRequest("Le pseudo ne doit pas dépasser 50 caractères");
                }
                if(joueur.ErrorCode == "AvatarTooLong")
                {
                    return BadRequest("	L'URL de l'avatar ne doit pas dépasser 255 caractères");
                }
                return StatusCode(500,"Unexpected error while creating joueur");
            }
            return Created(
                $"/api/joueurs/{joueur.Data!.Id_joueurs}",
                joueur.Data
            );
        }
        [Authorize(Roles ="Administrateur")]
        [HttpPatch("{idJoueur}")]
        public async Task<IActionResult> UpdateJoueurAsync(int idJoueur, UpdateJoueurDto request)
        {
            var joueur = await _joueurService.UpdateJoueurAsync(idJoueur, request);
            if(!joueur.IsSuccess)
            {
                if(joueur.ErrorCode == "InvalidJoueurId")
                {
                    return BadRequest("L'identifiant du joueur est invalide");
                }
                if(joueur.ErrorCode == "EmptyPseudo")
                {
                    return BadRequest("	Le pseudo ne peut pas être vide");
                }
                if(joueur.ErrorCode == "JoueurNotFound")
                {
                   return NotFound("Le joueur demandé est introuvable"); 
                }
                if(joueur.ErrorCode == "NoFieldsToUpdate")
                {
                    return BadRequest("Au moins un champ doit être renseigné pour effectuer la modification");
                }
                if(joueur.ErrorCode == "PseudoTooLong")
                {
                    return BadRequest("Le pseudo ne doit pas dépasser 50 caractères");
                }
                if(joueur.ErrorCode == "PseudoExists")
                {
                    return Conflict("Ce pseudo est déjà utilisé");
                }
                if(joueur.ErrorCode == "AvatarTooLong")
                {
                    return BadRequest("	L'URL de l'avatar ne doit pas dépasser 255 caractères");
                }
                return StatusCode(500,"Unexpected error while modifing  joueur");
            }
            return Ok(joueur.Data);
        }


    }

}