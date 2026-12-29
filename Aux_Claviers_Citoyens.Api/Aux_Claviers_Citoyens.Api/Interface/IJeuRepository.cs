using Aux_Claviers_Citoyens.Api.Models;
using Aux_Claviers_Citoyens.Api.Results;

namespace Aux_Claviers_Citoyens.Api.Interface
{
    public interface IJeuRepository
    {
        Task<List<Jeu>> GetAllJeuxAsync();
        Task<Jeu?> GetJeuByIdAsync(string idJeu);
        Task CreateJeuAsync(Jeu request);
        Task<bool> GetJeuByName(string nameJeu);
        Task UpdateJeuAsync(Jeu request);
        Task<bool> GameTitleExistsForAnotherGameAsync(string idJeu, string titre_jeu);
        Task<bool> IsJeuUsedByTournoisAsync(string idJeu);
        Task DeleteJeuAsync(Jeu request);
    }
}


