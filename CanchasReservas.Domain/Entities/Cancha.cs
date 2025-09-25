using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace CanchasReservas.Domain.Entities
{
    public class Cancha
    {
        [Key]
        public int IdCancha { get; set; }
        public TipoCancha Tipo {  get; set; }
        public SueloCancha Suelo{ get; set; }
        public decimal PrecioHora { get; set; }

        // Foreign Key
        public int IdComplejo { get; set; }
        public Complejo Complejo { get; set; } = null!;

        // Relaciones
        public ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();

        public enum TipoCancha
        {
            Futbol5,
            Futbol7,
            Futbol11
        }

        public enum SueloCancha
        {
            CespedNatural,
            CespedSintetico
        }
    }
}
