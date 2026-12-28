using System.Text.RegularExpressions;
using Aux_Claviers_Citoyens.Api.Models;

namespace Aux_Claviers_Citoyens.Api.Interface
{
    public interface IMatchRepository
    {
        Task<List<Matchs>> GetMatchsByTournoiAsync(string idTournoi);
        Task<Matchs?> GetMatchByIdAsync(string idTournoi, int idMatch);
        Task<List<Participer>> GetParticipationsByMatchAsync(int idMatch);
        Task<bool>  MatchNumberExistsInRoundAsync(int idRound, int numeroMatch);
        Task CreateMatchsAsync(List<(Matchs Match, List<string> IdEquipes)> matchs);
        Task DeleteMatchAsync(Matchs match);
        Task<Participer?> GetParticipationAsync(int idMatch, string idEquipe);
        Task SaveChangesAsync();
    }
}