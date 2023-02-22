namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ContratosXProveedor21 : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ContratosXProveedor",
                c => new
                {
                    ContratosXProveedor_ID = c.Int(nullable: false, identity: true),
                    Concepto = c.String(),
                    InicioVigencia = c.DateTime(nullable: false),
                    NumRegistro = c.Int(nullable: false),
                    NombreDocumento = c.String(),
                    Validacion = c.Boolean(nullable: false),
                    Observaciones = c.String(),
                    FechaDeRegistro = c.DateTime(nullable: false),
                })
                .PrimaryKey(t => t.ContratosXProveedor_ID);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.ContratosXProveedor");

        }
    }
}
