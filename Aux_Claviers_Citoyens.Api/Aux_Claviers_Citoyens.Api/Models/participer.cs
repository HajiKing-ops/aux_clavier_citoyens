using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Aux_Claviers_Citoyens.Api.Models
{
    [Table("participer")]
    public class Participer
    {
        [Key]
        [Column("Id_equipe")]
        [MaxLength(36)]
        public string? Id_equipe { get; set; }

        [Column("Id_match")]
        public int Id_match { get; set; }

        [Column("score")]        
        public int score { get; set; }
        

    }
}
