using Aux_Claviers_Citoyens.Api.Interface;
using Aux_Claviers_Citoyens.Api.Data;
using Aux_Claviers_Citoyens.Api.Results;
using Aux_Claviers_Citoyens.Api.Models;
using Microsoft.Owin.Security;
using Microsoft.EntityFrameworkCore;
using MySqlConnector.Logging;
using System.ComponentModel;
using System.Text;
namespace Aux_Claviers_Citoyens.Api.Repository
{
    public class JoueurRepository : IJoueurRepository
    {
        private readonly AppDbContext _context;
        public JoueurRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Joueurs>> GetAllJoueursAsync() 
        {
           return await _context.Joueurs.ToListAsync();
        }
        
        public async Task<Joueurs?> GetJoueurByIdAsync(int IdJoueur)
        {
            return await _context.Joueurs.FirstOrDefaultAsync(j=> j.Id_joueurs == IdJoueur);
        }
        public async Task CreateJoueurAsync(Joueurs request)
        {
            _context.Joueurs.Add(request);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> GetJoueurByPseudoAsync(string pseudo)
        {
            return await _context.Joueurs.AnyAsync(j=> j.pseudo == pseudo);
        }
        public async Task<bool> PseudoExistsForAnotherJoueurAsync(int idJoueur, string pseudo)
        {
            return await _context.Joueurs.AnyAsync(j=> j.Id_joueurs != idJoueur && j.pseudo == pseudo);
        }
        public async Task UpdateJoueurAsync(Joueurs request)
        {
            _context.Joueurs.Add(request);
            await _context.SaveChangesAsync();
        }
        public async Task<bool> IsJoueurUsedByEquipesAsync(int idJoueur)
        {
            return await _context.l_appartenance.AnyAsync(j=> j.Id_joueurs == idJoueur);
        }
        public async Task DeleteJoueurAsync(Joueurs request)
        {
            _context.Remove(request);
            await _context.SaveChangesAsync();
        }
    }
}