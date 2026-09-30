using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Aux_Claviers_Citoyens.Api.Models
{
    [Table("round")]
    public class Round
    {
        [Key]
        [Column("Id_round")]
        public int Id_round { get; set; }

        [Column("numero_round")]
        public int numero_round { get; set;}

        [Column("round_tournoi")]
        [MaxLength(50)]
        public string? round_tournoi { get; set; }

        [Column("Id_tournoi")]
        public int Id_tournoi { get; set; }

    }
}
