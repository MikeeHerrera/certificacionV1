using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMStarStaff.Models
{
    [Table("Estatus")]
    public class Estatus
    {
        [Key]
        public int Estatus_ID { get; set; }

        public string Descripcion { get; set; }

    }
}