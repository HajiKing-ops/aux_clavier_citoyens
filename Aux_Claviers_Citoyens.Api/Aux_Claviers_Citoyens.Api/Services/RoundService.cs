using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Interface;
using Aux_Claviers_Citoyens.Api.Models;
using Aux_Claviers_Citoyens.Api.Results;

namespace Aux_Claviers_Citoyens.Api.Services
{
    public class RoundService : IRoundService
    {
        private readonly IRoundRepository _roundRepository;
        private readonly ITournoiRepository _tournoiRepository;

        public RoundService(IRoundRepository roundRepository, ITournoiRepository tournoiRepository)
        {
            _roundRepository = roundRepository;
            _tournoiRepository = tournoiRepository;
        }

        public async Task<ServiceResult<List<RoundResponseDto>>> GetRoundsByTournoiAsync(string idTournoi)
        {
            if(!Guid.TryParse(idTournoi, out _))
            {
                return new ServiceResult<List<RoundResponseDto>>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "InvalidTournamentId"
                };
            }
            var tournoi = await _tournoiRepository.GetTournoiEntityByIdAsync(idTournoi);
            if(tournoi == null)
            {
                return new ServiceResult<List<RoundResponseDto>>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "TournoiNotFound"
                };
            }
            var tournoiRounds = await _roundRepository.GetRoundsByTournoiAsync(idTournoi);
            var roundList = new List<RoundResponseDto>();
            foreach(var round in tournoiRounds)
            {
                var dto = await BuildRoundResponseDtoAsync(round);
                roundList.Add(dto);
            }
            return new ServiceResult<List<RoundResponseDto>>
            {
              IsSuccess = true,
              Data = roundList,
              ErrorCode = null,  
            };
        }


        public async Task<ServiceResult<RoundResponseDto>> GetRoundByIdAsync(string idTournoi, int idRound)
        {
            if(!Guid.TryParse(idTournoi, out _))
            {
                return new ServiceResult<RoundResponseDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "InvalidTournamentId"
                };
            }
            if(idRound <= 0)
            {
                return new ServiceResult<RoundResponseDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "InvalidRoundId"
                };
            }
            var tournoi = await _tournoiRepository.GetTournoiEntityByIdAsync(idTournoi);
            if(tournoi == null)
            {
                return new ServiceResult<RoundResponseDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "TournoiNotFound"
                };
            }
            var round = await _roundRepository.GetRoundByIdAsync(idTournoi, idRound);
            if(round == null)
            {
                return new ServiceResult<RoundResponseDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "RoundNotFound"
                };
            }
            return  new ServiceResult<RoundResponseDto>
            {
              IsSuccess = true,
              Data = await BuildRoundResponseDtoAsync(round),
              ErrorCode = null,
            };

        }

        public async Task<ServiceResult<TournoiDetailsDto>> CreateRoundsAsync(string idTournoi, List<CreateRoundDto> request)
        {
            if(!Guid.TryParse(idTournoi, out _))
            {
                return new ServiceResult<TournoiDetailsDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "InvalidTournamentId"
                };
            }
            if(request == null||!request.Any())
            {
                return new ServiceResult<TournoiDetailsDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "EmptyRoundsList"
                };
            }
            var tournoi = await _tournoiRepository.GetTournoiByIdAsync(idTournoi);
            if(tournoi == null)
            {
                return new ServiceResult<TournoiDetailsDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "TournoiNotFound"
                };
            }
            if(request.Any(item => item == null||item.numero_round <=0))
            {
                return new ServiceResult<TournoiDetailsDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "InvalidRoundNumber"
                };
            }

            var distinctRoundCount = request.Select(s=> s.numero_round).Distinct().Count();
            if(distinctRoundCount != request.Count)
            {
                return new ServiceResult<TournoiDetailsDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "DuplicateRoundNumber",
                };
            }
            
            var existingRoundNumbers = await _roundRepository.GetRoundNumbersByTournoiAsync(idTournoi);
            
            if(request.Any(item => existingRoundNumbers.Contains(item.numero_round)))
            {
                return new ServiceResult<TournoiDetailsDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "RoundNumberAlreadyExists",
                };
            }
            var roundEntities = new List<Round>();
            foreach(var round in request)
            {
                var newRound = new Round
                {
                  numero_round =   round.numero_round,
                  Id_tournoi = idTournoi
                };
                roundEntities.Add(newRound);
            }
            await _roundRepository.CreateRoundsAsync(roundEntities);
            var tournoiDetailsDto = await BuildTournoiDetailsDtoAsync(tournoi);
            return new ServiceResult<TournoiDetailsDto>
                {
                    IsSuccess = true,
                    Data = tournoiDetailsDto,
                    ErrorCode = null,
                };
        }

        public async Task<ServiceResult<TournoiDetailsDto>> DeleteRoundAsync(string idTournoi, int idRound)
        {
            if(!Guid.TryParse(idTournoi, out _))
            {
                return new ServiceResult<TournoiDetailsDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "InvalidTournamentId"
                };
            }
            if(idRound <= 0)
            {
                return new ServiceResult<TournoiDetailsDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "InvalidRoundId"
                };
            }
            var tournoi = await _tournoiRepository.GetTournoiByIdAsync(idTournoi);
            if(tournoi == null)
            {
                return new ServiceResult<TournoiDetailsDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "TournoiNotFound"
                };
            }
            var round = await _roundRepository.GetRoundByIdAsync(idTournoi, idRound);
            if(round == null)
            {
                return new ServiceResult<TournoiDetailsDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "RoundNotFound"
                };
            }
            var RoundUsedByMatchs = await _roundRepository.IsRoundUsedByMatchsAsync(idRound);
            if(RoundUsedByMatchs)
            {
                return new ServiceResult<TournoiDetailsDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "RoundUsedByMatchs"
                };
            }
            await _roundRepository.DeleteRoundAsync(round);
 
            var tournoiDetailsDto = await BuildTournoiDetailsDtoAsync(tournoi);
            return new ServiceResult<TournoiDetailsDto>
                {
                    IsSuccess = true,
                    Data = tournoiDetailsDto,
                    ErrorCode = null,
                };
        }


        




        private async Task<TournoiDetailsDto> BuildTournoiDetailsDtoAsync(TournoiAvecJeu request)
        {
            var tournoiRounds = await _roundRepository.GetRoundsByTournoiAsync(request.Id_tournoi);
            var roundList = new List<RoundResponseDto>();
            foreach(var round in tournoiRounds)
            {
                var dto = await BuildRoundResponseDtoAsync(round);
                roundList.Add(dto);
            }
            var tournoiDetailsDto = new TournoiDetailsDto
            {
              Id_jeu = request.Id_jeu  ,
              nom_tournoi = request.nom_tournoi,
              status_tournoi = request.status_tournoi,
              date_debut = request.date_debut,
              date_fin = request.date_fin,
              nombre_equipes_max = request.nombre_equipes_max,
              Id_tournoi = request.Id_tournoi,
              titre_jeu = request.titre_jeu,
              rounds = roundList
            };
            return tournoiDetailsDto;
        }
        private async Task<RoundResponseDto> BuildRoundResponseDtoAsync(Round round)
        {
            var matchIds = await _roundRepository.GetMatchIdsByRoundAsync(round.id);
            var roundResponseDto = new RoundResponseDto
            {
                id = round.id,
                numero_round = round.numero_round,
                Id_tournoi = round.Id_tournoi,
               matchs = matchIds,
            };
            return roundResponseDto;
        }

    }
}
