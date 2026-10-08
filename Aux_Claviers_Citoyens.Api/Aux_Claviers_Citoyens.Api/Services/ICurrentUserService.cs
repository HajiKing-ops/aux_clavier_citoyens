using System.Security.Claims;
using Aux_Claviers_Citoyens.Api.Services.Results;
namespace Aux_Claviers_Citoyens.Api.Services
{
    public interface ICurrentUserService
    {
        CurrentUserResult GetCurrentUser(ClaimsPrincipal user);
    }
}
