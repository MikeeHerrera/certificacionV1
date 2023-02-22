namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Aseguradoras : DbMigration
    {
        public override void Up()
        {
            //CreateTable(
            //    "dbo.Aseguradoras",
            //    c => new
            //        {
            //            Id = c.Int(nullable: false, identity: true),
            //            IdAseguradora = c.Int(nullable: false),
            //            NumAseguradora = c.String(),
            //            Nombre = c.String(),
            //            Rfc = c.String(),
            //        })
            //    .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            //DropTable("dbo.Aseguradoras");
        }
    }
}
