using BibliotecaDigital;
using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Libro> libros = new List<Libro>
        {
            new Libro {Titulo="Cien años de soledad", Autor="Gabriel García Márquez", Anio=1967, Descripcion="Realismo mágico en Macondo"},
            new Libro {Titulo="Don Quijote", Autor="Miguel de Cervantes", Anio=1605, Descripcion="Aventuras de un caballero idealista"},
            new Libro {Titulo="La ciudad y los perros", Autor="Mario Vargas Llosa", Anio=1963, Descripcion="Novela militar en Lima"},
            new Libro {Titulo="El amor en los tiempos del cólera", Autor="Gabriel García Márquez", Anio=1985, Descripcion="Historia de amor y espera"}
        };

        Console.WriteLine("=== Módulo de Búsqueda ===");
        Console.WriteLine("1. Búsqueda lineal por título");
        Console.WriteLine("2. Búsqueda binaria por autor");
        Console.WriteLine("3. Libro más reciente y más antiguo");
        Console.WriteLine("4. Buscar coincidencias en descripciones");
        Console.Write("Seleccione opción: ");
        int opcion = int.Parse(Console.ReadLine());

        switch (opcion)
        {
            case 1:
                Console.Write("Ingrese título a buscar: ");
                string titulo = Console.ReadLine();
                var libro = Busquedas.BuscarPorTitulo(libros, titulo);
                Console.WriteLine(libro != null ? $"Encontrado: {libro}" : "No se encontró el libro.");
                break;

            case 2:
                List<string> autores = new List<string> { "Cervantes", "García Márquez", "Vargas Llosa" };
                autores.Sort();

                Console.Write("Ingrese autor a buscar: ");
                string autorBuscado = Console.ReadLine();
                var autor = Busquedas.BuscarAutor(autores, autorBuscado);
                Console.WriteLine(autor != null ? $"Autor encontrado: {autor}" : "Autor no encontrado.");
                break;

            case 3:
                var (reciente, antiguo) = Busquedas.BuscarRecienteAntiguo(libros);
                Console.WriteLine($"Más reciente: {reciente}");
                Console.WriteLine($"Más antiguo: {antiguo}");
                break;

            case 4:
                Console.Write("Ingrese palabra clave: ");
                string palabra = Console.ReadLine();
                var coincidencias = Busquedas.BuscarCoincidencias(libros, palabra);
                if (coincidencias.Count > 0)
                {
                    Console.WriteLine("Coincidencias encontradas:");
                    foreach (var l in coincidencias) Console.WriteLine(l);
                }
                else Console.WriteLine("No se encontraron coincidencias.");
                break;

            default:
                Console.WriteLine("Opción inválida.");
                break;
        }
    }
}