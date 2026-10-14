using Aux_Claviers_Citoyens.Api.Data;
using Aux_Claviers_Citoyens.Api.Models;
using Aux_Claviers_Citoyens.Api.Repository.Interfaces;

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
    }
}
