namespace SMStarStaff.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class modEstadoCurp : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Estado", "ClaveCURP", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Estado", "ClaveCURP");
        }
    }
}
