using System.Windows.Forms;

namespace sistemabi2
{
    /// <summary>
    /// Formulario principal de la aplicación.
    /// Hereda de Form, por lo que reutiliza el comportamiento y controles
    /// básicos de Windows Forms mediante herencia.
    /// </summary>
    public partial class Form1 : Form
    {
        // Constructor: inicializa los controles definidos en el archivo Designer.
        public Form1()
        {
            InitializeComponent();
        }

        private void AbrirFormulario(Form formulario)
        {
            // Form es el tipo base; formulario puede ser un objeto LibrosForm,
            // PrestamosForm o DevolucionesForm. Esto demuestra polimorfismo:
            // se utiliza una referencia Form para trabajar con distintas clases derivadas.
            formulario.StartPosition = FormStartPosition.CenterScreen;
            formulario.FormClosed += delegate { Show(); };
            Hide();
            formulario.Show();
        }

        private void btnLibros_Click(object sender, System.EventArgs e)
        {
            // Se crea un objeto de la clase LibrosForm cuando el usuario hace clic.
            AbrirFormulario(new LibrosForm());
        }

        private void btnPrestamos_Click(object sender, System.EventArgs e)
        {
            // El evento crea y abre un objeto del formulario de préstamos.
            AbrirFormulario(new PrestamosForm());
        }

        private void btnDevoluciones_Click(object sender, System.EventArgs e)
        {
            // El evento crea y abre un objeto del formulario de devoluciones.
            AbrirFormulario(new DevolucionesForm());
        }

        private void btnSalir_Click(object sender, System.EventArgs e)
        {
            Close();
        }
    }
}
