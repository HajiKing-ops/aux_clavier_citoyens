using System.Security.Claims;
using Aux_Claviers_Citoyens.Api.Results;
using Aux_Claviers_Citoyens.Api.Interface;
using Aux_Claviers_Citoyens.Api.DTOs;
namespace Aux_Claviers_Citoyens.Api.Services
{
    // Extracts the connected user's information from JWT claims
    public class CurrentUserService : ICurrentUserService
    {
        public ServiceResult<CurrentUSerInfo> GetCurrentUser(ClaimsPrincipal user)
        {

            var result = new ServiceResult<CurrentUSerInfo>();
            // Extract the user ID from the JWT claims
            if (!TryGetCurrentUserId(out int currentUserId, user))
            {
                result.IsSuccess = false;
                result.ErrorCode = "Token invalide : identifiant utilisateur manquant";
                return result;
            }
            // Extract the user role from the JWT claims
            var role = TryGetCurrentUserRole(user);
            if (role == null || string.IsNullOrWhiteSpace(role))
            {
                result.IsSuccess = false;
                result.ErrorCode = "Token invalide : role utilisateur manquant";
                return result;
            }
            // build the current user result
            result.Data = new CurrentUSerInfo
            {
                Role = role,
                UserId = currentUserId
            };
            result.IsSuccess = true;
            
            return result;
        }

        //Try to read and parse the user ID claims
        private bool TryGetCurrentUserId(out int currentUserId, ClaimsPrincipal user)
        {

            var id = user.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(id, out currentUserId);
        }

        //Read the user role claim
        private string? TryGetCurrentUserRole(ClaimsPrincipal user)
        {

            return user.FindFirstValue(ClaimTypes.Role);

        }
    }


}