namespace SMStarStaff.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class confEspecialidades : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Perfiles", "NumEpecialidades", c => c.Int(nullable: false));
            AddColumn("dbo.Perfiles", "NumSubEspecialidades", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Perfiles", "NumSubEspecialidades");
            DropColumn("dbo.Perfiles", "NumEpecialidades");
        }
    }
}
