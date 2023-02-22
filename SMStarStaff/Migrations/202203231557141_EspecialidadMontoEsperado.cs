namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EspecialidadMontoEsperado : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Especialidad", "MontoEsperado", c => c.Single(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Especialidad", "MontoEsperado");
        }
    }
}
