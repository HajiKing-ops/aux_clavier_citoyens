using Microsoft.AspNetCore.SignalR.Protocol;

namespace Aux_Claviers_Citoyens.Api.DTOs
{
    public class UpdateUtilisateur
    {
        public string role { get; set; }
        public string email { get; set; }
        public string pwd { get; set; }
    }
}
