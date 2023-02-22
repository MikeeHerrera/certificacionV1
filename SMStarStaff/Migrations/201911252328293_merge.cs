namespace SMStarStaff.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class merge : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Documento", "compuesto", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Documento", "compuesto");
        }
    }
}
