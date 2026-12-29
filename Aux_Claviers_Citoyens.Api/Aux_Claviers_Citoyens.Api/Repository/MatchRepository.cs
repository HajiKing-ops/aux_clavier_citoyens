using System.Text.RegularExpressions;
using Aux_Claviers_Citoyens.Api.Data;
using Aux_Claviers_Citoyens.Api.Interface;
using Aux_Claviers_Citoyens.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Aux_Claviers_Citoyens.Api.Repository
{
    public class MatchRepository : IMatchRepository
    {
        private readonly AppDbContext _context;
        public MatchRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Matchs>> GetMatchsByTournoiAsync(string idTournoi)
        {
            var query = await (from round in _context.Round
                        join match in _context.Matchs
                        on round.id equals match.Id 
                        where  round.Id_tournoi == idTournoi
                        select match).ToListAsync();
            return query;
            
        }

        public async Task<Matchs?> GetMatchByIdAsync(string idTournoi, int idMatch)
        {
            return  await (from round in _context.Round
                        join match in _context.Matchs
                        on round.id equals match.Id 
                        where  round.Id_tournoi == idTournoi 
                        && match.Id_match == idMatch
                        select match).FirstOrDefaultAsync();
        }
        public async Task<List<Participer>> GetParticipationsByMatchAsync(int idMatch)
        {
            return await _context.Participer.Where(p=> p.Id_match ==idMatch).ToListAsync();
            
        }
        public async Task<bool>  MatchNumberExistsInRoundAsync(int idRound, int numeroMatch)
        {
            return await _context.Matchs.AnyAsync(m=> m.Id == idRound && m.numero_match == numeroMatch);
        }

       
        public async Task CreateMatchsAsync(List<(Matchs Match, List<string> IdEquipes)> matchs)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                _context.Matchs.AddRange(matchs.Select(s=> s.Match));
                await SaveChangesAsync();
                foreach(var item in matchs)
                {
                    foreach(var idEquipe in item.IdEquipes)
                    {
                        var  participer = new Participer
                       {
                         Id_equipe = idEquipe,
                         score = 0,
                         Id_match = item.Match.Id_match
                       };
                       _context.Participer.Add(participer);
                    }
                }
                await SaveChangesAsync();
                await transaction.CommitAsync();
            }catch{
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task DeleteMatchAsync(Matchs match)
        {
            var participations = await GetParticipationsByMatchAsync(match.Id_match);
            _context.Participer.RemoveRange(participations);
            _context.Matchs.Remove(match);
            await SaveChangesAsync();
        }

        public async Task<Participer?> GetParticipationAsync(int idMatch, string idEquipe)
        {
            return await _context.Participer.FirstOrDefaultAsync(p=> p.Id_match == idMatch && p.Id_equipe == idEquipe);
            
        }
         public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}