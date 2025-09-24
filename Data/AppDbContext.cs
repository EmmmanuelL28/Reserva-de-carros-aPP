using ReservaCarrosApp.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReservaCarrosApp.Data
{
    
        public class AppDbContext : DbContext
        {

            public AppDbContext() : base("CarReservationsDb")
            {

            }

            public DbSet<Carro> Carros { get; set; }
            public DbSet<Cliente> Clientes { get; set; }
            public DbSet<Administrador> Administradores { get; set; }
            public DbSet<Reserva> Reservas { get; set; }
            public DbSet<AuthUser> AuthUsers { get; set; }
            public DbSet<Pago> Pagos { get; set; }


        }   
    
}
