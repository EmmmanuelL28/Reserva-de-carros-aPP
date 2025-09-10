namespace ReservaCarrosApp.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Administradors",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Nombre = c.String(nullable: false, maxLength: 80),
                        Email = c.String(nullable: false, maxLength: 120),
                        ContrasenaHash = c.String(maxLength: 60),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.AuthUsers",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Nombre = c.String(nullable: false, maxLength: 80),
                        Email = c.String(nullable: false, maxLength: 120),
                        PasswordHash = c.String(nullable: false, maxLength: 200),
                        Role = c.Int(nullable: false),
                        ClienteId = c.Int(),
                        AdministradorId = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Administradors", t => t.AdministradorId)
                .ForeignKey("dbo.Clientes", t => t.ClienteId)
                .Index(t => t.Email, unique: true, name: "IX_AuthUser_Email")
                .Index(t => t.ClienteId)
                .Index(t => t.AdministradorId);
            
            CreateTable(
                "dbo.Clientes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Nombre = c.String(nullable: false, maxLength: 80),
                        Email = c.String(nullable: false, maxLength: 120),
                        ContrasenaHash = c.String(maxLength: 60),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Carroes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Marca = c.String(nullable: false, maxLength: 30),
                        Modelo = c.String(nullable: false, maxLength: 30),
                        Anio = c.Int(nullable: false),
                        Estado = c.String(nullable: false, maxLength: 15),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Reservas",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CarroId = c.Int(nullable: false),
                        ClienteId = c.Int(nullable: false),
                        FechaInicio = c.DateTime(nullable: false),
                        FechaFin = c.DateTime(nullable: false),
                        Estado = c.String(nullable: false, maxLength: 15),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Carroes", t => t.CarroId, cascadeDelete: true)
                .ForeignKey("dbo.Clientes", t => t.ClienteId, cascadeDelete: true)
                .Index(t => t.CarroId)
                .Index(t => t.ClienteId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Reservas", "ClienteId", "dbo.Clientes");
            DropForeignKey("dbo.Reservas", "CarroId", "dbo.Carroes");
            DropForeignKey("dbo.AuthUsers", "ClienteId", "dbo.Clientes");
            DropForeignKey("dbo.AuthUsers", "AdministradorId", "dbo.Administradors");
            DropIndex("dbo.Reservas", new[] { "ClienteId" });
            DropIndex("dbo.Reservas", new[] { "CarroId" });
            DropIndex("dbo.AuthUsers", new[] { "AdministradorId" });
            DropIndex("dbo.AuthUsers", new[] { "ClienteId" });
            DropIndex("dbo.AuthUsers", "IX_AuthUser_Email");
            DropTable("dbo.Reservas");
            DropTable("dbo.Carroes");
            DropTable("dbo.Clientes");
            DropTable("dbo.AuthUsers");
            DropTable("dbo.Administradors");
        }
    }
}
