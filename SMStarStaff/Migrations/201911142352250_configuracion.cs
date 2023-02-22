namespace SMStarStaff.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class configuracion : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.DocumentosXPerfil",
                c => new
                    {
                        DocumentosXPerfil_ID = c.Int(nullable: false, identity: true),
                        Perfil_ID = c.Int(nullable: false),
                        Catalogo_Documento_ID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.DocumentosXPerfil_ID)
                .ForeignKey("dbo.Catalogo_Documento", t => t.Catalogo_Documento_ID, cascadeDelete: true)
                .ForeignKey("dbo.Perfiles", t => t.Perfil_ID, cascadeDelete: true)
                .Index(t => t.Perfil_ID)
                .Index(t => t.Catalogo_Documento_ID);
            
            CreateTable(
                "dbo.EspecialidadesXSolicitud",
                c => new
                    {
                        EspecialidadesXSolicitud_ID = c.Int(nullable: false, identity: true),
                        NumRegistro = c.Int(nullable: false),
                        Especialidad_ID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.EspecialidadesXSolicitud_ID)
                .ForeignKey("dbo.Especialidad", t => t.Especialidad_ID, cascadeDelete: true)
                .ForeignKey("dbo.DatosGeneralesStarStaf", t => t.NumRegistro, cascadeDelete: true)
                .Index(t => t.NumRegistro)
                .Index(t => t.Especialidad_ID);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.EspecialidadesXSolicitud", "NumRegistro", "dbo.DatosGeneralesStarStaf");
            DropForeignKey("dbo.EspecialidadesXSolicitud", "Especialidad_ID", "dbo.Especialidad");
            DropForeignKey("dbo.DocumentosXPerfil", "Perfil_ID", "dbo.Perfiles");
            DropForeignKey("dbo.DocumentosXPerfil", "Catalogo_Documento_ID", "dbo.Catalogo_Documento");
            DropIndex("dbo.EspecialidadesXSolicitud", new[] { "Especialidad_ID" });
            DropIndex("dbo.EspecialidadesXSolicitud", new[] { "NumRegistro" });
            DropIndex("dbo.DocumentosXPerfil", new[] { "Catalogo_Documento_ID" });
            DropIndex("dbo.DocumentosXPerfil", new[] { "Perfil_ID" });
            DropTable("dbo.EspecialidadesXSolicitud");
            DropTable("dbo.DocumentosXPerfil");
        }
    }
}
