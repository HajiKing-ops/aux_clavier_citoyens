using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Results;

namespace Aux_Claviers_Citoyens.Api.Interface
{
    public interface ITournoiService
    {
        Task<ServiceResult<List<TournoiResponseDto>>> GetAllTournoisAsync();
        Task<ServiceResult<TournoiResponseDto>> CreateTournoiAsync(CreateTournoiDto request);
        Task<ServiceResult<TournoiResponseDto>> GetTournoiByIdAsync(string idTournoi);
        Task<ServiceResult<TournoiResponseDto>> UpdateTournoiAsync(string idTournoi, UpdateTournoiDto request);
        Task<ServiceResult<string>> DeleteTournoiAsync(string idTournoi);
    }
}