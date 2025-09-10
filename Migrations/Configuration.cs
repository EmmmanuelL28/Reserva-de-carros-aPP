namespace ReservaCarrosApp.Migrations
{
    using ReservaCarrosApp.Models;
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;
    using ReservaCarrosApp.Services;

    internal sealed class Configuration : DbMigrationsConfiguration<ReservaCarrosApp.Data.AppDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(ReservaCarrosApp.Data.AppDbContext context)
        {

            if (!context.AuthUsers.Any(u => u.Role == RoleType.Admin))
            {
                context.AuthUsers.Add(new AuthUser
                {
                    Nombre = "Administrador",
                    Email = "admin@demo.com",
                    PasswordHash = AuthService.Hash("Admin123!"), 
                    Role = RoleType.Admin
                });
            }
        }
    }
}
