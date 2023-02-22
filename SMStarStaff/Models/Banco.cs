using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMStarStaff.Models
{

    [Table("Banco")]
    public class Banco
    {
        [Key]
        public int Banco_ID { get; set; }

        public string CLABE { get; set; }

        public string NombreCorto { get; set; }

        public string RazonSocial { get; set; }


    }
}