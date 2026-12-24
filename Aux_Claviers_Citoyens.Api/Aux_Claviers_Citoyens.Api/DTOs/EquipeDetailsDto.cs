namespace Aux_Claviers_Citoyens.Api.DTOs
{
    public class EquipeDetailsDto  : EquipeResponseDto
    {
        public  List<JoueurResponseDto> joueurs {get;set;} = new List<JoueurResponseDto>();
    }
}
