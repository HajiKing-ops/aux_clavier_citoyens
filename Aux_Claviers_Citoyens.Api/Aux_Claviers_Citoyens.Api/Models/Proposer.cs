using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Aux_Claviers_Citoyens.Api.Models
{
    [Table("proposer")]
    public class Proposer
    {
        [Key]
        [Column("Id_jeu")]
        [MaxLength(36)]
        public string? Id_jeu { get; set; }

        [Column("Id_evenement")]
        public int Id_evenement { get; set; }

        [Column("point_jeu")]
        public int point_jeu { get; set; }
    }
}
