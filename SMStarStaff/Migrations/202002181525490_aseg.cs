namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class aseg : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Aseguradoras",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        NumAseguradora = c.String(),
                        Nombre = c.String(),
                        Rfc = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Aseguradoras");
        }
    }
}
