namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ProveedorSAP_EspecialidadXSolicitud : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.EspecialidadesXSolicitud", "ProveedorSAP_ID", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.EspecialidadesXSolicitud", "ProveedorSAP_ID");
        }
    }
}
