namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class fechas : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DatosGeneralesStarStaf", "FechaPermisos", c => c.DateTime(nullable: false));
            AddColumn("dbo.DatosGeneralesStarStaf", "FechaSAP", c => c.DateTime(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.DatosGeneralesStarStaf", "FechaSAP");
            DropColumn("dbo.DatosGeneralesStarStaf", "FechaPermisos");
        }
    }
}
