namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class DocumentosXActualizar2 : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.DocumentoXActualizar", "Aux_ID");
        }
        
        public override void Down()
        {
            AddColumn("dbo.DocumentoXActualizar", "Aux_ID", c => c.Int(nullable: false));
        }
    }
}
