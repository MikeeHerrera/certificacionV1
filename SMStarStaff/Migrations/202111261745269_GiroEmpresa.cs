namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class GiroEmpresa : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DatosGeneralesStarStaf", "GiroEmpresa", c => c.String());
            AddColumn("dbo.DatosGeneralesStarStaf", "MontoAnual", c => c.String());
            AddColumn("dbo.DatosGeneralesStarStaf", "DiasCredito", c => c.String());
            AddColumn("dbo.DatosGeneralesStarStaf", "DiasCheck", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.DatosGeneralesStarStaf", "DiasCheck");
            DropColumn("dbo.DatosGeneralesStarStaf", "DiasCredito");
            DropColumn("dbo.DatosGeneralesStarStaf", "MontoAnual");
            DropColumn("dbo.DatosGeneralesStarStaf", "GiroEmpresa");
        }
    }
}
