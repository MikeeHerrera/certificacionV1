namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Catalogo_Ramos : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Catalogo_Ramos",
                c => new
                    {
                        Catalogo_Ramos_ID = c.Int(nullable: false, identity: true),
                        CodigoSAP = c.String(),
                        Descripcion = c.String(),
                    })
                .PrimaryKey(t => t.Catalogo_Ramos_ID);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Catalogo_Ramos");
        }
    }
}
