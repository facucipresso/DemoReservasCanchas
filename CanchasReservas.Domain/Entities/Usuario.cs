using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace CanchasReservas.Domain.Entities
{
    public class Usuario
    {
        [Key]
        public int IdUsuario { get; set; }
        public string Email { get; set; } = null!;
        public string Nombre { get; set; } = null!;
        public string Apellido { get; set; } = null!;
        public string Telefono { get; set; } = null!;
        public string contraseña { get; set; } = null!;
        public RolUsuario Rol {  get; set; }

        //relaciones
        public ICollection<Complejo> Complejos { get; set; } = new List<Complejo>();
        public ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();

        public enum RolUsuario
        {
            Cliente,
            Admin
        }
    }
}
