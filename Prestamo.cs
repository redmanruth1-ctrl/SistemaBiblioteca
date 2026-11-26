using System;

namespace sistemabi2
{
    /// <summary>
    /// Entidad que representa la relación entre un usuario y un libro prestado.
    /// </summary>
    public class Prestamo
    {
        // Identificador único del préstamo.
        public int Id { get; set; }
        // Objeto Libro asociado a este préstamo.
        public Libro Libro { get; set; }
        public string Usuario { get; set; }
        public DateTime FechaPrestamo { get; set; }
        public DateTime FechaDevolucion { get; set; }
        // Indica si el ejemplar ya fue devuelto.
        public bool Devuelto { get; set; }

        /// <summary>
        /// Polimorfismo: sobrescribe ToString() para mostrar el préstamo
        /// de forma comprensible cuando se utiliza en un control visual.
        /// </summary>
        public override string ToString()
        {
            return string.Format("{0} - {1}", Libro.Titulo, Usuario);
        }
    }
}
