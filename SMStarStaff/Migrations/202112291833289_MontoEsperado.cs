namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MontoEsperado : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DatosGeneralesStarStaf", "MontoEsperado", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.DatosGeneralesStarStaf", "MontoEsperado");
        }
    }
}
