using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMStarStaff.Models
{

    [Table("ActividadEconomica")]
    public class ActividadEconomica
    {
        [Key]
        public int Actividad_ID { get; set; }

        public int Documento_ID { get; set; }
        
        public string Descripcion { get; set; }
        
        public string Estatus { get; set; }

        public int Catalogo_Actividad_ID { get; set; }

    }
}