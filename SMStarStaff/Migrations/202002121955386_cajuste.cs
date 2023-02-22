namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class cajuste : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Bitcomentarios", "status", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Bitcomentarios", "status");
        }
    }
}
