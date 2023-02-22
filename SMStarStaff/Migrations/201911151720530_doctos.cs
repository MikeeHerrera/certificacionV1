namespace SMStarStaff.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class doctos : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DocumentosXPerfil", "Descripcion", c => c.String());
            AddColumn("dbo.DocumentosXPerfil", "tipo", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.DocumentosXPerfil", "tipo");
            DropColumn("dbo.DocumentosXPerfil", "Descripcion");
        }
    }
}
