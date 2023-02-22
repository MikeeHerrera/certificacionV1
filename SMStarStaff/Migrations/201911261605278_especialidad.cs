namespace SMStarStaff.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class especialidad : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Documento", "idEspecialidad", c => c.Int(nullable: false));
            DropColumn("dbo.Documento", "compuesto");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Documento", "compuesto", c => c.Int(nullable: false));
            DropColumn("dbo.Documento", "idEspecialidad");
        }
    }
}
