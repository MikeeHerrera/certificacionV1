using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMStarStaff.Models
{
    [Table("Catalogo_Documento")]
    public class Catalogo_Documento
    {
        [Key]
        public int Catalogo_Documento_ID { get; set; }

        public string Documento { get; set; }

        public int TipoDocumento_ID { get; set; }
        [ForeignKey("TipoDocumento_ID")]
        public virtual TipoDocumento TipoDocumento { get; set; }

        public bool Numero { get; set; }
        public bool Fecha { get; set; }
        public bool Nombre { get; set; }
        public bool InstitucionEmite { get; set; }
        public bool Consejo { get; set; }
        public bool FechaInicioVig { get; set; }
        public bool FechaFinVig { get; set; }
        public bool FechaNacimiento { get; set; }
        public bool Tipo { get; set; }

        public bool QuienVerifica { get; set; }
        public bool LugarVerifica { get; set; }
        public bool TipoVerifica { get; set; }
        public bool FechaVerifica { get; set; }

        public bool Observaciones { get; set; }
        
    }
}