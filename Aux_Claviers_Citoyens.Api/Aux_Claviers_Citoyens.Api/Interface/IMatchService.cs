using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Results;

namespace Aux_Claviers_Citoyens.Api.Interface
{
    public interface IMatchService
    {
        Task<ServiceResult<MatchResponseDto>> GetMatchByIdAsync(string idTournoi, int idMatch);
        Task<ServiceResult<List<MatchResponseDto>>> GetMatchsByTournoiAsync(string idTournoi);
        Task<ServiceResult<RoundResponseDto>> CreateMatchAsync(string idTournoi, int idRound, CreateMatchDto request);
        Task<ServiceResult<RoundResponseDto>> CreateMatchsAsync(string idTournoi, int idRound, List<CreateMatchDto> request);
        Task<ServiceResult<RoundResponseDto>> DeleteMatchAsync( string idTournoi, int idRound, int idMatch);
        Task<ServiceResult> UpdateScoreAsync(string idTournoi, int idMatch, string idEquipe, UpdateScoreDto request);
    }
}