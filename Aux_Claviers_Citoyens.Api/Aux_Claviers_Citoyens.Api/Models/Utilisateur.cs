using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Aux_Claviers_Citoyens.Api.Models
{
    
    [Table("utilisateur")]
    public class Utilisateur
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }


        [Column("email")]
        [MaxLength(200)]
        public string? email { get; set; }

        [Column("nom")]
        [MaxLength(60)]
        public string? nom { get; set; }

        [Column("Pwd")]
        [MaxLength(256)]
        public string? Pwd { get; set; }

        [Column("role")]
        [MaxLength(50)]
        public string? role { get; set; }


    }
}