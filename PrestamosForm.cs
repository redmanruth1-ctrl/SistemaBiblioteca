using System;
using System.Linq;
using System.Windows.Forms;

namespace sistemabi2
{
    /// <summary>
    /// Formulario para crear y consultar préstamos.
    /// Es una clase derivada de Form y utiliza objetos Libro y Prestamo.
    /// </summary>
    public partial class PrestamosForm : Form
    {
        // Constructor del formulario de préstamos.
        public PrestamosForm()
        {
            InitializeComponent();
            ActualizarDatos();
        }

        private void ActualizarDatos()
        {
            // Se crean colecciones temporales para enlazar objetos del dominio
            // con los controles ComboBox y DataGridView.
            cboLibro.DataSource = null;
            cboLibro.DataSource = BibliotecaDatos.Libros.Where(l => l.Disponible > 0).ToList();
            cboLibro.DisplayMember = "Titulo";
            cboLibro.ValueMember = "Id";
            dgvPrestamos.DataSource = null;
            dgvPrestamos.DataSource = BibliotecaDatos.PrestamosActivos().Select(p => new
            {
                p.Id,
                Libro = p.Libro.Titulo,
                p.Usuario,
                FechaPrestamo = p.FechaPrestamo.ToShortDateString(),
                FechaDevolucion = p.FechaDevolucion.ToShortDateString()
            }).ToList();
            if (dgvPrestamos.Columns.Count > 0)
            {
                dgvPrestamos.Columns["Id"].HeaderText = "ID";
                dgvPrestamos.Columns["FechaPrestamo"].HeaderText = "Fecha de préstamo";
                dgvPrestamos.Columns["FechaDevolucion"].HeaderText = "Fecha de devolución";
            }
        }

        private void btnPrestar_Click(object sender, EventArgs e)
        {
            // Se obtiene el objeto Libro seleccionado desde el ComboBox.
            Libro libro = cboLibro.SelectedItem as Libro;
            if (libro == null)
            {
                MessageBox.Show("Selecciona un libro disponible.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                MessageBox.Show("Escribe el nombre del usuario.", "Datos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsuario.Focus();
                return;
            }
            if (dtpDevolucion.Value.Date < dtpPrestamo.Value.Date)
            {
                MessageBox.Show("La fecha de devolución no puede ser anterior a la fecha de préstamo.", "Fechas no válidas", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (BibliotecaDatos.CrearPrestamo(libro, txtUsuario.Text.Trim(), dtpPrestamo.Value, dtpDevolucion.Value) == null)
            {
                MessageBox.Show("El libro ya no tiene existencias disponibles.", "Operación no permitida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ActualizarDatos();
                return;
            }
            MessageBox.Show("El préstamo se ha registrado correctamente.", "Operación completada", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LimpiarCampos();
            ActualizarDatos();
        }

        private void dtpPrestamo_ValueChanged(object sender, EventArgs e)
        {
            // Método de evento que mantiene coherentes las fechas del préstamo.
            dtpDevolucion.MinDate = dtpPrestamo.Value.Date;
            if (dtpDevolucion.Value.Date < dtpPrestamo.Value.Date)
                dtpDevolucion.Value = dtpPrestamo.Value.Date;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            // Método privado que restablece los valores de los controles.
            txtUsuario.Clear();
            dtpPrestamo.Value = DateTime.Today;
            dtpDevolucion.Value = DateTime.Today.AddDays(7);
            if (cboLibro.Items.Count > 0) cboLibro.SelectedIndex = 0;
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
