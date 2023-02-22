namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class nomComercialPaisesInDatosGenerales : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.DatosGeneralesStarStaf", "Pais_ID");
            AddForeignKey("dbo.DatosGeneralesStarStaf", "Pais_ID", "dbo.Paises", "Pais_ID", cascadeDelete: true);
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.DatosGeneralesStarStaf", "Pais_ID", "dbo.Paises");
            DropIndex("dbo.DatosGeneralesStarStaf", new[] { "Pais_ID" });
        }
    }
}
