using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMStarStaff.Models
{
    [Table("AutorizacionesXUsuario")]
    public class AutorizacionesXUsuario
    {
        [Key]
        public int AutorizacionesXUsuario_ID { get; set; }

        public string User_ID { get; set; }

        public int Catalogo_Autorizacion_ID { get; set; }
    }
}