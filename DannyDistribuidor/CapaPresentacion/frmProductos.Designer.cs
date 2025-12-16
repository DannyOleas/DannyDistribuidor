namespace DannyDistribuidor
{
    partial class frmProductos
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelControles = new System.Windows.Forms.Panel(); // NUEVO PANEL CON SCROLL
            this.label2 = new System.Windows.Forms.Label();
            this.txtCodigo = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtDescripcion = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.cboCategoria = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtStock = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtPrecioVenta = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.cboEstado = new System.Windows.Forms.ComboBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.lblPrecioCompra = new System.Windows.Forms.Label();
            this.txtPrecioCompra = new System.Windows.Forms.TextBox();
            this.dgvData = new System.Windows.Forms.DataGridView();
            this.label10 = new System.Windows.Forms.Label();
            this.txtId = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.cboBusqueda = new System.Windows.Forms.ComboBox();
            this.txtBusqueda = new System.Windows.Forms.TextBox();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.btnLimpiarBuscador = new System.Windows.Forms.Button();
            this.txtIndice = new System.Windows.Forms.TextBox();
            this.btnSeleccionar = new System.Windows.Forms.DataGridViewButtonColumn();
            this.Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Codigo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Nombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Descripcion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IdCategoria = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Categoria = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Stock = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PrecioCompra = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PrecioVenta = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.EstadoValor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Estado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panelControles.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvData)).BeginInit();
            this.SuspendLayout();

            // 
            // panelControles (ESTO HABILITA EL SCROLL)
            // 
            this.panelControles.AutoScroll = true;
            this.panelControles.BackColor = System.Drawing.Color.White;
            this.panelControles.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelControles.Controls.Add(this.label2);
            this.panelControles.Controls.Add(this.txtCodigo);
            this.panelControles.Controls.Add(this.label3);
            this.panelControles.Controls.Add(this.txtNombre);
            this.panelControles.Controls.Add(this.label4);
            this.panelControles.Controls.Add(this.txtDescripcion);
            this.panelControles.Controls.Add(this.label5);
            this.panelControles.Controls.Add(this.cboCategoria);
            this.panelControles.Controls.Add(this.label6);
            this.panelControles.Controls.Add(this.txtStock);
            this.panelControles.Controls.Add(this.label7);
            this.panelControles.Controls.Add(this.lblPrecioCompra);
            this.panelControles.Controls.Add(this.txtPrecioCompra);
            this.panelControles.Controls.Add(this.label8);
            this.panelControles.Controls.Add(this.txtPrecioVenta);
            this.panelControles.Controls.Add(this.label9);
            this.panelControles.Controls.Add(this.cboEstado);
            this.panelControles.Controls.Add(this.btnGuardar);
            this.panelControles.Controls.Add(this.btnLimpiar);
            this.panelControles.Controls.Add(this.btnEliminar);
            this.panelControles.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelControles.Location = new System.Drawing.Point(0, 0);
            this.panelControles.Name = "panelControles";
            this.panelControles.Size = new System.Drawing.Size(260, 523);
            this.panelControles.TabIndex = 0;

            // Titulo
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.label2.Location = new System.Drawing.Point(33, 21);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(155, 25);
            this.label2.TabIndex = 0;
            this.label2.Text = "Detalle Producto";

            // Codigo
            this.label3.AutoSize = true; this.label3.Location = new System.Drawing.Point(35, 56); this.label3.Text = "Codigo:";
            this.txtCodigo.Location = new System.Drawing.Point(38, 72); this.txtCodigo.Size = new System.Drawing.Size(192, 20);

            // Nombre
            this.label4.AutoSize = true; this.label4.Location = new System.Drawing.Point(35, 100); this.label4.Text = "Nombre:";
            this.txtNombre.Location = new System.Drawing.Point(38, 116); this.txtNombre.Size = new System.Drawing.Size(192, 20);

            // Descripcion
            this.label5.AutoSize = true; this.label5.Location = new System.Drawing.Point(35, 144); this.label5.Text = "Descripcion:";
            this.txtDescripcion.Location = new System.Drawing.Point(38, 160); this.txtDescripcion.Size = new System.Drawing.Size(192, 20);

            // Categoria
            this.label6.AutoSize = true; this.label6.Location = new System.Drawing.Point(35, 189); this.label6.Text = "Categoria:";
            this.cboCategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCategoria.FormattingEnabled = true;
            this.cboCategoria.Location = new System.Drawing.Point(38, 205); this.cboCategoria.Size = new System.Drawing.Size(192, 21);

            // Stock
            this.label7.AutoSize = true; this.label7.Location = new System.Drawing.Point(35, 234); this.label7.Text = "Stock:";
            this.txtStock.Location = new System.Drawing.Point(38, 250); this.txtStock.Size = new System.Drawing.Size(192, 20);

            // Precio Compra
            this.lblPrecioCompra.AutoSize = true; this.lblPrecioCompra.Location = new System.Drawing.Point(35, 278); this.lblPrecioCompra.Text = "Precio Compra:";
            this.txtPrecioCompra.Location = new System.Drawing.Point(38, 294); this.txtPrecioCompra.Size = new System.Drawing.Size(192, 20);
            this.txtPrecioCompra.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtPrecioCompra_KeyPress);

            // Precio Venta
            this.label8.AutoSize = true; this.label8.Location = new System.Drawing.Point(35, 323); this.label8.Text = "Precio Venta:";
            this.txtPrecioVenta.Location = new System.Drawing.Point(38, 339); this.txtPrecioVenta.Size = new System.Drawing.Size(192, 20);
            this.txtPrecioVenta.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtPrecioVenta_KeyPress);

            // Estado
            this.label9.AutoSize = true; this.label9.Location = new System.Drawing.Point(35, 368); this.label9.Text = "Estado:";
            this.cboEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboEstado.FormattingEnabled = true;
            this.cboEstado.Location = new System.Drawing.Point(38, 384); this.cboEstado.Size = new System.Drawing.Size(192, 21);

            // BOTONES (Con espacio suficiente para no montarse)
            this.btnGuardar.BackColor = System.Drawing.Color.ForestGreen;
            this.btnGuardar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.ForeColor = System.Drawing.Color.White;
            this.btnGuardar.Location = new System.Drawing.Point(38, 420);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(192, 23);
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = false;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);

            this.btnLimpiar.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnLimpiar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiar.ForeColor = System.Drawing.Color.White;
            this.btnLimpiar.Location = new System.Drawing.Point(38, 455);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(192, 23);
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);

            this.btnEliminar.BackColor = System.Drawing.Color.Firebrick;
            this.btnEliminar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEliminar.ForeColor = System.Drawing.Color.White;
            this.btnEliminar.Location = new System.Drawing.Point(38, 490);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(192, 23);
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = false;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);

            // GRID
            this.dgvData.AllowUserToAddRows = false;
            this.dgvData.BackgroundColor = System.Drawing.Color.White;
            this.dgvData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvData.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.btnSeleccionar, this.Id, this.Codigo, this.Nombre, this.Descripcion,
            this.IdCategoria, this.Categoria, this.Stock, this.PrecioCompra,
            this.PrecioVenta, this.EstadoValor, this.Estado});
            this.dgvData.Location = new System.Drawing.Point(283, 91);
            this.dgvData.MultiSelect = false;
            this.dgvData.Name = "dgvData";
            this.dgvData.ReadOnly = true;
            this.dgvData.RowTemplate.Height = 28;
            this.dgvData.Size = new System.Drawing.Size(849, 411);
            this.dgvData.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvData_CellContentClick);
            this.dgvData.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.dgvData_CellPainting);

            // Titulo Grid
            this.label10.BackColor = System.Drawing.Color.White;
            this.label10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.label10.Location = new System.Drawing.Point(283, 21);
            this.label10.Name = "label10";
            this.label10.Padding = new System.Windows.Forms.Padding(2, 0, 0, 0);
            this.label10.Size = new System.Drawing.Size(849, 57);
            this.label10.Text = "Lista de Productos";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // Buscador y Ocultos
            this.txtId.Location = new System.Drawing.Point(230, 53); this.txtId.Visible = false;
            this.txtIndice.Location = new System.Drawing.Point(200, 53); this.txtIndice.Visible = false;
            this.label11.AutoSize = true; this.label11.BackColor = System.Drawing.Color.White; this.label11.Location = new System.Drawing.Point(666, 43); this.label11.Text = "Buscar por:";
            this.cboBusqueda.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.cboBusqueda.Location = new System.Drawing.Point(732, 40); this.cboBusqueda.Size = new System.Drawing.Size(115, 21);
            this.txtBusqueda.Location = new System.Drawing.Point(853, 40); this.txtBusqueda.Size = new System.Drawing.Size(172, 20);
            this.btnBuscar.Location = new System.Drawing.Point(1031, 38); this.btnBuscar.Size = new System.Drawing.Size(42, 23); this.btnBuscar.Text = "Buscar"; this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            this.btnLimpiarBuscador.Location = new System.Drawing.Point(1079, 38); this.btnLimpiarBuscador.Size = new System.Drawing.Size(42, 23); this.btnLimpiarBuscador.Text = "Limpiar"; this.btnLimpiarBuscador.Click += new System.EventHandler(this.btnLimpiarBuscador_Click);

            // Definición Columnas
            this.btnSeleccionar.HeaderText = ""; this.btnSeleccionar.Name = "btnSeleccionar"; this.btnSeleccionar.ReadOnly = true; this.btnSeleccionar.Width = 30;
            this.Id.HeaderText = "Id"; this.Id.Name = "Id"; this.Id.ReadOnly = true; this.Id.Visible = false;
            this.Codigo.HeaderText = "Codigo"; this.Codigo.Name = "Codigo"; this.Codigo.ReadOnly = true;
            this.Nombre.HeaderText = "Nombre"; this.Nombre.Name = "Nombre"; this.Nombre.ReadOnly = true; this.Nombre.Width = 120;
            this.Descripcion.HeaderText = "Descripcion"; this.Descripcion.Name = "Descripcion"; this.Descripcion.ReadOnly = true; this.Descripcion.Width = 130;
            this.IdCategoria.HeaderText = "IdCategoria"; this.IdCategoria.Name = "IdCategoria"; this.IdCategoria.ReadOnly = true; this.IdCategoria.Visible = false;
            this.Categoria.HeaderText = "Categoria"; this.Categoria.Name = "Categoria"; this.Categoria.ReadOnly = true;
            this.Stock.HeaderText = "Stock"; this.Stock.Name = "Stock"; this.Stock.ReadOnly = true;
            this.PrecioCompra.HeaderText = "Precio Compra"; this.PrecioCompra.Name = "PrecioCompra"; this.PrecioCompra.ReadOnly = true;
            this.PrecioVenta.HeaderText = "Precio Venta"; this.PrecioVenta.Name = "PrecioVenta"; this.PrecioVenta.ReadOnly = true;
            this.EstadoValor.HeaderText = "EstadoValor"; this.EstadoValor.Name = "EstadoValor"; this.EstadoValor.ReadOnly = true; this.EstadoValor.Visible = false;
            this.Estado.HeaderText = "Estado"; this.Estado.Name = "Estado"; this.Estado.ReadOnly = true;

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1157, 523);
            this.Controls.Add(this.txtIndice);
            this.Controls.Add(this.btnLimpiarBuscador);
            this.Controls.Add(this.btnBuscar);
            this.Controls.Add(this.txtBusqueda);
            this.Controls.Add(this.cboBusqueda);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.txtId);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.dgvData);
            this.Controls.Add(this.panelControles); // Añadimos el panel con scroll
            this.Name = "frmProductos";
            this.Text = "frmProductos";
            this.Load += new System.EventHandler(this.frmProductos_Load);
            this.panelControles.ResumeLayout(false);
            this.panelControles.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvData)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        // Controles declarados
        private System.Windows.Forms.Panel panelControles;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtCodigo;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtDescripcion;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cboCategoria;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtStock;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtPrecioVenta;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cboEstado;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lblPrecioCompra;
        private System.Windows.Forms.TextBox txtPrecioCompra;
        private System.Windows.Forms.DataGridView dgvData;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox cboBusqueda;
        private System.Windows.Forms.TextBox txtBusqueda;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Button btnLimpiarBuscador;
        private System.Windows.Forms.TextBox txtIndice;
        private System.Windows.Forms.DataGridViewButtonColumn btnSeleccionar;
        private System.Windows.Forms.DataGridViewTextBoxColumn Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn Codigo;
        private System.Windows.Forms.DataGridViewTextBoxColumn Nombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn Descripcion;
        private System.Windows.Forms.DataGridViewTextBoxColumn IdCategoria;
        private System.Windows.Forms.DataGridViewTextBoxColumn Categoria;
        private System.Windows.Forms.DataGridViewTextBoxColumn Stock;
        private System.Windows.Forms.DataGridViewTextBoxColumn PrecioCompra;
        private System.Windows.Forms.DataGridViewTextBoxColumn PrecioVenta;
        private System.Windows.Forms.DataGridViewTextBoxColumn EstadoValor;
        private System.Windows.Forms.DataGridViewTextBoxColumn Estado;
    }
}