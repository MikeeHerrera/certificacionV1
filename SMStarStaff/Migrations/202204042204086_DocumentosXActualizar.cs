namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class DocumentosXActualizar : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.DocumentoXActualizar",
                c => new
                    {
                        DocumentoXActualizar_ID = c.Int(nullable: false, identity: true),
                        Documento = c.String(),
                        Catalogo_Documento_ID = c.Int(nullable: false),
                        Proveedor_GUID = c.Int(nullable: false),
                        Documento_ID = c.Int(nullable: false),
                        Aux_ID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.DocumentoXActualizar_ID);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.DocumentoXActualizar");
        }
    }
}
