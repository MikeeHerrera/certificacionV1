namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class vigencia : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.MedicosCreden", "RegistroVigente", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.MedicosCreden", "RegistroVigente");
        }
    }
}
