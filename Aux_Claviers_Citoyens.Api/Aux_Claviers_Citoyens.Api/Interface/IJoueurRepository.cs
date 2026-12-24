using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Models;
using Aux_Claviers_Citoyens.Api.Results;

namespace Aux_Claviers_Citoyens.Api.Interface
{
    public interface IJoueurRepository
    {
        Task<List<Joueurs>>GetAllJoueursAsync();
        Task<Joueurs?> GetJoueurByIdAsync(int IdJoueur);
        Task CreateJoueurAsync(Joueurs request);
        Task<bool> GetJoueurByPseudoAsync(string pseudo);
        Task<bool> PseudoExistsForAnotherJoueurAsync(int idJoueur, string pseudo);
        Task UpdateJoueurAsync(Joueurs request);
        Task <bool> IsJoueurUsedByEquipesAsync(int idJoueur);
        Task DeleteJoueurAsync(Joueurs request);
    }
}