namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AutorizacionXProveedorDos : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.AutorizacionesXProveedor",
                c => new
                    {
                        AutorizacionesXProveedor_ID = c.Int(nullable: false, identity: true),
                        Fecha = c.DateTime(nullable: false),
                        User_ID = c.String(),
                        Comentario = c.String(),
                        Aceptado = c.Boolean(nullable: false),
                        Estatus = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.AutorizacionesXProveedor_ID);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.AutorizacionesXProveedor");
        }
    }
}
