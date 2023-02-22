using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMStarStaff.Models
{
    public class ProveedorEspecialidad
    {
        public int NumReg { get; set; }
        public string Folio { get; set; }
        public int UnidadMedica{ get; set; }
        public string NombreProveedor { get; set; }
        public string MontoAnual { get; set; }
        public string MontoEsperado { get; set; }
        public string Correo { get; set; }
        public int Especialidad { get; set; }
        public string EspecialidadDescripcion { get; set; }
        public string EspecialidadMontoEsperado { get; set; }
        public int NumeroRegistro { get; set; }
    }
}