
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Aux_Claviers_Citoyens.Api.Models
{
    [Table("joueurs")]
    public class Joueurs
    {
        [Key]
        [Column("Id_joueurs")]
        public int Id_joueurs { get; set; }

        [Column("equipe")]
        [MaxLength(50)]
        public string? equipe { get; set; }

        [Column("pseudo")]
        [MaxLength(50)]
        public string? pseudo { get; set; }

        [Column("url_avatar")]
        [MaxLength(255)]
        public string? url_avatar { get; set; }

        [Column("Id_equipe")] 
        public int Id_equipes { get; set; }

        [Column("Id")]
        public int Id { get; set; }

    }
}
