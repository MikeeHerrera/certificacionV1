namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AnioEjercicio : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DatosGeneralesStarStaf", "AnioEjercicio", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.DatosGeneralesStarStaf", "AnioEjercicio");
        }
    }
}
