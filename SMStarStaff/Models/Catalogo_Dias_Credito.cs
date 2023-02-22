using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMStarStaff.Models
{
    [Table("Catalogo_Dias_Credito")]
    public class Catalogo_Dias_Credito
    {
        [Key]
        public int Catalogo_Dias_Credito_ID { get; set; }
        public string CodigoSAP { get; set; }
        public string Descripcion { get; set; }
        public string Descripcion_Corta { get; set; }
    }
}