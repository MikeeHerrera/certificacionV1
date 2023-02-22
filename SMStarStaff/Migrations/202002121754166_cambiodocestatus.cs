namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class cambiodocestatus : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Documento", "revisadoDGO", c => c.Int(nullable: false));
            AddColumn("dbo.Documento", "revisadoJur", c => c.Int(nullable: false));
            AddColumn("dbo.Documento", "rechazado", c => c.Int(nullable: false));
            DropColumn("dbo.Documento", "revisado");
            DropColumn("dbo.Documento", "aceptado");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Documento", "aceptado", c => c.Int(nullable: false));
            AddColumn("dbo.Documento", "revisado", c => c.Int(nullable: false));
            DropColumn("dbo.Documento", "rechazado");
            DropColumn("dbo.Documento", "revisadoJur");
            DropColumn("dbo.Documento", "revisadoDGO");
        }
    }
}
