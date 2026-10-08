
using Microsoft.AspNetCore.Mvc;
using Aux_Claviers_Citoyens.Api.Data;
using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Helpers;
using Aux_Claviers_Citoyens.Api.Models;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using Aux_Claviers_Citoyens.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Aux_Claviers_Citoyens.Api.Controllers
{
    [ApiController] // Enables model validation and smart binding 

    [Route("api/tournois")] // Base route for all endpoints in this controller
    public class TournoisController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ICurrentUserService _currentUserService;

        //DI container injects AppDbContext registered om program.cs
        public TournoisController(AppDbContext context, ICurrentUserService currentUserService)
        {
            _context = context;
            _currentUserService = currentUserService;

        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var query = await _context.Tournoi.ToListAsync();
            if (!query.Any())
            {
                return NotFound();
            }
            return Ok(); 
        }

        public async Task<IActionResult> CreateTournoi()
        {
            return Ok();
        }
    }
}
