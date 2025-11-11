using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROYECTO_INTEGRADOR_2
{
    public class ListaLibros
    {
        private NodoDoble<Libro> Cabeza;
        private NodoDoble<Libro> Cola;
        public int Contador { get; private set; }

        public ListaLibros()
        {
            Cabeza = null;
            Cola = null;
            Contador = 0;
        }
        public void InsertarLibro(Libro libro)
        {
            NodoDoble<Libro> nuevoNodo = new NodoDoble<Libro>(libro);
            if (Cabeza == null)
            {
                Cabeza = nuevoNodo;
                Cola = nuevoNodo;
            }
            else
            {
                Cola.Siguiente = nuevoNodo;
                nuevoNodo.Anterior = Cola;
                Cola = nuevoNodo;
            }
            Contador++;
        }

        public List<Libro> ObtenerTodos()
        {
            List<Libro> lista = new List<Libro>();
            NodoDoble<Libro> actual = Cabeza;
            while (actual != null)
            {
                lista.Add(actual.Dato);
                actual = actual.Siguiente;
            }
            return lista;
        }

        public Libro BuscarLibroPorTitulo(string titulo)
        {
            NodoDoble<Libro> actual = Cabeza;
            while (actual != null)
            {
                if (actual.Dato.Titulo.Equals(titulo, StringComparison.OrdinalIgnoreCase))
                {
                    return actual.Dato;
                }
                actual = actual.Siguiente;
            }
            return null;
        }
        public List<Libro> Buscar(string valorBusqueda, string criterio) 
        {
            List<Libro> resultados = new List<Libro>();
            NodoDoble<Libro> actual = Cabeza;
            string busquedaLower = valorBusqueda.ToLower();

            while (actual != null)
            {
                string valorLibro = "";
                if (criterio.Equals("Titulo", StringComparison.OrdinalIgnoreCase))
                    valorLibro = actual.Dato.Titulo;
                else if (criterio.Equals("Autor", StringComparison.OrdinalIgnoreCase))
                    valorLibro = actual.Dato.Autor;

                if (valorLibro.ToLower().Contains(busquedaLower))
                {
                    resultados.Add(actual.Dato);
                }
                actual = actual.Siguiente;
            }
            return resultados;
        }


        public void Ordenar(string criterio) 
        {
            if (Cabeza == null || Cabeza.Siguiente == null) return;

            List<Libro> libros = ObtenerTodos();

            int n = libros.Count;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    bool debeIntercambiar = false;

                    if (criterio.Equals("Titulo", StringComparison.OrdinalIgnoreCase))
                    {
                        if (string.Compare(libros[j].Titulo, libros[j + 1].Titulo, StringComparison.OrdinalIgnoreCase) > 0)
                            debeIntercambiar = true;
                    }
                    else if (criterio.Equals("AnioPublicacion", StringComparison.OrdinalIgnoreCase))
                    {
                        if (libros[j].AnioPublicacion > libros[j + 1].AnioPublicacion)
                            debeIntercambiar = true;
                    }

                    if (debeIntercambiar)
                    {
                        Libro temp = libros[j];
                        libros[j] = libros[j + 1];
                        libros[j + 1] = temp;
                    }
                }
            }

            Cabeza = null;
            Cola = null;
            Contador = 0;
            foreach (var libro in libros)
            {
                InsertarLibro(libro);
            }
        }
    }
}
