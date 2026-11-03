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
            /*var UtilisateurExists = await _context.Utilisateur.AsNoTracking().AnyAsync(s=> s.email == request.email);
            if (!UtilisateurExists)
            {
                
            }*/

            //Add it to the database
            _context.Utilisateur.Add(request);
            //Save the changes
            await _context.SaveChangesAsync();

            return request;

        }

        public async Task<bool> CheckUtilisateurAsync(string email)
        {
            return await _context.Utilisateur.AnyAsync(e=> e.email == email);
            
        }
    }
}
