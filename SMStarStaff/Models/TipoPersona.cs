using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMStarStaff.Models
{
    [Table("TipoPersona")]
    public class TipoPersona
    {
        [Key]
        public int TipoPersona_ID { get; set; }

        public string Descripcion { get; set; }

        
    }
}