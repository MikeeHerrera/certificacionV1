namespace SMStarStaff.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class perfilesconf2 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Perfiles", "configuracion", c => c.String());
            DropColumn("dbo.DocumentosXPerfil", "configuracion");
        }
        
        public override void Down()
        {
            AddColumn("dbo.DocumentosXPerfil", "configuracion", c => c.String());
            DropColumn("dbo.Perfiles", "configuracion");
        }
    }
}
