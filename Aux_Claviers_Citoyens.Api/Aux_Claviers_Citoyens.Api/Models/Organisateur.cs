using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Aux_Claviers_Citoyens.Api.Models
{
    [Table("organisateur")]
    public class Organisateur
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }
    }
}
