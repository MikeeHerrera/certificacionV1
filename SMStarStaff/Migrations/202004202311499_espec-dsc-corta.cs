namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class especdsccorta : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Especialidad", "DescripcionCorta", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Especialidad", "DescripcionCorta");
        }
    }
}
