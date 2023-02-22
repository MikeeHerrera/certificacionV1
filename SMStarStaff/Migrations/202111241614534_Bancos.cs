namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Bancos : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Banco",
                c => new
                    {
                        Banco_ID = c.Int(nullable: false, identity: true),
                        CLABE = c.String(),
                        NombreCorto = c.String(),
                        RazonSocial = c.String(),
                    })
                .PrimaryKey(t => t.Banco_ID);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Banco");
        }
    }
}
