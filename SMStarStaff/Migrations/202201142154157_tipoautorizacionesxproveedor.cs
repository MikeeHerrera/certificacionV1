namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class tipoautorizacionesxproveedor : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AutorizacionesXProveedor", "Tipo", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.AutorizacionesXProveedor", "Tipo");
        }
    }
}
