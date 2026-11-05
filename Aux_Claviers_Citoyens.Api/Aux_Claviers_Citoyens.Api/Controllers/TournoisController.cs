
using Microsoft.AspNetCore.Mvc;
using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Helpers;
using Aux_Claviers_Citoyens.Api.Interface;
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
        
        private readonly ICurrentUserService _currentUserService;

        public TournoisController(ICurrentUserService currentUserService)
        {
            _currentUserService = currentUserService;

        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
           return null;
        }

        public async Task<IActionResult> CreateTournoi()
        {
            return Ok();
        }
    }
}
