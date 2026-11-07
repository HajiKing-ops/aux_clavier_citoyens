using Aux_Claviers_Citoyens.Api.Interface;
using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Enums;
using Aux_Claviers_Citoyens.Api.Results;
using Aux_Claviers_Citoyens.Api.Models;
namespace Aux_Claviers_Citoyens.Api.Services
{
    // Handles tournament business rules and converts tournament data
    // into API response objects.
    public class TournoiService : ITournoiService
    {
        private readonly ITournoiRepository _tournoiRepository;

        public TournoiService(ITournoiRepository tournoiRepository)
        {
            _tournoiRepository = tournoiRepository;
        }

        // Retrieves all tournaments with their associated game information
        // and maps them to response DTOs.
        public async Task<ServiceResult<List<TournoiResponseDto>>> GetAllTournoisAsync()
        {
            var tournois = await _tournoiRepository.GetAllTournoisAsync();
            var reponsesTournois = new List<TournoiResponseDto>() ;
            foreach(var tournoi in tournois)
            {
                var tournoiDto = ToResponseDto(tournoi);
                reponsesTournois.Add(tournoiDto );
            }
            
            return new ServiceResult<List<TournoiResponseDto>>
            {
                IsSuccess = true,
                Data = reponsesTournois,
                ErrorCode = null

            };

        }
        // Validates the tournament creation request, persists the tournament,
        // and returns its details.
        public async Task<ServiceResult<TournoiResponseDto>> CreateTournoiAsync(CreateTournoiDto request)
        {
            // 1. Validate required fields, tournament name length and capacity.
            // Reject requests with a missing tournament name or game identifier.
            if (string.IsNullOrWhiteSpace(request.nom_tournoi) || string.IsNullOrWhiteSpace(request.Id_jeu) )
            { 
                return new ServiceResult<TournoiResponseDto>
                {
                  IsSuccess = false,
                  Data = null,
                  ErrorCode = "EmptyFields"
                };
            }
            // Enforce the 50-character limit defined by the tournament model.
            if(request.nom_tournoi.Length > 50)
            {
                return new ServiceResult<TournoiResponseDto>
                {
                  IsSuccess = false,
                  Data = null,
                  ErrorCode = "TournamentNameTooLong"
                };
            }
            // A tournament must support at least two participating teams.

            if (request.nombre_equipes < 2)
            {
                return new ServiceResult<TournoiResponseDto>
                {
                  IsSuccess = false,
                  Data = null,
                  ErrorCode = "NumberEquipeLessThan2"
                };
            }
            // 2. Retrieve the selected game before insertion to verify its existence
            //    and reuse its title in the response.

            var jeu = await _tournoiRepository.GetJeuByIdAsync(request.Id_jeu);

            // Reject an unknown game.
            if(jeu == null)
            {
                return  new ServiceResult<TournoiResponseDto>
                {
                  IsSuccess = false,
                  Data = null,
                  ErrorCode = "GameDoesn'tExist"
                };
            }
            
            
            if (string.IsNullOrWhiteSpace(jeu.titre_jeu))
            {
                return new ServiceResult<TournoiResponseDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "GameNameNotFound"
                };
            }   
        // 3. Initialize the new tournament in the planned state.
        //    Start and end dates remain unset until the tournament progresses.
            var nouveauTournoi = new Tournoi
            {
                Id_tournoi = Guid.NewGuid().ToString(),
                nom_tournoi = request.nom_tournoi,
                Id_jeu = request.Id_jeu,
                nombre_equipes_max = request.nombre_equipes,
                status_tournoi = StatutTournoi.Planifie,
                date_debut = null,
                date_fin = null
            };
            // 4. Persist the tournament after all business validations succeed.
            var tournoiCree = await _tournoiRepository.CreateTournoiAsync(nouveauTournoi);

            // 5. Build the creation response using the saved tournament and
            //    previously retrieved game, without another database query.
            
            return new ServiceResult<TournoiResponseDto>
            {
              IsSuccess = true,
              Data =  new TournoiResponseDto
              {
                  Id_jeu = tournoiCree.Id_jeu,
                titre_jeu = jeu.titre_jeu,
                nom_tournoi = tournoiCree.nom_tournoi,
                nombre_equipes_max = tournoiCree.nombre_equipes_max,
                status_tournoi = tournoiCree.status_tournoi,
                date_debut = tournoiCree.date_debut,
                date_fin = tournoiCree.date_fin,
                Id_tournoi = tournoiCree.Id_tournoi,
              } ,
              ErrorCode = null
            };

        }

        public async Task<ServiceResult<TournoiResponseDto>> GetTournoiByIdAsync(string idTournoi)
        {
            if(!Guid.TryParse(idTournoi, out _))
            {
                return new ServiceResult<TournoiResponseDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "EmptyIdTournoi"
                };
            }
            var tournoi = await _tournoiRepository.GetTournoiByIdAsync(idTournoi);
            if(tournoi == null)
            {
                return new ServiceResult<TournoiResponseDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "TournoiNotFound"
                };
            }

            return new ServiceResult<TournoiResponseDto>
            {
                IsSuccess = true,
                Data = ToResponseDto(tournoi),
                ErrorCode = null
            };
        }
        private static TournoiResponseDto ToResponseDto(TournoiAvecJeu tournoi)
        {
            return new TournoiResponseDto
                {
                    Id_tournoi = tournoi.Id_tournoi,
                    nom_tournoi = tournoi.nom_tournoi,
                    status_tournoi = tournoi.status_tournoi,
                    date_debut = tournoi.date_debut,
                    date_fin  = tournoi.date_fin,
                    Id_jeu = tournoi.Id_jeu,
                    titre_jeu = tournoi.titre_jeu,
                    nombre_equipes_max = tournoi.nombre_equipes_max
                };
        }
    }
}