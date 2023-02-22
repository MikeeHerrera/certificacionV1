namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Catalogo_Actividad_Economica2 : DbMigration
    {
        public override void Up()
        {
            DropPrimaryKey("dbo.Catalogo_Actividad_Economica");
            DropColumn("dbo.Catalogo_Actividad_Economica", "Actividad_ID");
            AddColumn("dbo.Catalogo_Actividad_Economica", "Catalogo_Actividad_ID", c => c.Int(nullable: false, identity: true));
            AddPrimaryKey("dbo.Catalogo_Actividad_Economica", "Catalogo_Actividad_ID");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Catalogo_Actividad_Economica", "Actividad_ID", c => c.Int(nullable: false, identity: true));
            DropPrimaryKey("dbo.Catalogo_Actividad_Economica");
            DropColumn("dbo.Catalogo_Actividad_Economica", "Catalogo_Actividad_ID");
            AddPrimaryKey("dbo.Catalogo_Actividad_Economica", "Actividad_ID");
        }
    }
}
