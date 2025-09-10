using ReservaCarrosApp.Models;
using ReservaCarrosApp.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReservaCarrosApp.Controllers
{
    internal class AuthController
    {
        private readonly AuthService _auth = new AuthService();

        public AuthUser Login(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email)) throw new ArgumentException("Ingrese su correo.");
            if (string.IsNullOrWhiteSpace(password)) throw new ArgumentException("Ingrese su contraseña.");

            var u = _auth.Login(email, password);
            if (u == null) throw new UnauthorizedAccessException("Credenciales inválidas.");
            AppSession.Set(u);
            return u;
        }
    }
}
