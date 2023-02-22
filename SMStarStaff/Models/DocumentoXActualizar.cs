using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMStarStaff.Models
{
    [Table("DocumentoXActualizar")]
    public class DocumentoXActualizar
    {
        [Key]
        public int DocumentoXActualizar_ID { get; set; }
        public string Documento { get; set; }
        public int Catalogo_Documento_ID { get; set; }
        public int Proveedor_GUID { get; set; }
        public int Documento_ID { get; set; }
    }
}