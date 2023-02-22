using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMStarStaff.Models
{

    [Table("Catalogo_Actividad_Economica")]
    public class Catalogo_Actividad_Economica
    {
        [Key]
        public int Catalogo_Actividad_ID { get; set; }

        public int Catalogo_Documento_ID { get; set; }
        
        public string Descripcion { get; set; }
        
        public string Estatus { get; set; }

    }
}