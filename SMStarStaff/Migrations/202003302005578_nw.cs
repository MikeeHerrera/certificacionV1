namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class nw : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.DatosGeneralesStarStaf", "FechaModi", c => c.DateTime());
            AlterColumn("dbo.DatosGeneralesStarStaf", "FechaPermisos", c => c.DateTime());
            AlterColumn("dbo.DatosGeneralesStarStaf", "FechaSAP", c => c.DateTime());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.DatosGeneralesStarStaf", "FechaSAP", c => c.DateTime(nullable: false));
            AlterColumn("dbo.DatosGeneralesStarStaf", "FechaPermisos", c => c.DateTime(nullable: false));
            AlterColumn("dbo.DatosGeneralesStarStaf", "FechaModi", c => c.DateTime(nullable: false));
        }
    }
}
