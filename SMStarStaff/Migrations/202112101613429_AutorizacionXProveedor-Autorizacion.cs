namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AutorizacionXProveedorAutorizacion : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AutorizacionesXProveedor", "Autorizacion", c => c.Int(nullable: false));
            DropColumn("dbo.AutorizacionesXProveedor", "Estatus");
        }
        
        public override void Down()
        {
            AddColumn("dbo.AutorizacionesXProveedor", "Estatus", c => c.Int(nullable: false));
            DropColumn("dbo.AutorizacionesXProveedor", "Autorizacion");
        }
    }
}
