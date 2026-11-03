using Aux_Claviers_Citoyens.Api.Data;
using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Helpers;
using Aux_Claviers_Citoyens.Api.Models;
using Aux_Claviers_Citoyens.Api.Interface;
using Aux_Claviers_Citoyens.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace PFMPManager.Api.Controllers
{
    [ApiController] // Enables model validation and smart binding 

    [Route("api/utilisateur")] // Base route for all endpoints in this controller

    public class UtilisateurController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly IUtilisateurRepository _utilisateurRepository;

        //DI container injects AppDbContext registered om program.cs
        public UtilisateurController(AppDbContext context, ICurrentUserService currentUserService, IUtilisateurRepository utilisateurRepository)
        {
            _context = context;
            _currentUserService = currentUserService;
            _utilisateurRepository = utilisateurRepository;

        }

        //[Authorize(Roles = "Administrateur")]
        [HttpPost]
        public async Task<IActionResult> CreateUtilisateur(CreateUtilisateurDto request)
        {
            
         

            var email = request.email;

            var pwd = request.pwd;
            var nom = request.nom;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(nom))
            {
                return BadRequest("Invalid email or name");

            }
            if(string.IsNullOrWhiteSpace(pwd) || pwd.Length < 8 || pwd.Length > 48)
            {
                return BadRequest("Invalid pwd");
            }
            


            var query = new CreateUtilisateurDto
            {
                email = email,
                pwd = pwd,
                nom = nom
            };
            var respond =  await _utilisateurRepository.CreateUtilisateurAsync(query);
           
            if(!respond.IsSuccess)
            {
                if(respond.ErrorCode == "EmailAlreadyExists")
                {
                    return BadRequest("Email already exist chose another one");
                }
            }
            
            return Ok(respond.Data);
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateUtilisateur(UpdateUtilisateur request)
        {
            var user = _currentUserService.GetCurrentUser(User);
            if (!user.IsSuccess)
            {
                return Unauthorized(user.ErrorCode);
            }
            var idUtilisateur = user.Data.UserId;

            var login = request.email;
            var pwd = request.pwd;
            var nom = request.;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(pwd) || string.IsNullOrWhiteSpace(nom))
            {
                return BadRequest();

            }
            if (pwd.Length < 8 || pwd.Length > 48)
            {
                return BadRequest("mdp il faut etre entre 8 et 48");
            }
            var pwdHash = PasswordHelper.HashPassword(request.pwd!);

            var query = await _context.Utilisateur.FirstOrDefaultAsync(u=> u.Id == idUtilisateur);
            if(query == null)
            {
                return BadRequest();
            }
            query.Login = login;
            query.nom = nom;
            query.Pwd = pwdHash;
            await _context.SaveChangesAsync();

            var update = new CreateUtilisateurDto
            {
                login = login,
                nom = nom,
            };
            return Ok(update);
        }


    }
}