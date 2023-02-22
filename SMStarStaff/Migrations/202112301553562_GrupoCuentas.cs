namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class GrupoCuentas : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Especialidad", "GrupoCuentas", c => c.String());
            AddColumn("dbo.Especialidad", "CuentaAsociada", c => c.String());
            AddColumn("dbo.Especialidad", "GrupoTesoreria", c => c.String());
            AddColumn("dbo.Especialidad", "GrupoCuenta", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Especialidad", "GrupoCuenta");
            DropColumn("dbo.Especialidad", "GrupoTesoreria");
            DropColumn("dbo.Especialidad", "CuentaAsociada");
            DropColumn("dbo.Especialidad", "GrupoCuentas");
        }
    }
}
