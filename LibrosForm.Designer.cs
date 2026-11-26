namespace sistemabi2
{
    partial class LibrosForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelCabecera;
        private System.Windows.Forms.Label lblTituloFormulario;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblAutor;
        private System.Windows.Forms.Label lblISBN;
        private System.Windows.Forms.Label lblCategoria;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.TextBox txtTitulo;
        private System.Windows.Forms.TextBox txtAutor;
        private System.Windows.Forms.TextBox txtISBN;
        private System.Windows.Forms.ComboBox cboCategoria;
        private System.Windows.Forms.NumericUpDown nudCantidad;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnVolver;
        private System.Windows.Forms.DataGridView dgvLibros;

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
            this.lblBuscar = new System.Windows.Forms.Label();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblAutor = new System.Windows.Forms.Label();
            this.lblISBN = new System.Windows.Forms.Label();
            this.lblCategoria = new System.Windows.Forms.Label();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.txtTitulo = new System.Windows.Forms.TextBox();
            this.txtAutor = new System.Windows.Forms.TextBox();
            this.txtISBN = new System.Windows.Forms.TextBox();
            this.cboCategoria = new System.Windows.Forms.ComboBox();
            this.nudCantidad = new System.Windows.Forms.NumericUpDown();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.btnEditar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnVolver = new System.Windows.Forms.Button();
            this.dgvLibros = new System.Windows.Forms.DataGridView();
            this.panelCabecera.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLibros)).BeginInit();
            this.SuspendLayout();
            this.panelCabecera.BackColor = System.Drawing.Color.FromArgb(22, 43, 74);
            this.panelCabecera.Controls.Add(this.lblTituloFormulario);
            this.panelCabecera.Controls.Add(this.lblBuscar);
            this.panelCabecera.Controls.Add(this.txtBuscar);
            this.panelCabecera.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelCabecera.Size = new System.Drawing.Size(1000, 82);
            this.lblTituloFormulario.AutoSize = true;
            this.lblTituloFormulario.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTituloFormulario.ForeColor = System.Drawing.Color.White;
            this.lblTituloFormulario.Location = new System.Drawing.Point(25, 22);
            this.lblTituloFormulario.Text = "Gestión de Libros";
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblBuscar.ForeColor = System.Drawing.Color.White;
            this.lblBuscar.Location = new System.Drawing.Point(590, 15);
            this.lblBuscar.Text = "Buscar libro";
            this.txtBuscar.Location = new System.Drawing.Point(590, 39);
            this.txtBuscar.Size = new System.Drawing.Size(350, 23);
            this.txtBuscar.TextChanged += new System.EventHandler(this.txtBuscar_TextChanged);
            ConfigurarEtiqueta(this.lblTitulo, "Título", 30, 112);
            ConfigurarEtiqueta(this.lblAutor, "Autor", 30, 165);
            ConfigurarEtiqueta(this.lblISBN, "ISBN", 30, 218);
            ConfigurarEtiqueta(this.lblCategoria, "Categoría", 30, 271);
            ConfigurarEtiqueta(this.lblCantidad, "Cantidad", 30, 324);
            ConfigurarTexto(this.txtTitulo, 130, 108);
            ConfigurarTexto(this.txtAutor, 130, 161);
            ConfigurarTexto(this.txtISBN, 130, 214);
            this.cboCategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCategoria.Items.AddRange(new object[] { "General", "Novela", "Ciencia", "Historia", "Tecnología", "Arte", "Infantil" });
            this.cboCategoria.Location = new System.Drawing.Point(130, 267);
            this.cboCategoria.Size = new System.Drawing.Size(290, 23);
            this.nudCantidad.Location = new System.Drawing.Point(130, 320);
            this.nudCantidad.Minimum = 1;
            this.nudCantidad.Maximum = 10000;
            this.nudCantidad.Size = new System.Drawing.Size(100, 23);
            ConfigurarBoton(this.btnAgregar, "Agregar", 30, 370, System.Drawing.Color.FromArgb(38, 166, 112));
            ConfigurarBoton(this.btnEditar, "Editar", 140, 370, System.Drawing.Color.FromArgb(44, 125, 190));
            ConfigurarBoton(this.btnEliminar, "Eliminar", 250, 370, System.Drawing.Color.FromArgb(205, 72, 72));
            ConfigurarBoton(this.btnLimpiar, "Limpiar", 360, 370, System.Drawing.Color.FromArgb(110, 120, 132));
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            this.btnEditar.Click += new System.EventHandler(this.btnEditar_Click);
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            this.btnVolver.BackColor = System.Drawing.Color.FromArgb(22, 43, 74);
            this.btnVolver.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVolver.FlatAppearance.BorderSize = 0;
            this.btnVolver.ForeColor = System.Drawing.Color.White;
            this.btnVolver.Location = new System.Drawing.Point(30, 535);
            this.btnVolver.Size = new System.Drawing.Size(250, 35);
            this.btnVolver.Text = "← Volver al Menú Principal";
            this.btnVolver.Click += new System.EventHandler(this.btnVolver_Click);
            this.dgvLibros.AllowUserToAddRows = false;
            this.dgvLibros.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLibros.BackgroundColor = System.Drawing.Color.White;
            this.dgvLibros.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvLibros.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLibros.Location = new System.Drawing.Point(450, 108);
            this.dgvLibros.MultiSelect = false;
            this.dgvLibros.ReadOnly = true;
            this.dgvLibros.RowHeadersVisible = false;
            this.dgvLibros.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLibros.Size = new System.Drawing.Size(510, 462);
            this.dgvLibros.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvLibros_CellClick);
            this.Controls.Add(this.dgvLibros);
            this.Controls.Add(this.btnVolver);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnEditar);
            this.Controls.Add(this.btnAgregar);
            this.Controls.Add(this.nudCantidad);
            this.Controls.Add(this.cboCategoria);
            this.Controls.Add(this.txtISBN);
            this.Controls.Add(this.txtAutor);
            this.Controls.Add(this.txtTitulo);
            this.Controls.Add(this.lblCantidad);
            this.Controls.Add(this.lblCategoria);
            this.Controls.Add(this.lblISBN);
            this.Controls.Add(this.lblAutor);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.panelCabecera);
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.ClientSize = new System.Drawing.Size(1000, 590);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "LibrosForm";
            this.Text = "Libros - Sistema de Biblioteca";
            this.panelCabecera.ResumeLayout(false);
            this.panelCabecera.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLibros)).EndInit();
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

        private void ConfigurarTexto(System.Windows.Forms.TextBox texto, int x, int y)
        {
            texto.Location = new System.Drawing.Point(x, y);
            texto.Size = new System.Drawing.Size(290, 23);
        }

        private void ConfigurarBoton(System.Windows.Forms.Button boton, string texto, int x, int y, System.Drawing.Color color)
        {
            boton.BackColor = color;
            boton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            boton.FlatAppearance.BorderSize = 0;
            boton.ForeColor = System.Drawing.Color.White;
            boton.Location = new System.Drawing.Point(x, y);
            boton.Size = new System.Drawing.Size(100, 38);
            boton.Text = texto;
        }
    }
}
