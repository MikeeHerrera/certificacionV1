namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AutorizacionXProveedorNumRegistro : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AutorizacionesXProveedor", "NumRegistro", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.AutorizacionesXProveedor", "NumRegistro");
        }
    }
}
