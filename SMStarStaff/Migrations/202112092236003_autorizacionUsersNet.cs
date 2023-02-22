namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class autorizacionUsersNet : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AspNetUsers", "Autorizacion", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.AspNetUsers", "Autorizacion");
        }
    }
}
