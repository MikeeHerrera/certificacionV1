using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMStarStaff.Models
{
    [Table("Bitacora")]
    public class Bitacora
    {
        [Key]
        public int Bitacora_ID { get; set; }
        public int Registro { get; set; }
        public string Descripcion { get; set; }
        public string UserID { get; set; }
        [ForeignKey("UserID")]
        public virtual ApplicationUser IdApplicationUser { get; set; }
        public DateTime FechaAlta { get; set; } = DateTime.Now;
        public bool Active { get; set; } = true;

    }
}