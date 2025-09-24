using ReservaCarrosApp.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ReservaCarrosApp.Models;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ReservaCarrosApp.Controllers
{
    internal class PagosController
    {
        private readonly PagosService _svc = new PagosService();

        public Pago Obtener(int id) => _svc.Get(id);

        public Pago ObtenerPorReserva(int reservaId) => _svc.GetPorReserva(reservaId);

        public Pago CrearPendiente(int reservaId, decimal monto) => _svc.CrearPendiente(reservaId, monto);

        public void Pagar(int pagoId, string metodo, string referencia) =>
            _svc.MarcarComoPagado(pagoId, metodo, referencia);
    }
}
