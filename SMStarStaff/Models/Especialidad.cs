using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMStarStaff.Models
{
    [Table("Especialidad")]
    public class Especialidad
    {
        [Key]
        public int Especialidad_ID { get; set; }

        public string Descripcion { get; set; }
        public string DescripcionCorta { get; set; }
        public int ConsejoEspecialidad_ID { get; set; }
        [ForeignKey("ConsejoEspecialidad_ID")]
        public virtual ConsejoEspecialidad ConsejoEspecialidad { get; set; }

        public int Activo { get; set; }
    }
}