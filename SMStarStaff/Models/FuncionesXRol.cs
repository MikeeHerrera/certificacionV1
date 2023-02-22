using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMStarStaff.Models
{
    [Table("FuncionesXRol")]
    public class FuncionesXRol
    {
        [Key]
        public int Id_FuncionesXRol { get; set; }
        public int Id_Funcion { get; set; }
        [ForeignKey("Id_Funcion")]
        public virtual Funciones IdFun { get; set; }
        public string Id_Rol { get; set; }
    }
}