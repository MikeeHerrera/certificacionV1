namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class htr : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DatosGeneralesStarStaf", "UnidadTerminoRegistro", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.DatosGeneralesStarStaf", "UnidadTerminoRegistro");
        }
    }
}
