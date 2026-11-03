using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Interface;
using Aux_Claviers_Citoyens.Api.Results;
using Aux_Claviers_Citoyens.Api.Helpers;
using Aux_Claviers_Citoyens.Api.Models;
namespace Aux_Claviers_Citoyens.Api.Services
{
  public class UtilisateurService : IUtilisateurService
    {
        private readonly IUtilisateurRepository _utilisateurRepository;

        public UtilisateurService(IUtilisateurRepository utilisateurRepository)
        {
            _utilisateurRepository  = utilisateurRepository;
        }
        
        public async Task<ServiceResult<UtilisateurResponseDto>> CreateUtilisateurAsync(CreateUtilisateurDto request)
        {
            var emailExist =  await _utilisateurRepository.CheckUtilisateurAsync(request.email!);
           
            if(emailExist)
            {
                return new ServiceResult<UtilisateurResponseDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "EmailAlreadyExists"
                };
            }

            var pwdHash = PasswordHelper.HashPassword(request.pwd!);
            var query = new Utilisateur
            {
              nom = request.nom,
              Pwd = pwdHash,
              email = request.email  
            };
            
            var added = await _utilisateurRepository.AddUtilisateurAsync(query);

            var respond = new UtilisateurResponseDto
            {
                id = added.Id,
                nom = added.nom,
                email = added.email  
            };
            return new ServiceResult<UtilisateurResponseDto>
            {
                IsSuccess = true,
                Data = respond,
                ErrorCode = null,
            };
        }
        public async Task<ServiceResult<UtilisateurResponseDto>> UpdateUtilisateurAsync(UpdateUtilisateurDto request, int idUtilisateur)
        {
            var utilisateurExits = await _utilisateurRepository.CheckUtilisateurAsyncByID(idUtilisateur);
            if(utilisateurExits == null)
            {
                return new ServiceResult<UtilisateurResponseDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "UserNotFound"
                };
            }
            if(!string.IsNullOrWhiteSpace(request.email))
            {
                utilisateurExits.email = request.email.Trim();
                var emailExist =  await _utilisateurRepository.CheckUtilisateurAsync(request.email!);       
                if(emailExist)
                   {
                        return new ServiceResult<UtilisateurResponseDto>
                            {
                                IsSuccess = false,
                                Data = null,
                                ErrorCode = "EmailAlreadyExists"
                            };
                    }

            }
            if(!string.IsNullOrWhiteSpace(request.nom))
            {
                utilisateurExits.nom = request.nom.Trim();
            }
            if(!string.IsNullOrWhiteSpace(request.pwd))
            {
                if (request.pwd.Length < 8 || request.pwd.Length > 48)
                {
                    return new ServiceResult<UtilisateurResponseDto>
                    {
                        IsSuccess = false,
                        ErrorCode = "InvalidPassword"  
                    };
                }
                utilisateurExits.Pwd = PasswordHelper.HashPassword(request.pwd!);
            }

            var updatedUtilisateur = await _utilisateurRepository.UpdateUtilisateurAsync(utilisateurExits);
            var respond = new UtilisateurResponseDto
            {
                email = updatedUtilisateur.email,
                nom = updatedUtilisateur.nom,
                id = updatedUtilisateur.Id
            };
            return new ServiceResult<UtilisateurResponseDto>
            {
                IsSuccess = true,
                Data = respond,
                ErrorCode = null
            };


        }

        
    }   
}