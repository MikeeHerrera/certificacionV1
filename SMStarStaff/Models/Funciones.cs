using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMStarStaff.Models
{
    [Table("Funciones")]
    public class Funciones
    {
        [Key]
        public int Id_Funcion { get; set; }
        public string NombreCorto { get; set; }
        public string Nombre { get; set; }
        public bool Ind_Activo { get; set; }
    }
}