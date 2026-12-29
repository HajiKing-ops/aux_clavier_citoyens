using Aux_Claviers_Citoyens.Api.Data;
using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Helpers;
using Aux_Claviers_Citoyens.Api.Interface;
using Aux_Claviers_Citoyens.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Aux_Claviers_Citoyens.Api.Controllers
{
    [ApiController]
    [Route("api/tournois/{idTournoi}/equipes")]
    public class EquipeController : ControllerBase
    {
        private readonly IEquipeService _equipeService;

        public EquipeController(IEquipeService equipeService)
        {
            _equipeService = equipeService;
        }

        [HttpGet]
        public async Task<IActionResult> GetEquipesByTournoiAsync(string idTournoi)
        {
            var equipes = await _equipeService.GetEquipesByTournoiAsync(idTournoi);
            if(!equipes.IsSuccess)
            {
                if(equipes.ErrorCode == "InvalidTournamentId")
                {
                    return BadRequest("L'identifiant du tournoi est invalide.");
                }
                if(equipes.ErrorCode == "TournoiNotFound")
                {
                    return NotFound("Le tournoi demandé est introuvable.");
                }
                return StatusCode(500, "Une erreur inattendue est survenue lors de la récupération des équipes.");
            }
            return Ok(equipes.Data);

        }
        [HttpGet("{idEquipe}")]
        public async Task<IActionResult> GetEquipeByIdAsync(string idTournoi, string idEquipe)
        {
            var equpeDetail = await _equipeService.GetEquipeByIdAsync(idTournoi, idEquipe);
            if(!equpeDetail.IsSuccess)
            {
                if(equpeDetail.ErrorCode == "InvalidTournamentId")
                {
                    return BadRequest("L'identifiant du tournoi est invalide.");
                }
                if(equpeDetail.ErrorCode == "InvalidEquipeId")
                {
                    return BadRequest("L'identifiant de l'équipe est invalide.");
                }
                if(equpeDetail.ErrorCode == "TournoiNotFound")
                {
                    return NotFound("Le tournoi demandé est introuvable.");
                }
                if(equpeDetail.ErrorCode == "EquipeNotFound")
                {
                    return NotFound("L'équipe demandée est introuvable dans ce tournoi.");
                }
                return StatusCode(500, "Une erreur inattendue est survenue lors de la récupération de l'équipe.");
            }
            return Ok(equpeDetail.Data);
        }
        [Authorize(Roles ="Administrateur")]
        [HttpPost]
        public async Task<IActionResult> CreateEquipeAsync(string idTournoi,CreateEquipeDto request)
        {
            var equipeCreate = await _equipeService.CreateEquipeAsync(idTournoi, request);
            if(!equipeCreate.IsSuccess)
            {
                if(equipeCreate.ErrorCode == "InvalidTournamentId")
                {
                    return BadRequest("L'identifiant du tournoi est invalide.");
                }
                if(equipeCreate.ErrorCode == "EmptyEquipeName")
                {
                    return BadRequest("Le nom de l'équipe ne peut pas être vide.");
                }
                if(equipeCreate.ErrorCode == "EquipeNameTooLong")
                {
                    return BadRequest("Le nom de l'équipe ne doit pas dépasser 50 caractères.");
                }
                if(equipeCreate.ErrorCode == "EmptyImage")
                {
                    return BadRequest("L'URL de l'image ne peut pas être vide.");
                }
                if(equipeCreate.ErrorCode == "ImageTooLong")
                {
                    return BadRequest("L'URL de l'image ne doit pas dépasser 256 caractères.");
                }
                if(equipeCreate.ErrorCode == "TournoiNotFound")
                {
                    return NotFound("Le tournoi demandé est introuvable.");
                }
                if(equipeCreate.ErrorCode =="TournamentRegistrationClosed")
                {
                    return Conflict("Les inscriptions à ce tournoi sont fermées.");
                }
                if(equipeCreate.ErrorCode == "EquipeNameExists")
                {
                    return Conflict("Une équipe porte déjà ce nom dans ce tournoi.");
                }
                if(equipeCreate.ErrorCode == "TournamentCapacityReached")
                {
                    return Conflict("Le nombre maximal d'équipes autorisées dans ce tournoi est atteint.");
                }
                return StatusCode(500, "Une erreur inattendue est survenue lors de la création de l'équipe.");
            }
            return Created(
                $"/api/tournois/{equipeCreate.Data!.Id_tournoi}/equipes/{equipeCreate.Data!.Id_equipe}",
                equipeCreate.Data
            );
        }

        [Authorize(Roles ="Administrateur")]
        [HttpPatch("{idEquipe}")]
        public async Task<IActionResult> UpdateEquipeAsync(string idTournoi, string idEquipe, UpdateEquipeDto request)
        {
            var updateEquipe = await _equipeService.UpdateEquipeAsync(idTournoi, idEquipe, request);
            if(!updateEquipe.IsSuccess)
            {
                if(updateEquipe.ErrorCode =="InvalidTournamentId")
                {
                    return BadRequest("L'identifiant du tournoi est invalide.");
                }
                if(updateEquipe.ErrorCode =="InvalidEquipeId")
                {
                    return BadRequest("L'identifiant de l'équipe est invalide.");
                }
                if(updateEquipe.ErrorCode =="NoFieldsToUpdate")
                {
                    return BadRequest("Le nouveau nom de l'équipe doit être renseigné.");
                }
                if(updateEquipe.ErrorCode =="EmptyEquipeName")
                {
                    return BadRequest("Le nom de l'équipe ne peut pas être vide.");
                }
                if(updateEquipe.ErrorCode =="EquipeNameTooLong")
                {
                    return BadRequest("Le nom de l'équipe ne doit pas dépasser 50 caractères.");
                }
                if(updateEquipe.ErrorCode =="TournoiNotFound")
                {
                    return NotFound("Le tournoi demandé est introuvable.");
                }
                if(updateEquipe.ErrorCode =="EquipeNotFound")
                {
                    return NotFound("L'équipe demandée est introuvable dans ce tournoi.");
                }
                if(updateEquipe.ErrorCode =="EquipeNameExists")
                {
                    return Conflict("Une autre équipe porte déjà ce nom dans ce tournoi.");
                }
                return StatusCode(500, "Une erreur inattendue est survenue lors de la modification de l'équipe.");
            }
            return Ok(updateEquipe.Data);
        }

        [Authorize(Roles ="Administrateur")]
        [HttpDelete("{idEquipe}")]
        public async Task<IActionResult> DeleteEquipeAsync(string idTournoi, string idEquipe)
        {
            var deleteEquipe = await _equipeService.DeleteEquipeAsync(idTournoi, idEquipe);
            if(!deleteEquipe.IsSuccess)
            {
                if(deleteEquipe.ErrorCode == "InvalidTournamentId")
                {
                    return BadRequest("L'identifiant du tournoi est invalide.");
                }
                if(deleteEquipe.ErrorCode == "InvalidEquipeId")
                {
                    return BadRequest("L'identifiant de l'équipe est invalide.");
                }
                if(deleteEquipe.ErrorCode == "TournoiNotFound")
                {
                    return NotFound("Le tournoi demandé est introuvable.");
                }
                if(deleteEquipe.ErrorCode == "EquipeNotFound")
                {
                    return NotFound("L'équipe demandée est introuvable dans ce tournoi.");
                }
                if(deleteEquipe.ErrorCode == "EquipeUsedByMatchs")
                {
                    return Conflict("Impossible de supprimer cette équipe, car elle est associée à un ou plusieurs matchs.");
                }
                return StatusCode(500, "Une erreur inattendue est survenue lors de la suppression de l'équipe.");
            }
            return Ok("L'équipe a été supprimée avec succès");
        }
        [Authorize(Roles ="Administrateur")]
        [HttpPost("{idEquipe}/joueurs/{idJoueur}")]

        public async Task<IActionResult> AddJoueurToEquipeAsync(string idTournoi, string idEquipe, int idJoueur)
        {
            var addJoueur = await _equipeService.AddJoueurToEquipeAsync(idTournoi, idEquipe, idJoueur);
            if(!addJoueur.IsSuccess)
            {
                if(addJoueur.ErrorCode == "InvalidTournamentId")
                {
                    return BadRequest("L'identifiant du tournoi est invalide.");
                }
                if(addJoueur.ErrorCode == "InvalidEquipeId")
                {
                    return BadRequest("L'identifiant de l'équipe est invalide.");
                }
                if(addJoueur.ErrorCode == "InvalidJoueurId")
                {
                    return BadRequest("L'identifiant du joueur est invalide.");
                }
                if(addJoueur.ErrorCode == "TournoiNotFound")
                {
                    return NotFound("Le tournoi demandé est introuvable.");
                }
                if(addJoueur.ErrorCode == "EquipeNotFound")
                {
                    return NotFound("L'équipe demandée est introuvable dans ce tournoi.");
                }
                if(addJoueur.ErrorCode == "JoueurNotFound")
                {
                    return NotFound("Le joueur demandé est introuvable.");
                }
                if(addJoueur.ErrorCode == "JoueurAlreadyRegisteredInTournoi")
                {
                    return Conflict("Ce joueur appartient déjà à une équipe dans ce tournoi.");
                }
                return StatusCode(500, "Une erreur inattendue est survenue lors de l'ajout du joueur à l'équipe.");
            }
            return Ok(addJoueur.Data);
        }

        [Authorize(Roles = "Administrateur")]
        [HttpDelete("{idEquipe}/joueurs/{idJoueur}")]
        public async Task<IActionResult> RemoveJoueurFromEquipeAsync(string idTournoi, string idEquipe, int idJoueur)
        {
            var removeJoueur = await _equipeService.RemoveJoueurFromEquipeAsync(idTournoi, idEquipe, idJoueur);
            if(!removeJoueur.IsSuccess)
            {
                if(removeJoueur.ErrorCode == "InvalidTournamentId")
                {
                    return BadRequest("L'identifiant du tournoi est invalide.");
                }
                if(removeJoueur.ErrorCode == "InvalidEquipeId")
                {
                    return BadRequest("L'identifiant de l'équipe est invalide.");
                }
                if(removeJoueur.ErrorCode == "InvalidJoueurId")
                {
                    return BadRequest("L'identifiant du joueur est invalide.");
                }
                if(removeJoueur.ErrorCode == "TournoiNotFound")
                {
                    return NotFound("Le tournoi demandé est introuvable.");
                }
                if(removeJoueur.ErrorCode == "EquipeNotFound")
                {
                    return NotFound("L'équipe demandée est introuvable dans ce tournoi.");
                }
                if(removeJoueur.ErrorCode == "JoueurNotFound")
                {
                    return NotFound("Le joueur demandé est introuvable.");
                }
                if(removeJoueur.ErrorCode == "JoueurNotInEquipe")
                {
                    return NotFound("Ce joueur n'appartient pas à cette équipe.");
                }
                
                return StatusCode(500, "Une erreur inattendue est survenue lors du retrait du joueur de l'équipe.");
            }
            return Ok(removeJoueur.Data);
        }
    
    }
}
