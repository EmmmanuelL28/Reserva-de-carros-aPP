using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReservaCarrosApp.Models
{
    public class Pago
    {
        public int Id { get; set; }
        public int ReservaId { get; set; }
        public decimal Monto { get; set; }
        public string Metodo { get; set; }       // "Efectivo", "Tarjeta", etc.
        public string Autorizacion { get; set; } 
        public System.DateTime Fecha { get; set; }
        public virtual Reserva Reserva { get; set; }

        [MaxLength(50)]                 
        public string Referencia { get; set; }
    }
}
