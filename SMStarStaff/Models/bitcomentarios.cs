using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMStarStaff.Models
{
    [Table("Bitcomentarios")]
    public class Bitcomentarios
    {
        [Key]
        public int Comentario_ID { get; set; }

        
        public int NumRegsitro { get; set; }
        [ForeignKey("NumRegsitro")]
        public virtual DatosGeneralesStarStaf IDNumRegistro { get; set; }
        public int JerarquiaID { get; set; }
        public int status { get; set; }
        public string UserID { get; set; }
        [ForeignKey("UserID")]
        public virtual ApplicationUser IdApplicationUser { get; set; }
        public System.DateTime Fecha { get; set; }//(now)
        public string Comentario { get; set; }

    }
}