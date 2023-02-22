namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ASPNETUsersCatalogoAutorizacion : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AspNetUsers", "Catalogo_Autorizacion_ID", c => c.String());
            DropColumn("dbo.AspNetUsers", "Autorizacion");
        }
        
        public override void Down()
        {
            AddColumn("dbo.AspNetUsers", "Autorizacion", c => c.String());
            DropColumn("dbo.AspNetUsers", "Catalogo_Autorizacion_ID");
        }
    }
}
