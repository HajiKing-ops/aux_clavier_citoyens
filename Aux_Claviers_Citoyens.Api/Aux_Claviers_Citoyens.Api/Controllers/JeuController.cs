using Aux_Claviers_Citoyens.Api.Interface;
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
            if(!listJeu.IsSuccess)
            {
                if(listJeu.ErrorCode == "NoGame")
                {
                    return NotFound("There is no game");
                }
            }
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
                    return BadRequest("InvalidJeuId");
                }
                if(jeu.ErrorCode == "NoGame")
                {
                    return NotFound("There is no game");
                }
            }
            return Ok(jeu.Data);

        }
    }
}