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

            if (!ValidationField(nom,pwd,email))
            {
                return BadRequest("Fields are invalid");

            }
            if(!ValidationPwd(pwd))
            {
                return BadRequest("Invalid pwd");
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
                    return Conflict("Email already exists try another one");
                }
                return BadRequest();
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
                return Unauthorized(user.ErrorCode);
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
                    return BadRequest("User Not found");
                }
                if(query.ErrorCode == "InvalidPassword")
                {
                    return BadRequest("invalid password");
                }
                if(query.ErrorCode == "EmailAlreadyExists")
                {
                    return Conflict("Email already exists try another one");
                }
                if(query.ErrorCode == "InvalidInput")
                {
                    return BadRequest("At least one field must be provided");    
                }
                return BadRequest();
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
                return Unauthorized(user.ErrorCode);
            }
            var idUtilisateur = user.Data!.UserId;

            var utilisateur = await _utilisateurService.GetUtilisateurByIdAsync(idUtilisateur);
            if(utilisateur.ErrorCode == "invalidId")
            {
                return  BadRequest("invald Id");
            }
            if(utilisateur.ErrorCode == "UserNotFound")
            {
                return NotFound("user not found");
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
                return  BadRequest("invald Id");
            }
            if(utilisateur.ErrorCode == "UserNotFound")
            {
                return NotFound("user not found");
            }
            return Ok(utilisateur.Data);
        }







        private bool ValidationField(string nom, string pwd, string email)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(pwd) || string.IsNullOrWhiteSpace(nom))
            {
                return false;

            }
            return true;
        }
        private bool ValidationPwd(string pwd)
        {
            if (pwd.Length < 8 || pwd.Length > 48)
            {
                return false;
            }
            return true;
        }


    }
}