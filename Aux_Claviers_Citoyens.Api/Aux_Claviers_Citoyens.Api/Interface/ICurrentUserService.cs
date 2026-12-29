using System.Security.Claims;
using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Results;
using Aux_Claviers_Citoyens.Api.Services;
namespace Aux_Claviers_Citoyens.Api.Interface
{
    public interface ICurrentUserService
    {
        ServiceResult<CurrentUSerInfo> GetCurrentUser(ClaimsPrincipal user);
        
    }
}
