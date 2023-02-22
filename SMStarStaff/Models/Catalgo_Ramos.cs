using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMStarStaff.Models
{
    [Table("Catalogo_Ramos")]
    public class Catalogo_Ramos
    {
        [Key]
        public int Catalogo_Ramos_ID { get; set; }

        public string CodigoSAP { get; set; }
        
        public string Descripcion { get; set; }

    }
}