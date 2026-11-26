namespace sistemabi2
{
    partial class PrestamosForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelCabecera;
        private System.Windows.Forms.Label lblTituloFormulario;
        private System.Windows.Forms.Label lblLibro;
        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.Label lblFechaPrestamo;
        private System.Windows.Forms.Label lblFechaDevolucion;
        private System.Windows.Forms.ComboBox cboLibro;
        private System.Windows.Forms.TextBox txtUsuario;
        private System.Windows.Forms.DateTimePicker dtpPrestamo;
        private System.Windows.Forms.DateTimePicker dtpDevolucion;
        private System.Windows.Forms.Button btnPrestar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnVolver;
        private System.Windows.Forms.DataGridView dgvPrestamos;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panelCabecera = new System.Windows.Forms.Panel();
            this.lblTituloFormulario = new System.Windows.Forms.Label();
            this.lblLibro = new System.Windows.Forms.Label();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.lblFechaPrestamo = new System.Windows.Forms.Label();
            this.lblFechaDevolucion = new System.Windows.Forms.Label();
            this.cboLibro = new System.Windows.Forms.ComboBox();
            this.txtUsuario = new System.Windows.Forms.TextBox();
            this.dtpPrestamo = new System.Windows.Forms.DateTimePicker();
            this.dtpDevolucion = new System.Windows.Forms.DateTimePicker();
            this.btnPrestar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnVolver = new System.Windows.Forms.Button();
            this.dgvPrestamos = new System.Windows.Forms.DataGridView();
            this.panelCabecera.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrestamos)).BeginInit();
            this.SuspendLayout();
            this.panelCabecera.BackColor = System.Drawing.Color.FromArgb(22, 43, 74);
            this.panelCabecera.Controls.Add(this.lblTituloFormulario);
            this.panelCabecera.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelCabecera.Size = new System.Drawing.Size(1000, 82);
            this.lblTituloFormulario.AutoSize = true;
            this.lblTituloFormulario.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTituloFormulario.ForeColor = System.Drawing.Color.White;
            this.lblTituloFormulario.Location = new System.Drawing.Point(25, 22);
            this.lblTituloFormulario.Text = "Préstamos Activos";
            ConfigurarEtiqueta(this.lblLibro, "Libro disponible", 35, 125);
            ConfigurarEtiqueta(this.lblUsuario, "Nombre del usuario", 35, 185);
            ConfigurarEtiqueta(this.lblFechaPrestamo, "Fecha de préstamo", 35, 245);
            ConfigurarEtiqueta(this.lblFechaDevolucion, "Fecha de devolución", 35, 305);
            this.cboLibro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLibro.Location = new System.Drawing.Point(190, 121);
            this.cboLibro.Size = new System.Drawing.Size(250, 23);
            this.txtUsuario.Location = new System.Drawing.Point(190, 181);
            this.txtUsuario.Size = new System.Drawing.Size(250, 23);
            this.dtpPrestamo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpPrestamo.Location = new System.Drawing.Point(190, 241);
            this.dtpPrestamo.Size = new System.Drawing.Size(150, 23);
            this.dtpPrestamo.ValueChanged += new System.EventHandler(this.dtpPrestamo_ValueChanged);
            this.dtpDevolucion.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDevolucion.Location = new System.Drawing.Point(190, 301);
            this.dtpDevolucion.Size = new System.Drawing.Size(150, 23);
            this.dtpDevolucion.Value = System.DateTime.Today.AddDays(7);
            ConfigurarBoton(this.btnPrestar, "Prestar Libro", 35, 370, System.Drawing.Color.FromArgb(38, 166, 112));
            ConfigurarBoton(this.btnCancelar, "Cancelar", 180, 370, System.Drawing.Color.FromArgb(110, 120, 132));
            this.btnPrestar.Click += new System.EventHandler(this.btnPrestar_Click);
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            this.btnVolver.BackColor = System.Drawing.Color.FromArgb(22, 43, 74);
            this.btnVolver.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVolver.FlatAppearance.BorderSize = 0;
            this.btnVolver.ForeColor = System.Drawing.Color.White;
            this.btnVolver.Location = new System.Drawing.Point(35, 535);
            this.btnVolver.Size = new System.Drawing.Size(250, 35);
            this.btnVolver.Text = "← Volver al Menú Principal";
            this.btnVolver.Click += new System.EventHandler(this.btnVolver_Click);
            this.dgvPrestamos.AllowUserToAddRows = false;
            this.dgvPrestamos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPrestamos.BackgroundColor = System.Drawing.Color.White;
            this.dgvPrestamos.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvPrestamos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPrestamos.Location = new System.Drawing.Point(480, 120);
            this.dgvPrestamos.ReadOnly = true;
            this.dgvPrestamos.RowHeadersVisible = false;
            this.dgvPrestamos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPrestamos.Size = new System.Drawing.Size(480, 450);
            this.Controls.Add(this.dgvPrestamos);
            this.Controls.Add(this.btnVolver);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnPrestar);
            this.Controls.Add(this.dtpDevolucion);
            this.Controls.Add(this.dtpPrestamo);
            this.Controls.Add(this.txtUsuario);
            this.Controls.Add(this.cboLibro);
            this.Controls.Add(this.lblFechaDevolucion);
            this.Controls.Add(this.lblFechaPrestamo);
            this.Controls.Add(this.lblUsuario);
            this.Controls.Add(this.lblLibro);
            this.Controls.Add(this.panelCabecera);
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.ClientSize = new System.Drawing.Size(1000, 590);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "PrestamosForm";
            this.Text = "Préstamos - Sistema de Biblioteca";
            this.panelCabecera.ResumeLayout(false);
            this.panelCabecera.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrestamos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void ConfigurarEtiqueta(System.Windows.Forms.Label etiqueta, string texto, int x, int y)
        {
            etiqueta.AutoSize = true;
            etiqueta.Font = new System.Drawing.Font("Segoe UI", 10F);
            etiqueta.ForeColor = System.Drawing.Color.FromArgb(50, 60, 75);
            etiqueta.Location = new System.Drawing.Point(x, y);
            etiqueta.Text = texto;
        }

        private void ConfigurarBoton(System.Windows.Forms.Button boton, string texto, int x, int y, System.Drawing.Color color)
        {
            boton.BackColor = color;
            boton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            boton.FlatAppearance.BorderSize = 0;
            boton.ForeColor = System.Drawing.Color.White;
            boton.Location = new System.Drawing.Point(x, y);
            boton.Size = new System.Drawing.Size(130, 38);
            boton.Text = texto;
        }
    }
}
