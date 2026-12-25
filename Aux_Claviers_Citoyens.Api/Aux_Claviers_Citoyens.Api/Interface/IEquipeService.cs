using Aux_Claviers_Citoyens.Api.Models;
using Aux_Claviers_Citoyens.Api.DTOs;
using Aux_Claviers_Citoyens.Api.Results;

namespace Aux_Claviers_Citoyens.Api.Interface
{
    public interface IEquipeService
    {
        Task<ServiceResult<List<EquipeResponseDto>>> GetEquipesByTournoiAsync(string idTournoi);
        Task<ServiceResult<EquipeDetailsDto>> GetEquipeByIdAsync(string idTournoi, string idEquipe);
        Task<ServiceResult<EquipeResponseDto>> CreateEquipeAsync(string idTournoi, CreateEquipeDto request);
        Task<ServiceResult<EquipeResponseDto>> UpdateEquipeAsync( string idTournoi, string idEquipe, UpdateEquipeDto request);
        Task<ServiceResult> DeleteEquipeAsync(string idTournoi, string idEquipe);
        Task<ServiceResult<EquipeDetailsDto>> AddJoueurToEquipeAsync(string idTournoi, string idEquipe, int idJoueur);
        Task<ServiceResult<EquipeDetailsDto>> RemoveJoueurFromEquipeAsync(string idTournoi, string idEquipe, int idJoueur);
    }
}