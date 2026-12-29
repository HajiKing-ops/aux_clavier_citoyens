using Aux_Claviers_Citoyens.Api.Data;
using Aux_Claviers_Citoyens.Api.Interface;
using Aux_Claviers_Citoyens.Api.Models;
using Microsoft.EntityFrameworkCore;
namespace Aux_Claviers_Citoyens.Api.Services;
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
       
        var utilisateur = await _context.Utilisateur.AsNoTracking()
           .FirstOrDefaultAsync(e => e.Id == idUtilisateur);
        if (utilisateur == null)
        { 
            return null;
        }
        switch (utilisateur.role)
        {
            case "Admin":
                return "Administrateur";
            case "Joueur":
                return "Joueur";
            case "Visiteur":
                return "Visiteur";
            default:
                break;
        }
        return null;
    }
}