using Aux_Claviers_Citoyens.Api.Interface;
using Aux_Claviers_Citoyens.Api.Data;
using Aux_Claviers_Citoyens.Api.DTOs;
using Microsoft.EntityFrameworkCore;
using Aux_Claviers_Citoyens.Api.Enums;
using Aux_Claviers_Citoyens.Api.Models;
using System.Net.WebSockets;
namespace Aux_Claviers_Citoyens.Api.Repository
{
    public class TournoiRepository  : ITournoiRepository
    {
        private readonly AppDbContext _context;
        public TournoiRepository(AppDbContext context)
        {
            _context = context;

        }
        public async Task<List<TournoiAvecJeu>> GetAllTournoisAsync()
        {
           
            var query = from tournoi in _context.Tournoi
                                join jeu in _context.Jeu
                                on tournoi.Id_jeu equals jeu.Id_jeu
                                select new TournoiAvecJeu
                                {
                                  Id_tournoi = tournoi.Id_tournoi,
                                  nom_tournoi =tournoi.nom_tournoi,
                                  status_tournoi = tournoi.status_tournoi,
                                  Id_jeu =tournoi.Id_jeu,
                                  titre_jeu =jeu.titre_jeu,
                                  date_debut = tournoi.date_debut,
                                  date_fin = tournoi.date_fin,
                                  nombre_equipes_max = tournoi.nombre_equipes_max
                                
                                };
            return  await query.ToListAsync();;
        }
        public async Task<TournoiAvecJeu?> GetTournoiByIdAsync(string idTournoi)
        {
           var query =  from jeu in _context.Jeu
                            join tournoi in _context.Tournoi
                            on jeu.Id_jeu equals tournoi.Id_jeu
                            where tournoi.Id_tournoi == idTournoi
                            select new TournoiAvecJeu
                            {
                              titre_jeu = jeu.titre_jeu,
                              Id_tournoi = tournoi.Id_tournoi,
                              nom_tournoi = tournoi.nom_tournoi,
                              status_tournoi = tournoi.status_tournoi,
                              date_debut = tournoi.date_debut,
                              date_fin = tournoi.date_fin,
                              Id_jeu = tournoi.Id_jeu,
                              nombre_equipes_max = tournoi.nombre_equipes_max
                            };
            return await query.FirstOrDefaultAsync();
                      

                            
             
        }

        

        /// Persists a tournament after business validation
        /// has been performed by TournoiService.
        public async Task<Tournoi> CreateTournoiAsync(Tournoi request)
        {
            _context.Tournoi.Add(request);
            await _context.SaveChangesAsync();
            return request;
            
        }

        /// Retrieves a game by its identifier without tracking changes.
        /// Returns null when the game does not exist.
        public async Task<Jeu?> GetJeuByIdAsync(string idJeu){
            return await _context.Jeu.AsNoTracking().FirstOrDefaultAsync(g=> g.Id_jeu == idJeu);
        }
        
        public async Task<Tournoi?> GetTournoiEntityByIdAsync(string idTournoi)
        {
            return await _context.Tournoi.FirstOrDefaultAsync(s=> s.Id_tournoi == idTournoi);
        }
        public async Task SaveChangesAsync(){
            await _context.SaveChangesAsync();
        }
        public async Task DeleteTournoiAsync(string idTournoi)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var idEquipes = await _context.Equipe
                                .Where(e=> e.Id_tournoi == idTournoi)
                                .Select(e=> e.Id_equipe)
                                .ToListAsync();
                var idRound = await _context.Round
                            .Where(r=> r.Id_tournoi == idTournoi)
                            .Select(r=> r.id)
                            .ToListAsync();
                var idMatchs = await _context.Matchs
                            .Where(m=> idRound.Contains(m.Id))
                            .Select(m=> m.Id_match)
                            .ToListAsync();

                var participations = await _context.Participer
                                .Where(p=> idMatchs.Contains(p.Id_match) ||
                                    idEquipes.Contains(p.Id_equipe))
                                .ToListAsync();
                _context.Participer.RemoveRange(participations);

                var appartenances = await _context.l_appartenance
                                    .Where(a=> idEquipes.Contains(a.Id_equipe)) 
                                    .ToListAsync();
                _context.l_appartenance.RemoveRange(appartenances);
                
                await _context.SaveChangesAsync();

                var matchs = await _context.Matchs
                            .Where(m=> idMatchs.Contains(m.Id_match))
                            .ToListAsync();
                            
                _context.Matchs.RemoveRange(matchs);           
                 await _context.SaveChangesAsync();

                var round = await _context.Round
                            .Where(r=> idRound.Contains(r.id))
                            .ToListAsync();
                _context.Round.RemoveRange(round);           

                var equipe = await _context.Equipe
                            .Where(e=> idEquipes.Contains(e.Id_equipe))
                            .ToListAsync();
                _context.Equipe.RemoveRange(equipe); 
                 await _context.SaveChangesAsync();

                var tournoi = await _context.Tournoi
                                .Where(t=> t.Id_tournoi == idTournoi)
                                .ToListAsync();
                _context.Tournoi.RemoveRange(tournoi);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
            
        }


    }
}