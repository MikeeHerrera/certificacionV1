using System.Data.Entity;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;

namespace SMStarStaff.Models
{
    // Para agregar datos de perfil del usuario, agregue más propiedades a su clase ApplicationUser. Visite https://go.microsoft.com/fwlink/?LinkID=317594 para obtener más información.
    public class ApplicationUser : IdentityUser
    {
        public string UltimoIngreso { get; set; }
        public string NombreCompleto { get; set; }
        public bool IndAct { get; set; }

        public string Catalogo_Autorizacion_ID { get; set; }
        public async Task<ClaimsIdentity> GenerateUserIdentityAsync(UserManager<ApplicationUser> manager)
        {
            // Tenga en cuenta que el valor de authenticationType debe coincidir con el definido en CookieAuthenticationOptions.AuthenticationType
            var userIdentity = await manager.CreateIdentityAsync(this, DefaultAuthenticationTypes.ApplicationCookie);
            // Agregar aquí notificaciones personalizadas de usuario
            return userIdentity;
        }
    }

    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext()
            : base("DefaultConnection", throwIfV1Schema: false)
        {
            Database.SetInitializer(new MigrateDatabaseToLatestVersion<ApplicationDbContext, Migrations.Configuration>("DefaultConnection"));
        }

        public DbSet<UnidadesMedicas> UnidadesMedicas { get; set; }
        public DbSet<UsuarioxUmedica> UsuarioxUmedica { get; set; }

        public DbSet<Funciones> Funciones { get; set; }
        public DbSet<FuncionesXRol> FuncionesXRol { get; set; }

        public DbSet<AutorizacionesXProveedor> AutorizacionesXProveedor { get; set; }

        public DbSet<DatosGeneralesStarStaf> DatosGeneralesStarStaf { get; set; }

        public DbSet<Documento> Documento { get; set; }

        public DbSet<Catalogo_Autorizacion> Catalogo_Autorizacion { get; set; }

        public DbSet<Catalogo_Ramos> Catalogo_Ramos { get; set; }

        public DbSet<AutorizacionesXUsuario> AutorizacionesXUsuario { get; set; }

        public DbSet<Especialidad> Especialidad { get; set; }

        public DbSet<Jerarquia> Jerarquia { get; set; }
        public DbSet<Catalogo_Actividad_Economica> Catalogo_Actividad_Economica { get; set; }
        public DbSet<Catalogo_Dias_Credito> Catalogo_Dias_Credito { get; set; }

        public DbSet<Perfiles> Perfiles { get; set; }

        public DbSet<TipoAlarma> TipoAlarma { get; set; }

        public DbSet<TipoDocumento> TipoDocumento { get; set; }

        public DbSet<TipoPersona> TipoPersonas { get; set; }

        public DbSet<ConsejoEspecialidad> ConsejoEspecialidad { get; set; }
        public DbSet<Catalogo_Documento> Catalogo_Documento { get; set; }
        public DbSet<ContratosXProveedor> ContratosXProveedor { get; set; }
        public DbSet<AnexosXProveedor> AnexosXProveedor { get; set; }
        public DbSet<CartasXProveedor> CartasXProveedor { get; set; }
        public DbSet<DocumentoXActualizar> DocumentoXActualizar{ get; set; }
        public DbSet<Estado> Estado { get; set; }
        public DbSet<Paises> Paises { get; set; }
        public DbSet<Municipio> Municipio { get; set; }
        public DbSet<PermisosHospital> PermisosHospital { get; set; }
        public DbSet<Estatus> Estatus { get; set; }
        public DbSet<DocumentosXPerfil> DocumentosXPerfil { get; set; }
        public DbSet<EspecialidadesXSolicitud> EspecialidadesXSolicitud { get; set; }
        public DbSet<Bitacora> Bitacora { get; set; }
        public DbSet<Convenio> Convenio { get; set; }
        public DbSet<Bitcomentarios> Bitcomentarios { get; set; }
        public DbSet<ConfiguracionCorreos> ConfiguracionCorreos { get; set; }
        public DbSet<Aseguradoras> Aseguradoras { get; set; }
        public DbSet<MedicosCreden> GetMedicosCreden { get; set; }
        public DbSet<MensajesCorreos> MensajesCorreos { get; set; }
        public DbSet<Configuracion> Configuracion { get; set; }
        public DbSet<ConfigAlarmas> ConfigAlarmas { get; set; }
        public DbSet<Banco> Banco { get; set; }
        public DbSet<ActividadEconomica> ActividadEconomica { get; set; }
        public DbSet<EstructuraAccionaria> EstructuraAccionaria { get; set; }
        public DbSet<ClientesProveedor> ClientesProveedor { get; set; }
        public static ApplicationDbContext Create()
        {

            return new ApplicationDbContext();
        }
    }
}