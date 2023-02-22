namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class paises : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Paises",
                c => new
                    {
                        Pais_ID = c.Int(nullable: false, identity: true),
                        Iso = c.String(),
                        Descripcion = c.String(),
                    })
                .PrimaryKey(t => t.Pais_ID);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Paises");
        }
    }
}
