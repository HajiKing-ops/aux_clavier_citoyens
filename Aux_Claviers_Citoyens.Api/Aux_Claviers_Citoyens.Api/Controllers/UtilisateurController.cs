using Aux_Claviers_Citoyens.Api.Data;
using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Helpers;
using Aux_Claviers_Citoyens.Api.Models;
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

        //DI container injects AppDbContext registered om program.cs
        public UtilisateurController(AppDbContext context, ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;

        }

        //[Authorize(Roles = "Administrateur")]
        [HttpPost]
        public async Task<IActionResult> CreateUtilisateur(CreateUtilisateurDto request)
        {
            
         

            var login = request.login;

            var pwd = request.pwd;
            var nom = request.nom;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(pwd) || string.IsNullOrWhiteSpace(nom))
            {
                return BadRequest();

            }

            var pwdHash = PasswordHelper.HashPassword(request.pwd!);

            var query = new Utilisateur
            {
                Login = login,
                Pwd = pwdHash,
                nom = nom
            };

            _context.Utilisateur.Add(query);
            await _context.SaveChangesAsync();

            var create = new CreateUtilisateurDto
            {
                login = query.Login,
                id = query.Id,

            };
            return Ok(create);
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateUtilisateur(UpdateUtilisateur request)
        {
            var user = _currentUserService.GetCurrentUser(User);
            if (!user.Success)
            {
                return Unauthorized(user.ErrorMessage);
            }
            var idUtilisateur = user.UserId;

            var login = request.login;
            var pwd = request.pwd;
            var nom = request.nom;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(pwd) || string.IsNullOrWhiteSpace(nom))
            {
                return BadRequest();

            }
            if (pwd.Length < 8 || pwd.Length > 48)
            {
                return BadRequest("mdp il faut etre entre 8 et 48");
            }
            var pwdHash = PasswordHelper.HashPassword(request.pwd!);

            var query = await _context.Utilisateur.AsNoTracking().FirstOrDefaultAsync(u=> u.Id == idUtilisateur);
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