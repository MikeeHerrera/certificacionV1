using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMStarStaff.Models
{

    [Table("Estado")]
    public class Estado
    {
        [Key]
        public int Estado_ID { get; set; }

        public string Region { get; set; }

        public string ClaveCURP { get; set; }

        public string Descripcion { get; set; }


    }
}