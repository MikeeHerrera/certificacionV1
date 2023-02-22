using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMStarStaff.Models
{
    [Table("Catalogo_Autorizacion")]
    public class Catalogo_Autorizacion
    {
        [Key]
        public int Catalogo_Autorizacion_ID { get; set; }

        public string Descripcion { get; set; }

        public bool Ind_Activo { get; set; }

        public int Prioridad { get; set; }
        
    }
}