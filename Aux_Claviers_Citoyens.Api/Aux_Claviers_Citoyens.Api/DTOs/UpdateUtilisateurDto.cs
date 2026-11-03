using Microsoft.AspNetCore.SignalR.Protocol;

namespace Aux_Claviers_Citoyens.Api.DTOs
{
    public class UpdateUtilisateurDto
    {
        public string? nom { get; set; }
        public string? email { get; set; }
        public string? pwd { get; set; }
    }
}
