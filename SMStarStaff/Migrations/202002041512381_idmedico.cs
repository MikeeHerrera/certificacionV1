namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class idmedico : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DatosGeneralesStarStaf", "IdMedico", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.DatosGeneralesStarStaf", "IdMedico");
        }
    }
}
