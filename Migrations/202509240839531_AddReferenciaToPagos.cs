
namespace ReservaCarrosApp.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddReferenciaToPagos : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Pagoes", "Referencia", c => c.String(maxLength: 50));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Pagoes", "Referencia");
        }
    }
}
