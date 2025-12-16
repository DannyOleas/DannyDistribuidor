namespace DannyDistribuidor
{
    partial class frmReportes
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtFechaInicio = new System.Windows.Forms.DateTimePicker();
            this.txtFechaFin = new System.Windows.Forms.DateTimePicker();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.dgvData = new System.Windows.Forms.DataGridView();
            this.FechaRegistro = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TipoDocumento = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NumeroDocumento = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.UsuarioRegistro = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NombreCliente = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CodigoProducto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NombreProducto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PrecioVenta = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cantidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SubTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label4 = new System.Windows.Forms.Label();
            this.cboVendedores = new System.Windows.Forms.ComboBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblTotalVenta = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblTotalCosto = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lblTotalGanancia = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.chartVentas = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)(this.dgvData)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartVentas)).BeginInit();
            this.SuspendLayout();

            // Header Blanco
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(1178, 106);
            this.label1.TabIndex = 0;
            this.label1.Text = "Reporte de Ventas e Indicadores";

            // Filtros
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(30, 48);
            this.label2.Text = "Desde:";
            this.txtFechaInicio.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.txtFechaInicio.Location = new System.Drawing.Point(75, 45);
            this.txtFechaInicio.Size = new System.Drawing.Size(95, 20);

            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(185, 48);
            this.label3.Text = "Hasta:";
            this.txtFechaFin.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.txtFechaFin.Location = new System.Drawing.Point(225, 45);
            this.txtFechaFin.Size = new System.Drawing.Size(95, 20);

            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(340, 48);
            this.label4.Text = "Vendedor:";
            this.cboVendedores.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboVendedores.FormattingEnabled = true;
            this.cboVendedores.Location = new System.Drawing.Point(400, 45);
            this.cboVendedores.Size = new System.Drawing.Size(150, 21);

            this.btnBuscar.BackColor = System.Drawing.Color.SteelBlue;
            this.btnBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuscar.ForeColor = System.Drawing.Color.White;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.Location = new System.Drawing.Point(565, 43);
            this.btnBuscar.Size = new System.Drawing.Size(80, 25);
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);

            // Indicadores (Tarjetas)
            // VENTA TOTAL
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.lblTotalVenta);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Location = new System.Drawing.Point(670, 25);
            this.panel1.Size = new System.Drawing.Size(150, 70);
            this.label6.Text = "Total Ventas";
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label6.Location = new System.Drawing.Point(10, 10);
            this.lblTotalVenta.Text = "0.00";
            this.lblTotalVenta.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblTotalVenta.Location = new System.Drawing.Point(10, 35);

            // COSTO TOTAL
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.lblTotalCosto);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Location = new System.Drawing.Point(830, 25);
            this.panel2.Size = new System.Drawing.Size(150, 70);
            this.label8.Text = "Total Costos";
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label8.Location = new System.Drawing.Point(10, 10);
            this.lblTotalCosto.Text = "0.00";
            this.lblTotalCosto.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblTotalCosto.ForeColor = System.Drawing.Color.Red;
            this.lblTotalCosto.Location = new System.Drawing.Point(10, 35);

            // GANANCIA
            this.panel3.BackColor = System.Drawing.Color.White;
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.lblTotalGanancia);
            this.panel3.Controls.Add(this.label10);
            this.panel3.Location = new System.Drawing.Point(990, 25);
            this.panel3.Size = new System.Drawing.Size(150, 70);
            this.label10.Text = "Ganancia Neta";
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label10.Location = new System.Drawing.Point(10, 10);
            this.lblTotalGanancia.Text = "0.00";
            this.lblTotalGanancia.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblTotalGanancia.ForeColor = System.Drawing.Color.Green;
            this.lblTotalGanancia.Location = new System.Drawing.Point(10, 35);

            // TABLA
            this.dgvData.AllowUserToAddRows = false;
            this.dgvData.BackgroundColor = System.Drawing.Color.White;
            this.dgvData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvData.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.FechaRegistro, this.TipoDocumento, this.NumeroDocumento,
                this.UsuarioRegistro, this.NombreCliente,
                this.CodigoProducto, this.NombreProducto, this.PrecioVenta, this.Cantidad, this.SubTotal
            });
            this.dgvData.Location = new System.Drawing.Point(12, 130);
            this.dgvData.Size = new System.Drawing.Size(750, 380);

            this.FechaRegistro.HeaderText = "Fecha"; this.FechaRegistro.Name = "FechaRegistro";
            this.TipoDocumento.HeaderText = "Tipo"; this.TipoDocumento.Name = "TipoDocumento"; this.TipoDocumento.Width = 60;
            this.NumeroDocumento.HeaderText = "Nro"; this.NumeroDocumento.Name = "NumeroDocumento";
            this.UsuarioRegistro.HeaderText = "Vendedor"; this.UsuarioRegistro.Name = "UsuarioRegistro";
            this.NombreCliente.HeaderText = "Cliente"; this.NombreCliente.Name = "NombreCliente";
            this.CodigoProducto.HeaderText = "Cod"; this.CodigoProducto.Name = "CodigoProducto"; this.CodigoProducto.Width = 60;
            this.NombreProducto.HeaderText = "Producto"; this.NombreProducto.Name = "NombreProducto";
            this.PrecioVenta.HeaderText = "Precio"; this.PrecioVenta.Name = "PrecioVenta"; this.PrecioVenta.Width = 80;
            this.Cantidad.HeaderText = "Cant"; this.Cantidad.Name = "Cantidad"; this.Cantidad.Width = 50;
            this.SubTotal.HeaderText = "SubTotal"; this.SubTotal.Name = "SubTotal";

            // GRAFICO (CHART)
            chartArea1.Name = "ChartArea1";
            this.chartVentas.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartVentas.Legends.Add(legend1);
            this.chartVentas.Location = new System.Drawing.Point(780, 130);
            this.chartVentas.Name = "chartVentas";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Totales";
            this.chartVentas.Series.Add(series1);
            this.chartVentas.Size = new System.Drawing.Size(410, 380);
            this.chartVentas.Text = "chart1";

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 530);
            this.Controls.Add(this.chartVentas);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.cboVendedores);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.dgvData);
            this.Controls.Add(this.btnBuscar);
            this.Controls.Add(this.txtFechaFin);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtFechaInicio);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "frmReportes";
            this.Text = "frmReportes";
            this.Load += new System.EventHandler(this.frmReportes_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvData)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartVentas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker txtFechaInicio;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker txtFechaFin;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.DataGridView dgvData;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cboVendedores;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblTotalVenta;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblTotalCosto;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label lblTotalGanancia;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartVentas;
        private System.Windows.Forms.DataGridViewTextBoxColumn FechaRegistro;
        private System.Windows.Forms.DataGridViewTextBoxColumn TipoDocumento;
        private System.Windows.Forms.DataGridViewTextBoxColumn NumeroDocumento;
        private System.Windows.Forms.DataGridViewTextBoxColumn UsuarioRegistro;
        private System.Windows.Forms.DataGridViewTextBoxColumn NombreCliente;
        private System.Windows.Forms.DataGridViewTextBoxColumn CodigoProducto;
        private System.Windows.Forms.DataGridViewTextBoxColumn NombreProducto;
        private System.Windows.Forms.DataGridViewTextBoxColumn PrecioVenta;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cantidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn SubTotal;
    }
}