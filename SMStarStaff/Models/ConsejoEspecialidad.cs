using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMStarStaff.Models
{
    [Table("ConsejoEspecialidad")]
    public class ConsejoEspecialidad
    {
        [Key]
        public int ConsejoEspecialidad_ID { get; set; }

        public string Descripcion { get; set; }
    }
}