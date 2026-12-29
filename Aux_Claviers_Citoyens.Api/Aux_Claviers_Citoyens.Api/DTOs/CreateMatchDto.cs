namespace Aux_Claviers_Citoyens.Api.DTOs
{
    public class CreateMatchDto
    {
        public int numeroMatch {get;set;}
        public List<string> equipes {get;set;} = new List<string>();
    }
}