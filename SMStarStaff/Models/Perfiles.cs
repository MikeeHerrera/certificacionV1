using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMStarStaff.Models
{
    [Table("Perfiles")]
    public class Perfiles
    {
        [Key]
        public int Perfil_ID { get; set; }

        public string Descripcion_Perfil { get; set; }

        public int NumEpecialidades { get; set; }

        public string configuracion { get; set; }
    }
}