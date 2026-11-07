namespace Aux_Claviers_Citoyens.Api.DTOs
{
    public class CreateTournoiDto
    {
        public string? nom_tournoi{get; set;}
        public string? Id_jeu{get; set;}
        public int nombre_equipes {get;set;}
    }
}
