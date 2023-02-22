using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMStarStaff.Models
{
    [Table("MensajesCorreos")]
    public class MensajesCorreos
    {
        [Key]
        public int Mensaje_ID { get; set; }
        
        public int Estatus_ID { get; set; }
        [ForeignKey("Estatus_ID")]
        public virtual Estatus IdEstatus { get; set; }
        public string Mensaje { get; set; }
        public int Activo { get; set; }

    }
}