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
        public string GrupoCuentas { get; set; }
        public string CuentaAsociada { get; set; }
        public string GrupoTesoreria { get; set; }
        public string GrupoCuenta { get; set; }
        public int Activo { get; set; }
        public float MontoEsperado { get; set; }
    }
}