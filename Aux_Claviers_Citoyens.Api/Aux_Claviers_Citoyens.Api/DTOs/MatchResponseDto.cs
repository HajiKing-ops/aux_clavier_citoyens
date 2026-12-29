namespace Aux_Claviers_Citoyens.Api.DTOs
{
    public class MatchResponseDto
    {
        public int idMatch {get;set;}
        public int numeroMatch {get;set;}
        public int idRound {get;set;}
        public List<MatchEquipeDto> equipes {get;set;} = new List<MatchEquipeDto>();
    }
}