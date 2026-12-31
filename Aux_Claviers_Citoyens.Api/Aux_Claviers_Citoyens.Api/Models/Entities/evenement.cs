using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Aux_Claviers_Citoyens.Api.Models.Entities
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
    }
}
