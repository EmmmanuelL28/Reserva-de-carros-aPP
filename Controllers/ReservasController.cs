using System.Data.Entity;
using ReservaCarrosApp.Data;
using ReservaCarrosApp.Models;
using ReservaCarrosApp.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReservaCarrosApp.Controllers
{
    internal class ReservasController
    {
        private readonly ReservasService _svc = new ReservasService();

       
        public List<Reserva> Listar()
        {
            using (var db = new AppDbContext())
                return db.Reservas
                         .Include(r => r.Cliente)
                         .Include(r => r.Carro)
                         .OrderByDescending(r => r.Id)
                         .ToList();
        }

        public Reserva Get(int id)
        {
            using (var db = new AppDbContext())
                return db.Reservas
                         .Include(r => r.Cliente)
                         .Include(r => r.Carro)
                         .FirstOrDefault(r => r.Id == id);
        }

        public void Eliminar(int id)
        {
            using (var db = new AppDbContext())
            {
                var e = db.Reservas.Find(id);
                if (e != null) { db.Reservas.Remove(e); db.SaveChanges(); }
            }
        }

       
        public List<Reserva> Buscar(DateTime? desde, DateTime? hasta, string estado, string cliente, string carro)
            => _svc.Buscar(desde, hasta, estado, cliente, carro);

        public decimal CalcularPrecio(int carroId, DateTime ini, DateTime fin)
        {
            // Normaliza fechas
            if (fin <= ini) fin = ini.AddDays(1);

            using (var db = new AppDbContext())
            {
                var carro = db.Carros.Find(carroId);
                if (carro == null) return 0m;

                // 1) Precio por día (reflexión, sin tocar el modelo)
                var precioDia =
                    TryGetDecimal(carro, "PrecioDia") ??
                    TryGetDecimal(carro, "PrecioDiario") ??
                    TryGetDecimal(carro, "TarifaDia") ??
                    TryGetDecimal(carro, "Tarifa") ??
                    TryGetDecimal(carro, "Precio") ??
                    0m;

                // Si no hay precio en el modelo/BD, pon un default para que no dé 0
                if (precioDia <= 0) precioDia = 120000m; // <- ajusta este default si quieres

                // 2) Días (mínimo 1)
                var dias = (int)Math.Ceiling((fin.Date - ini.Date).TotalDays);
                if (dias <= 0) dias = 1;

                // 3) Factor por marca/modelo (opcional)
                var marca = TryGetString(carro, "Marca")?.ToLowerInvariant() ?? "";
                var modelo = TryGetString(carro, "Modelo")?.ToLowerInvariant() ?? "";
                decimal factor = 1m;

                if (marca.Contains("bmw") || marca.Contains("mercedes")) factor += 0.20m;
                else if (marca.Contains("mazda")) factor += 0.05m;
                else if (marca.Contains("kia") || marca.Contains("chevrolet")) factor += 0.02m;

                // También puedes ajustar por modelo si quieres:
                if (modelo.Contains("cx5") || modelo.Contains("cx-5")) factor += 0.03m;

                var total = precioDia * dias * factor;
                return decimal.Round(total, 2);
            }
        }

        // ======= HELPERS DE REFLEXIÓN =======
        private static decimal? TryGetDecimal(object obj, string prop)
        {
            var p = obj.GetType().GetProperty(prop);
            if (p == null) return null;

            var val = p.GetValue(obj);
            if (val == null) return null;

            try { return Convert.ToDecimal(val); }
            catch { return null; }
        }

        private static string TryGetString(object obj, string prop)
        {
            var p = obj.GetType().GetProperty(prop);
            return p != null ? p.GetValue(obj)?.ToString() : null;
        }
    

        /// <summary>Crea o actualiza; valida y normaliza fechas.</summary>
        public int Guardar(Reserva r)
        {
            if (r == null) throw new ArgumentNullException(nameof(r));

            r.FechaInicio = r.FechaInicio.Date;
            r.FechaFin = r.FechaFin.Date;
            if (r.FechaFin <= r.FechaInicio)
                throw new ArgumentException("El rango de fechas de la reserva es inválido.");

            if (r.Id == 0) return _svc.Crear(r);
            _svc.Actualizar(r);
            return r.Id;
        }

        public void CambiarEstado(int id, string estado)
        {
            if (string.IsNullOrWhiteSpace(estado))
                throw new ArgumentException("El estado es requerido.", nameof(estado));
            _svc.CambiarEstado(id, estado);
        }

        public bool CarroDisponible(int carroId, DateTime ini, DateTime fin, int? ignorar = null)
            => _svc.CarroDisponible(carroId, ini.Date, fin.Date, ignorar);
    }
}
