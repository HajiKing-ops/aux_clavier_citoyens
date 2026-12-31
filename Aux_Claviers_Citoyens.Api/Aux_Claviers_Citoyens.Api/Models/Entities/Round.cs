using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Aux_Claviers_Citoyens.Api.Models.Entities
{
    [Table("round")]
    public class Round
    {
        [Key]
        [Column("id")]
        public int id { get; set; }

        [Column("numero_round")]
        public int numero_round { get; set;}

        [Column("Id_tournoi")]
        [MaxLength(36)]
        public string? Id_tournoi { get; set; }

    }
}
