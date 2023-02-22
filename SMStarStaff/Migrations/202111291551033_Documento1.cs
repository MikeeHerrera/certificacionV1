namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Documento1 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Documento", "Validacion", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Documento", "Validacion");
        }
    }
}
