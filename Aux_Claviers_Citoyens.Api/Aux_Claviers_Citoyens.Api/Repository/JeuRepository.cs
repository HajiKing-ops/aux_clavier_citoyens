using Aux_Claviers_Citoyens.Api.Interface;
using Aux_Claviers_Citoyens.Api.Data;
using Aux_Claviers_Citoyens.Api.Results;
using Aux_Claviers_Citoyens.Api.Models;
using Microsoft.Owin.Security;
using Microsoft.EntityFrameworkCore;
using MySqlConnector.Logging;
using System.ComponentModel;
namespace Aux_Claviers_Citoyens.Api.Repository
{
    public class JeuRepository : IJeuRepository
    {
        private readonly AppDbContext _context;
        public JeuRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Jeu>> GetAllJeuxAsync()
        {
            return await _context.Jeu.ToListAsync();
        }
        
        public async Task<Jeu?> GetJeuByIdAsync(string idJeu)
        {
            return await _context.Jeu.Where(j=> j.Id_jeu == idJeu).FirstOrDefaultAsync();
            
        }
        
        public async Task CreateJeuAsync(Jeu request)
        {
            _context.Jeu.Add(request);
            await _context.SaveChangesAsync();
        }
        public async Task<bool> GetJeuByName(string nameJeu)
        {
            return await _context.Jeu.AnyAsync(j=> j.titre_jeu == nameJeu);
        }
        public async Task UpdateJeuAsync(Jeu request)
        {
            await _context.SaveChangesAsync();

        }

    
    }
}

