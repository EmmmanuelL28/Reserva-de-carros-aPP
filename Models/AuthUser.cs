using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReservaCarrosApp.Models
{
    public class AuthUser
    {
        public int Id { get; set; }

        [Required, MaxLength(80)]
        public string Nombre { get; set; }

        [Required, MaxLength(120), EmailAddress]
        [Index("IX_AuthUser_Email", IsUnique = true)] 
        public string Email { get; set; }

        [Required, MaxLength(200)]
        public string PasswordHash { get; set; }

        [Required]
        public RoleType Role { get; set; }

        public int? ClienteId { get; set; }
        public int? AdministradorId { get; set; }
        [ForeignKey(nameof(ClienteId))] public virtual Cliente Cliente { get; set; }
        [ForeignKey(nameof(AdministradorId))] public virtual Administrador Administrador { get; set; }
    }
}
