using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReservaCarrosApp.Models
{
    public class Reserva
    {
        public int Id { get; set; }
        [Required] public int CarroId { get; set; }
        [Required] public int ClienteId { get; set; }
        [Required] public DateTime FechaInicio { get; set; }
        [Required] public DateTime FechaFin { get; set; }
        [Required, MaxLength(15)] public string Estado { get; set; } // Activa|Cancelada|Finalizada

        [ForeignKey(nameof(CarroId))] public virtual Carro Carro { get; set; }
        [ForeignKey(nameof(ClienteId))] public virtual Cliente Cliente { get; set; }
    }
}
