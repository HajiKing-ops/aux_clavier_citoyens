
using Aux_Claviers_Citoyens.Api.Repository;
using Aux_Claviers_Citoyens.Api.Models;
namespace Aux_Claviers_Citoyens.Api.Repository.Interfaces
{
    public interface IUtilisateurRepository
    {

        Task<Utilisateur> AddUtilisateurAsync(Utilisateur request);
    }
}
