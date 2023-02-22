namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ActivoJerarquia : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Jerarquia", "Activo", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Jerarquia", "Activo");
        }
    }
}
