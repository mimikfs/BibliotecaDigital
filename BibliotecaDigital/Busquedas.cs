using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace BibliotecaDigital
{
    public static class Busquedas
    {
        // Búsqueda lineal por título
        public static Libro BuscarPorTitulo(List<Libro> libros, string titulo)
        {
            foreach (var libro in libros)
            {
                if (libro.Titulo.ToLower() == titulo.ToLower())
                    return libro;
            }
            return null;
        }

        // Libro más reciente y más antiguo
        public static (Libro reciente, Libro antiguo) BuscarRecienteAntiguo(List<Libro> libros)
        {
            Libro masReciente = libros[0];
            Libro masAntiguo = libros[0];

            foreach (var libro in libros)
            {
                if (libro.Anio > masReciente.Anio) masReciente = libro;
                if (libro.Anio < masAntiguo.Anio) masAntiguo = libro;
            }

            return (masReciente, masAntiguo);
        }

        // Coincidencias en descripciones
        public static List<Libro> BuscarCoincidencias(List<Libro> libros, string palabra)
        {
            List<Libro> resultados = new List<Libro>();
            foreach (var libro in libros)
            {
                if (libro.Descripcion.ToLower().Contains(palabra.ToLower()))
                    resultados.Add(libro);
            }
            return resultados;
        }
    }
}
