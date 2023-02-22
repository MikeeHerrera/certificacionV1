namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class FinVigenciaContratos : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ContratosXProveedor", "FinVigencia", c => c.DateTime(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.ContratosXProveedor", "FinVigencia");
        }
    }
}
