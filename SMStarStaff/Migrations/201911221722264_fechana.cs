namespace SMStarStaff.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class fechana : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Documento", "FechaNacimiento", c => c.DateTime(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Documento", "FechaNacimiento");
        }
    }
}
