using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMStarStaff.Models
{
    [Table("PermisosHospital")]
    public class PermisosHospital
    {
        [Key]
        public int PermisosHospital_ID { get; set; }

        public int NumRegistro { get; set; }

        [ForeignKey("NumRegistro")]
        public virtual DatosGeneralesStarStaf GetDatosGeneralesStarStaf { get; set; }

        public int Id_UnidadMed { get; set; }
       
    }
}