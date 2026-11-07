using Aux_Claviers_Citoyens.Api.Interface;
using Aux_Claviers_Citoyens.Api.Data;
using Aux_Claviers_Citoyens.Api.DTOs;
using Microsoft.EntityFrameworkCore;
using Aux_Claviers_Citoyens.Api.Enums;
using Aux_Claviers_Citoyens.Api.Models;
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
        

    }
}