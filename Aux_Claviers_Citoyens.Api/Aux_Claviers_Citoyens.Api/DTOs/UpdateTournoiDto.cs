using Aux_Claviers_Citoyens.Api.Enums;
namespace Aux_Claviers_Citoyens.Api.DTOs
{
    public class UpdateTournoiDto{
        public string? nom_tournoi { get; set; }
        public string? Id_jeu { get; set; }
        public StatutTournoi? status_tournoi { get; set; }
    }

}