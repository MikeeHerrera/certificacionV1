using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMStarStaff.Models
{
    [Table("CartasXProveedor")]
    public class CartasXProveedor
    {
        [Key]
        public int CartaXProveedor_ID { get; set; }
        public int NumRegistro { get; set; }
        public string NombreDocumento { get; set; }
        public bool Validacion { get; set; }
        public string Observaciones { get; set; }
        public DateTime FechaDeRegistro { get; set; }
        public string NombreOriginal { get; set; }
        public int completo { get; set; }
    }
}