using System.Net.Quic;
using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Interface;
using Aux_Claviers_Citoyens.Api.Models;
using Aux_Claviers_Citoyens.Api.Results;
namespace Aux_Claviers_Citoyens.Api.Services
{
    public class JoueurService : IJoueurService
    {
        private readonly IJoueurRepository _joueurRepository;

        public JoueurService(IJoueurRepository joueurRepository)
        {
            _joueurRepository = joueurRepository;
        }

        public async Task<ServiceResult<List<JoueurResponseDto>>> GetAllJoueursAsync()
        {
           var joueurs = await _joueurRepository.GetAllJoueursAsync();
           var responseJoueurs = new List<JoueurResponseDto>();
           foreach(var joueur in joueurs)
            {
                var joueurDto = new JoueurResponseDto
                {
                  Id_joueurs = joueur.Id_joueurs,
                  pseudo = joueur.pseudo,
                  url_avatar = joueur.url_avatar  
                };
                responseJoueurs.Add(joueurDto);
            }
            return new ServiceResult<List<JoueurResponseDto>>
            {
              IsSuccess = true,
              Data = responseJoueurs,
              ErrorCode = null,
            };
        }
        public async Task<ServiceResult<JoueurResponseDto>> GetJoueurByIdAsync(int IdJoueur)
        {
            if(IdJoueur <= 0)
            {
                return new ServiceResult<JoueurResponseDto>
                {
                  Data = null,
                  IsSuccess = false,
                  ErrorCode = "InvalidJoueurId" 
                };
            }
            var joueur = await _joueurRepository.GetJoueurByIdAsync(IdJoueur);
            if(joueur == null)
            {
                return new ServiceResult<JoueurResponseDto>
                {
                  Data = null,
                  IsSuccess = false,
                  ErrorCode = "JoueurNotFound" 
                };
            }
            var joueurDto = new JoueurResponseDto
            {
                
                  Id_joueurs = joueur.Id_joueurs,
                  pseudo = joueur.pseudo,
                  url_avatar = joueur.url_avatar  
            };
            return new ServiceResult<JoueurResponseDto>
            {
                Data = joueurDto,
                IsSuccess = true,
                ErrorCode = null
            };
        }
        public async Task<ServiceResult<JoueurResponseDto>> CreateJoueurAsync(CreateJoueurDto request)
        {
            if(string.IsNullOrWhiteSpace(request.pseudo))
            {
                return new ServiceResult<JoueurResponseDto>
                {
                  Data = null,
                  IsSuccess = false,
                  ErrorCode = "EmptyPseudo"
                };
            }
            if(request.pseudo.Length > 50)
            {
                return new ServiceResult<JoueurResponseDto>
                {
                  Data = null,
                  IsSuccess = false,
                  ErrorCode = "PseudoTooLong"
                };
            }
            if(request.url_avatar != null)
            {
                if(request.url_avatar.Length > 255)
                {
                  return new ServiceResult<JoueurResponseDto>
                    {
                        Data = null,
                        IsSuccess = false,
                        ErrorCode = "AvatarTooLong"
                    };  
                }
            }
            

            var pseudoExists = await _joueurRepository.GetJoueurByPseudoAsync(request.pseudo);
            if(pseudoExists)
            {
                return new ServiceResult<JoueurResponseDto>
                {
                  Data = null,
                  IsSuccess = false,
                  ErrorCode = "PseudoExists"
                };
            }
            var joueur = new Joueurs
            {
                pseudo = request.pseudo
            };
            if(request.url_avatar != null)
            {
                joueur.url_avatar = request.url_avatar;
            }
            await _joueurRepository.CreateJoueurAsync(joueur);
            return new ServiceResult<JoueurResponseDto>
            {
                ErrorCode = null,
                IsSuccess = true,
                Data = new JoueurResponseDto
                {
                    pseudo = joueur.pseudo,
                    Id_joueurs = joueur.Id_joueurs,
                    url_avatar = joueur.url_avatar
                }
            };
        
        }
        
        public async Task<ServiceResult<JoueurResponseDto>> UpdateJoueurAsync(int idJoueur, UpdateJoueurDto request)
        {

            if(idJoueur <= 0)
            {
                return new ServiceResult<JoueurResponseDto>
                {
                  Data = null,
                  IsSuccess = false,  
                  ErrorCode= "InvalidJoueurId"
                };
            }
            if(request.pseudo == null && request.url_avatar == null)
            {
                return new ServiceResult<JoueurResponseDto>
                    {
                        Data = null,
                        IsSuccess = false,
                        ErrorCode = "NoFieldsToUpdate"
                    };  
            }
            var joueur = await _joueurRepository.GetJoueurByIdAsync(idJoueur);
            if(joueur == null)
            {
                return new ServiceResult<JoueurResponseDto>
                {
                  Data = null,
                  IsSuccess = false,
                  ErrorCode = "JoueurNotFound" 
                };
            }
            if(request.pseudo != null)
            {
                if(request.pseudo.Length > 50)
                {
                    return new ServiceResult<JoueurResponseDto>
                    {
                        Data = null,
                        IsSuccess = false,
                        ErrorCode = "PseudoTooLong"
                    };
                }
                if(string.IsNullOrWhiteSpace(request.pseudo))
                {
                    return new ServiceResult<JoueurResponseDto>
                    {
                        Data = null,
                        IsSuccess = false,
                        ErrorCode = "EmptyPseudo"
                    };
                }
                var pseudoExists = await _joueurRepository.PseudoExistsForAnotherJoueurAsync(idJoueur, request.pseudo);
                if (pseudoExists)
                {
                  return new ServiceResult<JoueurResponseDto>
                    {
                    Data = null,
                    IsSuccess = false,
                    ErrorCode = "PseudoExists"
                    };  
                }
            }
            
            if(request.url_avatar != null)
            {
                if(request.url_avatar.Length > 255)
                {
                  return new ServiceResult<JoueurResponseDto>
                    {
                        Data = null,
                        IsSuccess = false,
                        ErrorCode = "AvatarTooLong"
                    };  
                }
                if(request.url_avatar == "")
                {
                    joueur.url_avatar = null;
                }else { joueur.url_avatar = request.url_avatar;}
            }   

            
            if(request.pseudo != null)
            {
                joueur.pseudo = request.pseudo;
            }
            await _joueurRepository.UpdateJoueurAsync(joueur);
            return new ServiceResult<JoueurResponseDto>
            {
              IsSuccess = true,
              Data = new JoueurResponseDto
              {
                Id_joueurs = joueur.Id_joueurs,
                pseudo = joueur.pseudo,
                url_avatar = joueur.url_avatar
              }
            };
        }
        public async Task<ServiceResult> DeleteJoueurAsync(int idJoueur)
        {
            if(idJoueur <= 0)
            {
                return new ServiceResult
                {
                  IsSuccess = false,  
                  ErrorCode= "InvalidJoueurId"
                };
            }
             var joueur = await _joueurRepository.GetJoueurByIdAsync(idJoueur);
            if(joueur == null)
            {
                return new ServiceResult
                {
                  IsSuccess = false,
                  ErrorCode = "JoueurNotFound" 
                };
            }
            var belongsToTeam = await _joueurRepository.IsJoueurUsedByEquipesAsync(idJoueur);
            if(belongsToTeam)
            {
                return new ServiceResult
                {
                  IsSuccess = false,
                  ErrorCode = "JoueurBelongsToTeam" 
                };
            }
            await _joueurRepository.DeleteJoueurAsync(joueur);
            return new ServiceResult
            {
              IsSuccess = true,
              ErrorCode = null  
            };
        }

    }
}