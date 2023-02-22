namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CompletoContratos : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ContratosXProveedor", "completo", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.ContratosXProveedor", "completo");
        }
    }
}
