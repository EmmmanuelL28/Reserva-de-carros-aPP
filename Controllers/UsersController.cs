using ReservaCarrosApp.Models;
using ReservaCarrosApp.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace ReservaCarrosApp.Controllers
{
    public class UsersController
    {
        private readonly UserService _service = new UserService();

        public AuthUser RegistrarCliente(string nombre, string email, string password, string confirm)
        {
            if (string.IsNullOrWhiteSpace(nombre)) throw new ArgumentException("El nombre es obligatorio.");
            if (string.IsNullOrWhiteSpace(email)) throw new ArgumentException("El correo es obligatorio.");
            if (!EsEmail(email)) throw new ArgumentException("Correo no válido.");
            if (string.IsNullOrWhiteSpace(password)) throw new ArgumentException("La contraseña es obligatoria.");
            if (!Fuerte(password)) throw new ArgumentException("Min 8, 1 mayúscula y 1 número.");
            if (password != confirm) throw new ArgumentException("Las contraseñas no coinciden.");

            return _service.RegistrarCliente(nombre, email, password);
        }

        private bool EsEmail(string c) { try { _ = new MailAddress(c); return true; } catch { return false; } }
        private bool Fuerte(string p) { if (p == null || p.Length < 8) return false; bool A = false, N = false; foreach (var ch in p) { if (char.IsUpper(ch)) A = true; if (char.IsDigit(ch)) N = true; if (A && N) return true; } return false; }
    }
}
