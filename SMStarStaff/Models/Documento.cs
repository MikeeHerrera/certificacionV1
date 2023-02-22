using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMStarStaff.Models
{
    [Table("Documento")]
    public class Documento
    {
        [Key]
        public int Documento_ID { get; set; }

        public int NumRegistro { get; set; }

        [ForeignKey("NumRegistro")]
        public virtual DatosGeneralesStarStaf GetDatosGeneralesStarStaf { get; set; }

        public int Catalogo_Documento_ID { get; set; }
        [ForeignKey("Catalogo_Documento_ID")]
        public virtual Catalogo_Documento CatDocumento { get; set; }

        public string NumeroDocumento { get; set; }

        public string NombreDocumento { get; set; }

        public Nullable<DateTime> FechaDocumento { get; set; }

        public string Consejo { get; set; }

        public Nullable<DateTime> InicioVigencia { get; set; }

        public Nullable<DateTime> FinVigencia { get; set; }

        public string NombreEspecialidad { get; set; }

        public string GeneroDocumento { get; set; }

        public string NombreOriginal { get; set; }

        public Nullable<DateTime> FechaNacimiento { get; set; }

        public int completo { set; get; }

        public int revisadoDGO { set; get; }

        public int revisadoJur { set; get; }

        public int rechazado { set; get; }

        public int idEspecialidad { set; get; }

        public string QuienVerifica { get; set; }
        public string LugarVerifica { get; set; }
        public string TipoVerifica { get; set; }
        public Nullable<DateTime> FechaVerifica { get; set; }
        public string NombreOriginalVerifica { get; set; }
        public int ifePass { get; set; }

        public string Observaciones { get; set; }

        public bool Validacion { get; set; }
    }
}