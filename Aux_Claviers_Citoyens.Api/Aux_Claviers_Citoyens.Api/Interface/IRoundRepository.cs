using Aux_Claviers_Citoyens.Api.Models;

namespace Aux_Claviers_Citoyens.Api.Interface
{
    public interface IRoundRepository
    {
        Task<List<Round>> GetRoundsByTournoiAsync(string idTournoi);
        Task<Round?> GetRoundByIdAsync (String idTournoi, int idRound);
        Task<List<int>> GetMatchIdsByRoundAsync(int idRound);
        Task<List<int>> GetRoundNumbersByTournoiAsync(string idTournoi);
        Task CreateRoundsAsync(List<Round> request);
        Task<bool> IsRoundUsedByMatchsAsync(int idRound);
        Task DeleteRoundAsync(Round request);
    }
}