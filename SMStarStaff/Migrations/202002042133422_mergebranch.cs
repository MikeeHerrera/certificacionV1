namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class mergebranch : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Bitcomentarios",
                c => new
                    {
                        Comentario_ID = c.Int(nullable: false, identity: true),
                        NumRegsitro = c.Int(nullable: false),
                        JerarquiaID = c.Int(nullable: false),
                        UserID = c.String(maxLength: 128),
                        Fecha = c.DateTime(nullable: false),
                        Comentario = c.String(),
                    })
                .PrimaryKey(t => t.Comentario_ID)
                .ForeignKey("dbo.AspNetUsers", t => t.UserID)
                .ForeignKey("dbo.DatosGeneralesStarStaf", t => t.NumRegsitro, cascadeDelete: true)
                .Index(t => t.NumRegsitro)
                .Index(t => t.UserID);
            
           // AddColumn("dbo.Documento", "revisado", c => c.Int(nullable: false));
           // AddColumn("dbo.Documento", "aceptado", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Bitcomentarios", "NumRegsitro", "dbo.DatosGeneralesStarStaf");
            DropForeignKey("dbo.Bitcomentarios", "UserID", "dbo.AspNetUsers");
            DropIndex("dbo.Bitcomentarios", new[] { "UserID" });
            DropIndex("dbo.Bitcomentarios", new[] { "NumRegsitro" });
           // DropColumn("dbo.Documento", "aceptado");
           // DropColumn("dbo.Documento", "revisado");
            DropTable("dbo.Bitcomentarios");
        }
    }
}
