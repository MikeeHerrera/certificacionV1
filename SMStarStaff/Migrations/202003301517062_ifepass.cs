namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ifepass : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Documento", "ifePass", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Documento", "ifePass");
        }
    }
}
