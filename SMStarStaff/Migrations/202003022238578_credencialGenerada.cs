namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class credencialGenerada : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DatosGeneralesStarStaf", "CredencialGenerada", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.DatosGeneralesStarStaf", "CredencialGenerada");
        }
    }
}
