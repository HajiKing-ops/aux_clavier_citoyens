using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Models;
using Aux_Claviers_Citoyens.Api.Results;

namespace Aux_Claviers_Citoyens.Api.Interface
{
    public interface IJeuService
    {
        Task<ServiceResult<List<JeuResponseDto>>> GetAllJeuxAsync();
        Task<ServiceResult<JeuResponseDto?>> GetJeuByIdAsync(string idJeu);
        Task<ServiceResult<JeuResponseDto>> CreateJeuAsync(CreateJeuDto request);
        Task<ServiceResult<JeuResponseDto>> UpdateJeuAsync(UpdateJeuDto request, string idJeu);
        Task<ServiceResult> DeleteJeuAsync(string idJeu);
    }
} 