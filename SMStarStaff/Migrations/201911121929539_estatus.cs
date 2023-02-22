namespace SMStarStaff.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class estatus : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Estatus",
                c => new
                    {
                        Estatus_ID = c.Int(nullable: false, identity: true),
                        Descripcion = c.String(),
                    })
                .PrimaryKey(t => t.Estatus_ID);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Estatus");
        }
    }
}
