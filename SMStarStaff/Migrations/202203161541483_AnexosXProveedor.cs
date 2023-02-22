namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AnexosXProveedor : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.AnexosXProveedor",
                c => new
                    {
                        AnexoXProveedor_ID = c.Int(nullable: false, identity: true),
                        InicioVigencia = c.DateTime(nullable: false),
                        FinVigencia = c.DateTime(nullable: false),
                        NumRegistro = c.Int(nullable: false),
                        NombreDocumento = c.String(),
                        Validacion = c.Boolean(nullable: false),
                        Observaciones = c.String(),
                        FechaDeRegistro = c.DateTime(nullable: false),
                        NombreOriginal = c.String(),
                        completo = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.AnexoXProveedor_ID);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.AnexosXProveedor");
        }
    }
}
