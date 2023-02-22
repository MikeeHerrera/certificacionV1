namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class merge2 : DbMigration
    {
        public override void Up()
        {
            //CreateTable(
            //    "dbo.Bitcomentarios",
            //    c => new
            //        {
            //            Comentario_ID = c.Int(nullable: false, identity: true),
            //            NumRegsitro = c.Int(nullable: false),
            //            JerarquiaID = c.Int(nullable: false),
            //            UserID = c.String(maxLength: 128),
            //            Fecha = c.DateTime(nullable: false),
            //            Comentario = c.String(),
            //        })
            //    .PrimaryKey(t => t.Comentario_ID)
            //    .ForeignKey("dbo.AspNetUsers", t => t.UserID)
            //    .ForeignKey("dbo.DatosGeneralesStarStaf", t => t.NumRegsitro, cascadeDelete: true)
            //    .Index(t => t.NumRegsitro)
            //    .Index(t => t.UserID);
            
            CreateTable(
                "dbo.ConfiguracionCorreos",
                c => new
                    {
                        Configuracion_ID = c.Int(nullable: false, identity: true),
                        Proceso = c.Int(nullable: false),
                        Id_UnidadMedica = c.Int(nullable: false),
                        Id_Rol = c.String(),
                        UserID = c.String(maxLength: 128),
                        Estatus_ID = c.Int(nullable: false),
                        link = c.String(),
                        Activo = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Configuracion_ID)
                .ForeignKey("dbo.AspNetUsers", t => t.UserID)
                .ForeignKey("dbo.Estatus", t => t.Estatus_ID, cascadeDelete: true)
                .ForeignKey("dbo.UnidadesMedicas", t => t.Id_UnidadMedica, cascadeDelete: true)
                .Index(t => t.Id_UnidadMedica)
                .Index(t => t.UserID)
                .Index(t => t.Estatus_ID);
            
           
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ConfiguracionCorreos", "Id_UnidadMedica", "dbo.UnidadesMedicas");
            DropForeignKey("dbo.ConfiguracionCorreos", "Estatus_ID", "dbo.Estatus");
            DropForeignKey("dbo.ConfiguracionCorreos", "UserID", "dbo.AspNetUsers");
            //DropForeignKey("dbo.Bitcomentarios", "NumRegsitro", "dbo.DatosGeneralesStarStaf");
            //DropForeignKey("dbo.Bitcomentarios", "UserID", "dbo.AspNetUsers");
            DropIndex("dbo.ConfiguracionCorreos", new[] { "Estatus_ID" });
            DropIndex("dbo.ConfiguracionCorreos", new[] { "UserID" });
            DropIndex("dbo.ConfiguracionCorreos", new[] { "Id_UnidadMedica" });
            //DropIndex("dbo.Bitcomentarios", new[] { "UserID" });
            //DropIndex("dbo.Bitcomentarios", new[] { "NumRegsitro" });
           
            DropTable("dbo.ConfiguracionCorreos");
            //DropTable("dbo.Bitcomentarios");
        }
    }
}
