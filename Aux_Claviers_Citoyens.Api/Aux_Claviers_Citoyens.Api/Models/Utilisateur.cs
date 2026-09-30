using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Aux_Claviers_Citoyens.Api.Models
{
    // Represents the base user account shared by all application roles
    [Table("utilisateur")]
    public class utilisateur
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }


        [Column("Nom")]
        [MaxLength(50)]
        public string? Nom { get; set; }


        [Column("Prenom")]
        [MaxLength(50)]
        public string? Prenom { get; set; }

        [Column("Login")]
        [MaxLength(50)]
        public string? Login { get; set; }

        [Column("Pwd")]
        [MaxLength(256)]
        public string? Pwd { get; set; }

    }
}