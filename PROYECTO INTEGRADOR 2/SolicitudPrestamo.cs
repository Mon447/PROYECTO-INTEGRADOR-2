using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROYECTO_INTEGRADOR_2
{
    public class SolicitudPrestamo
    {
        public string NombreUsuario { get; set; }
        public Libro LibroSolicitado { get; set; }
        public DateTime FechaSolicitud { get; set; }

        public SolicitudPrestamo(string usuario, Libro libro)
        {
            NombreUsuario = usuario;
            LibroSolicitado = libro;
            FechaSolicitud = DateTime.Now;
        }

        public override string ToString()
        {
            return $"USUARIO: {NombreUsuario} SOLICITA {LibroSolicitado.Titulo} EL {FechaSolicitud.ToShortDateString()}";
        }
    }
}
