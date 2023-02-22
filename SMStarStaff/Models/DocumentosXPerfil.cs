using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMStarStaff.Models
{
    [Table("DocumentosXPerfil")]
    public class DocumentosXPerfil
    {
        [Key]
        public int DocumentosXPerfil_ID { get; set; }

        public int Perfil_ID { get; set; }
        [ForeignKey(" Perfil_ID")]
        public virtual Perfiles Perfil { get; set; }

        public int Catalogo_Documento_ID { get; set; }

        [ForeignKey("Catalogo_Documento_ID")]
        public virtual Catalogo_Documento Catalogo_Documento { get; set; }

       public DateTime FechaAplicacíon { get; set; }

      
    }
}