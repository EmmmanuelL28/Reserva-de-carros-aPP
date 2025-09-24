using ReservaCarrosApp.Data;
using ReservaCarrosApp.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace ReservaCarrosApp.Services
{
    public class ReservasService
    {
        // Estados “activos” que afectan disponibilidad del carro
        private static readonly string[] ESTADOS_ACTIVOS = { "Pendiente", "Confirmada", "EnCurso" };

      
        public List<Reserva> Buscar(DateTime? desde, DateTime? hasta, string estado, string cliente, string carro)
        {
            using (var db = new AppDbContext())
            {
                var q = db.Reservas
                    .Include(r => r.Cliente)
                    .Include(r => r.Carro)
                    .AsQueryable();

                if (desde.HasValue) q = q.Where(r => r.FechaFin >= desde.Value);
                if (hasta.HasValue) q = q.Where(r => r.FechaInicio <= hasta.Value);
                if (!string.IsNullOrWhiteSpace(estado)) q = q.Where(r => (r.Estado ?? "") == estado);
                if (!string.IsNullOrWhiteSpace(cliente)) q = q.Where(r => (r.Cliente.Nombre ?? "").Contains(cliente));
                if (!string.IsNullOrWhiteSpace(carro)) q = q.Where(r => (r.Carro.Marca + " " + r.Carro.Modelo).Contains(carro));

                return q.OrderByDescending(r => r.Id).ToList();
            }
        }

        public decimal CalcularPrecio(int carroId, DateTime ini, DateTime fin)
        {
            if (fin <= ini) return 0m;
            using (var db = new AppDbContext())
            {
                var c = db.Carros.Find(carroId);
                if (c == null) return 0m;

                
                var pProp = typeof(Carro).GetProperty("PrecioDia");
                var precioDia = pProp != null && pProp.PropertyType == typeof(decimal)
                    ? (decimal)(pProp.GetValue(c) ?? 0m)
                    : 0m;

                var dias = (decimal)(fin.Date - ini.Date).TotalDays;
                return Math.Max(0m, dias) * precioDia;
            }
        }

        
        public int Crear(Reserva r)
        {
            using (var db = new AppDbContext())
            {
                db.Reservas.Add(r);
                db.SaveChanges();
                ActualizarEstadoCarro(db, r.CarroId);
                return r.Id;
            }
        }

        public void Actualizar(Reserva r)
        {
            using (var db = new AppDbContext())
            {
                db.Entry(r).State = EntityState.Modified;
                db.SaveChanges();
                ActualizarEstadoCarro(db, r.CarroId);
            }
        }

      
        public int Guardar(Reserva r)
        {
            if (r.Id == 0)
                return Crear(r);

            Actualizar(r);
            return r.Id;
        }

      
        public void CambiarEstado(int id, string estado)
        {
            using (var db = new AppDbContext())
            {
                var res = db.Reservas.Find(id);
                if (res == null) throw new Exception("Reserva no encontrada.");

                res.Estado = estado;
                db.SaveChanges();

                
                ActualizarEstadoCarro(db, res.CarroId);
            }
        }

        public bool CarroDisponible(int carroId, DateTime ini, DateTime fin, int? ignorar = null)
        {
            using (var db = new AppDbContext())
            {
                // Solo bloquean las reservas ACTIVAS (Pendiente/Confirmada/EnCurso)
                bool choque = db.Reservas.Any(r =>
                    r.CarroId == carroId
                    && ESTADOS_ACTIVOS.Contains(r.Estado ?? "")
                    && (ignorar == null || r.Id != ignorar.Value)
                   
                    && r.FechaInicio < fin && ini < r.FechaFin
                );

                return !choque;
            }
        }

        
        public string DebugDisponibilidad(int carroId, DateTime ini, DateTime fin)
        {
            using (var db = new AppDbContext())
            {
                var solapes = db.Reservas
                    .Where(r => r.CarroId == carroId
                                && ESTADOS_ACTIVOS.Contains(r.Estado ?? "")
                                && r.FechaInicio < fin && ini < r.FechaFin)
                    .Select(r => $"Id={r.Id} [{r.FechaInicio:yyyy-MM-dd} -> {r.FechaFin:yyyy-MM-dd}] Estado={r.Estado}")
                    .ToList();

                return solapes.Count == 0 ? "Sin solapes activos" : string.Join(Environment.NewLine, solapes);
            }
        }

       
        private void ActualizarEstadoCarro(AppDbContext db, int carroId)
        {
            var hoy = DateTime.Today;

            bool hayActivas = db.Reservas.Any(r =>
                r.CarroId == carroId
                && ESTADOS_ACTIVOS.Contains(r.Estado ?? "")
                && r.FechaFin > hoy);

            var carro = db.Carros.Find(carroId);
            if (carro == null) return;

            carro.Estado = hayActivas ? "Reservado" : "Disponible";
            db.SaveChanges();
        }
    }
}