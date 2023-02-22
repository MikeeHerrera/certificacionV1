namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ActividadEconomicaTable : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ActividadEconomica",
                c => new
                    {
                        Actividad_ID = c.Int(nullable: false, identity: true),
                        Documento_ID = c.Int(nullable: false),
                        Descripcion = c.String(),
                        Estatus = c.String(),
                    })
                .PrimaryKey(t => t.Actividad_ID);
            
            CreateTable(
                "dbo.EstructuraAccionaria",
                c => new
                    {
                        Accionista_ID = c.Int(nullable: false, identity: true),
                        Usuario_ID = c.Int(nullable: false),
                        Estructura = c.String(),
                        Capital = c.String(),
                    })
                .PrimaryKey(t => t.Accionista_ID);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.EstructuraAccionaria");
            DropTable("dbo.ActividadEconomica");
        }
    }
}
