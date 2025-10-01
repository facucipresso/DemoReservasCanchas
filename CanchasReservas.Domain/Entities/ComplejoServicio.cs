using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CanchasReservas.Domain.Entities
{
    public class ComplejoServicio
    {
        public int IdServicio { get; set; }
        public Servicio Servicio { get; set; } = null!;

        public int IdComplejo { get; set; }
        public Complejo Complejo { get; set; } = null!;
    }
}
