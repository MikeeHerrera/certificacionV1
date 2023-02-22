using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System;

namespace SMStarStaff.Models
{
    [Table("AutorizacionesXProveedor")]
    public class AutorizacionesXProveedor
    {
        [Key]
        public int AutorizacionesXProveedor_ID { get; set; }
        public DateTime Fecha { get; set; }
        public string User_ID { get; set; }
        public string Comentario { get; set; }
        public bool Aceptado { get; set; }
        public int Autorizacion { get; set; }
        public int NumRegistro { get; set; }
        public string Tipo { get; set; }
    }
}