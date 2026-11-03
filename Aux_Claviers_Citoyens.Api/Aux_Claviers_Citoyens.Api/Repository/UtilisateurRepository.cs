using Aux_Claviers_Citoyens.Api.Data;
using Aux_Claviers_Citoyens.Api.Models;
using Aux_Claviers_Citoyens.Api.Interface;
using Microsoft.EntityFrameworkCore;

namespace Aux_Claviers_Citoyens.Api.Repository
{
    public class UtilisateurRepository : IUtilisateurRepository
    {
        private readonly AppDbContext _context;
        public UtilisateurRepository(AppDbContext context)
        {
            _context = context;

        }

        public async Task<Utilisateur> AddUtilisateurAsync(Utilisateur request)
        {
            

            //Add it to the database
            _context.Utilisateur.Add(request);
            //Save the changes
            await _context.SaveChangesAsync();

            return request;

        }

        public async Task<Utilisateur> UpdateUtilisateurAsync(Utilisateur request)
        {
            await _context.SaveChangesAsync();
            return request;
            
        }
        public async Task<bool> CheckUtilisateurAsync(string email)
        {
            return await _context.Utilisateur.AnyAsync(e=> e.email == email);
            
        }
        public async Task<Utilisateur?> CheckUtilisateurAsyncByID(int id)
        {
            return await _context.Utilisateur.FirstOrDefaultAsync(i=> i.Id == id);
        }

    }
}
