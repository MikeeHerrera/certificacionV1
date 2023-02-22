using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace SMStarStaff.Models
{
    [Table("ConfigAlarmas")]
    public class ConfigAlarmas
    {
        [Key]
        public int Id { set; get; }
        public int anio { set; get; }=5;
    }
}