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


        [Column("Login")]
        [MaxLength(50)]
        public string? Login { get; set; }

        [Column("Pwd")]
        [MaxLength(256)]
        public string? Pwd { get; set; }

        [Column("nom")]
        [MaxLength(250)]
        public string? nom{ get; set; }

    }
}