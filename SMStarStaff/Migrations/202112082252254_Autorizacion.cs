namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Autorizacion : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.AutorizacionesXUsuario",
                c => new
                    {
                        AutorizacionesXUsuario_ID = c.Int(nullable: false, identity: true),
                        User_ID = c.String(),
                        Catalogo_Autorizacion_ID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.AutorizacionesXUsuario_ID);
            
            CreateTable(
                "dbo.Catalogo_Autorizacion",
                c => new
                    {
                        Catalogo_Autorizacion_ID = c.Int(nullable: false, identity: true),
                        Descripcion = c.String(),
                        Prioridad = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Catalogo_Autorizacion_ID);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Catalogo_Autorizacion");
            DropTable("dbo.AutorizacionesXUsuario");
        }
    }
}
