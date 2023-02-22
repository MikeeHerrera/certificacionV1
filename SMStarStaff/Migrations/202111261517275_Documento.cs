namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Documento : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Catalogo_Documento", "Observaciones", c => c.Boolean(nullable: false));
            AddColumn("dbo.Documento", "Observaciones", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Documento", "Observaciones");
            DropColumn("dbo.Catalogo_Documento", "Observaciones");
        }
    }
}
