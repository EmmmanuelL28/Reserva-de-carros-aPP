namespace ReservaCarrosApp.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddPagos : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Pagoes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ReservaId = c.Int(nullable: false),
                        Monto = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Metodo = c.String(),
                        Autorizacion = c.String(),
                        Fecha = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Reservas", t => t.ReservaId, cascadeDelete: true)
                .Index(t => t.ReservaId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Pagoes", "ReservaId", "dbo.Reservas");
            DropIndex("dbo.Pagoes", new[] { "ReservaId" });
            DropTable("dbo.Pagoes");
        }
    }
}
