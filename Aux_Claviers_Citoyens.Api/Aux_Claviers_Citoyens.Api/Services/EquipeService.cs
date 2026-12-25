using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Interface;
using Aux_Claviers_Citoyens.Api.Models;
using Aux_Claviers_Citoyens.Api.Repository;
using Aux_Claviers_Citoyens.Api.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Query.Internal;

namespace Aux_Claviers_Citoyens.Api.Services
{
    public class EquipeService : IEquipeService
    {
        private readonly IEquipeRepository _equipeRepository;
        private readonly IJoueurRepository  _joueurRepository;
        private readonly ITournoiRepository _tournoiRepository;

        public EquipeService(IEquipeRepository equipeRepository, ITournoiRepository tournoiRepository, IJoueurRepository joueurRepository)
        {
            _equipeRepository = equipeRepository;
            _tournoiRepository = tournoiRepository;
            _joueurRepository = joueurRepository;
        }   

        public async Task<ServiceResult<List<EquipeResponseDto>>> GetEquipesByTournoiAsync(string idTournoi)
        {
            if(!Guid.TryParse(idTournoi, out _))
            {
                return new ServiceResult<List<EquipeResponseDto>>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "InvalidTournamentId"
                };
            }
            var tournoi = await _tournoiRepository.GetTournoiEntityByIdAsync(idTournoi);
            if(tournoi == null)
            {
                return new ServiceResult<List<EquipeResponseDto>>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "TournoiNotFound"
                };
            }
            var equipes = await _equipeRepository.GetEquipesByTournoiAsync(idTournoi);
            var equipeDto = new List<EquipeResponseDto>();
            foreach(var equipe in equipes)
            {
                var dto = new EquipeResponseDto
                {
                    Id_equipe = equipe.Id_equipe,
                    nom_equipe = equipe.nom_equipe,
                    url_image_equipe = equipe.url_image_equipe,
                    point_equipe = equipe.point_equipe,
                    Id_tournoi = equipe.Id_tournoi,
                };
                equipeDto.Add(dto);
            }
            return new ServiceResult<List<EquipeResponseDto>>
            {
                IsSuccess = true,
                ErrorCode = null,
                Data = equipeDto
            };
        }
        public async Task<ServiceResult<EquipeDetailsDto>> GetEquipeByIdAsync(string idTournoi, string idEquipe)
        {
            if(!Guid.TryParse(idTournoi, out _))
            {
                return new ServiceResult<EquipeDetailsDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "InvalidTournamentId"
                };
            }
            if(!Guid.TryParse(idEquipe, out _))
            {
                return new ServiceResult<EquipeDetailsDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "InvalidEquipeId"
                };
            }
            var tournoi = await _tournoiRepository.GetTournoiEntityByIdAsync(idTournoi);
            if(tournoi == null)
            {
                return new ServiceResult<EquipeDetailsDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "TournoiNotFound"
                };
            }
            var equipe = await _equipeRepository.GetEquipeByIdAsync(idTournoi,idEquipe);
            if(equipe == null)
            {
                return new ServiceResult<EquipeDetailsDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "EquipeNotFound"
                };
            }
            var equipeDetailsDto = await BuildEquipeDetailsDtoAsync(equipe);
            return new ServiceResult<EquipeDetailsDto>
            {
              IsSuccess = true,
              Data = equipeDetailsDto,
              ErrorCode = null,  
            };
        }

        public async Task<ServiceResult<EquipeResponseDto>> CreateEquipeAsync(string idTournoi, CreateEquipeDto request)
        {
            if(!Guid.TryParse(idTournoi, out _))
            {
                return new ServiceResult<EquipeResponseDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "InvalidTournamentId"
                };
            }
            if(string.IsNullOrWhiteSpace(request.nom_equipe))
            {
                return new ServiceResult<EquipeResponseDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "EmptyEquipeName"
                };
            }
            if(request.nom_equipe.Length > 50)
            {
                return new ServiceResult<EquipeResponseDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "EquipeNameTooLong"
                };
            }
            if(string.IsNullOrWhiteSpace(request.url_image_equipe))
            {
                return new ServiceResult<EquipeResponseDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "EmptyImage"
                };
            }
            if(request.url_image_equipe.Length > 256)
            {
                return new ServiceResult<EquipeResponseDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "ImageTooLong"
                };
            }
            var tournoi = await _tournoiRepository.GetTournoiEntityByIdAsync(idTournoi);
            if(tournoi == null)
            {
                return new ServiceResult<EquipeResponseDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "TournoiNotFound"
                };
            }
            if(tournoi.status_tournoi != Enums.StatutTournoi.Planifie)
            {
                return new ServiceResult<EquipeResponseDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "TournamentRegistrationClosed"
                };
            }
            var equipeNomExists = await _equipeRepository.EquipeNameExistsInTournoiAsync(idTournoi, request.nom_equipe);
            if(equipeNomExists)
            {
                return new ServiceResult<EquipeResponseDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "EquipeNameExists"
                };
            }
            var nombreEquipesActuelles = await _equipeRepository.CountEquipesByTournoiAsync(idTournoi);
            if(nombreEquipesActuelles >= tournoi.nombre_equipes_max)
            {
                return new ServiceResult<EquipeResponseDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "TournamentCapacityReached"
                };
            }
            var equipe = new Equipe
            {
                Id_equipe = Guid.NewGuid().ToString(),
                nom_equipe = request.nom_equipe,
                url_image_equipe = request.url_image_equipe,
                point_equipe     = 0,
                Id_tournoi = idTournoi
            };

            await _equipeRepository.CreateEquipeAsync(equipe);
            return new ServiceResult<EquipeResponseDto>
            {
              IsSuccess = true,
              Data = new EquipeResponseDto
              {
                Id_equipe =  equipe.Id_equipe,
                nom_equipe = equipe.nom_equipe,
                url_image_equipe = equipe.url_image_equipe,
                point_equipe = equipe.point_equipe,
                Id_tournoi = equipe.Id_tournoi
              },
              ErrorCode = null, 
            };
        }
        
        public async Task<ServiceResult<EquipeResponseDto>> UpdateEquipeAsync( string idTournoi, string idEquipe, UpdateEquipeDto request)
        {
            if(!Guid.TryParse(idTournoi, out _))
            {
                return new ServiceResult<EquipeResponseDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "InvalidTournamentId"
                };
            }
            if(!Guid.TryParse(idEquipe, out _))
            {
                return new ServiceResult<EquipeResponseDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "InvalidEquipeId"
                };
            }
            if(request.nom_equipe == null)
            {
                return new ServiceResult<EquipeResponseDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "NoFieldsToUpdate"
                };
            }
            if(string.IsNullOrWhiteSpace(request.nom_equipe))
            {
                return new ServiceResult<EquipeResponseDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "EmptyEquipeName"
                };
            }
            if(request.nom_equipe.Length > 50)
            {
                return new ServiceResult<EquipeResponseDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "EquipeNameTooLong"
                };
            }
            var tournoi = await _tournoiRepository.GetTournoiEntityByIdAsync(idTournoi);
            if(tournoi == null)
            {
                return new ServiceResult<EquipeResponseDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "TournoiNotFound"
                };
            }
            var equipe = await _equipeRepository.GetEquipeByIdAsync(idTournoi,idEquipe);
            if(equipe == null)
            {
                return new ServiceResult<EquipeResponseDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "EquipeNotFound"
                };
            }
            var equipeNomExists = await _equipeRepository.EquipeNameExistsForAnotherEquipeAsync(idTournoi, idEquipe, request.nom_equipe);
            if(equipeNomExists)
            {
                return new ServiceResult<EquipeResponseDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "EquipeNameExists"
                };
            }

            equipe.nom_equipe = request.nom_equipe;
            await _equipeRepository.SaveChangesAsync();
            return new ServiceResult<EquipeResponseDto>
            {
              IsSuccess = true,
              Data = new EquipeResponseDto
              {
                  Id_equipe = equipe.Id_equipe,
                  Id_tournoi = equipe.Id_tournoi,
                  url_image_equipe = equipe.url_image_equipe,
                  nom_equipe = equipe.nom_equipe,
                  point_equipe = equipe.point_equipe,

              }  
            };
        }

        public async Task<ServiceResult> DeleteEquipeAsync(string idTournoi, string idEquipe)
        {
            if(!Guid.TryParse(idTournoi, out _))
            {
                return new ServiceResult
                {
                    IsSuccess = false,
                    ErrorCode = "InvalidTournamentId"
                };
            }
            if(!Guid.TryParse(idEquipe, out _))
            {
                return new ServiceResult
                {
                    IsSuccess = false,
                    ErrorCode = "InvalidEquipeId"
                };
            }
            var tournoi = await _tournoiRepository.GetTournoiEntityByIdAsync(idTournoi);
            if(tournoi == null)
            {
                return new ServiceResult
                {
                    IsSuccess = false,
                    ErrorCode = "TournoiNotFound"
                };
            }
            var equipe = await _equipeRepository.GetEquipeByIdAsync(idTournoi,idEquipe);
            if(equipe == null)
            {
                return new ServiceResult
                {
                    IsSuccess = false,
                    ErrorCode = "EquipeNotFound"
                };
            }
            var isEquipeUsedByMatchs = await _equipeRepository.IsEquipeUsedByMatchsAsync(idEquipe);
            if(isEquipeUsedByMatchs)
            {
                return new ServiceResult
                {
                    IsSuccess = false,
                    ErrorCode = "EquipeUsedByMatchs"
                };
            }
            await _equipeRepository.DeleteEquipeAsync(equipe);
            return new ServiceResult
                {
                    IsSuccess = true,
                    ErrorCode = null
                }; 
        }

        public async Task<ServiceResult<EquipeDetailsDto>> AddJoueurToEquipeAsync(string idTournoi, string idEquipe, int idJoueur)
        {
            if(!Guid.TryParse(idTournoi, out _))
            {
                return new ServiceResult<EquipeDetailsDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "InvalidTournamentId"
                };
            }
            if(!Guid.TryParse(idEquipe, out _))
            {
                return new ServiceResult<EquipeDetailsDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "InvalidEquipeId"
                };
            }
            if(idJoueur <= 0)
            {
                return new ServiceResult<EquipeDetailsDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "InvalidJoueurId"
                };
            }
            var tournoi = await _tournoiRepository.GetTournoiEntityByIdAsync(idTournoi);
            if(tournoi == null)
            {
                return new ServiceResult<EquipeDetailsDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "TournoiNotFound"
                };
            }
            var equipe = await _equipeRepository.GetEquipeByIdAsync(idTournoi,idEquipe);
            if(equipe == null)
            {
                return new ServiceResult<EquipeDetailsDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "EquipeNotFound"
                };
            }
            var joueur = await _joueurRepository.GetJoueurByIdAsync(idJoueur);
            if(joueur == null)
            {
                return new ServiceResult<EquipeDetailsDto>
                {
                  IsSuccess = false,
                  Data = null,
                  ErrorCode = "JoueurNotFound" 
                };
            }
            var joueurAlreadyRegistered = await _equipeRepository.IsJoueurRegisteredInTournoiAsync(idTournoi, idJoueur);
            if(joueurAlreadyRegistered)
            {
                return new ServiceResult<EquipeDetailsDto>
                {
                  IsSuccess = false,
                  Data = null,
                  ErrorCode = "JoueurAlreadyRegisteredInTournoi" 
                };
            }
            var appartenances = new l_appartenance
            {
              Id_equipe = idEquipe,
              Id_joueurs = idJoueur  
            };
            await _equipeRepository.AddJoueurToEquipeAsync(appartenances);
            var equipeDetailsDto = await BuildEquipeDetailsDtoAsync(equipe);

            return new ServiceResult<EquipeDetailsDto>
            {
                IsSuccess = true,
                Data = equipeDetailsDto,
                ErrorCode = null
            };

        }

        public async Task<ServiceResult<EquipeDetailsDto>> RemoveJoueurFromEquipeAsync(string idTournoi, string idEquipe, int idJoueur)
        {
            if(!Guid.TryParse(idTournoi, out _))
            {
                return new ServiceResult<EquipeDetailsDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "InvalidTournamentId"
                };
            }
            if(!Guid.TryParse(idEquipe, out _))
            {
                return new ServiceResult<EquipeDetailsDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "InvalidEquipeId"
                };
            }
            if(idJoueur <= 0)
            {
                return new ServiceResult<EquipeDetailsDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "InvalidJoueurId"
                };
            }
            var tournoi = await _tournoiRepository.GetTournoiEntityByIdAsync(idTournoi);
            if(tournoi == null)
            {
                return new ServiceResult<EquipeDetailsDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "TournoiNotFound"
                };
            }
            var equipe = await _equipeRepository.GetEquipeByIdAsync(idTournoi,idEquipe);
            if(equipe == null)
            {
                return new ServiceResult<EquipeDetailsDto>
                {
                    IsSuccess = false,
                    Data = null,
                    ErrorCode = "EquipeNotFound"
                };
            }
            var joueur = await _joueurRepository.GetJoueurByIdAsync(idJoueur);
            if(joueur == null)
            {
                return new ServiceResult<EquipeDetailsDto>
                {
                  IsSuccess = false,
                  Data = null,
                  ErrorCode = "JoueurNotFound" 
                };
            }
            var joueurMembership = await _equipeRepository.GetJoueurMembershipAsync(idEquipe, idJoueur);
            if(joueurMembership == null)
            {
                return new ServiceResult<EquipeDetailsDto>
                {
                  IsSuccess = false,
                  Data = null,
                  ErrorCode = "JoueurNotInEquipe" 
                };
            }
            await _equipeRepository.RemoveJoueurFromEquipeAsync(joueurMembership);
            var equipeDetailsDto = await BuildEquipeDetailsDtoAsync(equipe);

            return new ServiceResult<EquipeDetailsDto>
            {
                IsSuccess = true,
                Data = equipeDetailsDto,
                ErrorCode = null
            };
        }


















        private async Task<EquipeDetailsDto> BuildEquipeDetailsDtoAsync(Equipe equipe)
        {
            var joueurs = await _equipeRepository.GetJoueursByEquipeAsync(equipe.Id_equipe);
            var joueursResponseDto = new List<JoueurResponseDto>();
            foreach(var joueur in joueurs)
            {
                var dto = new JoueurResponseDto
                {
                  Id_joueurs =  joueur.Id_joueurs,
                  pseudo = joueur.pseudo,
                  url_avatar = joueur.url_avatar
                };
                joueursResponseDto.Add(dto);
            }

            var equipeDetailsDto = new EquipeDetailsDto
            {
                Id_equipe = equipe.Id_equipe,
                nom_equipe = equipe.nom_equipe,
                url_image_equipe = equipe.url_image_equipe,
                point_equipe = equipe.point_equipe,
                Id_tournoi = equipe.Id_tournoi,
                joueurs  = joueursResponseDto
            };
            return equipeDetailsDto;
        }

        
    }
}