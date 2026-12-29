using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Results;

namespace Aux_Claviers_Citoyens.Api.Interface
{
    public interface IUtilisateurService
    {
        Task<ServiceResult<UtilisateurResponseDto>> CreateUtilisateurAsync(CreateUtilisateurDto request);
        Task<ServiceResult<UtilisateurResponseDto>> UpdateUtilisateurAsync(UpdateUtilisateurDto request, int idUtilisateur);    
        Task <ServiceResult<UtilisateurResponseDto>> GetUtilisateurByIdAsync(int id);
    }
}
