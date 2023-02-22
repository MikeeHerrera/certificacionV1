using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SMStarStaff.Models
{
    public class Notificacion
    {
        public int idProveedor { get; set; }
        public int Catalogo_Documento_ID { get; set; }
        public string  nombreProveedor{ get; set; }
        public string  Documento { get; set; }
        public DateTime FechaVigecia { get; set; }
        public bool vencido { get; set; }
        public string tipo { get; set; }
        public string UnidadMedica { get; set; }
        public string RFC { get; set; }
        public string Folio { get; set; }
        public List<string> TipoProveedor { get; set; }
        public string Correo { get; set; }
        public int Documento_ID { get; set; }

    }
}