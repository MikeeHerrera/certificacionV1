using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMStarStaff.Models
{

    [Table("TipoAlarma")]
    public class TipoAlarma
    {
        [Key]
        public int TipoAlarma_ID { get; set; }

        public int Categoria { get; set; }

        public string Descripcion { get; set; }


    }
}