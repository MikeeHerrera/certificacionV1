using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace SMStarStaff.Models
{
    [Table("Aseguradoras")]
    public class Aseguradoras
    {
        [Key]
        public int Id { set; get; }
        public string NumAseguradora { set; get; }
        public string Nombre { set; get; }
        public string Rfc { set; get; }

    }
}