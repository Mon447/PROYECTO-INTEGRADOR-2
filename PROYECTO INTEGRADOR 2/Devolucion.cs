using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROYECTO_INTEGRADOR_2
{
    public class Devolucion
    {
        public Libro LibroDevuelto { get; set; }
        public DateTime FechaDevolucion { get; set; }
        public string EstadoLibro { get; set; }

        public Devolucion(Libro libro, string estado)
        {
            LibroDevuelto = libro;
            FechaDevolucion = DateTime.Now;
            EstadoLibro = estado;
        }

        public override string ToString()
        {
            return $"[DEVUELTO: {FechaDevolucion.ToShortDateString()}] {LibroDevuelto.Titulo}. ESTADO: {EstadoLibro}";
        }
    }
}
