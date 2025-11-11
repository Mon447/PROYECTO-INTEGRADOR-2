namespace PROYECTO_INTEGRADOR_2
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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
            this.btnRegistrarLibro = new System.Windows.Forms.Button();
            this.btnBuscarLibro = new System.Windows.Forms.Button();
            this.btnOrdenarLibros = new System.Windows.Forms.Button();
            this.btnSolicitarPrestamo = new System.Windows.Forms.Button();
            this.btnRegistrarDevolucion = new System.Windows.Forms.Button();
            this.txtTitulo = new System.Windows.Forms.TextBox();
            this.txtAutor = new System.Windows.Forms.TextBox();
            this.txtAnio = new System.Windows.Forms.TextBox();
            this.Titulo = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtBusqueda = new System.Windows.Forms.TextBox();
            this.txtUsuarioPrestamo = new System.Windows.Forms.TextBox();
            this.txtLibroSolicitado = new System.Windows.Forms.TextBox();
            this.txtLibroDevuelto = new System.Windows.Forms.TextBox();
            this.txtEstadoLibro = new System.Windows.Forms.TextBox();
            this.dgvLibros = new System.Windows.Forms.DataGridView();
            this.label8 = new System.Windows.Forms.Label();
            this.cbxCriterioBusqueda = new System.Windows.Forms.ComboBox();
            this.dgvResultadosBusqueda = new System.Windows.Forms.DataGridView();
            this.label9 = new System.Windows.Forms.Label();
            this.cbxCriterioOrdenamiento = new System.Windows.Forms.ComboBox();
            this.dgvPrestamos = new System.Windows.Forms.DataGridView();
            this.label10 = new System.Windows.Forms.Label();
            this.dgvDevoluciones = new System.Windows.Forms.DataGridView();
            this.DEVOLUCIONES = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.btnSalir = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLibros)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResultadosBusqueda)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrestamos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDevoluciones)).BeginInit();
            this.SuspendLayout();
            // 
            // btnRegistrarLibro
            // 
            this.btnRegistrarLibro.Location = new System.Drawing.Point(4, 10);
            this.btnRegistrarLibro.Name = "btnRegistrarLibro";
            this.btnRegistrarLibro.Size = new System.Drawing.Size(237, 54);
            this.btnRegistrarLibro.TabIndex = 0;
            this.btnRegistrarLibro.Text = "REGISTRAR LIBRO";
            this.btnRegistrarLibro.UseVisualStyleBackColor = true;
            this.btnRegistrarLibro.Click += new System.EventHandler(this.btnRegistrarLibro_Click);
            // 
            // btnBuscarLibro
            // 
            this.btnBuscarLibro.Location = new System.Drawing.Point(249, 10);
            this.btnBuscarLibro.Name = "btnBuscarLibro";
            this.btnBuscarLibro.Size = new System.Drawing.Size(237, 53);
            this.btnBuscarLibro.TabIndex = 1;
            this.btnBuscarLibro.Text = "BUSCAR LIBRO ";
            this.btnBuscarLibro.UseVisualStyleBackColor = true;
            this.btnBuscarLibro.Click += new System.EventHandler(this.btnBuscarLibro_Click);
            // 
            // btnOrdenarLibros
            // 
            this.btnOrdenarLibros.Location = new System.Drawing.Point(506, 12);
            this.btnOrdenarLibros.Name = "btnOrdenarLibros";
            this.btnOrdenarLibros.Size = new System.Drawing.Size(237, 52);
            this.btnOrdenarLibros.TabIndex = 2;
            this.btnOrdenarLibros.Text = "ORDENAR LIBROS";
            this.btnOrdenarLibros.UseVisualStyleBackColor = true;
            this.btnOrdenarLibros.Click += new System.EventHandler(this.btnOrdenarLibros_Click);
            // 
            // btnSolicitarPrestamo
            // 
            this.btnSolicitarPrestamo.Location = new System.Drawing.Point(752, 14);
            this.btnSolicitarPrestamo.Name = "btnSolicitarPrestamo";
            this.btnSolicitarPrestamo.Size = new System.Drawing.Size(237, 52);
            this.btnSolicitarPrestamo.TabIndex = 3;
            this.btnSolicitarPrestamo.Text = "SOLICITAR PRESTAMOS";
            this.btnSolicitarPrestamo.UseVisualStyleBackColor = true;
            this.btnSolicitarPrestamo.Click += new System.EventHandler(this.btnSolicitarPrestamo_Click);
            // 
            // btnRegistrarDevolucion
            // 
            this.btnRegistrarDevolucion.Location = new System.Drawing.Point(1002, 14);
            this.btnRegistrarDevolucion.Name = "btnRegistrarDevolucion";
            this.btnRegistrarDevolucion.Size = new System.Drawing.Size(237, 52);
            this.btnRegistrarDevolucion.TabIndex = 4;
            this.btnRegistrarDevolucion.Text = "REGISTRAR DEVOLUCIÓN";
            this.btnRegistrarDevolucion.UseVisualStyleBackColor = true;
            this.btnRegistrarDevolucion.Click += new System.EventHandler(this.btnRegistrarDevolucion_Click);
            // 
            // txtTitulo
            // 
            this.txtTitulo.Location = new System.Drawing.Point(248, 112);
            this.txtTitulo.Name = "txtTitulo";
            this.txtTitulo.Size = new System.Drawing.Size(143, 22);
            this.txtTitulo.TabIndex = 5;
            // 
            // txtAutor
            // 
            this.txtAutor.Location = new System.Drawing.Point(249, 179);
            this.txtAutor.Name = "txtAutor";
            this.txtAutor.Size = new System.Drawing.Size(142, 22);
            this.txtAutor.TabIndex = 6;
            // 
            // txtAnio
            // 
            this.txtAnio.Location = new System.Drawing.Point(248, 274);
            this.txtAnio.Name = "txtAnio";
            this.txtAnio.Size = new System.Drawing.Size(142, 22);
            this.txtAnio.TabIndex = 7;
            // 
            // Titulo
            // 
            this.Titulo.AutoSize = true;
            this.Titulo.Location = new System.Drawing.Point(122, 112);
            this.Titulo.Name = "Titulo";
            this.Titulo.Size = new System.Drawing.Size(58, 16);
            this.Titulo.TabIndex = 8;
            this.Titulo.Text = "TITULO:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(122, 185);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(58, 16);
            this.label2.TabIndex = 9;
            this.label2.Text = "AUTOR:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(122, 274);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(39, 16);
            this.label3.TabIndex = 10;
            this.label3.Text = "AÑO:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(719, 112);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(86, 16);
            this.label1.TabIndex = 11;
            this.label1.Text = "BUSQUEDA:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(655, 185);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(150, 16);
            this.label4.TabIndex = 12;
            this.label4.Text = "USUARIO PRESTAMO:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(1063, 121);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(131, 16);
            this.label5.TabIndex = 13;
            this.label5.Text = "LIBRO SOLICITADO:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(1063, 182);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(125, 16);
            this.label6.TabIndex = 14;
            this.label6.Text = "LIBRO DEVUELTO:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(857, 239);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(108, 16);
            this.label7.TabIndex = 15;
            this.label7.Text = "ESTADO LIBRO:";
            // 
            // txtBusqueda
            // 
            this.txtBusqueda.Location = new System.Drawing.Point(837, 115);
            this.txtBusqueda.Name = "txtBusqueda";
            this.txtBusqueda.Size = new System.Drawing.Size(172, 22);
            this.txtBusqueda.TabIndex = 16;
            // 
            // txtUsuarioPrestamo
            // 
            this.txtUsuarioPrestamo.Location = new System.Drawing.Point(837, 179);
            this.txtUsuarioPrestamo.Name = "txtUsuarioPrestamo";
            this.txtUsuarioPrestamo.Size = new System.Drawing.Size(172, 22);
            this.txtUsuarioPrestamo.TabIndex = 17;
            // 
            // txtLibroSolicitado
            // 
            this.txtLibroSolicitado.Location = new System.Drawing.Point(1225, 115);
            this.txtLibroSolicitado.Name = "txtLibroSolicitado";
            this.txtLibroSolicitado.Size = new System.Drawing.Size(135, 22);
            this.txtLibroSolicitado.TabIndex = 18;
            // 
            // txtLibroDevuelto
            // 
            this.txtLibroDevuelto.Location = new System.Drawing.Point(1230, 176);
            this.txtLibroDevuelto.Name = "txtLibroDevuelto";
            this.txtLibroDevuelto.Size = new System.Drawing.Size(130, 22);
            this.txtLibroDevuelto.TabIndex = 19;
            // 
            // txtEstadoLibro
            // 
            this.txtEstadoLibro.Location = new System.Drawing.Point(1002, 236);
            this.txtEstadoLibro.Name = "txtEstadoLibro";
            this.txtEstadoLibro.Size = new System.Drawing.Size(222, 22);
            this.txtEstadoLibro.TabIndex = 20;
            // 
            // dgvLibros
            // 
            this.dgvLibros.BackgroundColor = System.Drawing.Color.Azure;
            this.dgvLibros.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLibros.Location = new System.Drawing.Point(4, 464);
            this.dgvLibros.Name = "dgvLibros";
            this.dgvLibros.RowHeadersWidth = 51;
            this.dgvLibros.RowTemplate.Height = 24;
            this.dgvLibros.Size = new System.Drawing.Size(334, 283);
            this.dgvLibros.TabIndex = 21;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(137, 428);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(55, 16);
            this.label8.TabIndex = 22;
            this.label8.Text = "LIBROS";
            // 
            // cbxCriterioBusqueda
            // 
            this.cbxCriterioBusqueda.FormattingEnabled = true;
            this.cbxCriterioBusqueda.Location = new System.Drawing.Point(788, 312);
            this.cbxCriterioBusqueda.Name = "cbxCriterioBusqueda";
            this.cbxCriterioBusqueda.Size = new System.Drawing.Size(201, 24);
            this.cbxCriterioBusqueda.TabIndex = 23;
            // 
            // dgvResultadosBusqueda
            // 
            this.dgvResultadosBusqueda.BackgroundColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.dgvResultadosBusqueda.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvResultadosBusqueda.GridColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.dgvResultadosBusqueda.Location = new System.Drawing.Point(365, 464);
            this.dgvResultadosBusqueda.Name = "dgvResultadosBusqueda";
            this.dgvResultadosBusqueda.RowHeadersWidth = 51;
            this.dgvResultadosBusqueda.RowTemplate.Height = 24;
            this.dgvResultadosBusqueda.Size = new System.Drawing.Size(326, 282);
            this.dgvResultadosBusqueda.TabIndex = 24;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(436, 428);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(178, 16);
            this.label9.TabIndex = 25;
            this.label9.Text = "RESULTADOS BUSQUEDA";
            // 
            // cbxCriterioOrdenamiento
            // 
            this.cbxCriterioOrdenamiento.FormattingEnabled = true;
            this.cbxCriterioOrdenamiento.Location = new System.Drawing.Point(1183, 312);
            this.cbxCriterioOrdenamiento.Name = "cbxCriterioOrdenamiento";
            this.cbxCriterioOrdenamiento.Size = new System.Drawing.Size(197, 24);
            this.cbxCriterioOrdenamiento.TabIndex = 26;
            // 
            // dgvPrestamos
            // 
            this.dgvPrestamos.BackgroundColor = System.Drawing.SystemColors.InactiveCaption;
            this.dgvPrestamos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPrestamos.Location = new System.Drawing.Point(731, 464);
            this.dgvPrestamos.Name = "dgvPrestamos";
            this.dgvPrestamos.RowHeadersWidth = 51;
            this.dgvPrestamos.RowTemplate.Height = 24;
            this.dgvPrestamos.Size = new System.Drawing.Size(326, 282);
            this.dgvPrestamos.TabIndex = 27;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(847, 428);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(92, 16);
            this.label10.TabIndex = 28;
            this.label10.Text = "PRESTAMOS";
            // 
            // dgvDevoluciones
            // 
            this.dgvDevoluciones.BackgroundColor = System.Drawing.SystemColors.InactiveCaption;
            this.dgvDevoluciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDevoluciones.Location = new System.Drawing.Point(1086, 468);
            this.dgvDevoluciones.Name = "dgvDevoluciones";
            this.dgvDevoluciones.RowHeadersWidth = 51;
            this.dgvDevoluciones.RowTemplate.Height = 24;
            this.dgvDevoluciones.Size = new System.Drawing.Size(326, 279);
            this.dgvDevoluciones.TabIndex = 29;
            // 
            // DEVOLUCIONES
            // 
            this.DEVOLUCIONES.AutoSize = true;
            this.DEVOLUCIONES.Location = new System.Drawing.Point(1202, 428);
            this.DEVOLUCIONES.Name = "DEVOLUCIONES";
            this.DEVOLUCIONES.Size = new System.Drawing.Size(112, 16);
            this.DEVOLUCIONES.TabIndex = 30;
            this.DEVOLUCIONES.Text = "DEVOLUCIONES";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(816, 354);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(149, 16);
            this.label11.TabIndex = 31;
            this.label11.Text = "CRITERIO BUSQUEDA";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(1197, 354);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(183, 16);
            this.label12.TabIndex = 32;
            this.label12.Text = "CRITERIO ORDENAMIENTO";
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(1256, 12);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(156, 54);
            this.btnSalir.TabIndex = 33;
            this.btnSalir.Text = "SALIR";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1466, 775);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.DEVOLUCIONES);
            this.Controls.Add(this.dgvDevoluciones);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.dgvPrestamos);
            this.Controls.Add(this.cbxCriterioOrdenamiento);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.dgvResultadosBusqueda);
            this.Controls.Add(this.cbxCriterioBusqueda);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.dgvLibros);
            this.Controls.Add(this.txtEstadoLibro);
            this.Controls.Add(this.txtLibroDevuelto);
            this.Controls.Add(this.txtLibroSolicitado);
            this.Controls.Add(this.txtUsuarioPrestamo);
            this.Controls.Add(this.txtBusqueda);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.Titulo);
            this.Controls.Add(this.txtAnio);
            this.Controls.Add(this.txtAutor);
            this.Controls.Add(this.txtTitulo);
            this.Controls.Add(this.btnRegistrarDevolucion);
            this.Controls.Add(this.btnSolicitarPrestamo);
            this.Controls.Add(this.btnOrdenarLibros);
            this.Controls.Add(this.btnBuscarLibro);
            this.Controls.Add(this.btnRegistrarLibro);
            this.Name = "Form1";
            this.Text = "Sistema de Gestión de Biblioteca";
            ((System.ComponentModel.ISupportInitialize)(this.dgvLibros)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResultadosBusqueda)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrestamos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDevoluciones)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnRegistrarLibro;
        private System.Windows.Forms.Button btnBuscarLibro;
        private System.Windows.Forms.Button btnOrdenarLibros;
        private System.Windows.Forms.Button btnSolicitarPrestamo;
        private System.Windows.Forms.Button btnRegistrarDevolucion;
        private System.Windows.Forms.TextBox txtTitulo;
        private System.Windows.Forms.TextBox txtAutor;
        private System.Windows.Forms.TextBox txtAnio;
        private System.Windows.Forms.Label Titulo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtBusqueda;
        private System.Windows.Forms.TextBox txtUsuarioPrestamo;
        private System.Windows.Forms.TextBox txtLibroSolicitado;
        private System.Windows.Forms.TextBox txtLibroDevuelto;
        private System.Windows.Forms.TextBox txtEstadoLibro;
        private System.Windows.Forms.DataGridView dgvLibros;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cbxCriterioBusqueda;
        private System.Windows.Forms.DataGridView dgvResultadosBusqueda;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox cbxCriterioOrdenamiento;
        private System.Windows.Forms.DataGridView dgvPrestamos;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.DataGridView dgvDevoluciones;
        private System.Windows.Forms.Label DEVOLUCIONES;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Button btnSalir;
    }
}

