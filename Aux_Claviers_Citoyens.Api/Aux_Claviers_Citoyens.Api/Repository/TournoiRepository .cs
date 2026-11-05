using Aux_Claviers_Citoyens.Api.Interface;
using Aux_Claviers_Citoyens.Api.Data;
using Aux_Claviers_Citoyens.Api.Models;
using Microsoft.EntityFrameworkCore;
namespace Aux_Claviers_Citoyens.Api.Repository
{
    public class TournoiRepository  : ITournoiRepository
    {
        private readonly AppDbContext _context;
        public TournoiRepository(AppDbContext context)
        {
            _context = context;

        }
        public async Task<List<Tournoi>> GetAllTournoisAsync()
        {
            var listTournoi = await _context.Tournoi.AsNoTracking().ToListAsync();
            return listTournoi;
        }
    }
}