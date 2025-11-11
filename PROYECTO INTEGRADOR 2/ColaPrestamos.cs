using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROYECTO_INTEGRADOR_2
{
    public class ColaPrestamos
    {
        private Nodo<SolicitudPrestamo> Frente; 
        private Nodo<SolicitudPrestamo> Final; 
        public int Contador { get; private set; }

        public ColaPrestamos()
        {
            Frente = null;
            Final = null;
            Contador = 0;
        }

        public void Encolar(SolicitudPrestamo solicitud)
        {
            Nodo<SolicitudPrestamo> nuevoNodo = new Nodo<SolicitudPrestamo>(solicitud);
            if (EstaVacia())
            {
                Frente = nuevoNodo;
                Final = nuevoNodo;
            }
            else
            {
                Final.Siguiente = nuevoNodo;
                Final = nuevoNodo;
            }
            Contador++;
        }

        public SolicitudPrestamo Desencolar()
        {
            if (EstaVacia())
            {
                return null; 
            }

            SolicitudPrestamo datoDesencolado = Frente.Dato;
            Frente = Frente.Siguiente;

            if (Frente == null)
            {
                Final = null; 
            }
            Contador--;
            return datoDesencolado;
        }

        public bool EstaVacia()
        {
            return Frente == null;
        }

        public List<SolicitudPrestamo> ObtenerTodos()
        {
            List<SolicitudPrestamo> lista = new List<SolicitudPrestamo>();
            Nodo<SolicitudPrestamo> actual = Frente;
            while (actual != null)
            {
                lista.Add(actual.Dato);
                actual = actual.Siguiente;
            }
            return lista;
        }
    }
}
