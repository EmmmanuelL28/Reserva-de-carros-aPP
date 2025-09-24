using System;
using System.Linq;
using System.Reflection;
using ReservaCarrosApp.Data;
using ReservaCarrosApp.Models;

namespace ReservaCarrosApp.Services
{
    public class PagosService
    {
       
        private static void SetProp(object obj, string[] names, object value)
        {
            var t = obj.GetType();
            foreach (var n in names)
            {
                var p = t.GetProperty(n, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                if (p != null && p.CanWrite)
                {
                    object v = value;
                    try
                    {
                        if (value != null && p.PropertyType != value.GetType())
                            v = Convert.ChangeType(value, Nullable.GetUnderlyingType(p.PropertyType) ?? p.PropertyType);
                    }
                    catch {  }

                    p.SetValue(obj, v);
                    return;
                }
            }
        }

        private static TOut GetProp<TOut>(object obj, string[] names, TOut fallback = default)
        {
            var t = obj.GetType();
            foreach (var n in names)
            {
                var p = t.GetProperty(n, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                if (p != null && p.CanRead)
                {
                    var v = p.GetValue(obj);
                    if (v is TOut ok) return ok;
                    try { return (TOut)Convert.ChangeType(v, typeof(TOut)); } catch { }
                }
            }
            return fallback;
        }

        public Pago Get(int id)
        {
            using (var db = new AppDbContext())
                return db.Pagos.FirstOrDefault(p => p.Id == id);
        }

        public Pago GetPorReserva(int reservaId)
        {
            using (var db = new AppDbContext())
                return db.Pagos.FirstOrDefault(p => p.ReservaId == reservaId);
        }

        /// Crea un pago en estado "Pendiente" si aún no existe para esa reserva.
        public Pago CrearPendiente(int reservaId, decimal monto)
        {
            using (var db = new AppDbContext())
            {
                var existente = db.Pagos.FirstOrDefault(p => p.ReservaId == reservaId);
                if (existente != null) return existente;

                var pago = new Pago();
                pago.ReservaId = reservaId;

                SetProp(pago, new[] { "Monto", "Total", "Valor", "Importe" }, monto);
                SetProp(pago, new[] { "Estado", "Status", "EstadoPago" }, "Pendiente");
                SetProp(pago, new[] { "Fecha", "FechaPago", "CreadoEn" }, DateTime.Now);

                db.Pagos.Add(pago);
                db.SaveChanges();
                return pago;
            }
        }

        public int RegistrarPago(int reservaId, decimal monto, string referencia)
        {
            using (var db = new AppDbContext())
            using (var tx = db.Database.BeginTransaction())
            {
                // 1) Guardar pago
                var pago = new Pago
                {
                    ReservaId = reservaId,
                    Monto = monto,
                    Referencia = referencia,
                    Fecha = DateTime.Now
                };
                db.Pagos.Add(pago);
                db.SaveChanges();

                // 2) Confirmar reserva + ajustar estado del carro
                //    (reutiliza la lógica que ya tienes en ReservasService para no duplicar reglas)
                var reservasSvc = new ReservasService();
                reservasSvc.CambiarEstado(reservaId, "Confirmada");  

                tx.Commit();
                return pago.Id;
            }
        }
        /// Marca un pago como Pagado y confirma la reserva asociada
        public void MarcarComoPagado(int pagoId, string metodo, string referencia)
        {
            using (var db = new AppDbContext())
            {
                var pago = db.Pagos.FirstOrDefault(p => p.Id == pagoId);
                if (pago == null) throw new Exception("Pago no encontrado.");

                SetProp(pago, new[] { "Estado", "Status", "EstadoPago" }, "Pagado");
                SetProp(pago, new[] { "Metodo", "Medio", "FormaPago" }, metodo);
                SetProp(pago, new[] { "Referencia", "Ref", "Comprobante" }, referencia);
                SetProp(pago, new[] { "Fecha", "FechaPago", "ActualizadoEn" }, DateTime.Now);
                db.SaveChanges();

                // Confirmar la reserva
                var reservaId = pago.ReservaId; 
                var r = db.Reservas.FirstOrDefault(x => x.Id == reservaId);
                if (r != null)
                {
                    SetProp(r, new[] { "Estado", "Status" }, "Confirmada");
                    db.SaveChanges();
                }
            }
        }
    }
}