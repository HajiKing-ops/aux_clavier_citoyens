using Aux_Claviers_Citoyens.Api.Data;
using Microsoft.EntityFrameworkCore;
namespace Aux_Claviers_Citoyens.Api.Service;
//Resolves the application role of a user from role-specific tables
public class RoleService : IRoleService
{
    private readonly AppDbContext _context;

    public RoleService(AppDbContext context)
    {
        _context = context;
    }

    // Returns the first matching role for the given user, or null if no role is found    
    public async Task<string?> GetUserRoleAsync(int idUtilisateur)
    {
        var isJoueurs = await _context.Joueurs.AsNoTracking()
           .AnyAsync(e => e.Id_joueurs == idUtilisateur);

        if (isJoueurs)
            return "Etudiant";

        var isAdmin = await _context.Administrateur.AsNoTracking()
            .AnyAsync(r => r.Id == idUtilisateur);

        if (isAdmin)
            return "Enseignant"; 
        return null;

    }
}