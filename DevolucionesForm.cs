using System;
using System.Linq;
using System.Windows.Forms;

namespace sistemabi2
{
    /// <summary>
    /// Formulario para registrar devoluciones y consultar su historial.
    /// Hereda de Form y trabaja con objetos Prestamo seleccionados desde la interfaz.
    /// </summary>
    public partial class DevolucionesForm : Form
    {
        // Constructor del formulario de devoluciones.
        public DevolucionesForm()
        {
            InitializeComponent();
            ActualizarDatos();
        }

        private void ActualizarDatos()
        {
            // La lista de objetos Prestamo activos se enlaza al ComboBox.
            cboPrestamo.DataSource = null;
            cboPrestamo.DataSource = BibliotecaDatos.PrestamosActivos().ToList();
            cboPrestamo.DisplayMember = "ToString";
            cboPrestamo.ValueMember = "Id";
            dgvDevoluciones.DataSource = null;
            dgvDevoluciones.DataSource = BibliotecaDatos.HistorialDevoluciones().Select(p => new
            {
                p.Id,
                Libro = p.Libro.Titulo,
                p.Usuario,
                FechaPrestamo = p.FechaPrestamo.ToShortDateString(),
                FechaDevolucion = p.FechaDevolucion.ToShortDateString(),
                Estado = "Devuelto"
            }).ToList();
            if (dgvDevoluciones.Columns.Count > 0)
            {
                dgvDevoluciones.Columns["Id"].HeaderText = "ID";
                dgvDevoluciones.Columns["FechaPrestamo"].HeaderText = "Fecha de préstamo";
                dgvDevoluciones.Columns["FechaDevolucion"].HeaderText = "Fecha de devolución";
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            // Se recupera el objeto Prestamo seleccionado y se delega la regla
            // de devolución a la clase BibliotecaDatos.
            Prestamo prestamo = cboPrestamo.SelectedItem as Prestamo;
            if (prestamo == null)
            {
                MessageBox.Show("Selecciona un préstamo activo.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("¿Confirmas la devolución del libro?", "Confirmar devolución", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            BibliotecaDatos.RegistrarDevolucion(prestamo);
            MessageBox.Show("La devolución se ha registrado correctamente.", "Operación completada", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ActualizarDatos();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
