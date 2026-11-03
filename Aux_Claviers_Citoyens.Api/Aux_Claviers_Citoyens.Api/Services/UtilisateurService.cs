using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Interface;
using Aux_Claviers_Citoyens.Api.Results;
using Aux_Claviers_Citoyens.Api.Data;
using Aux_Claviers_Citoyens.Api.Helpers;
using Aux_Claviers_Citoyens.Api.Models;
using Microsoft.EntityFrameworkCore;
namespace Aux_Claviers_Citoyens.Api.Services
{
  public class UtilisateurService
    {
        private readonly IUtilisateurRepository _utilisateurRepository;
        private readonly AppDbContext _context;

        public UtilisateurService(IUtilisateurRepository utilisateurRepository, AppDbContext context)
        {
            _utilisateurRepository  = utilisateurRepository;
            _context = context;
        }
        
        public async Task<ServiceResult<UtilisateurResponseDto>> CreateUtilisateurAsync(CreateUtilisateurDto request)
        {
            
            var pwdHash = PasswordHelper.HashPassword(request.pwd!);
            var query = new Utilisateur
            {
              nom = request.nom,
              Pwd = pwdHash,
              email = request.email  
            };
            _context.Utilisateur.Add(query);
            await _context.SaveChangesAsync();
            var respond = new UtilisateurResponseDto
            {
                id = query.Id,
                nom = query.nom,
                email = query.email  
            };
            return new ServiceResult<UtilisateurResponseDto>
            {
                IsSuccess = true,
                Data = respond,
                ErrorCode = null,
            };
        }
    }   
}