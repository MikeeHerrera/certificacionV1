namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class unidadTermino : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.MedicosCreden", "UnidadTerminoRegistro", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.MedicosCreden", "UnidadTerminoRegistro");
        }
    }
}
