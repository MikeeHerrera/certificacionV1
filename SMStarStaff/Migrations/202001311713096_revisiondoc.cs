namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class revisiondoc : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Documento", "revisado", c => c.Int(nullable: false));
            AddColumn("dbo.Documento", "aceptado", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Documento", "aceptado");
            DropColumn("dbo.Documento", "revisado");
        }
    }
}
