namespace SMStarStaff.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class temp : DbMigration
    {
        public override void Up()
        {
            //AddColumn("dbo.MedicosCreden", "FechaModi", c => c.DateTime());
            //AddColumn("dbo.MedicosCreden", "FechaPermisos", c => c.DateTime());
            //AddColumn("dbo.MedicosCreden", "FechaSAP", c => c.DateTime());
        }

        public override void Down()
        {
            //DropColumn("dbo.MedicosCreden", "FechaSAP");
            //DropColumn("dbo.MedicosCreden", "FechaPermisos");
            //DropColumn("dbo.MedicosCreden", "FechaModi");
        }
    }
}
