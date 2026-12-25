using Aux_Claviers_Citoyens.Api.Models;
using Aux_Claviers_Citoyens.Api.Results;

namespace Aux_Claviers_Citoyens.Api.Interface
{
    public interface IEquipeRepository
    {
        Task<List<Equipe>> GetEquipesByTournoiAsync(string idTournoi);
        Task<Equipe?> GetEquipeByIdAsync(string idTournoi, string idEquipe);
        Task<List<Joueurs>> GetJoueursByEquipeAsync(string idEquipe);
        Task CreateEquipeAsync(Equipe request);
        Task<bool> EquipeNameExistsInTournoiAsync(string idTournoi, string nomEquipe);
        Task<int> CountEquipesByTournoiAsync(string idTournoi);
        Task<bool> EquipeNameExistsForAnotherEquipeAsync(string idTournoi, string idEquipe, string nomEquipe);
        Task SaveChangesAsync();
        Task<bool> IsEquipeUsedByMatchsAsync(string idEquipe);
        Task DeleteEquipeAsync(Equipe request);
        Task<bool> IsJoueurRegisteredInTournoiAsync(string idTournoi, int idJoueurs);
        Task AddJoueurToEquipeAsync(l_appartenance request);
        Task<l_appartenance?> GetJoueurMembershipAsync (string idEquipe, int idJoueur);
        Task RemoveJoueurFromEquipeAsync(l_appartenance request);
    }
}