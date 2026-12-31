using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;

namespace Aux_Claviers_Citoyens.Api.Models.Entities
{
    [Table("l_appartenance")]
    public class l_appartenance
    {
        [Key]
        [Column("Id_joueurs")]
        public int Id_joueurs { get; set; }

        [Key]
        [Column("Id_equipe")]
        [MaxLength(36)]
        public string? Id_equipe { get; set; }


    }
}
