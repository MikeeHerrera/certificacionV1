using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMStarStaff.Models
{
    [Table("UnidadesMedicas")]
    public class UnidadesMedicas
    {
        [Key]
        public int Id_UnidadMed { get; set; }
        public string Codigo { get; set; }
        public string NombreUnidad { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string LicSanitaria { get; set; }
        public bool Ind_Activo { get; set; }
        public string Abreviacion { get; set; }
    }
}