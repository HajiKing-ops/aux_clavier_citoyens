
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Aux_Claviers_Citoyens.Api.Models.Entities
{
    [Table("joueurs")]
    public class Joueurs
    {
        [Key]
        [Column("Id_joueurs")]
        public int Id_joueurs { get; set; }

        [Column("pseudo")]
        [MaxLength(50)]
        public string? pseudo { get; set; }

        [Column("url_avatar")]
        [MaxLength(255)]
        public string? url_avatar { get; set; }

    }
}
