using ReservaCarrosApp.Data;
using ReservaCarrosApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ReservaCarrosApp.Services
{
    internal class AuthService
    {
        public AuthUser Login(string email, string password)
        {
            using (var db = new AppDbContext())
            {
                var u = db.AuthUsers.SingleOrDefault(x => x.Email == email);
                if (u == null) return null;
                return Verify(password, u.PasswordHash) ? u : null;
            }
        }

        public static string Hash(string text)
        {
            using (var sha = SHA256.Create())
            {
                var b = sha.ComputeHash(Encoding.UTF8.GetBytes(text));
                return System.Convert.ToBase64String(b);
            }
        }
        public static bool Verify(string text, string hash) => Hash(text) == hash;
    }
}