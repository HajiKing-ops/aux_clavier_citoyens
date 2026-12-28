namespace Aux_Claviers_Citoyens.Api.DTOs
{
    public class RoundResponseDto
    {
        public int id {get;set;}
        public int numero_round {get;set;}
        public string? Id_tournoi {get;set;}
        public List<int> matchs {get;set;} = new List<int>();


    }
}