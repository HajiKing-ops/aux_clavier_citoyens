using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Aux_Claviers_Citoyens.Api.Enums;
namespace Aux_Claviers_Citoyens.Api.Models.Entities
{
    [Table("tournoi")]
    public class Tournoi
    {
        [Key]
        [Column("Id_tournoi")]
        [MaxLength(36)]
        public string? Id_tournoi { get; set; }

        [Column("nom_tournoi")]
        [MaxLength(50)]
        public string? nom_tournoi { get; set; }

        [Column("status_tournoi")]
        public StatutTournoi status_tournoi { get; set; }

        [Column("date_debut")]
        public DateTime? date_debut { get; set; }

        [Column("date_fin")]
        public DateTime? date_fin { get; set; }

        [Column("Id_jeu")]
        [MaxLength(36)]
        public string? Id_jeu { get; set; }

        [Column("nombre_equipes_max")]
        public int nombre_equipes_max { get; set; }


        


    }
}
