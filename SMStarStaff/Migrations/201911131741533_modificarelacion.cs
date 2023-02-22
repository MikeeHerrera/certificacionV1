namespace SMStarStaff.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class modificarelacion : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Catalogo_Documento", "Numero", c => c.Boolean(nullable: false));
            AddColumn("dbo.Catalogo_Documento", "Fecha", c => c.Boolean(nullable: false));
            AddColumn("dbo.Catalogo_Documento", "Nombre", c => c.Boolean(nullable: false));
            AddColumn("dbo.Catalogo_Documento", "InstitucionEmite", c => c.Boolean(nullable: false));
            AddColumn("dbo.Catalogo_Documento", "Consejo", c => c.Boolean(nullable: false));
            AddColumn("dbo.Catalogo_Documento", "FechaInicioVig", c => c.Boolean(nullable: false));
            AddColumn("dbo.Catalogo_Documento", "FechaFinVig", c => c.Boolean(nullable: false));
            AddColumn("dbo.Catalogo_Documento", "FechaNacimiento", c => c.Boolean(nullable: false));
            AddColumn("dbo.Catalogo_Documento", "Tipo", c => c.Boolean(nullable: false));
            DropColumn("dbo.DatosGeneralesStarStaf", "Interlocutor");
            DropColumn("dbo.DatosGeneralesStarStaf", "InterlocutorExt");
            DropColumn("dbo.Perfiles", "NumSubEspecialidades");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Perfiles", "NumSubEspecialidades", c => c.Int(nullable: false));
            AddColumn("dbo.DatosGeneralesStarStaf", "InterlocutorExt", c => c.String());
            AddColumn("dbo.DatosGeneralesStarStaf", "Interlocutor", c => c.String());
            DropColumn("dbo.Catalogo_Documento", "Tipo");
            DropColumn("dbo.Catalogo_Documento", "FechaNacimiento");
            DropColumn("dbo.Catalogo_Documento", "FechaFinVig");
            DropColumn("dbo.Catalogo_Documento", "FechaInicioVig");
            DropColumn("dbo.Catalogo_Documento", "Consejo");
            DropColumn("dbo.Catalogo_Documento", "InstitucionEmite");
            DropColumn("dbo.Catalogo_Documento", "Nombre");
            DropColumn("dbo.Catalogo_Documento", "Fecha");
            DropColumn("dbo.Catalogo_Documento", "Numero");
        }
    }
}
