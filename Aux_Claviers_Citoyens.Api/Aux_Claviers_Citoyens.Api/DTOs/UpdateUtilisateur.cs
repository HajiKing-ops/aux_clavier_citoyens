using Microsoft.AspNetCore.SignalR.Protocol;

namespace Aux_Claviers_Citoyens.Api.DTOs
{
    public class UpdateUtilisateur
    {
        public string nom { get; set; }
        public string login { get; set; }
        public string pwd { get; set; }
    }
}
