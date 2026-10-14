namespace Aux_Claviers_Citoyens.Api.DTOs
{
    public class CreateUtilisateurDto
    {
        public string? email { get;  set; }
        public string? pwd { get; set; }
        public int? id { get; set; }
        public string? role { get; set; }
    }
}
