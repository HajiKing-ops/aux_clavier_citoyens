using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Aux_Claviers_Citoyens.Api.Models
{
    [Table("evenement")]
    public class Evenement
    {
        [Key]
        [Column("Id_evenement")]
        public int Id_evenement { get; set; }

        [Column("libelle")]
        [MaxLength(50)]
        public string? libelle { get; set; }

        [Column("evenement_point_jeu")]
        public int evenement_point_jeu { get; set; }
    }
}
