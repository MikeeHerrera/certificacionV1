namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class datosdefault2 : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.ConfiguracionCorreos", "Id_UnidadMedica", "dbo.UnidadesMedicas");
            DropIndex("dbo.ConfiguracionCorreos", new[] { "Id_UnidadMedica" });
            DropColumn("dbo.ConfiguracionCorreos", "Proceso");
            DropColumn("dbo.ConfiguracionCorreos", "Id_UnidadMedica");
            DropColumn("dbo.ConfiguracionCorreos", "Id_Rol");
        }
        
        public override void Down()
        {
            AddColumn("dbo.ConfiguracionCorreos", "Id_Rol", c => c.String());
            AddColumn("dbo.ConfiguracionCorreos", "Id_UnidadMedica", c => c.Int());
            AddColumn("dbo.ConfiguracionCorreos", "Proceso", c => c.Int());
            CreateIndex("dbo.ConfiguracionCorreos", "Id_UnidadMedica");
            AddForeignKey("dbo.ConfiguracionCorreos", "Id_UnidadMedica", "dbo.UnidadesMedicas", "Id_UnidadMed");
        }
    }
}
