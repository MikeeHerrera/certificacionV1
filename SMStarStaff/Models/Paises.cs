using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMStarStaff.Models
{

    [Table("Paises")]
    public class Paises
    {
        [Key]
        public int Pais_ID { get; set; }

        public string Iso { get; set; }

        public string Descripcion { get; set; }


    }
}