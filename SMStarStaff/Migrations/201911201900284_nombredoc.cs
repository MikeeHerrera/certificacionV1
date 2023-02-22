namespace SMStarStaff.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class nombredoc : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Documento", "NombreOriginal", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Documento", "NombreOriginal");
        }
    }
}
