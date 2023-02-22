namespace SMStarStaff.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class bitacora : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Bitacora",
                c => new
                    {
                        Bitacora_ID = c.Int(nullable: false, identity: true),
                        Descripcion = c.String(),
                        UserID = c.String(maxLength: 128),
                        FechaAlta = c.DateTime(nullable: false),
                        Active = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Bitacora_ID)
                .ForeignKey("dbo.AspNetUsers", t => t.UserID)
                .Index(t => t.UserID);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Bitacora", "UserID", "dbo.AspNetUsers");
            DropIndex("dbo.Bitacora", new[] { "UserID" });
            DropTable("dbo.Bitacora");
        }
    }
}
