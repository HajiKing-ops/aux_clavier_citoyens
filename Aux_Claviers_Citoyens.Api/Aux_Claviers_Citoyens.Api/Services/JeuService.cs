using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Interface;
using Aux_Claviers_Citoyens.Api.Models;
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
            if(listJeu == null)
            {
                return new ServiceResult<List<JeuResponseDto>>
                {
                  IsSuccess= false,
                  Data = null,
                  ErrorCode ="NoGame"  
                };
            }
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
    } 
}