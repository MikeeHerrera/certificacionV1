using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace SMStarStaff.Models
{
    [Table("Configuracion")]
    public class Configuracion
    {
        public int Id { get; set; }
        public string Desc { get; set; }
        public bool Valor { get; set; }
        public string Valor1 { get; set; }
        public int Valor2 { get; set; }
    }
}