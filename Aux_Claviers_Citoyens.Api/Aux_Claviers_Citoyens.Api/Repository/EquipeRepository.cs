using Aux_Claviers_Citoyens.Api.Interface;
using Aux_Claviers_Citoyens.Api.Data;
using Aux_Claviers_Citoyens.Api.Models;
using Microsoft.EntityFrameworkCore;
namespace Aux_Claviers_Citoyens.Api.Repository
{
    public class EquipeRepository : IEquipeRepository
    {
        private readonly AppDbContext _context;
        public EquipeRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Equipe>> GetEquipesByTournoiAsync(string idTournoi)
        {
            return await _context.Equipe.Where(e=> e.Id_tournoi == idTournoi).ToListAsync();
        }
        public async Task<Equipe?> GetEquipeByIdAsync(string idTournoi, string idEquipe)
        {
            return await _context.Equipe.FirstOrDefaultAsync(e=> e.Id_equipe == idEquipe && e.Id_tournoi == idTournoi);
        }
        public async Task<List<Joueurs>> GetJoueursByEquipeAsync(string idEquipe)
        {
            return await (from l_appartenance in _context.l_appartenance
                         join joueurs in _context.Joueurs
                         on l_appartenance.Id_joueurs equals joueurs.Id_joueurs
                         where l_appartenance.Id_equipe == idEquipe
                         select joueurs).ToListAsync();
        }
        public async Task CreateEquipeAsync(Equipe request)
        {
            _context.Equipe.Add(request);
            await _context.SaveChangesAsync();
        }
        public async Task<bool> EquipeNameExistsInTournoiAsync(string idTournoi, string nomEquipe)
        {
            return await _context.Equipe.AnyAsync(e=> e.Id_tournoi == idTournoi && e.nom_equipe == nomEquipe);
        }
        public async Task<int> CountEquipesByTournoiAsync(string idTournoi)
        {
            return await _context.Equipe.Where(e=> e.Id_tournoi ==idTournoi).CountAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
        public async Task<bool> EquipeNameExistsForAnotherEquipeAsync(string idTournoi, string idEquipe, string nomEquipe)
        {
            return await _context.Equipe.AnyAsync(e=> e.Id_tournoi == idTournoi && e.nom_equipe == nomEquipe && e.Id_equipe != idEquipe);
        }   
        public async Task<bool> IsEquipeUsedByMatchsAsync(string idEquipe)
        {
            return await _context.Participer.AnyAsync(p=> p.Id_equipe == idEquipe);
        }
        public async Task DeleteEquipeAsync(Equipe request)
        {
            var appartenances = await _context.l_appartenance
                                    .Where(a=> request.Id_equipe == a.Id_equipe) 
                                    .ToListAsync();
                _context.l_appartenance.RemoveRange(appartenances);
                _context.Equipe.Remove(request); 
               await SaveChangesAsync();
        }
        public async Task<bool> IsJoueurRegisteredInTournoiAsync(string idTournoi, int idJoueurs )
        {
            return await (from appartenances in _context.l_appartenance
                            join equipe in _context.Equipe
                            on appartenances.Id_equipe equals equipe.Id_equipe
                            where appartenances.Id_joueurs == idJoueurs && equipe.Id_tournoi == idTournoi select appartenances).AnyAsync();
        }
        public async Task AddJoueurToEquipeAsync(l_appartenance request)
        {
            _context.l_appartenance.Add(request);
            await SaveChangesAsync();
        }
        public async Task<l_appartenance?> GetJoueurMembershipAsync (string idEquipe, int idJoueur)
        {
            return await _context.l_appartenance.FirstOrDefaultAsync(l=> l.Id_equipe == idEquipe && l.Id_joueurs == idJoueur);
        }
        public async Task RemoveJoueurFromEquipeAsync(l_appartenance request)
        {
            _context.l_appartenance.Remove(request);
            await SaveChangesAsync();
        }

    }
}