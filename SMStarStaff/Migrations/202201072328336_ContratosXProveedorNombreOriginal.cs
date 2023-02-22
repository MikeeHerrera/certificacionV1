namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class ContratosXProveedorNombreOriginal : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ContratosXProveedor", "NombreOriginal", c => c.String()); //columna
        }
        
        public override void Down()
        {
            DropColumn("dbo.ContratosXProveedor", "NombreOriginal");
        }
    }
}
