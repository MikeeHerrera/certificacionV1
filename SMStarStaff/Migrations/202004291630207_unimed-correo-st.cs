namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class unimedcorreost : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ConfiguracionCorreos", "Id_UnidadMedica", c => c.Int());
            CreateIndex("dbo.ConfiguracionCorreos", "Id_UnidadMedica");
            AddForeignKey("dbo.ConfiguracionCorreos", "Id_UnidadMedica", "dbo.UnidadesMedicas", "Id_UnidadMed");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ConfiguracionCorreos", "Id_UnidadMedica", "dbo.UnidadesMedicas");
            DropIndex("dbo.ConfiguracionCorreos", new[] { "Id_UnidadMedica" });
            DropColumn("dbo.ConfiguracionCorreos", "Id_UnidadMedica");
        }
    }
}
