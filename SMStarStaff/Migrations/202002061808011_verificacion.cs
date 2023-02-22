namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class verificacion : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Catalogo_Documento", "QuienVerifica", c => c.Boolean(nullable: false));
            AddColumn("dbo.Catalogo_Documento", "LugarVerifica", c => c.Boolean(nullable: false));
            AddColumn("dbo.Catalogo_Documento", "TipoVerifica", c => c.Boolean(nullable: false));
            AddColumn("dbo.Catalogo_Documento", "FechaVerifica", c => c.Boolean(nullable: false));
            AddColumn("dbo.Documento", "QuienVerifica", c => c.String());
            AddColumn("dbo.Documento", "LugarVerifica", c => c.String());
            AddColumn("dbo.Documento", "TipoVerifica", c => c.String());
            AddColumn("dbo.Documento", "FechaVerifica", c => c.DateTime());
            AddColumn("dbo.Documento", "NombreOriginalVerifica", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Documento", "NombreOriginalVerifica");
            DropColumn("dbo.Documento", "FechaVerifica");
            DropColumn("dbo.Documento", "TipoVerifica");
            DropColumn("dbo.Documento", "LugarVerifica");
            DropColumn("dbo.Documento", "QuienVerifica");
            DropColumn("dbo.Catalogo_Documento", "FechaVerifica");
            DropColumn("dbo.Catalogo_Documento", "TipoVerifica");
            DropColumn("dbo.Catalogo_Documento", "LugarVerifica");
            DropColumn("dbo.Catalogo_Documento", "QuienVerifica");
        }
    }
}
