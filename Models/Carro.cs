using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReservaCarrosApp.Models
{
    public class Carro
    {
        public int Id { get; set; }
        [Required, MaxLength(30)] public string Marca { get; set; }
        [Required, MaxLength(30)] public string Modelo { get; set; }
        [Range(1980, 2100)] public int Anio { get; set; }
        [Required, MaxLength(15)] public string Estado { get; set; } // Disponible|Reservado|Mantenimiento
    
    }
}
