using System;
using System.Collections.Generic;
using System.Text;

namespace BibliotecaDigital
{
    public class Libro
    {
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public int Anio { get; set; }
        public string Descripcion { get; set; }

        public override string ToString()
        {
            return $"{Titulo} - {Autor} ({Anio})";
        }
    }
}
