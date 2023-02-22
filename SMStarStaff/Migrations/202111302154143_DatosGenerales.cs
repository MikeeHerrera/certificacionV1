namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class DatosGenerales : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DatosGeneralesStarStaf", "Antiguerdad", c => c.DateTime(nullable: false));
            AddColumn("dbo.DatosGeneralesStarStaf", "Tipo_Distribuidor", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.DatosGeneralesStarStaf", "Tipo_Distribuidor");
            DropColumn("dbo.DatosGeneralesStarStaf", "Antiguerdad");
        }
    }
}
