using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Aux_Claviers_Citoyens.Api.Models
{
    [Table("tournoi")]
    public class Tournoi
    {
        [Key]
        [Column("Id_tournoi")]
        public int Id_tournoi { get; set; }

        [Column("nom_tournoi")]
        [MaxLength(50)]
        public string? nom_tournoi { get; set; }

        [Column("status_tournoi")]
        public int status_tournoi { get; set; }

        [Column("date_debut")]
        public DateTime? date_debut { get; set; }

        [Column("date_fin")]
        public DateTime? date_fin { get; set; }

        [Column("Jeu_tournoi")]
        [MaxLength(50)]
        public string? Jeu_tournoi { get; set; }

        [Column("Id_jeu")]
        public int Id_jeu { get; set; }


    }
}
