using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMStarStaff.Models
{

    [Table("ClientesProveedor")]
    public class ClientesProveedor
    {
        [Key]
        public int Cliente_Proveedor_ID { get; set; }
        public int Usuario_ID { get; set; }

        public string Monto { get; set; }
        public string Cliente { get; set; }
        public string URL { get; set; }

    }
}