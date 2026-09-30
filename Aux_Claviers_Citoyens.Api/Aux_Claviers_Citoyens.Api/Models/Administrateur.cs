using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Aux_Claviers_Citoyens.Api.Models
{
    [Table("administrateur")]
    public class Administrateur
    {
            [Key]
            [Column("Id")]
            public int Id { set; get; }
            
        
    }
}
