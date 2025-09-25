using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace CanchasReservas.Domain.Entities
{
    public class Reserva
    {
        [Key]
        public int IdReserva { get; set; }
        public DateTime Fecha { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin {  get; set; }

        // Foreign Key a Ususario
        public int IdUsuario { get; set; }
        public Usuario Usuario { get; set; } = null!;

        // FK a Cancha
        public int IdCancha { get; set; }
        public Cancha Cancha { get; set; } = null!;
    }
}
