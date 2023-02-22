using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMStarStaff.Models
{
    [Table("Jerarquia")]
    public class Jerarquia
    {
        [Key]
        public int Jerarquia_ID { get; set; }

        public string idSAP { get; set; }

        public string ValorSAP { get; set; }

        public string Descripcion_Jerarquia { get; set; }

        public int Activo { get; set; }
    }
}