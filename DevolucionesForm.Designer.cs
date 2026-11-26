namespace sistemabi2
{
    partial class DevolucionesForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelCabecera;
        private System.Windows.Forms.Label lblTituloFormulario;
        private System.Windows.Forms.Label lblPrestamo;
        private System.Windows.Forms.ComboBox cboPrestamo;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnVolver;
        private System.Windows.Forms.DataGridView dgvDevoluciones;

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
            this.lblPrestamo = new System.Windows.Forms.Label();
            this.cboPrestamo = new System.Windows.Forms.ComboBox();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.btnVolver = new System.Windows.Forms.Button();
            this.dgvDevoluciones = new System.Windows.Forms.DataGridView();
            this.panelCabecera.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDevoluciones)).BeginInit();
            this.SuspendLayout();
            this.panelCabecera.BackColor = System.Drawing.Color.FromArgb(22, 43, 74);
            this.panelCabecera.Controls.Add(this.lblTituloFormulario);
            this.panelCabecera.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelCabecera.Size = new System.Drawing.Size(1000, 82);
            this.lblTituloFormulario.AutoSize = true;
            this.lblTituloFormulario.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTituloFormulario.ForeColor = System.Drawing.Color.White;
            this.lblTituloFormulario.Location = new System.Drawing.Point(25, 22);
            this.lblTituloFormulario.Text = "Historial de Devoluciones";
            this.lblPrestamo.AutoSize = true;
            this.lblPrestamo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPrestamo.ForeColor = System.Drawing.Color.FromArgb(50, 60, 75);
            this.lblPrestamo.Location = new System.Drawing.Point(35, 130);
            this.lblPrestamo.Text = "Préstamo a devolver";
            this.cboPrestamo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPrestamo.Location = new System.Drawing.Point(35, 160);
            this.cboPrestamo.Size = new System.Drawing.Size(350, 23);
            this.btnRegistrar.BackColor = System.Drawing.Color.FromArgb(38, 166, 112);
            this.btnRegistrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegistrar.FlatAppearance.BorderSize = 0;
            this.btnRegistrar.ForeColor = System.Drawing.Color.White;
            this.btnRegistrar.Location = new System.Drawing.Point(35, 215);
            this.btnRegistrar.Size = new System.Drawing.Size(190, 40);
            this.btnRegistrar.Text = "Registrar Devolución";
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);
            this.btnVolver.BackColor = System.Drawing.Color.FromArgb(22, 43, 74);
            this.btnVolver.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVolver.FlatAppearance.BorderSize = 0;
            this.btnVolver.ForeColor = System.Drawing.Color.White;
            this.btnVolver.Location = new System.Drawing.Point(35, 535);
            this.btnVolver.Size = new System.Drawing.Size(250, 35);
            this.btnVolver.Text = "← Volver al Menú Principal";
            this.btnVolver.Click += new System.EventHandler(this.btnVolver_Click);
            this.dgvDevoluciones.AllowUserToAddRows = false;
            this.dgvDevoluciones.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDevoluciones.BackgroundColor = System.Drawing.Color.White;
            this.dgvDevoluciones.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvDevoluciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDevoluciones.Location = new System.Drawing.Point(430, 120);
            this.dgvDevoluciones.ReadOnly = true;
            this.dgvDevoluciones.RowHeadersVisible = false;
            this.dgvDevoluciones.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDevoluciones.Size = new System.Drawing.Size(530, 450);
            this.Controls.Add(this.dgvDevoluciones);
            this.Controls.Add(this.btnVolver);
            this.Controls.Add(this.btnRegistrar);
            this.Controls.Add(this.cboPrestamo);
            this.Controls.Add(this.lblPrestamo);
            this.Controls.Add(this.panelCabecera);
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.ClientSize = new System.Drawing.Size(1000, 590);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "DevolucionesForm";
            this.Text = "Devoluciones - Sistema de Biblioteca";
            this.panelCabecera.ResumeLayout(false);
            this.panelCabecera.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDevoluciones)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
