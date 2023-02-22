namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Catalogo_Actividad_Economica1 : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Catalogo_Actividad_Economica",
                c => new
                    {
                        Actividad_ID = c.Int(nullable: false, identity: true),
                        Catalogo_Documento_ID = c.Int(nullable: false),
                        Descripcion = c.String(),
                        Estatus = c.String(),
                    })
                .PrimaryKey(t => t.Actividad_ID);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Catalogo_Actividad_Economica");
        }
    }
}
