namespace SMStarStaff.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class catalogos : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Catalogo_Documento",
                c => new
                    {
                        Catalogo_Documento_ID = c.Int(nullable: false, identity: true),
                        Documento = c.String(),
                        TipoDocumento_ID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Catalogo_Documento_ID)
                .ForeignKey("dbo.TipoDocumento", t => t.TipoDocumento_ID, cascadeDelete: true)
                .Index(t => t.TipoDocumento_ID);
            
            CreateTable(
                "dbo.TipoDocumento",
                c => new
                    {
                        TipoDocumento_ID = c.Int(nullable: false, identity: true),
                        Descripcion = c.String(),
                    })
                .PrimaryKey(t => t.TipoDocumento_ID);
            
            CreateTable(
                "dbo.ConsejoEspecialidad",
                c => new
                    {
                        ConsejoEspecialidad_ID = c.Int(nullable: false, identity: true),
                        Descripcion = c.String(),
                    })
                .PrimaryKey(t => t.ConsejoEspecialidad_ID);
            
            CreateTable(
                "dbo.DatosGeneralesStarStaf",
                c => new
                    {
                        NumRegistro = c.Int(nullable: false, identity: true),
                        Estatus_solicitud = c.Int(nullable: false),
                        Interlocutor = c.String(),
                        InterlocutorExt = c.String(),
                        Hospital_id = c.Int(nullable: false),
                        FechaRegistro = c.DateTime(nullable: false),
                        Titulo = c.String(),
                        ComplemNombre = c.String(),
                        Nombre = c.String(),
                        ApellidoPaterno = c.String(),
                        ApellidoMaterno = c.String(),
                        FechaNacimiento = c.DateTime(nullable: false),
                        Direccion = c.String(),
                        Idioma = c.String(),
                        Colonia = c.String(),
                        NoExt = c.String(),
                        NoInt = c.String(),
                        Ciudad = c.Int(nullable: false),
                        Estado_id = c.Int(nullable: false),
                        Municipio_id = c.Int(nullable: false),
                        Región_id = c.Int(nullable: false),
                        CodigoPostal = c.String(),
                        TelCelular = c.String(),
                        TelCasa = c.String(),
                        TelConsultorio1 = c.String(),
                        TelConsultorio2 = c.String(),
                        Email = c.String(),
                        Sexo = c.String(),
                        RFC = c.String(),
                        CURP = c.String(),
                        TipoPersona_id = c.Int(nullable: false),
                        PermisosEnHospital = c.Int(nullable: false),
                        Jerarquía_id = c.Int(nullable: false),
                        PerfilDeMedico_id = c.Int(nullable: false),
                        Comentarios = c.String(),
                        Válidez = c.DateTime(nullable: false),
                        Rant = c.String(),
                        Acreditado = c.Boolean(nullable: false),
                        AutExt = c.Boolean(nullable: false),
                        NoMedico = c.String(),
                        NumPerExt = c.String(),
                        IndInst = c.String(),
                    })
                .PrimaryKey(t => t.NumRegistro);
            
            CreateTable(
                "dbo.Documento",
                c => new
                    {
                        Documento_ID = c.Int(nullable: false, identity: true),
                        NumRegistro = c.Int(nullable: false),
                        Catalogo_Documento_ID = c.Int(nullable: false),
                        NumeroDocumento = c.String(),
                        NombreDocumento = c.String(),
                        FechaDocumento = c.DateTime(nullable: false),
                        Consejo = c.String(),
                        InicioVigencia = c.DateTime(nullable: false),
                        FinVigencia = c.DateTime(nullable: false),
                        NombreEspecialidad = c.String(),
                        GeneroDocumento = c.String(),
                    })
                .PrimaryKey(t => t.Documento_ID)
                .ForeignKey("dbo.Catalogo_Documento", t => t.Catalogo_Documento_ID, cascadeDelete: true)
                .ForeignKey("dbo.DatosGeneralesStarStaf", t => t.NumRegistro, cascadeDelete: true)
                .Index(t => t.NumRegistro)
                .Index(t => t.Catalogo_Documento_ID);
            
            CreateTable(
                "dbo.Especialidad",
                c => new
                    {
                        Especialidad_ID = c.Int(nullable: false, identity: true),
                        Descripcion = c.String(),
                        ConsejoEspecialidad_ID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Especialidad_ID)
                .ForeignKey("dbo.ConsejoEspecialidad", t => t.ConsejoEspecialidad_ID, cascadeDelete: true)
                .Index(t => t.ConsejoEspecialidad_ID);
            
            CreateTable(
                "dbo.Jerarquia",
                c => new
                    {
                        Jerarquia_ID = c.Int(nullable: false, identity: true),
                        Descripcion_Jerarquia = c.String(),
                    })
                .PrimaryKey(t => t.Jerarquia_ID);
            
            CreateTable(
                "dbo.Perfiles",
                c => new
                    {
                        Perfil_ID = c.Int(nullable: false, identity: true),
                        Descripcion_Perfil = c.String(),
                    })
                .PrimaryKey(t => t.Perfil_ID);
            
            CreateTable(
                "dbo.TipoAlarma",
                c => new
                    {
                        TipoAlarma_ID = c.Int(nullable: false, identity: true),
                        Categoria = c.Int(nullable: false),
                        Descripcion = c.String(),
                    })
                .PrimaryKey(t => t.TipoAlarma_ID);
            
            CreateTable(
                "dbo.TipoPersona",
                c => new
                    {
                        TipoPersona_ID = c.Int(nullable: false, identity: true),
                        Descripcion = c.String(),
                    })
                .PrimaryKey(t => t.TipoPersona_ID);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Especialidad", "ConsejoEspecialidad_ID", "dbo.ConsejoEspecialidad");
            DropForeignKey("dbo.Documento", "NumRegistro", "dbo.DatosGeneralesStarStaf");
            DropForeignKey("dbo.Documento", "Catalogo_Documento_ID", "dbo.Catalogo_Documento");
            DropForeignKey("dbo.Catalogo_Documento", "TipoDocumento_ID", "dbo.TipoDocumento");
            DropIndex("dbo.Especialidad", new[] { "ConsejoEspecialidad_ID" });
            DropIndex("dbo.Documento", new[] { "Catalogo_Documento_ID" });
            DropIndex("dbo.Documento", new[] { "NumRegistro" });
            DropIndex("dbo.Catalogo_Documento", new[] { "TipoDocumento_ID" });
            DropTable("dbo.TipoPersona");
            DropTable("dbo.TipoAlarma");
            DropTable("dbo.Perfiles");
            DropTable("dbo.Jerarquia");
            DropTable("dbo.Especialidad");
            DropTable("dbo.Documento");
            DropTable("dbo.DatosGeneralesStarStaf");
            DropTable("dbo.ConsejoEspecialidad");
            DropTable("dbo.TipoDocumento");
            DropTable("dbo.Catalogo_Documento");
        }
    }
}
