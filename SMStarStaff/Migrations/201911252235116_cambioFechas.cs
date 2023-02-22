namespace SMStarStaff.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class cambioFechas : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Documento", "completo", c => c.Int(nullable: false));
            AlterColumn("dbo.Documento", "FechaDocumento", c => c.DateTime());
            AlterColumn("dbo.Documento", "InicioVigencia", c => c.DateTime());
            AlterColumn("dbo.Documento", "FinVigencia", c => c.DateTime());
            AlterColumn("dbo.Documento", "FechaNacimiento", c => c.DateTime());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Documento", "FechaNacimiento", c => c.DateTime(nullable: false));
            AlterColumn("dbo.Documento", "FinVigencia", c => c.DateTime(nullable: false));
            AlterColumn("dbo.Documento", "InicioVigencia", c => c.DateTime(nullable: false));
            AlterColumn("dbo.Documento", "FechaDocumento", c => c.DateTime(nullable: false));
            DropColumn("dbo.Documento", "completo");
        }
    }
}
