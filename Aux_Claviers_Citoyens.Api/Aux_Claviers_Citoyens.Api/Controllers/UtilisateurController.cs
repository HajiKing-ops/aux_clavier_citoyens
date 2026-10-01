using Aux_Claviers_Citoyens.Api.Data;
using Aux_Claviers_Citoyens.Api.Helpers;
using Aux_Claviers_Citoyens.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Aux_Claviers_Citoyens.Api.DTOs;


namespace PFMPManager.Api.Controllers
{
    [ApiController] // Enables model validation and smart binding 

    [Route("api/utilisateur")] // Base route for all endpoints in this controller

    public class UtilisateurController : ControllerBase
    {
        private readonly AppDbContext _context;

        //DI container injects AppDbContext registered om program.cs
        public UtilisateurController(AppDbContext context)
        {
            _context = context;
        }

        //[Authorize(Roles = "Administrateur")]
        [HttpPost]
        public async Task<IActionResult> CreateUtilisateur(CreateUtilisateurDto request)
        { 
            var login = request.login;
        
            var pwd = request.pwd;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(pwd))
            {
                return BadRequest();

            }

            var pwdHash = PasswordHelper.HashPassword(request.pwd);

            var query = new Utilisateur
            {
                Login = login,
                Pwd = pwdHash,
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

    }
}