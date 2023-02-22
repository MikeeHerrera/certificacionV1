namespace SMStarStaff.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class modregion : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Estado", "Region", c => c.String());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Estado", "Region", c => c.Int(nullable: false));
        }
    }
}
