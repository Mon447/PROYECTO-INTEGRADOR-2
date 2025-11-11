using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROYECTO_INTEGRADOR_2
{
    public class Libro
    {
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public string ISBN { get; set; }
        public int AnioPublicacion { get; set; }
        public bool EstaPrestado { get; set; }

        public Libro(string titulo, string autor, string isbn, int anio)
        {
            Titulo = titulo;
            Autor = autor;
            ISBN = isbn;
            AnioPublicacion = anio;
            EstaPrestado = false; 
        }

        public override string ToString()
        {
            return $"{Titulo} ({AnioPublicacion}) POR {Autor} - {(EstaPrestado ? "PRESTADO" : "DISPONIBLE")}";
        }

    }
}
