namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Catalogo_Estatus : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Catalogo_Autorizacion", "Ind_Activo", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Catalogo_Autorizacion", "Ind_Activo");
        }
    }
}
