using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMStarStaff.Models
{
    [Table("ConfiguracionCorreos")]
    public class ConfiguracionCorreos
    {
        [Key]
        public int Configuracion_ID { get; set; }
        //public int? Proceso { get; set; }
        public int? Id_UnidadMedica { get; set; }
        [ForeignKey("Id_UnidadMedica")]
        public virtual UnidadesMedicas IdUnidadesMedicas { get; set; }
        //public int Puesto_Id { get; set; }
        //[ForeignKey("Puesto_Id")]
        //public virtual Bitcomentarios IdPuesto { get; set; }
        //public string Id_Rol { get; set; }
        public string UserID { get; set; }
        [ForeignKey("UserID")]
        public virtual ApplicationUser IdApplicationUser { get; set; }
        public int Estatus_ID { get; set; }
        [ForeignKey("Estatus_ID")]
        public virtual Estatus IdEstatus { get; set; }
        public string link { get; set; }
        public int Activo { get; set; }

    }
}