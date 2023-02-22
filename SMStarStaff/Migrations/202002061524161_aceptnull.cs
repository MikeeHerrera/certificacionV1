namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class aceptnull : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.DatosGeneralesStarStaf", "Estado_ID", "dbo.Estado");
            DropForeignKey("dbo.DatosGeneralesStarStaf", "Municipio_ID", "dbo.Municipio");
            DropIndex("dbo.DatosGeneralesStarStaf", new[] { "Estado_ID" });
            DropIndex("dbo.DatosGeneralesStarStaf", new[] { "Municipio_ID" });
            AlterColumn("dbo.DatosGeneralesStarStaf", "Estado_ID", c => c.Int());
            AlterColumn("dbo.DatosGeneralesStarStaf", "Municipio_ID", c => c.Int());
            CreateIndex("dbo.DatosGeneralesStarStaf", "Estado_ID");
            CreateIndex("dbo.DatosGeneralesStarStaf", "Municipio_ID");
            AddForeignKey("dbo.DatosGeneralesStarStaf", "Estado_ID", "dbo.Estado", "Estado_ID");
            AddForeignKey("dbo.DatosGeneralesStarStaf", "Municipio_ID", "dbo.Municipio", "Municipio_ID");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.DatosGeneralesStarStaf", "Municipio_ID", "dbo.Municipio");
            DropForeignKey("dbo.DatosGeneralesStarStaf", "Estado_ID", "dbo.Estado");
            DropIndex("dbo.DatosGeneralesStarStaf", new[] { "Municipio_ID" });
            DropIndex("dbo.DatosGeneralesStarStaf", new[] { "Estado_ID" });
            AlterColumn("dbo.DatosGeneralesStarStaf", "Municipio_ID", c => c.Int(nullable: false));
            AlterColumn("dbo.DatosGeneralesStarStaf", "Estado_ID", c => c.Int(nullable: false));
            CreateIndex("dbo.DatosGeneralesStarStaf", "Municipio_ID");
            CreateIndex("dbo.DatosGeneralesStarStaf", "Estado_ID");
            AddForeignKey("dbo.DatosGeneralesStarStaf", "Municipio_ID", "dbo.Municipio", "Municipio_ID", cascadeDelete: true);
            AddForeignKey("dbo.DatosGeneralesStarStaf", "Estado_ID", "dbo.Estado", "Estado_ID", cascadeDelete: true);
        }
    }
}
