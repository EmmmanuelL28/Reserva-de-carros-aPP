using ReservaCarrosApp.Data;
using ReservaCarrosApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReservaCarrosApp.Services
{
    public class UserService
    {
        public AuthUser RegistrarCliente(string nombre, string email, string password)
        {
            using (var db = new AppDbContext())
            {
                if (db.AuthUsers.Any(u => u.Email.ToLower() == email.ToLower()))
                    throw new System.InvalidOperationException("El email ya está registrado.");

                var user = new AuthUser
                {
                    Nombre = nombre.Trim(),
                    Email = email.Trim().ToLower(),
                    PasswordHash = AuthService.Hash(password),
                    Role = RoleType.Cliente
                };
                db.AuthUsers.Add(user);
                db.SaveChanges();
                return user;
            }
        }
    }
}