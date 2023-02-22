namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class anexossinfechas : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.AnexosXProveedor", "InicioVigencia");
            DropColumn("dbo.AnexosXProveedor", "FinVigencia");
        }
        
        public override void Down()
        {
            AddColumn("dbo.AnexosXProveedor", "FinVigencia", c => c.DateTime(nullable: false));
            AddColumn("dbo.AnexosXProveedor", "InicioVigencia", c => c.DateTime(nullable: false));
        }
    }
}
