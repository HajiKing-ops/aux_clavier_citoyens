using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Aux_Claviers_Citoyens.Api.Models.Entities
{
    [Table("jeu")]
    public class Jeu
    {
        [Key]
        [Column("Id_jeu")]
        [MaxLength(36)]
        public string? Id_jeu { get; set; }

        [Column("titre_jeu")]
        [MaxLength(50)]
        public string? titre_jeu { get; set; }

        [Column("url_image_jeu")]
        [MaxLength(255)]
        public string? url_image_jeu { get; set; }


    }
}
