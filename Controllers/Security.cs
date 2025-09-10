using ReservaCarrosApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ReservaCarrosApp.Controllers
{
    public static class AppSession
    {
        private static AuthUser _current;
        public static AuthUser CurrentUser => _current;
        public static bool IsLogged => _current != null;
        public static void Set(AuthUser u) => _current = u;
        public static void Clear() => _current = null;
    }

    public static class Authorization
    {
        public static bool IsAdmin => Is(RoleType.Admin);
        public static bool IsCliente => Is(RoleType.Cliente);

        private static bool Is(RoleType r) =>
            AppSession.CurrentUser != null && AppSession.CurrentUser.Role == r;

        public static void Require(RoleType role)
        {
            if (AppSession.CurrentUser == null)
                throw new System.UnauthorizedAccessException("Debe iniciar sesión.");
            if (AppSession.CurrentUser.Role != role)
                throw new System.UnauthorizedAccessException("Operación no permitida para este rol.");
        }
    }
}

