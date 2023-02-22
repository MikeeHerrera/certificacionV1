namespace SMStarStaff.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class roles : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Funciones",
                c => new
                    {
                        Id_Funcion = c.Int(nullable: false, identity: true),
                        NombreCorto = c.String(),
                        Nombre = c.String(),
                        Ind_Activo = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id_Funcion);
            
            CreateTable(
                "dbo.FuncionesXRol",
                c => new
                    {
                        Id_FuncionesXRol = c.Int(nullable: false, identity: true),
                        Id_Funcion = c.Int(nullable: false),
                        Id_Rol = c.String(),
                    })
                .PrimaryKey(t => t.Id_FuncionesXRol)
                .ForeignKey("dbo.Funciones", t => t.Id_Funcion, cascadeDelete: true)
                .Index(t => t.Id_Funcion);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.FuncionesXRol", "Id_Funcion", "dbo.Funciones");
            DropIndex("dbo.FuncionesXRol", new[] { "Id_Funcion" });
            DropTable("dbo.FuncionesXRol");
            DropTable("dbo.Funciones");
        }
    }
}
