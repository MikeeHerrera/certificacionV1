namespace SMStarStaff.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class mods : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.DatosGeneralesStarStaf", "Titulo");
            DropColumn("dbo.DatosGeneralesStarStaf", "ComplemNombre");
            DropColumn("dbo.DatosGeneralesStarStaf", "Idioma");
        }
        
        public override void Down()
        {
            AddColumn("dbo.DatosGeneralesStarStaf", "Idioma", c => c.String());
            AddColumn("dbo.DatosGeneralesStarStaf", "ComplemNombre", c => c.String());
            AddColumn("dbo.DatosGeneralesStarStaf", "Titulo", c => c.String());
        }
    }
}
