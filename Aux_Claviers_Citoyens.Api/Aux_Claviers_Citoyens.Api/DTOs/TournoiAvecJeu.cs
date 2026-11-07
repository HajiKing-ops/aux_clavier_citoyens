using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Aux_Claviers_Citoyens.Api.Enums;

namespace Aux_Claviers_Citoyens.Api.DTOs
{
    /// Represents tournament data combined with its game information.
/// Used for Repository query results; not mapped as a database entity.
    public class TournoiAvecJeu
    {
        public string? Id_tournoi { get; set; }

        public string? nom_tournoi { get; set; }

        public StatutTournoi status_tournoi { get; set; }

        public DateTime? date_debut { get; set; }

        public DateTime? date_fin { get; set; }

        public string? Id_jeu { get; set; }
        public string? titre_jeu { get; set; }
        public int nombre_equipes_max { get; set; }

    }
}
