using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMStarStaff.Models
{
    [Table("EspecialidadesXSolicitud")]
    public class EspecialidadesXSolicitud
    {
        [Key]
        public int EspecialidadesXSolicitud_ID { get; set; }

        public int NumRegistro { get; set; }

        [ForeignKey("NumRegistro")]
        public virtual DatosGeneralesStarStaf GetDatosGeneralesStarStaf { get; set; }

        public int Especialidad_ID { get; set; }

        [ForeignKey("Especialidad_ID")]
        public virtual Especialidad Especialidad { get; set; }

        public string ProveedorSAP_ID { get; set; }

        public string MontoEsperado { get; set; }
        public string MontoAnual { get; set; }

    }
}