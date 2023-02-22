namespace SMStarStaff.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class perfilesconf : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DocumentosXPerfil", "configuracion", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.DocumentosXPerfil", "configuracion");
        }
    }
}
