using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMStarStaff.Models
{
    [Table("ContratosXProveedor")]
    public class ContratosXProveedor
    {
        [Key]
        public int ContratosXProveedor_ID { get; set; }

        public string Concepto { get; set; }

        public DateTime InicioVigencia { get; set; }
        public DateTime FinVigencia { get; set; }
        public int NumRegistro { get; set; }
        public string NombreDocumento { get; set; }
        public bool Validacion { get; set; }
        public string Observaciones { get; set; }
        public DateTime FechaDeRegistro { get; set; }
        public string NombreOriginal { get; set; }
        public int completo { get; set; }
    }
}