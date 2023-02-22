namespace SMStarStaff.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class doctos2 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DocumentosXPerfil", "FechaAplicacíon", c => c.DateTime(nullable: false));
            DropColumn("dbo.DocumentosXPerfil", "Descripcion");
            DropColumn("dbo.DocumentosXPerfil", "tipo");
        }
        
        public override void Down()
        {
            AddColumn("dbo.DocumentosXPerfil", "tipo", c => c.Int(nullable: false));
            AddColumn("dbo.DocumentosXPerfil", "Descripcion", c => c.String());
            DropColumn("dbo.DocumentosXPerfil", "FechaAplicacíon");
        }
    }
}
