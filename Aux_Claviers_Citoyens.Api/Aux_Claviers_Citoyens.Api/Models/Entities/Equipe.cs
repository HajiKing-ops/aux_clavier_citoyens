using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Aux_Claviers_Citoyens.Api.Models.Entities
{
    [Table("equipe")]
    public class Equipe
    {
        [Key]
        [Column("Id_equipe")]
        [MaxLength(36)]
        public string? Id_equipe { get; set;}

        [Column("nom_equipe")]
        [MaxLength(50)]
        public string? nom_equipe { get; set; }

        [Column("url_image_equipe")]
        [MaxLength(256)]
        public string? url_image_equipe { get; set; }

        [Column("point_equipe")]
        public int point_equipe { get; set; }

        [Column("Id_tournoi")]
        [MaxLength(36)]
        public string? Id_tournoi {  get; set; }
    }
}
