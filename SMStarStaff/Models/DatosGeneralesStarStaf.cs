using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMStarStaff.Models
{

    [Table("DatosGeneralesStarStaf")]
    public class DatosGeneralesStarStaf
    {
        [Key]
        public int NumRegistro { get; set; }

        public int Estatus_ID { get; set; }
        [ForeignKey("Estatus_ID")]
        public virtual Estatus Estatus { get; set; }

        public string folio { get; set; }

        public int Id_UnidadMed { get; set; }
        [ForeignKey("Id_UnidadMed")]
        public virtual UnidadesMedicas UnidadesMedicas { get; set; }

        public DateTime FechaRegistro { get; set; }

        public string IdMedico { get; set; }

        public string Nombre { get; set; }

        public string ApellidoPaterno { get; set; }

        public string ApellidoMaterno { get; set; }

        public DateTime FechaNacimiento { get; set; }

        public string Direccion { get; set; }

        public string Colonia { get; set; }

        public string NoExt { get; set; }

        public string NoInt { get; set; }

        public string Ciudad { get; set; }

        public int? Estado_ID { get; set; }
        [ForeignKey("Estado_ID")]
        public virtual Estado Estado { get; set; }

        public int? Municipio_ID { get; set; }
        [ForeignKey("Municipio_ID")]
        public virtual Municipio Municipio { get; set; }

        public string CodigoPostal { get; set; }

        public string TelCelular { get; set; }

        public string TelCasa { get; set; }

        public string TelConsultorio1 { get; set; }

        public string TelConsultorio2 { get; set; }

        public string Email { get; set; }

        public string Sexo { get; set; }

        public string RFC { get; set; }

        public string CURP { get; set; }

        public int TipoPersona_ID { get; set; }

        public int PermisosEnHospital { get; set; }

        public int Jerarquia_ID { get; set; }
        [ForeignKey("Jerarquia_ID")]
        public virtual Jerarquia Jerarquia { get; set; }

        public int Perfil_ID { get; set; }
        [ForeignKey("Perfil_ID")]
        public virtual Perfiles Perfil { get; set; }

        public string Comentarios { get; set; }

        public string Nacionalidad { get; set; }

        public int CredencialGenerada { get; set; }

        public int EnvioDatos { set; get; }//si esta en 1 se envia a autorizacion, de lo contrario se envia directo a service desk

        public Nullable<DateTime> FechaModi { get; set; }

        public Nullable<DateTime> FechaPermisos { get; set; }//fecha cuando se le asignan los permisos de jerarquia, es cuando pasa a estatus 8, cuando juridico lo aprueba

        public Nullable<DateTime> FechaSAP { get; set; }//cuando se exporta y se guarda con status de SAP, ES CUANDO Pasa de status 8 a 9

        public int UnidadTerminoRegistro{set;get;}

        public int Pais_ID { get; set; }
        [ForeignKey("Pais_ID")]
        public virtual Paises Pais { get; set; }
        public bool ListaNegra { get; set; }
        public string NombreComercial { get; set; }
        public string RazonSocial { get; set; }
        public string GiroEmpresa { get; set; }
        public string MontoAnual { get; set; }
        public string DiasCredito { get; set; }
        public bool DiasCheck { get; set; }
        public DateTime Antiguedad { get; set; }
        public int Tipo_Distribuidor { get; set; }
        public bool CorreoAbierto { get; set; }
        public string ProveedorGUID { get; set; }
        public int Autorizacion { get; set;}
        public DateTime? ExpiryDate { get; set; }
        public string MontoEsperado { get; set; }
        public string ProveedorSAP { get; set; }
        public string AnioEjercicio { get; set; }
        public DatosGeneralesStarStaf() {
            EnvioDatos = 0;
        }
    }
}