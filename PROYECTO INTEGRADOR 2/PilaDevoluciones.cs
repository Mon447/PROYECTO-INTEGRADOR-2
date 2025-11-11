using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROYECTO_INTEGRADOR_2
{
    public class PilaDevoluciones
    {
        private Nodo<Devolucion> Cima; 
        public int Contador { get; private set; }

        public PilaDevoluciones()
        {
            Cima = null;
            Contador = 0;
        }
        public void Apilar(Devolucion devolucion)
        {
            Nodo<Devolucion> nuevoNodo = new Nodo<Devolucion>(devolucion);
            nuevoNodo.Siguiente = Cima;
            Cima = nuevoNodo;
            Contador++;
        }
        public Devolucion Desapilar()
        {
            if (EstaVacia())
            {
                return null;
            }

            Devolucion datoDesapilado = Cima.Dato;
            Cima = Cima.Siguiente;
            Contador--;
            return datoDesapilado;
        }
        public Devolucion CimaPila()
        {
            return EstaVacia() ? null : Cima.Dato;
        }

        public bool EstaVacia()
        {
            return Cima == null;
        }

        public List<Devolucion> ObtenerTodos()
        {
            List<Devolucion> lista = new List<Devolucion>();
            Nodo<Devolucion> actual = Cima;
            while (actual != null)
            {
                lista.Add(actual.Dato);
                actual = actual.Siguiente;
            }
            return lista;
        }
    }
}
