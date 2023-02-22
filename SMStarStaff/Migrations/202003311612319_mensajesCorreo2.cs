namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class mensajesCorreo2 : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.MensajesCorreos",
                c => new
                    {
                        Mensaje_ID = c.Int(nullable: false, identity: true),
                        Estatus_ID = c.Int(nullable: false),
                        Mensaje = c.String(),
                        Activo = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Mensaje_ID)
                .ForeignKey("dbo.Estatus", t => t.Estatus_ID, cascadeDelete: true)
                .Index(t => t.Estatus_ID);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.MensajesCorreos", "Estatus_ID", "dbo.Estatus");
            DropIndex("dbo.MensajesCorreos", new[] { "Estatus_ID" });
            DropTable("dbo.MensajesCorreos");
        }
    }
}
