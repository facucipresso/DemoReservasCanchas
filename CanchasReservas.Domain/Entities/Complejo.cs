using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace CanchasReservas.Domain.Entities
{
    public class Complejo
    {
        [Key]
        public int IdComplejo { get; set; }
        public string Nombre { get; set; } = null!;
        public string Descripcion { get; set; } = null!;
        public string Direccion { get; set; } = null!;
        public string Telefono { get; set; } = null!;
        //public Servicio Servicios { get; set; }

        // Foreign Key
        public int IdUsuario { get; set; }
        public Usuario Usuario { get; set; } = null!;

        // Relaciones
        public ICollection<Cancha> Canchas { get; set; } = new List<Cancha>();

        // Relacion con tabla intermedia complejoServicio
        public ICollection<ComplejoServicio> ComplejoServicios { get; set; } = new List<ComplejoServicio>();


        //[Flags]
        /*public enum Servicio
        {
            Ninguno = 0,
            Vestuario = 1,
            Estacionamiento = 2,
            Buffet = 3
        }*/
    }
}
