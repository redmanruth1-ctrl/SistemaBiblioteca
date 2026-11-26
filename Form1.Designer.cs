namespace sistemabi2
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelLateral;
        private System.Windows.Forms.Panel panelContenido;
        private System.Windows.Forms.Label lblNombreSistema;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Label lblBienvenida;
        private System.Windows.Forms.Label lblDescripcion;
        private System.Windows.Forms.Button btnLibros;
        private System.Windows.Forms.Button btnPrestamos;
        private System.Windows.Forms.Button btnDevoluciones;
        private System.Windows.Forms.Button btnSalir;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panelLateral = new System.Windows.Forms.Panel();
            this.btnSalir = new System.Windows.Forms.Button();
            this.btnDevoluciones = new System.Windows.Forms.Button();
            this.btnPrestamos = new System.Windows.Forms.Button();
            this.btnLibros = new System.Windows.Forms.Button();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblNombreSistema = new System.Windows.Forms.Label();
            this.panelContenido = new System.Windows.Forms.Panel();
            this.lblDescripcion = new System.Windows.Forms.Label();
            this.lblBienvenida = new System.Windows.Forms.Label();
            this.panelLateral.SuspendLayout();
            this.panelContenido.SuspendLayout();
            this.SuspendLayout();
            // panelLateral
            this.panelLateral.BackColor = System.Drawing.Color.FromArgb(22, 43, 74);
            this.panelLateral.Controls.Add(this.btnSalir);
            this.panelLateral.Controls.Add(this.btnDevoluciones);
            this.panelLateral.Controls.Add(this.btnPrestamos);
            this.panelLateral.Controls.Add(this.btnLibros);
            this.panelLateral.Controls.Add(this.lblSubtitulo);
            this.panelLateral.Controls.Add(this.lblNombreSistema);
            this.panelLateral.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLateral.Location = new System.Drawing.Point(0, 0);
            this.panelLateral.Name = "panelLateral";
            this.panelLateral.Size = new System.Drawing.Size(245, 560);
            // lblNombreSistema
            this.lblNombreSistema.AutoSize = true;
            this.lblNombreSistema.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblNombreSistema.ForeColor = System.Drawing.Color.White;
            this.lblNombreSistema.Location = new System.Drawing.Point(24, 35);
            this.lblNombreSistema.Name = "lblNombreSistema";
            this.lblNombreSistema.Size = new System.Drawing.Size(192, 32);
            this.lblNombreSistema.Text = "Sistema de";
            // lblSubtitulo
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(92, 181, 232);
            this.lblSubtitulo.Location = new System.Drawing.Point(24, 68);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(130, 32);
            this.lblSubtitulo.Text = "Biblioteca";
            // Buttons
            this.btnLibros.BackColor = System.Drawing.Color.FromArgb(36, 61, 96);
            this.btnLibros.FlatAppearance.BorderSize = 0;
            this.btnLibros.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLibros.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnLibros.ForeColor = System.Drawing.Color.White;
            this.btnLibros.Location = new System.Drawing.Point(15, 150);
            this.btnLibros.Name = "btnLibros";
            this.btnLibros.Size = new System.Drawing.Size(215, 48);
            this.btnLibros.Text = "  Libros";
            this.btnLibros.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLibros.UseVisualStyleBackColor = false;
            this.btnLibros.Click += new System.EventHandler(this.btnLibros_Click);
            this.btnPrestamos = CrearBotonMenu(this.btnPrestamos, "  Préstamos", 205);
            this.btnPrestamos.Click += new System.EventHandler(this.btnPrestamos_Click);
            this.btnDevoluciones = CrearBotonMenu(this.btnDevoluciones, "  Devoluciones", 260);
            this.btnDevoluciones.Click += new System.EventHandler(this.btnDevoluciones_Click);
            this.btnSalir = CrearBotonMenu(this.btnSalir, "  Salir", 475);
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // panelContenido
            this.panelContenido.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.panelContenido.Controls.Add(this.lblDescripcion);
            this.panelContenido.Controls.Add(this.lblBienvenida);
            this.panelContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContenido.Location = new System.Drawing.Point(245, 0);
            this.panelContenido.Name = "panelContenido";
            this.panelContenido.Size = new System.Drawing.Size(755, 560);
            // lblBienvenida
            this.lblBienvenida.AutoSize = true;
            this.lblBienvenida.Font = new System.Drawing.Font("Segoe UI", 25F, System.Drawing.FontStyle.Bold);
            this.lblBienvenida.ForeColor = System.Drawing.Color.FromArgb(22, 43, 74);
            this.lblBienvenida.Location = new System.Drawing.Point(65, 155);
            this.lblBienvenida.Name = "lblBienvenida";
            this.lblBienvenida.Size = new System.Drawing.Size(458, 46);
            this.lblBienvenida.Text = "Bienvenido a tu biblioteca";
            // lblDescripcion
            this.lblDescripcion.AutoSize = false;
            this.lblDescripcion.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblDescripcion.ForeColor = System.Drawing.Color.FromArgb(90, 100, 115);
            this.lblDescripcion.Location = new System.Drawing.Point(70, 220);
            this.lblDescripcion.Name = "lblDescripcion";
            this.lblDescripcion.Size = new System.Drawing.Size(520, 80);
            this.lblDescripcion.Text = "Administra tus libros, préstamos y devoluciones\r\nde forma sencilla y organizada.";
            // Form1
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 560);
            this.Controls.Add(this.panelContenido);
            this.Controls.Add(this.panelLateral);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sistema de Biblioteca";
            this.panelLateral.ResumeLayout(false);
            this.panelLateral.PerformLayout();
            this.panelContenido.ResumeLayout(false);
            this.panelContenido.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Button CrearBotonMenu(System.Windows.Forms.Button boton, string texto, int y)
        {
            boton.BackColor = System.Drawing.Color.FromArgb(22, 43, 74);
            boton.FlatAppearance.BorderSize = 0;
            boton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            boton.Font = new System.Drawing.Font("Segoe UI", 11F);
            boton.ForeColor = System.Drawing.Color.White;
            boton.Location = new System.Drawing.Point(15, y);
            boton.Name = texto.Trim().Replace(" ", "");
            boton.Size = new System.Drawing.Size(215, 48);
            boton.Text = texto;
            boton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            boton.UseVisualStyleBackColor = false;
            return boton;
        }

        #endregion
    }
}

