namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Catalogo_Dias_Credito : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Catalogo_Dias_Credito",
                c => new
                    {
                        Catalogo_Dias_Credito_ID = c.Int(nullable: false, identity: true),
                        CodigoSAP = c.String(),
                        Descripcion = c.String(),
                        Descripcion_Corta = c.String(),
                    })
                .PrimaryKey(t => t.Catalogo_Dias_Credito_ID);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Catalogo_Dias_Credito");
        }
    }
}
