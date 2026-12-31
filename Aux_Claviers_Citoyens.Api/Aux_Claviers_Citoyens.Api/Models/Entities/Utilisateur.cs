using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Aux_Claviers_Citoyens.Api.Models.Entities
{
    
    [Table("utilisateur")]
    public class Utilisateur
    {
        public const int MaxEmailLength = 200;
        public const int MaxNameLength = 60;

        [Key]
        [Column("Id")]
        public int Id { get; set; }


        [Column("email")]
        [MaxLength(MaxEmailLength)]
        public string? email { get; set; }

        [Column("nom")]
        [MaxLength(MaxNameLength)]
        public string? nom { get; set; }

        [Column("Pwd")]
        [MaxLength(256)]
        public string? Pwd { get; set; }

        [Column("role")]
        [MaxLength(50)]
        public string? role { get; set; }


    }
}