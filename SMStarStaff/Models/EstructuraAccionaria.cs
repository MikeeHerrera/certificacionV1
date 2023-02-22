using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMStarStaff.Models
{

    [Table("EstructuraAccionaria")]
    public class EstructuraAccionaria
    {
        [Key]
        public int Accionista_ID { get; set; }

        public int Usuario_ID { get; set; }

        public string Estructura { get; set; }

        public string Capital { get; set; }


    }
}