namespace SMStarStaff.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class estatus2 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DatosGeneralesStarStaf", "Estatus_ID", c => c.Int(nullable: false));
            CreateIndex("dbo.DatosGeneralesStarStaf", "Estatus_ID");
            AddForeignKey("dbo.DatosGeneralesStarStaf", "Estatus_ID", "dbo.Estatus", "Estatus_ID", cascadeDelete: true);
            DropColumn("dbo.DatosGeneralesStarStaf", "Estatus_solicitud");
        }
        
        public override void Down()
        {
            AddColumn("dbo.DatosGeneralesStarStaf", "Estatus_solicitud", c => c.Int(nullable: false));
            DropForeignKey("dbo.DatosGeneralesStarStaf", "Estatus_ID", "dbo.Estatus");
            DropIndex("dbo.DatosGeneralesStarStaf", new[] { "Estatus_ID" });
            DropColumn("dbo.DatosGeneralesStarStaf", "Estatus_ID");
        }
    }
}
