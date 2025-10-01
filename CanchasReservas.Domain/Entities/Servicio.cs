using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CanchasReservas.Domain.Entities
{
    public class Servicio
    {
        [Key]
        public int IdServicio { get; set; }
        public string Nombre { get; set; } = null!;

        // Relacion con tabla intermedia con complejoServicio
        public ICollection<ComplejoServicio> ComplejoServicios { get; set; } = new List<ComplejoServicio>();

    }
}
