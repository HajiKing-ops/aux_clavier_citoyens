using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Results;

namespace Aux_Claviers_Citoyens.Api.Interface
{
    public interface IRoundService
    {
        Task<ServiceResult<List<RoundResponseDto>>> GetRoundsByTournoiAsync(string idTournoi);
        Task<ServiceResult<RoundResponseDto>> GetRoundByIdAsync(string idTournoi, int idRound);
        Task<ServiceResult<TournoiDetailsDto>> CreateRoundsAsync(string idTournoi, List<CreateRoundDto> request);
        Task<ServiceResult<TournoiDetailsDto>>  DeleteRoundAsync(string idTournoi, int idRound);
    }
}