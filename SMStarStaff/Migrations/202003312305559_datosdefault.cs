namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class datosdefault : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.ConfiguracionCorreos", "Id_UnidadMedica", "dbo.UnidadesMedicas");
            DropIndex("dbo.ConfiguracionCorreos", new[] { "Id_UnidadMedica" });
            AlterColumn("dbo.ConfiguracionCorreos", "Proceso", c => c.Int());
            AlterColumn("dbo.ConfiguracionCorreos", "Id_UnidadMedica", c => c.Int());
            CreateIndex("dbo.ConfiguracionCorreos", "Id_UnidadMedica");
            AddForeignKey("dbo.ConfiguracionCorreos", "Id_UnidadMedica", "dbo.UnidadesMedicas", "Id_UnidadMed");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ConfiguracionCorreos", "Id_UnidadMedica", "dbo.UnidadesMedicas");
            DropIndex("dbo.ConfiguracionCorreos", new[] { "Id_UnidadMedica" });
            AlterColumn("dbo.ConfiguracionCorreos", "Id_UnidadMedica", c => c.Int(nullable: false));
            AlterColumn("dbo.ConfiguracionCorreos", "Proceso", c => c.Int(nullable: false));
            CreateIndex("dbo.ConfiguracionCorreos", "Id_UnidadMedica");
            AddForeignKey("dbo.ConfiguracionCorreos", "Id_UnidadMedica", "dbo.UnidadesMedicas", "Id_UnidadMed", cascadeDelete: true);
        }
    }
}
