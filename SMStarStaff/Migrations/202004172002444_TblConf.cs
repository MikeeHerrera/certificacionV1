namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class TblConf : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Configuracion",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Desc = c.String(),
                        Valor = c.Boolean(nullable: false),
                        Valor1 = c.String(),
                        Valor2 = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Configuracion");
        }
    }
}
