using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Aux_Claviers_Citoyens.Api.Models.Entities
{
    [Table("matchs")]
    public class Matchs
    {
        [Key]
        [Column("Id_match")]
        public int Id_match { get; set; }

        [Column("numero_match")]
        public int numero_match { get; set; }

        [Column("Id")]
        public int Id { get; set; }

    }
}
