namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class medicosCreden : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.MedicosCreden",
                c => new
                    {
                        NumRegistro = c.Int(nullable: false, identity: true),
                        Estatus_ID = c.Int(nullable: false),
                        folio = c.String(),
                        Id_UnidadMed = c.Int(nullable: false),
                        FechaRegistro = c.DateTime(nullable: false),
                        IdMedico = c.String(),
                        Nombre = c.String(),
                        ApellidoPaterno = c.String(),
                        ApellidoMaterno = c.String(),
                        FechaNacimiento = c.DateTime(nullable: false),
                        Direccion = c.String(),
                        Colonia = c.String(),
                        NoExt = c.String(),
                        NoInt = c.String(),
                        Ciudad = c.String(),
                        Estado_ID = c.Int(),
                        Municipio_ID = c.Int(),
                        CodigoPostal = c.String(),
                        TelCelular = c.String(),
                        TelCasa = c.String(),
                        TelConsultorio1 = c.String(),
                        TelConsultorio2 = c.String(),
                        Email = c.String(),
                        Sexo = c.String(),
                        RFC = c.String(),
                        CURP = c.String(),
                        TipoPersona_ID = c.Int(nullable: false),
                        PermisosEnHospital = c.Int(nullable: false),
                        Jerarquia_ID = c.Int(nullable: false),
                        Perfil_ID = c.Int(nullable: false),
                        Comentarios = c.String(),
                        Nacionalidad = c.String(),
                        CredencialGenerada = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.NumRegistro)
                .ForeignKey("dbo.Estado", t => t.Estado_ID)
                .ForeignKey("dbo.Estatus", t => t.Estatus_ID, cascadeDelete: true)
                .ForeignKey("dbo.Jerarquia", t => t.Jerarquia_ID, cascadeDelete: true)
                .ForeignKey("dbo.Municipio", t => t.Municipio_ID)
                .ForeignKey("dbo.Perfiles", t => t.Perfil_ID, cascadeDelete: true)
                .ForeignKey("dbo.UnidadesMedicas", t => t.Id_UnidadMed, cascadeDelete: true)
                .Index(t => t.Estatus_ID)
                .Index(t => t.Id_UnidadMed)
                .Index(t => t.Estado_ID)
                .Index(t => t.Municipio_ID)
                .Index(t => t.Jerarquia_ID)
                .Index(t => t.Perfil_ID);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.MedicosCreden", "Id_UnidadMed", "dbo.UnidadesMedicas");
            DropForeignKey("dbo.MedicosCreden", "Perfil_ID", "dbo.Perfiles");
            DropForeignKey("dbo.MedicosCreden", "Municipio_ID", "dbo.Municipio");
            DropForeignKey("dbo.MedicosCreden", "Jerarquia_ID", "dbo.Jerarquia");
            DropForeignKey("dbo.MedicosCreden", "Estatus_ID", "dbo.Estatus");
            DropForeignKey("dbo.MedicosCreden", "Estado_ID", "dbo.Estado");
            DropIndex("dbo.MedicosCreden", new[] { "Perfil_ID" });
            DropIndex("dbo.MedicosCreden", new[] { "Jerarquia_ID" });
            DropIndex("dbo.MedicosCreden", new[] { "Municipio_ID" });
            DropIndex("dbo.MedicosCreden", new[] { "Estado_ID" });
            DropIndex("dbo.MedicosCreden", new[] { "Id_UnidadMed" });
            DropIndex("dbo.MedicosCreden", new[] { "Estatus_ID" });
            DropTable("dbo.MedicosCreden");
        }
    }
}
