using System;

namespace sistemabi2
{
    /// <summary>
    /// Entidad que representa un libro dentro del sistema.
    /// Las propiedades encapsulan los datos del libro y permiten acceder a ellos
    /// mediante una interfaz sencilla para el resto de la aplicación.
    /// </summary>
    public class Libro
    {
        // Identificador único del libro.
        public int Id { get; set; }
        // Datos descriptivos del libro.
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public string ISBN { get; set; }
        public string Categoria { get; set; }
        // Cantidad total y cantidad que todavía se puede prestar.
        public int Cantidad { get; set; }
        public int Disponible { get; set; }

        /// <summary>
        /// Polimorfismo: reemplaza el método ToString() heredado de System.Object.
        /// Así, el libro puede mostrarse con información útil en un ComboBox.
        /// </summary>
        public override string ToString()
        {
            return string.Format("{0} - {1}", Titulo, Autor);
        }
    }
}
