namespace SMStarStaff.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class modcatalogo2 : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Estado",
                c => new
                    {
                        Estado_ID = c.Int(nullable: false, identity: true),
                        Region = c.Int(nullable: false),
                        Descripcion = c.String(),
                    })
                .PrimaryKey(t => t.Estado_ID);
            
            CreateTable(
                "dbo.Municipio",
                c => new
                    {
                        Municipio_ID = c.Int(nullable: false, identity: true),
                        Estado_ID = c.Int(nullable: false),
                        Descripcion = c.String(),
                    })
                .PrimaryKey(t => t.Municipio_ID);
            
            CreateTable(
                "dbo.PermisosHospital",
                c => new
                    {
                        PermisosHospital_ID = c.Int(nullable: false, identity: true),
                        NumRegistro = c.Int(nullable: false),
                        Id_UnidadMed = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.PermisosHospital_ID)
                .ForeignKey("dbo.DatosGeneralesStarStaf", t => t.NumRegistro, cascadeDelete: true)
                .Index(t => t.NumRegistro);
            
            AddColumn("dbo.DatosGeneralesStarStaf", "Id_UnidadMed", c => c.Int(nullable: false));
            AddColumn("dbo.DatosGeneralesStarStaf", "Jerarquia_ID", c => c.Int(nullable: false));
            AddColumn("dbo.DatosGeneralesStarStaf", "Perfil_ID", c => c.Int(nullable: false));
            AddColumn("dbo.Jerarquia", "idSAP", c => c.String());
            AddColumn("dbo.Jerarquia", "ValorSAP", c => c.String());
            CreateIndex("dbo.DatosGeneralesStarStaf", "Id_UnidadMed");
            CreateIndex("dbo.DatosGeneralesStarStaf", "Estado_ID");
            CreateIndex("dbo.DatosGeneralesStarStaf", "Municipio_ID");
            CreateIndex("dbo.DatosGeneralesStarStaf", "TipoPersona_ID");
            CreateIndex("dbo.DatosGeneralesStarStaf", "Jerarquia_ID");
            CreateIndex("dbo.DatosGeneralesStarStaf", "Perfil_ID");
            AddForeignKey("dbo.DatosGeneralesStarStaf", "Estado_ID", "dbo.Estado", "Estado_ID", cascadeDelete: true);
            AddForeignKey("dbo.DatosGeneralesStarStaf", "Jerarquia_ID", "dbo.Jerarquia", "Jerarquia_ID", cascadeDelete: true);
            AddForeignKey("dbo.DatosGeneralesStarStaf", "Municipio_ID", "dbo.Municipio", "Municipio_ID", cascadeDelete: true);
            AddForeignKey("dbo.DatosGeneralesStarStaf", "Perfil_ID", "dbo.Perfiles", "Perfil_ID", cascadeDelete: true);
            AddForeignKey("dbo.DatosGeneralesStarStaf", "TipoPersona_ID", "dbo.TipoPersona", "TipoPersona_ID", cascadeDelete: true);
            AddForeignKey("dbo.DatosGeneralesStarStaf", "Id_UnidadMed", "dbo.UnidadesMedicas", "Id_UnidadMed", cascadeDelete: true);
            DropColumn("dbo.DatosGeneralesStarStaf", "Hospital_id");
            DropColumn("dbo.DatosGeneralesStarStaf", "Región_id");
            DropColumn("dbo.DatosGeneralesStarStaf", "Jerarquía_id");
            DropColumn("dbo.DatosGeneralesStarStaf", "PerfilDeMedico_id");
            DropColumn("dbo.DatosGeneralesStarStaf", "Válidez");
            DropColumn("dbo.DatosGeneralesStarStaf", "Rant");
            DropColumn("dbo.DatosGeneralesStarStaf", "Acreditado");
            DropColumn("dbo.DatosGeneralesStarStaf", "AutExt");
            DropColumn("dbo.DatosGeneralesStarStaf", "NoMedico");
            DropColumn("dbo.DatosGeneralesStarStaf", "NumPerExt");
            DropColumn("dbo.DatosGeneralesStarStaf", "IndInst");
        }
        
        public override void Down()
        {
            AddColumn("dbo.DatosGeneralesStarStaf", "IndInst", c => c.String());
            AddColumn("dbo.DatosGeneralesStarStaf", "NumPerExt", c => c.String());
            AddColumn("dbo.DatosGeneralesStarStaf", "NoMedico", c => c.String());
            AddColumn("dbo.DatosGeneralesStarStaf", "AutExt", c => c.Boolean(nullable: false));
            AddColumn("dbo.DatosGeneralesStarStaf", "Acreditado", c => c.Boolean(nullable: false));
            AddColumn("dbo.DatosGeneralesStarStaf", "Rant", c => c.String());
            AddColumn("dbo.DatosGeneralesStarStaf", "Válidez", c => c.DateTime(nullable: false));
            AddColumn("dbo.DatosGeneralesStarStaf", "PerfilDeMedico_id", c => c.Int(nullable: false));
            AddColumn("dbo.DatosGeneralesStarStaf", "Jerarquía_id", c => c.Int(nullable: false));
            AddColumn("dbo.DatosGeneralesStarStaf", "Región_id", c => c.Int(nullable: false));
            AddColumn("dbo.DatosGeneralesStarStaf", "Hospital_id", c => c.Int(nullable: false));
            DropForeignKey("dbo.PermisosHospital", "NumRegistro", "dbo.DatosGeneralesStarStaf");
            DropForeignKey("dbo.DatosGeneralesStarStaf", "Id_UnidadMed", "dbo.UnidadesMedicas");
            DropForeignKey("dbo.DatosGeneralesStarStaf", "TipoPersona_ID", "dbo.TipoPersona");
            DropForeignKey("dbo.DatosGeneralesStarStaf", "Perfil_ID", "dbo.Perfiles");
            DropForeignKey("dbo.DatosGeneralesStarStaf", "Municipio_ID", "dbo.Municipio");
            DropForeignKey("dbo.DatosGeneralesStarStaf", "Jerarquia_ID", "dbo.Jerarquia");
            DropForeignKey("dbo.DatosGeneralesStarStaf", "Estado_ID", "dbo.Estado");
            DropIndex("dbo.PermisosHospital", new[] { "NumRegistro" });
            DropIndex("dbo.DatosGeneralesStarStaf", new[] { "Perfil_ID" });
            DropIndex("dbo.DatosGeneralesStarStaf", new[] { "Jerarquia_ID" });
            DropIndex("dbo.DatosGeneralesStarStaf", new[] { "TipoPersona_ID" });
            DropIndex("dbo.DatosGeneralesStarStaf", new[] { "Municipio_ID" });
            DropIndex("dbo.DatosGeneralesStarStaf", new[] { "Estado_ID" });
            DropIndex("dbo.DatosGeneralesStarStaf", new[] { "Id_UnidadMed" });
            DropColumn("dbo.Jerarquia", "ValorSAP");
            DropColumn("dbo.Jerarquia", "idSAP");
            DropColumn("dbo.DatosGeneralesStarStaf", "Perfil_ID");
            DropColumn("dbo.DatosGeneralesStarStaf", "Jerarquia_ID");
            DropColumn("dbo.DatosGeneralesStarStaf", "Id_UnidadMed");
            DropTable("dbo.PermisosHospital");
            DropTable("dbo.Municipio");
            DropTable("dbo.Estado");
        }
    }
}
