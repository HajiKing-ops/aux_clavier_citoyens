using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Models;
using Aux_Claviers_Citoyens.Api.Results;
using Aux_Claviers_Citoyens.Api.Enums;

using Aux_Claviers_Citoyens.Api.Interface;

namespace Aux_Claviers_Citoyens.Api.Services
{
    public class MatchService : IMatchService
    {
        private readonly IMatchRepository _matchRepository;
        private readonly IRoundRepository _roundRepository;
        private readonly IEquipeRepository _equipeRepository;
        private readonly ITournoiRepository _tournoiRepository;
        public MatchService(IMatchRepository matchRepository, ITournoiRepository tournoiRepository, IRoundRepository roundRepository, IEquipeRepository equipeRepository)
        {
            _matchRepository = matchRepository;
            _tournoiRepository = tournoiRepository;
            _roundRepository = roundRepository;
            _equipeRepository = equipeRepository;
        }
        public async Task<ServiceResult<MatchResponseDto>> GetMatchByIdAsync(string idTournoi, int idMatch)
        {
            if(!Guid.TryParse(idTournoi, out _))
            {
                return new ServiceResult<MatchResponseDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "InvalidTournamentId"
                };
            }
            if(idMatch <= 0)
            {
                return new ServiceResult<MatchResponseDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "InvalidMatchId"
                };
            }
            var tournoi = await _tournoiRepository.GetTournoiEntityByIdAsync(idTournoi);
            if(tournoi == null)
            {
                return new ServiceResult<MatchResponseDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "TournoiNotFound"
                };
            }
            var match = await _matchRepository.GetMatchByIdAsync(idTournoi ,idMatch);
            if(match == null)
            {
                return new ServiceResult<MatchResponseDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "MatchNotFound"
                };
            }
            var matchResponseDto = await BuildMatchResponseDtoAsync(match);
            return new ServiceResult<MatchResponseDto>
            {
              IsSuccess = true,
              Data = matchResponseDto,
              ErrorCode = null,
            };
        }

        public async Task<ServiceResult<List<MatchResponseDto>>> GetMatchsByTournoiAsync(string idTournoi)
        {
            if(!Guid.TryParse(idTournoi, out _))
            {
                return new ServiceResult<List<MatchResponseDto>>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "InvalidTournamentId"
                };
            }
           
            var tournoi = await _tournoiRepository.GetTournoiEntityByIdAsync(idTournoi);
            if(tournoi == null)
            {
                return new ServiceResult<List<MatchResponseDto>>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "TournoiNotFound"
                };
            }
            var tournoiMatchs = await _matchRepository.GetMatchsByTournoiAsync(idTournoi);
            var matchsResponseDto = new List<MatchResponseDto>();
            foreach(var match in tournoiMatchs)
            {
                var dto = await BuildMatchResponseDtoAsync(match);
                matchsResponseDto.Add(dto);
            }
            return new ServiceResult<List<MatchResponseDto>>
            {
                IsSuccess = true,
              Data = matchsResponseDto,
              ErrorCode = null,
            };
        }

        public async Task<ServiceResult<RoundResponseDto>> CreateMatchAsync(string idTournoi, int idRound, CreateMatchDto request)
        {
            var matchs = new List<CreateMatchDto> { request };

            return await CreateMatchsAsync(idTournoi, idRound, matchs);
        }

        public async Task<ServiceResult<RoundResponseDto>> CreateMatchsAsync(string idTournoi, int idRound, List<CreateMatchDto> request)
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

            if(request == null || !request.Any())
            {
                return new ServiceResult<RoundResponseDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "EmptyMatchsList"
                };
            }
            if(request.Any(s=> s == null || s.numeroMatch <= 0))
            {
                return new ServiceResult<RoundResponseDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "InvalidMatchNumber"
                };
            }
            if(request.Select(s=>s.numeroMatch).Distinct().Count() != request.Count)
            {
                return new ServiceResult<RoundResponseDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "DuplicateMatchNumber"
                };
            }

            if(request.Any(s=> s.equipes == null || s.equipes.Count != 2))
            {
                return new ServiceResult<RoundResponseDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "InvalidEquipeCount"
                };
            }
            if(request.Any(s=>s.equipes.Any(idEquipe  => !Guid.TryParse(idEquipe , out _))))
            {
                return new ServiceResult<RoundResponseDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "InvalidEquipeId"
                };
            }
            if (request.Any(s=> s.equipes.Select(id => Guid.Parse(id)).Distinct().Count() != 2))
            {
                return new ServiceResult<RoundResponseDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "DuplicateEquipe"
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
            foreach(var match in request)
            {
                var matchNumberAlreadyExists = await _matchRepository.MatchNumberExistsInRoundAsync(idRound, match.numeroMatch);
                if(matchNumberAlreadyExists)
                {
                    return new ServiceResult<RoundResponseDto>
                        {
                        IsSuccess = false,
                        Data = null,
                        ErrorCode = "MatchNumberAlreadyExists"
                    };
                }
                foreach(var idEquipe in match.equipes)
                {
                    var equipe = await _equipeRepository.GetEquipeByIdAsync(idTournoi,idEquipe);
                    if(equipe == null)
                    {
                        return new ServiceResult<RoundResponseDto>
                        {
                            IsSuccess = false,
                            Data = null,
                            ErrorCode = "EquipeNotFound"
                        };
                    } 
                }
            }
            
            
            var matchs = new List<(Matchs Match, List<string> IdEquipes)>();
            
            foreach(var match in request)
            {
                var matchEntity  = new Matchs
                {
                  numero_match = match.numeroMatch,
                  Id = round.id
                };
                matchs.Add((matchEntity, match.equipes ));
            }
            await _matchRepository.CreateMatchsAsync(matchs);

            return new ServiceResult<RoundResponseDto>
            {
              IsSuccess = true,
              Data = new RoundResponseDto 
              {
                id = round.id,
                numero_round = round.numero_round,
                Id_tournoi = round.Id_tournoi,
                matchs = await _roundRepository.GetMatchIdsByRoundAsync(idRound)  
              },
              ErrorCode = null,
            };
        }

        public async Task<ServiceResult<RoundResponseDto>> DeleteMatchAsync(string idTournoi, int idRound, int idMatch)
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
            if(idMatch <= 0)
            {
                return new ServiceResult<RoundResponseDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "InvalidMatchId"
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
            var match = await _matchRepository.GetMatchByIdAsync(idTournoi ,idMatch);
            if(match == null || match.Id != idRound)
            {
                return new ServiceResult<RoundResponseDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "MatchNotFound"
                };
            }
            await _matchRepository.DeleteMatchAsync(match);
            return new ServiceResult<RoundResponseDto>
            {
              IsSuccess = true,
              Data = new RoundResponseDto 
              {
                id = round.id,
                numero_round = round.numero_round,
                Id_tournoi = round.Id_tournoi,
                matchs = await _roundRepository.GetMatchIdsByRoundAsync(idRound)  
              },
              ErrorCode = null,
            };
        }
        
        public async Task<ServiceResult> UpdateScoreAsync(string idTournoi, int idMatch, string idEquipe, UpdateScoreDto request)
        {
            if(!Guid.TryParse(idTournoi, out _))
            {
                return new ServiceResult
                {
                    IsSuccess = false,
                    ErrorCode = "InvalidTournamentId"
                };
            }
            if(idMatch <= 0)
            {
                return new ServiceResult
                {
                    IsSuccess = false,
                    ErrorCode = "InvalidMatchId"
                };
            }
            if(!Guid.TryParse(idEquipe, out _))
            {
                return new ServiceResult
                {
                    IsSuccess = false,
                    ErrorCode = "InvalidEquipeId"
                };
            }
            if(!request.score.HasValue || request.score.Value < 0)
            {
                return new ServiceResult
                {
                    IsSuccess = false,
                    ErrorCode = "InvalidScore"
                };
            }
            var tournoi = await _tournoiRepository.GetTournoiEntityByIdAsync(idTournoi);
            if(tournoi == null)
            {
                return new ServiceResult
                {
                    IsSuccess = false,
                    ErrorCode = "TournoiNotFound"
                };
            }
            if(tournoi.status_tournoi != StatutTournoi.EnCours)
            {
                return new ServiceResult
                {
                    IsSuccess = false,
                    ErrorCode = "TournamentNotInProgress"
                };
            }
            var match = await _matchRepository.GetMatchByIdAsync(idTournoi ,idMatch);
            if(match == null)
            {
                return new ServiceResult
                {
                    IsSuccess = false,
                    ErrorCode = "MatchNotFound"
                };
            }
            var participation = await _matchRepository.GetParticipationAsync(idMatch, idEquipe);
            if(participation == null)
            {
                return new ServiceResult
                {
                    IsSuccess = false,
                    ErrorCode = "EquipeNotInMatch"
                };
            }
            participation.score = request.score.Value;
            await _matchRepository.SaveChangesAsync();
            return new ServiceResult
            {
                IsSuccess = true,
                ErrorCode = null
            };
            
        }

        private async Task<MatchResponseDto> BuildMatchResponseDtoAsync(Matchs match)
        {
            var participations = await _matchRepository.GetParticipationsByMatchAsync(match.Id_match);
            var matchEquipeDto  = new List<MatchEquipeDto>();
            foreach(var participation in participations)
            {
                var dto = new MatchEquipeDto
                {
                  idEquipe = participation.Id_equipe,
                  score = participation.score  
                };
                matchEquipeDto.Add(dto);
            }
            var matchResponseDto = new MatchResponseDto
            {
                idMatch = match.Id_match,
                numeroMatch = match.numero_match,
                idRound = match.Id,
                equipes = matchEquipeDto
            };
            return matchResponseDto;
        }
    }
}