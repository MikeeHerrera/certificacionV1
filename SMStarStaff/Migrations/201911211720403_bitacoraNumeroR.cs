namespace SMStarStaff.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class bitacoraNumeroR : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Bitacora", "Registro", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Bitacora", "Registro");
        }
    }
}
