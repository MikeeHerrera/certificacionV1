using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMStarStaff.Models
{
    [Table("UsuarioxUmedica")]
    public class UsuarioxUmedica
    {
        [Key]
        public int Id_UxUM { get; set; }
        public int Id_UnidadMedica { get; set; }
        [ForeignKey("Id_UnidadMedica")]
        public virtual UnidadesMedicas IdUnidadesMedicas { get; set; }
        public string UserID { get; set; }
        [ForeignKey("UserID")]
        public virtual ApplicationUser IdApplicationUser { get; set; }
    }
}