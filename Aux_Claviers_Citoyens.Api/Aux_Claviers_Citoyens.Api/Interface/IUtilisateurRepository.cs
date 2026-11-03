using Aux_Claviers_Citoyens.Api.Models;
namespace Aux_Claviers_Citoyens.Api.Interface
{
    public interface IUtilisateurRepository
    {

        Task<Utilisateur> AddUtilisateurAsync(Utilisateur request);
        Task<bool> CheckUtilisateurAsync(string email);
        Task<Utilisateur?> CheckUtilisateurAsyncByID(int id);
        Task<Utilisateur> UpdateUtilisateurAsync(Utilisateur request);
    }
}
