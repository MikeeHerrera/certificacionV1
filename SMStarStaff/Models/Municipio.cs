using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMStarStaff.Models
{

    [Table("Municipio")]
    public class Municipio
    {
        [Key]
        public int Municipio_ID { get; set; }

        public int Estado_ID { get; set; }
        //[ForeignKey("Estado_ID")] 
        //public virtual Estado Estados { get; set; }

        public string Descripcion { get; set; }


    }
}