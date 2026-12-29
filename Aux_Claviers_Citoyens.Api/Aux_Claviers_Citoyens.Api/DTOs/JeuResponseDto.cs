using System.Diagnostics.Contracts;

namespace Aux_Claviers_Citoyens.Api.DTOs
{
    public class JeuResponseDto
    {
        public string? Id_jeu { get; set; }
        public string? titre_jeu { get; set; }
        public string? url_image_jeu { get; set; }
    }
}