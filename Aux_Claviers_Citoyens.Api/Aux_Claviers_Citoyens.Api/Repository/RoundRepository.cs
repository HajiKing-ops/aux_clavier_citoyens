using Aux_Claviers_Citoyens.Api.Data;
using Aux_Claviers_Citoyens.Api.Interface;
using Aux_Claviers_Citoyens.Api.Models;
using Microsoft.EntityFrameworkCore;
namespace Aux_Claviers_Citoyens.Api.Repository
{
    public class RoundRepository : IRoundRepository
    {
        private readonly AppDbContext _context;
        public  RoundRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Round>> GetRoundsByTournoiAsync(string idTournoi)
        {
            return await _context.Round.Where(r=> r.Id_tournoi == idTournoi).OrderBy(o=> o.numero_round).ToListAsync();
        }
        public async Task<Round?> GetRoundByIdAsync(string idTournoi, int idRound)
        {
            return await _context.Round.FirstOrDefaultAsync(r=> r.Id_tournoi == idTournoi && r.id == idRound);
        }

        public async Task<List<int>> GetMatchIdsByRoundAsync(int idRound)
        {
            return await _context.Matchs.Where(m=> m.Id == idRound).Select(s=> s.Id_match).ToListAsync();
        }
        public async Task<List<int>> GetRoundNumbersByTournoiAsync(string idTournoi)
        {
            return await _context.Round.Where(r=> r.Id_tournoi == idTournoi).Select(s=> s.numero_round).ToListAsync();
        }
        public async Task CreateRoundsAsync(List<Round> request)
        {
            _context.Round.AddRange(request);
            await _context.SaveChangesAsync();
        }
        public async Task<bool> IsRoundUsedByMatchsAsync(int idRound)
        {
            return await _context.Matchs.AnyAsync(m=> m.Id == idRound);
        }
        public async Task DeleteRoundAsync(Round request)
        {
            _context.Round.Remove(request);
            await _context.SaveChangesAsync();
        }

    }
}