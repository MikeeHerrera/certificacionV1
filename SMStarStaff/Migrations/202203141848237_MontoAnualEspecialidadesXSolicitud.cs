namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MontoAnualEspecialidadesXSolicitud : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.EspecialidadesXSolicitud", "MontoAnual", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.EspecialidadesXSolicitud", "MontoAnual");
        }
    }
}
