namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CartasXProveedor : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.CartasXProveedor",
                c => new
                    {
                        CartaXProveedor_ID = c.Int(nullable: false, identity: true),
                        NumRegistro = c.Int(nullable: false),
                        NombreDocumento = c.String(),
                        Validacion = c.Boolean(nullable: false),
                        Observaciones = c.String(),
                        FechaDeRegistro = c.DateTime(nullable: false),
                        NombreOriginal = c.String(),
                        completo = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.CartaXProveedor_ID);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.CartasXProveedor");
        }
    }
}
