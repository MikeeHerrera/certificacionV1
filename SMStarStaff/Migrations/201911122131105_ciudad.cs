namespace SMStarStaff.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class ciudad : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.DatosGeneralesStarStaf", "Ciudad", c => c.String());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.DatosGeneralesStarStaf", "Ciudad", c => c.Int(nullable: false));
        }
    }
}
