using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Results;

namespace Aux_Claviers_Citoyens.Api.Interface
{
    public interface ITournoiService
    {
        Task<ServiceResult<List<TournoiResponseDto>>> GetAllTournoisAsync();
    }
}