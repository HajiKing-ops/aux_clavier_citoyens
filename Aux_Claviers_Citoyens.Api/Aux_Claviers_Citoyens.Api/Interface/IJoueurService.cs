using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Results;

namespace Aux_Claviers_Citoyens.Api.Interface
{
    public interface IJoueurService
    {
        Task<ServiceResult<List<JoueurResponseDto>>>GetAllJoueursAsync();
        Task<ServiceResult<JoueurResponseDto>> GetJoueurByIdAsync(int IdJoueur);
        Task<ServiceResult<JoueurResponseDto>> CreateJoueurAsync(CreateJoueurDto request);
        Task<ServiceResult<JoueurResponseDto>> UpdateJoueurAsync(int idJoueur ,UpdateJoueurDto request);
        Task <ServiceResult> DeleteJoueurAsync(int idJoueur);
    }
}