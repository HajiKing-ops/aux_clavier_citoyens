using Aux_Claviers_Citoyens.Api.Repository;
using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Results;
using Aux_Claviers_Citoyens.Api.Models;
namespace Aux_Claviers_Citoyens.Api.Interface
{
    public interface ITournoiRepository
    {
        Task<List<TournoiAvecJeu>> GetAllTournoisAsync();
        Task<Tournoi> CreateTournoiAsync (Tournoi request);
        Task<Jeu?> GetJeuByIdAsync(string idJeu);
        Task<TournoiAvecJeu?> GetTournoiByIdAsync(string idTournoi);
        Task<Tournoi?> GetTournoiEntityByIdAsync(string idTournoi);
        Task SaveChangesAsync();
        Task DeleteTournoiAsync(string idTournoi);
    }
}