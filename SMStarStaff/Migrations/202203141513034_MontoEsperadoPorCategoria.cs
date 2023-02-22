namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MontoEsperadoPorCategoria : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.EspecialidadesXSolicitud", "MontoEsperado", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.EspecialidadesXSolicitud", "MontoEsperado");
        }
    }
}
