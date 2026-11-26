using System;
using System.Linq;
using System.Windows.Forms;

namespace sistemabi2
{
    /// <summary>
    /// Formulario para registrar y administrar libros.
    /// Hereda de Form y encapsula la interacción de los controles de pantalla.
    /// </summary>
    public partial class LibrosForm : Form
    {
        // Campo privado encapsulado: guarda el libro seleccionado en el grid.
        private Libro libroSeleccionado;

        // Constructor del objeto formulario.
        public LibrosForm()
        {
            InitializeComponent();
            cboCategoria.SelectedIndex = 0;
            ActualizarGrid();
        }

        private void ActualizarGrid()
        {
            // Variables locales: busqueda contiene el filtro y libros contiene
            // la colección resultante que se asignará al DataGridView.
            string busqueda = txtBuscar.Text.Trim().ToLower();
            var libros = BibliotecaDatos.Libros.Where(l =>
                string.IsNullOrEmpty(busqueda) ||
                l.Titulo.ToLower().Contains(busqueda) ||
                l.Autor.ToLower().Contains(busqueda) ||
                l.ISBN.ToLower().Contains(busqueda) ||
                l.Categoria.ToLower().Contains(busqueda)).ToList();
            dgvLibros.DataSource = null;
            dgvLibros.DataSource = libros;
            if (dgvLibros.Columns.Count > 0)
            {
                dgvLibros.Columns["Id"].HeaderText = "ID";
                dgvLibros.Columns["Titulo"].HeaderText = "Título";
                dgvLibros.Columns["Categoria"].HeaderText = "Categoría";
                dgvLibros.Columns["Cantidad"].HeaderText = "Cantidad";
                dgvLibros.Columns["Disponible"].HeaderText = "Disponibles";
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            // Método de evento que coordina validación, creación del objeto Libro
            // y actualización de la vista.
            if (!ValidarCampos()) return;
            BibliotecaDatos.AgregarLibro(txtTitulo.Text.Trim(), txtAutor.Text.Trim(), txtISBN.Text.Trim(), cboCategoria.Text, (int)nudCantidad.Value);
            MessageBox.Show("El libro se ha registrado correctamente.", "Operación completada", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LimpiarCampos();
            ActualizarGrid();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            // Se modifica el objeto libroSeleccionado sin reemplazar la lista completa.
            if (libroSeleccionado == null)
            {
                MessageBox.Show("Selecciona un libro para editar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidarCampos()) return;
            int prestados = libroSeleccionado.Cantidad - libroSeleccionado.Disponible;
            if (nudCantidad.Value < prestados)
            {
                MessageBox.Show("La cantidad no puede ser menor que los ejemplares actualmente prestados.", "Cantidad no válida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            libroSeleccionado.Titulo = txtTitulo.Text.Trim();
            libroSeleccionado.Autor = txtAutor.Text.Trim();
            libroSeleccionado.ISBN = txtISBN.Text.Trim();
            libroSeleccionado.Categoria = cboCategoria.Text;
            libroSeleccionado.Disponible += (int)nudCantidad.Value - libroSeleccionado.Cantidad;
            libroSeleccionado.Cantidad = (int)nudCantidad.Value;
            MessageBox.Show("El libro se ha actualizado correctamente.", "Operación completada", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LimpiarCampos();
            ActualizarGrid();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            // La regla de eliminación se delega a BibliotecaDatos para mantener
            // encapsulada la lógica relacionada con los préstamos activos.
            if (libroSeleccionado == null)
            {
                MessageBox.Show("Selecciona un libro para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (BibliotecaDatos.TienePrestamosActivos(libroSeleccionado))
            {
                MessageBox.Show("No se puede eliminar un libro con préstamos activos.", "Operación no permitida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("¿Deseas eliminar el libro seleccionado?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                BibliotecaDatos.Libros.Remove(libroSeleccionado);
                MessageBox.Show("El libro se ha eliminado correctamente.", "Operación completada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                ActualizarGrid();
            }
        }

        private bool ValidarCampos()
        {
            // Método privado: solo el formulario puede utilizar esta validación.
            if (string.IsNullOrWhiteSpace(txtTitulo.Text) || string.IsNullOrWhiteSpace(txtAutor.Text) || string.IsNullOrWhiteSpace(txtISBN.Text) || string.IsNullOrWhiteSpace(cboCategoria.Text) || nudCantidad.Value < 1)
            {
                MessageBox.Show("Completa todos los campos y especifica una cantidad válida.", "Datos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void dgvLibros_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // DataBoundItem devuelve el objeto Libro asociado a la fila seleccionada.
            if (e.RowIndex < 0 || dgvLibros.Rows[e.RowIndex].DataBoundItem == null) return;
            libroSeleccionado = (Libro)dgvLibros.Rows[e.RowIndex].DataBoundItem;
            txtTitulo.Text = libroSeleccionado.Titulo;
            txtAutor.Text = libroSeleccionado.Autor;
            txtISBN.Text = libroSeleccionado.ISBN;
            cboCategoria.Text = libroSeleccionado.Categoria;
            nudCantidad.Value = libroSeleccionado.Cantidad;
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            ActualizarGrid();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            // Restablece el estado del formulario y libera la referencia al objeto seleccionado.
            libroSeleccionado = null;
            txtTitulo.Clear();
            txtAutor.Clear();
            txtISBN.Clear();
            cboCategoria.SelectedIndex = 0;
            nudCantidad.Value = 1;
            dgvLibros.ClearSelection();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
