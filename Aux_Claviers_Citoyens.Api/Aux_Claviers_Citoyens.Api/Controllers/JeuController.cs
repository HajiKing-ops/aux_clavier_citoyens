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
                    return BadRequest("L'identifiant du jeu est invalide.");
                }
                if(jeu.ErrorCode == "NoGame")
                {
                    return NotFound("Le jeu demandé est introuvable.");
                }
                return StatusCode(500,"Une erreur inattendue est survenue lors de la récupération du jeu.");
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
                    return BadRequest("Le titre du jeu ne peut pas être vide.");
                }
                if(jeuCree.ErrorCode == "imageEmpty")
                {
                    return BadRequest("L'URL de l'image du jeu ne peut pas être vide.");
                }
                if(jeuCree.ErrorCode == "MaxTitre")
                {
                    return BadRequest("Le titre du jeu ne doit pas dépasser 50 caractères.");
                }
                if(jeuCree.ErrorCode == "maxImage")
                {
                    return BadRequest("L'URL de l'image du jeu ne doit pas dépasser 255 caractères.");
                }
                if(jeuCree.ErrorCode == "GameExists")
                {
                    return Conflict("Un jeu porte déjà ce titre.");
                }
                return StatusCode(500, "Une erreur inattendue est survenue lors de la création du jeu.");
            }
            return Created(
                $"/api/jeux/{jeuCree.Data!.Id_jeu}",
                jeuCree.Data
            );
        }

        [Authorize(Roles = "Administrateur")]
        [HttpPatch("{idJeu}")]
        public async Task<IActionResult> UpdateJeuAsync(UpdateJeuDto request, string idJeu)
        {
            var jeu = await _jeuService.UpdateJeuAsync(request, idJeu);
            if(!jeu.IsSuccess)
            {
                if(jeu.ErrorCode == "InvalidJeuId")
                {
                    return BadRequest("L'identifiant du jeu est invalide.");
                }
                if(jeu.ErrorCode == "NoFieldsToUpdate")
                {
                    return BadRequest("Au moins un champ doit être renseigné pour effectuer la modification.");
                }
                if(jeu.ErrorCode == "titreEmpty")
                {
                    return BadRequest("Le titre du jeu ne peut pas être vide.");
                }
                if(jeu.ErrorCode == "MaxTitre")
                {
                    return BadRequest("Le titre du jeu ne doit pas dépasser 50 caractères.");
                }
                if(jeu.ErrorCode == "imageEmpty")
                {
                    return BadRequest("L'URL de l'image du jeu ne peut pas être vide.");
                }
                if(jeu.ErrorCode == "maxImage")
                {
                    return BadRequest("L'URL de l'image du jeu ne doit pas dépasser 255 caractères.");
                }
                if(jeu.ErrorCode == "GameNotExists")
                {
                    return NotFound("Le jeu demandé est introuvable.");
                }
                if(jeu.ErrorCode == "GameTitleExists")
                {
                    return Conflict("Un autre jeu porte déjà ce titre.");
                }

                return StatusCode(500,"Une erreur inattendue est survenue lors de la modification du jeu.");
            }
            return Ok(jeu.Data);
        }
        [Authorize(Roles = "Administrateur")]
        [HttpDelete("{idJeu}")]
        public async Task<IActionResult> DeleteJeuAsync(string idJeu)
        {
            var deleteJeu = await _jeuService.DeleteJeuAsync(idJeu);
            if(!deleteJeu.IsSuccess)
            {
                if(deleteJeu.ErrorCode == "InvalidJeuId")
                {
                    return BadRequest("L'identifiant du jeu est invalide.");
                }
                if(deleteJeu.ErrorCode == "GameNotExists")
                {
                    return NotFound("Le jeu demandé est introuvable.");
                }
                if(deleteJeu.ErrorCode == "IsUsedByTournois")
                {
                    return Conflict("Impossible de supprimer ce jeu, car il est associé à un ou plusieurs tournois.");
                }
                return StatusCode(500,"Une erreur inattendue est survenue lors de la suppression du jeu.");
            }
            return NoContent();
        }

    }
}