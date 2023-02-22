using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMStarStaff.Models
{
    [Table("Convenio")]
    public class Convenio
    {
        [Key]
        public int IdConvenio { get; set; }

        public int NumRegistro { get; set; }

        [ForeignKey("NumRegistro")]
        public virtual DatosGeneralesStarStaf GetDatosGeneralesStarStaf { get; set; }

        public string NumAseguradora { get; set; }

        public string Nombre { get; set; }
    }
}