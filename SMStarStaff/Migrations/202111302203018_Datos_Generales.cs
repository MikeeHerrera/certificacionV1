namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Datos_Generales : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DatosGeneralesStarStaf", "Antiguedad", c => c.DateTime(nullable: false));
            DropColumn("dbo.DatosGeneralesStarStaf", "Antiguerdad");
        }
        
        public override void Down()
        {
            AddColumn("dbo.DatosGeneralesStarStaf", "Antiguerdad", c => c.DateTime(nullable: false));
            DropColumn("dbo.DatosGeneralesStarStaf", "Antiguedad");
        }
    }
}
