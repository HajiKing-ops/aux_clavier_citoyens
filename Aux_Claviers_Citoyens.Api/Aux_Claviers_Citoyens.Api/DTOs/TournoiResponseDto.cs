using Aux_Claviers_Citoyens.Api.Enums;
namespace Aux_Claviers_Citoyens.Api.DTOs
{
    public class TournoiResponseDto
    {
        public string? Id_tournoi {get; set;}
        public string? nom_tournoi {get; set;}
        public StatutTournoi status_tournoi {get;set;}
        public DateTime? date_debut {get;set;}
        public DateTime? date_fin {get;set;}
        public string? Id_jeu{get;set;}
        public string? titre_jeu {get;set;} 
        public int nombre_equipes_max {get;set;}
    }
}