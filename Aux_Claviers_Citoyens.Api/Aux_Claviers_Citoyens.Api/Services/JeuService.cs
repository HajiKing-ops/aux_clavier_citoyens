using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Interface;
using Aux_Claviers_Citoyens.Api.Models;
using Aux_Claviers_Citoyens.Api.Repository;
using Aux_Claviers_Citoyens.Api.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Query.Internal;

namespace Aux_Claviers_Citoyens.Api.Services
{
    public class JeuService : IJeuService
    {
        private readonly IJeuRepository _jeuRepository;

        public JeuService(IJeuRepository jeuRepository)
        {
            _jeuRepository = jeuRepository;
        }

        public async Task<ServiceResult<List<JeuResponseDto>>> GetAllJeuxAsync()
        {
            var listJeu = await _jeuRepository.GetAllJeuxAsync();
            var listJeuDto = new List<JeuResponseDto>();
            foreach(var jeu in listJeu)
            {
                var dto = new JeuResponseDto
                {
                  Id_jeu = jeu.Id_jeu,
                  titre_jeu = jeu.titre_jeu,
                  url_image_jeu = jeu.url_image_jeu
                };
                listJeuDto.Add(dto);
            }
            return new ServiceResult<List<JeuResponseDto>>
            {
              IsSuccess = true,
              Data = listJeuDto,  
              ErrorCode = null
            };
        }
        public async Task<ServiceResult<JeuResponseDto?>> GetJeuByIdAsync(string idJeu)
        {
             if(!Guid.TryParse(idJeu, out _))
            {
                return new ServiceResult<JeuResponseDto?>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "InvalidJeuId"
                };
            }
            var jeu = await _jeuRepository.GetJeuByIdAsync(idJeu);
            if(jeu == null)
            {
                return new ServiceResult<JeuResponseDto?>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "NoGame"
                };
            }
            var jeudto = new JeuResponseDto
            {
                Id_jeu = jeu.Id_jeu,
                titre_jeu = jeu.titre_jeu,
                url_image_jeu = jeu.url_image_jeu
            };
            return new ServiceResult<JeuResponseDto?>
            {
                IsSuccess = true,
                Data = jeudto,
                ErrorCode = null
            };
        }
        public async Task<ServiceResult<JeuResponseDto>> CreateJeuAsync(CreateJeuDto request)
        {
            if (string.IsNullOrWhiteSpace(request.titre_jeu))
            {
                return new ServiceResult<JeuResponseDto>
                {
                    ErrorCode = "titreEmpty",
                    Data = null,
                    IsSuccess = false
                };
            }
            if(request.titre_jeu.Count() <= 50)
            {
                return new ServiceResult<JeuResponseDto>
                    {
                        ErrorCode = "MaxTitre",
                        Data = null,
                        IsSuccess = false
                    };
            }

        
            if (string.IsNullOrWhiteSpace(request.url_image_jeu))
            {
                return new ServiceResult<JeuResponseDto>
                {
                    ErrorCode = "imageEmpty",
                    Data = null,
                    IsSuccess = false
                };
            }

            if(request.url_image_jeu.Count() <= 255)
            {
                return new ServiceResult<JeuResponseDto>
                    {
                        ErrorCode = "maxImage",
                        Data = null,
                        IsSuccess = false
                    };
            }
            var jeu = new Jeu
            {
              titre_jeu = request.titre_jeu,
              Id_jeu = Guid.NewGuid().ToString(),
              url_image_jeu = request.url_image_jeu  
            };
            var jeuExist = await _jeuRepository.GetJeuByName(jeu.titre_jeu);
            if (jeuExist)
            {
                return new ServiceResult<JeuResponseDto>
                {
                    ErrorCode = "GameExists",
                    Data = null,
                    IsSuccess = false
                };
            }
            await _jeuRepository.CreateJeuAsync(jeu);
            return new ServiceResult<JeuResponseDto>
            {
              IsSuccess = true,
              Data = new JeuResponseDto
              {
                titre_jeu = jeu.titre_jeu,
                url_image_jeu = jeu.url_image_jeu,
                Id_jeu = jeu.Id_jeu
              },
              ErrorCode = null
            };
        }

        public async Task<ServiceResult<JeuResponseDto>> UpdateJeuAsync(UpdateJeuDto request)
        {
            if (string.IsNullOrWhiteSpace(request.titre_jeu))
            {
                return new ServiceResult<JeuResponseDto>
                {
                    ErrorCode = "titreEmpty",
                    Data = null,
                    IsSuccess = false
                };
            }
            if(request.titre_jeu.Count() <= 50)
            {
                return new ServiceResult<JeuResponseDto>
                    {
                        ErrorCode = "MaxTitre",
                        Data = null,
                        IsSuccess = false
                    };
            }

        
            if (string.IsNullOrWhiteSpace(request.url_image_jeu))
            {
                return new ServiceResult<JeuResponseDto>
                {
                    ErrorCode = "imageEmpty",
                    Data = null,
                    IsSuccess = false
                };
            }

            if(request.url_image_jeu.Count() <= 255)
            {
                return new ServiceResult<JeuResponseDto>
                    {
                        ErrorCode = "maxImage",
                        Data = null,
                        IsSuccess = false
                    };
            }
            var jeuExist = await _jeuRepository.GetJeuByIdAsync(request.titre_jeu);
            if (jeuExist == null)
            {
                return new ServiceResult<JeuResponseDto>
                {
                    ErrorCode = "GameNotExists",
                    Data = null,
                    IsSuccess = false
                };
            }
            
            jeuExist.Id_jeu = request.Id_jeu;
            jeuExist.titre_jeu = request.titre_jeu;
            jeuExist.url_image_jeu = request.url_image_jeu;
            await _jeuRepository.UpdateJeuAsync(jeuExist);

            return new ServiceResult<JeuResponseDto>
            {
                IsSuccess = true,
                Data  = new JeuResponseDto
                {
                    Id_jeu = jeuExist.Id_jeu,
                    titre_jeu = jeuExist.titre_jeu,
                    url_image_jeu = jeuExist.url_image_jeu
                },
                ErrorCode = null,
            };
        }

        

        
    } 
}