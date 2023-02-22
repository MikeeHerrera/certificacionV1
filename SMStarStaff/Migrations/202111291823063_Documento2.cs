namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Documento2 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ActividadEconomica", "Catalogo_Actividad_ID", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.ActividadEconomica", "Catalogo_Actividad_ID");
        }
    }
}
