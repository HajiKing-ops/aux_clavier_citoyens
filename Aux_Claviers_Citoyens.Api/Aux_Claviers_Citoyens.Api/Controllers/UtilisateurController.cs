using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Helpers;
using Aux_Claviers_Citoyens.Api.Models;
using Aux_Claviers_Citoyens.Api.Interface;
using Aux_Claviers_Citoyens.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Owin.Security.Provider;


namespace Aux_Claviers_Citoyens.Api.Controllers
{
    [ApiController] // Enables model validation and smart binding 

    [Route("api/utilisateur")] // Base route for all endpoints in this controller

    public class UtilisateurController : ControllerBase
    {
        private readonly ICurrentUserService _currentUserService;
        private readonly IUtilisateurRepository _utilisateurRepository;
        private readonly IUtilisateurService _utilisateurService;

        
        public UtilisateurController( ICurrentUserService currentUserService, IUtilisateurRepository utilisateurRepository, IUtilisateurService utilisateurService)
        {
            _utilisateurService = utilisateurService;
            _currentUserService = currentUserService;
            _utilisateurRepository = utilisateurRepository;

        }

        [Authorize(Roles = "Administrateur")]
        [HttpPost]
        public async Task<IActionResult> CreateUtilisateur(CreateUtilisateurDto request)
        {
            
            var email = request.email;

            var pwd = request.pwd;
            var nom = request.nom;

            if (string.IsNullOrWhiteSpace(nom) || string.IsNullOrWhiteSpace(pwd) || string.IsNullOrWhiteSpace(email))
            {
                return BadRequest("Le nom, l'adresse e-mail et le mot de passe sont obligatoires.");

            }
            if(pwd.Length < 8 || pwd.Length > 48)
            {
                return BadRequest("Le mot de passe doit comporter entre 8 et 48 caractères.");
            }
            
            

            var query = new CreateUtilisateurDto
            {
                email = email.Trim(),
                pwd = pwd,
                nom = nom.Trim()
            };
            var respond = await _utilisateurService.CreateUtilisateurAsync(query);
            if(!respond.IsSuccess)
            {
                if (respond.ErrorCode  == "EmailAlreadyExists")
                {
                    return Conflict("Cette adresse e-mail est déjà utilisée.");
                }
                var lengthMessage = GetProfileLengthMessage(respond.ErrorCode);
                return lengthMessage == null ? BadRequest() : BadRequest(lengthMessage);
            }
            
            return StatusCode(201,respond.Data);
        }
        [Authorize]
        [HttpPut("update")]
        public async Task<IActionResult> UpdateUtilisateur(UpdateUtilisateurDto request)
        {
            var user = _currentUserService.GetCurrentUser(User);
            if (!user.IsSuccess)
            {
                return Unauthorized("L'identité de l'utilisateur n'a pas pu être vérifiée.");
            }
            var idUtilisateur = user.Data!.UserId;
            var email = request.email;
            var pwd = request.pwd;
            var nom = request.nom;

            
            var query = await _utilisateurService.UpdateUtilisateurAsync(request, idUtilisateur);
            if(!query.IsSuccess)
            {
                if(query.ErrorCode == "UserNotFound")
                {
                    return NotFound("L'utilisateur demandé est introuvable.");
                }
                if(query.ErrorCode == "InvalidPassword")
                {
                    return BadRequest("Le mot de passe doit comporter entre 8 et 48 caractères et contenir au moins un caractère autre qu'un espace.");
                }
                if(query.ErrorCode == "EmailAlreadyExists")
                {
                    return Conflict("Cette adresse e-mail est déjà utilisée.");
                }
                if(query.ErrorCode == "InvalidInput")
                {
                    return BadRequest("Au moins un champ doit être renseigné pour effectuer la modification.");    
                }
                var lengthMessage = GetProfileLengthMessage(query.ErrorCode);
                return lengthMessage == null ? BadRequest() : BadRequest(lengthMessage);
            }
            return Ok(query.Data);
        }
        
        [Authorize]
        [HttpGet("me")]
        public  async Task<IActionResult> CurrentUtilisateur()
        {
            var user = _currentUserService.GetCurrentUser(User);
            if (!user.IsSuccess)
            {
                return Unauthorized("L'identité de l'utilisateur n'a pas pu être vérifiée.");
            }
            var idUtilisateur = user.Data!.UserId;

            var utilisateur = await _utilisateurService.GetUtilisateurByIdAsync(idUtilisateur);
            if(utilisateur.ErrorCode == "invalidId")
            {
                return  BadRequest("L'identifiant de l'utilisateur est invalide.");
            }
            if(utilisateur.ErrorCode == "UserNotFound")
            {
                return NotFound("L'utilisateur demandé est introuvable.");
            }
            return Ok(utilisateur.Data);

        }

        [Authorize]
        [HttpGet("{id}")]

        public async Task<IActionResult> FindUtilisateurById(int id)
        {

            var utilisateur = await _utilisateurService.GetUtilisateurByIdAsync(id);
            if(utilisateur.ErrorCode == "invalidId")
            {
                return  BadRequest("L'identifiant de l'utilisateur est invalide.");
            }
            if(utilisateur.ErrorCode == "UserNotFound")
            {
                return NotFound("L'utilisateur demandé est introuvable.");
            }
            return Ok(utilisateur.Data);
        }







        private static string? GetProfileLengthMessage(string? errorCode)
        {
            return errorCode switch
            {
                "EmailTooLong" => $"L'adresse e-mail ne doit pas dépasser {Utilisateur.MaxEmailLength} caractères.",
                "UserNameTooLong" => $"Le nom de l'utilisateur ne doit pas dépasser {Utilisateur.MaxNameLength} caractères.",
                _ => null
            };
        }


    }
}