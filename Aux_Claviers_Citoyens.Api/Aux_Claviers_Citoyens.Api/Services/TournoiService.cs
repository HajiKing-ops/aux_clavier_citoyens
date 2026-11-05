using Aux_Claviers_Citoyens.Api.Interface;
using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Results;
using Aux_Claviers_Citoyens.Api.Models;
namespace Aux_Claviers_Citoyens.Api.Services
{
    public class TournoiService : ITournoiService
    {
        private readonly ITournoiRepository _tournoiRepository;

        public TournoiService(ITournoiRepository tournoiRepository)
        {
            _tournoiRepository = tournoiRepository;
        }

        public async Task<ServiceResult<List<TournoiResponseDto>>> GetAllTournoisAsync()
        {
            var tournois = await _tournoiRepository.GetAllTournoisAsync();
            var dtos = new List<TournoiResponseDto>() ;
            foreach(var tournoi in tournois)
            {
                var dto = new TournoiResponseDto
                {
                    Id_tournoi = tournoi.Id_tournoi,
                    nom_tournoi = tournoi.nom_tournoi,
                    status_tournoi =tournoi.status_tournoi,
                    date_debut = tournoi.date_debut,
                    date_fin = tournoi.date_fin,
                    Id_jeu = tournoi.Id_jeu
                };
                dtos.Add(dto);
            }
            
            return new ServiceResult<List<TournoiResponseDto>>
            {
                IsSuccess = true,
                Data = dtos,
                ErrorCode = null

            };

        }
    }
}