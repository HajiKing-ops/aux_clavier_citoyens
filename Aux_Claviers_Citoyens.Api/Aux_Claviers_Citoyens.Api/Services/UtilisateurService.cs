using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Interface;
using Aux_Claviers_Citoyens.Api.Results;
using Aux_Claviers_Citoyens.Api.Helpers;
using Aux_Claviers_Citoyens.Api.Models;
using System.ComponentModel.DataAnnotations;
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
            var lengthError = GetProfileLengthError(request.email, request.nom);
            if (lengthError != null)
            {
                return new ServiceResult<UtilisateurResponseDto> { ErrorCode = lengthError };
            }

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
              email = request.email,
              role = "Visiteur"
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
            if(request == null || (string.IsNullOrWhiteSpace(request.email)&&string.IsNullOrWhiteSpace(request.nom)&& string.IsNullOrWhiteSpace(request.pwd)))
            {
                return new ServiceResult<UtilisateurResponseDto>
                {
                    IsSuccess = false,
                    ErrorCode ="InvalidInput"
                };
            }
            var lengthError = GetProfileLengthError(request.email, request.nom);
            if (lengthError != null)
            {
                return new ServiceResult<UtilisateurResponseDto> { ErrorCode = lengthError };
            }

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
            

            
            if(!string.IsNullOrWhiteSpace(request.email) 
                && !string.Equals(request.email.Trim(),
                utilisateurExits.email,
                StringComparison.OrdinalIgnoreCase))
            {
                var email = request.email.Trim();    
                var emailExist =  await _utilisateurRepository.CheckUtilisateurAsync(email);       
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
            
            if(request.pwd != null)
            {
                if (string.IsNullOrWhiteSpace(request.pwd) || request.pwd.Length < 8 || request.pwd.Length > 48)
                {
                    return new ServiceResult<UtilisateurResponseDto>
                    {
                        IsSuccess = false,
                        ErrorCode = "InvalidPassword"  
                    };
                }
            }

            if(!string.IsNullOrWhiteSpace(request.email))
            {
                utilisateurExits.email = request.email.Trim();
            }
            
            if(!string.IsNullOrWhiteSpace(request.nom))
            {
                utilisateurExits.nom = request.nom.Trim();
            }
            if(request.pwd != null)
            {
                utilisateurExits.Pwd = PasswordHelper.HashPassword(request.pwd);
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

        private static string? GetProfileLengthError(string? email, string? nom)
        {
            if (email?.Trim().Length > Utilisateur.MaxEmailLength)
            {
                return "EmailTooLong";
            }

            if (nom?.Trim().Length > Utilisateur.MaxNameLength)
            {
                return "UserNameTooLong";
            }

            return null;
        }

        public async Task<ServiceResult<UtilisateurResponseDto>> GetUtilisateurByIdAsync(int id)
        {
            if(id <= 0)
            {
                return new ServiceResult<UtilisateurResponseDto>
                {
                    IsSuccess = false,
                    ErrorCode = "invalidId"
                };
            }
            var utilisateur = await  _utilisateurRepository.CheckUtilisateurAsyncByID(id);
            if(utilisateur == null)
            {
                return new ServiceResult<UtilisateurResponseDto>
                {
                    IsSuccess = false,
                    ErrorCode  = "UserNotFound"
                };
            }
            var query = new UtilisateurResponseDto
            {
                id = utilisateur.Id,
                nom = utilisateur.nom,
                email = utilisateur.email                
            };

            return new ServiceResult<UtilisateurResponseDto>
            {
                IsSuccess = true,
                Data = query,
                ErrorCode = null,

            };
        }

        
    }   
}