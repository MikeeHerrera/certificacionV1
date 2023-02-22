namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class clientesProveedor : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ClientesProveedor",
                c => new
                    {
                        Cliente_Proveedor_ID = c.Int(nullable: false, identity: true),
                        Usuario_ID = c.Int(nullable: false),
                        Monto = c.String(),
                        Cliente = c.String(),
                        URL = c.String(),
                    })
                .PrimaryKey(t => t.Cliente_Proveedor_ID);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.ClientesProveedor");
        }
    }
}
