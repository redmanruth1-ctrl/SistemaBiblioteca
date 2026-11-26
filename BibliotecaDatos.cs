using System;
using System.Collections.Generic;
using System.Linq;

namespace sistemabi2
{
    /// <summary>
    /// Clase estática que encapsula el almacenamiento temporal de la aplicación.
    /// Al ser estática, existe una única instancia compartida por todos los formularios.
    /// </summary>
    public static class BibliotecaDatos
    {
        // Las propiedades permiten consultar las listas, pero solo esta clase
        // puede reemplazar la referencia de cada lista gracias a private set.
        public static List<Libro> Libros { get; private set; }
        public static List<Prestamo> Prestamos { get; private set; }

        // Variables privadas encapsuladas para generar identificadores consecutivos.
        private static int siguienteLibroId = 1;
        private static int siguientePrestamoId = 1;

        // Constructor estático: se ejecuta una sola vez antes del primer uso de la clase.
        static BibliotecaDatos()
        {
            Libros = new List<Libro>();
            Prestamos = new List<Prestamo>();
        }

        public static Libro AgregarLibro(string titulo, string autor, string isbn, string categoria, int cantidad)
        {
            // Objeto Libro creado mediante un inicializador de propiedades.
            Libro libro = new Libro
            {
                Id = siguienteLibroId++,
                Titulo = titulo,
                Autor = autor,
                ISBN = isbn,
                Categoria = categoria,
                Cantidad = cantidad,
                Disponible = cantidad
            };
            Libros.Add(libro);
            return libro;
        }

        public static Prestamo CrearPrestamo(Libro libro, string usuario, DateTime fechaPrestamo, DateTime fechaDevolucion)
        {
            if (libro == null || libro.Disponible <= 0)
            {
                return null;
            }

            // Se modifica el objeto Libro recibido para actualizar su disponibilidad.
            libro.Disponible--;
            // Objeto Prestamo que relaciona el libro con el usuario y las fechas.
            Prestamo prestamo = new Prestamo
            {
                Id = siguientePrestamoId++,
                Libro = libro,
                Usuario = usuario,
                FechaPrestamo = fechaPrestamo,
                FechaDevolucion = fechaDevolucion,
                Devuelto = false
            };
            Prestamos.Add(prestamo);
            return prestamo;
        }

        public static bool RegistrarDevolucion(Prestamo prestamo)
        {
            if (prestamo == null || prestamo.Devuelto)
            {
                return false;
            }

            // El método concentra la regla de negocio y protege la consistencia
            // entre el estado del préstamo y la cantidad disponible del libro.
            prestamo.Devuelto = true;
            prestamo.Libro.Disponible++;
            return true;
        }

        public static bool TienePrestamosActivos(Libro libro)
        {
            return Prestamos.Any(p => p.Libro == libro && !p.Devuelto);
        }

        public static IEnumerable<Prestamo> PrestamosActivos()
        {
            return Prestamos.Where(p => !p.Devuelto);
        }

        public static IEnumerable<Prestamo> HistorialDevoluciones()
        {
            return Prestamos.Where(p => p.Devuelto);
        }
    }
}
