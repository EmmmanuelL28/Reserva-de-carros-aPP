using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReservaCarrosApp.Models
{
    public class Administrador
    {
        public int Id { get; set; }
        [Required, MaxLength(80)] public string Nombre { get; set; }
        [Required, MaxLength(120), EmailAddress] public string Email { get; set; }
        [MaxLength(60)] public string ContrasenaHash { get; set; }
    }
}
