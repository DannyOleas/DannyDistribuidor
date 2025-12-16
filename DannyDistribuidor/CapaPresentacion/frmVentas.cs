using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms; // <--- IMPORTANTE
using DannyDistribuidor.CapaNegocio;
using DannyDistribuidor.CapaDatos;

namespace DannyDistribuidor
{
    // ESTA LÍNEA ES LA CLAVE: " : Form" HACE QUE LOS ERRORES DESAPAREZCAN
    public partial class frmVentas : Form
    {
        private Usuario _Usuario;

        public frmVentas(Usuario oUsuario)
        {
            _Usuario = oUsuario;
            InitializeComponent();

            this.Load += new EventHandler(this.frmVentas_Load);
            try { this.btnBuscarCliente.Click += new EventHandler(this.btnBuscarCliente_Click); } catch { }
            try { this.btnBuscarProducto.Click += new EventHandler(this.btnBuscarProducto_Click); } catch { }
            try { this.btnAgregar.Click += new EventHandler(this.btnAgregar_Click); } catch { }
            try { this.btnRegistrar.Click += new EventHandler(this.btnRegistrar_Click); } catch { }
            try { this.txtPagaCon.KeyDown += new KeyEventHandler(this.txtPagaCon_KeyDown); } catch { }
        }

        private void frmVentas_Load(object sender, EventArgs e)
        {
            txtFecha.Text = DateTime.Now.ToString("dd/MM/yyyy");
            txtIdProducto.Text = "0";
            txtIdCliente.Text = "0";
            txtPagaCon.Text = "";
            txtCambio.Text = "";
            txtSubTotal.Text = "0.00";
            txtIVA.Text = "0.00";
            txtTotalPagar.Text = "0.00";

            // Etiqueta Vendedor
            Label lblVendedor = new Label();
            lblVendedor.Text = "Vendedor: " + (_Usuario != null ? _Usuario.NombreCompleto : "Admin");
            lblVendedor.Location = new Point(750, 20);
            lblVendedor.AutoSize = true;
            lblVendedor.Font = new Font("Microsoft Sans Serif", 10, FontStyle.Bold);
            this.Controls.Add(lblVendedor);
            lblVendedor.BringToFront();

            cboTipoDocumento.Items.Clear();
            cboTipoDocumento.Items.Add(new OpcionCombo() { Valor = "Boleta", Texto = "Boleta" });
            cboTipoDocumento.Items.Add(new OpcionCombo() { Valor = "Factura", Texto = "Factura" });
            cboTipoDocumento.DisplayMember = "Texto";
            cboTipoDocumento.ValueMember = "Valor";
            cboTipoDocumento.SelectedIndex = 0;
        }

        private void btnBuscarCliente_Click(object sender, EventArgs e)
        {
            using (var modal = new mdCliente())
            {
                var result = modal.ShowDialog();
                if (result == DialogResult.OK)
                {
                    List<Cliente> lista = new CN_Cliente().Listar();
                    Cliente oCliente = lista.Where(c => c.Documento == modal._Cliente.Documento).FirstOrDefault();
                    if (oCliente != null)
                    {
                        txtIdCliente.Text = oCliente.IdCliente.ToString();
                        txtDocumentoCliente.Text = oCliente.Documento;
                        txtNombreCliente.Text = oCliente.NombreCompleto;
                    }
                }
            }
        }

        private void btnBuscarProducto_Click(object sender, EventArgs e)
        {
            using (var modal = new mdProducto())
            {
                var result = modal.ShowDialog();
                if (result == DialogResult.OK)
                {
                    txtIdProducto.Text = modal._Producto.IdProducto.ToString();
                    txtCodigoProducto.Text = modal._Producto.Codigo;
                    txtNombreProducto.Text = modal._Producto.Nombre;
                    txtPrecio.Text = modal._Producto.PrecioVenta.ToString("0.00");
                    txtStock.Text = modal._Producto.Stock.ToString();
                    txtCantidad.Select();
                }
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            decimal precio = 0;
            if (txtIdProducto.Text == "0") { MessageBox.Show("Seleccione producto"); return; }
            if (!decimal.TryParse(txtPrecio.Text, out precio)) return;

            foreach (DataGridViewRow fila in dgvData.Rows)
            {
                if (fila.Cells["IdProducto"].Value.ToString() == txtIdProducto.Text)
                {
                    MessageBox.Show("Producto ya agregado"); return;
                }
            }

            dgvData.Rows.Add(new object[] {
                txtIdProducto.Text,
                txtNombreProducto.Text,
                precio.ToString("0.00"),
                txtCantidad.Value.ToString(),
                (txtCantidad.Value * precio).ToString("0.00")
            });

            CalcularTotal();
            txtIdProducto.Text = "0"; txtCodigoProducto.Text = ""; txtNombreProducto.Text = ""; txtPrecio.Text = ""; txtStock.Text = ""; txtCantidad.Value = 1;
        }

        private void CalcularTotal()
        {
            decimal subtotal_neto = 0;
            if (dgvData.Rows.Count > 0)
            {
                foreach (DataGridViewRow row in dgvData.Rows)
                    subtotal_neto += Convert.ToDecimal(row.Cells["SubTotal"].Value.ToString());
            }
            decimal monto_iva = subtotal_neto * 0.15m;
            decimal total_final = subtotal_neto + monto_iva;

            txtSubTotal.Text = subtotal_neto.ToString("0.00");
            txtIVA.Text = monto_iva.ToString("0.00");
            txtTotalPagar.Text = total_final.ToString("0.00");
        }

        private void txtPagaCon_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData == Keys.Enter)
            {
                decimal pagacon, total = Convert.ToDecimal(txtTotalPagar.Text);
                if (decimal.TryParse(txtPagaCon.Text.Trim(), out pagacon))
                {
                    txtCambio.Text = (pagacon < total) ? "0.00" : (pagacon - total).ToString("0.00");
                }
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (txtIdCliente.Text == "0" || dgvData.Rows.Count < 1) { MessageBox.Show("Faltan datos"); return; }

            DataTable detalle_venta = new DataTable();
            detalle_venta.Columns.Add("IdProducto", typeof(int));
            detalle_venta.Columns.Add("PrecioVenta", typeof(decimal));
            detalle_venta.Columns.Add("Cantidad", typeof(int));
            detalle_venta.Columns.Add("SubTotal", typeof(decimal));

            foreach (DataGridViewRow row in dgvData.Rows)
            {
                detalle_venta.Rows.Add(new object[] {
                    Convert.ToInt32(row.Cells["IdProducto"].Value),
                    Convert.ToDecimal(row.Cells["Precio"].Value),
                    Convert.ToInt32(row.Cells["Cantidad"].Value),
                    Convert.ToDecimal(row.Cells["SubTotal"].Value)
                });
            }

            int idcorrelativo = new CN_Venta().ObtenerCorrelativo();
            string numeroDocumento = string.Format("{0:00000}", idcorrelativo);
            decimal pagaCon = 0, cambio = 0;
            decimal.TryParse(txtPagaCon.Text, out pagaCon);
            decimal.TryParse(txtCambio.Text, out cambio);

            Venta oVenta = new Venta()
            {
                oUsuario = _Usuario,
                TipoDocumento = ((OpcionCombo)cboTipoDocumento.SelectedItem).Texto,
                NumeroDocumento = numeroDocumento,
                DocumentoCliente = txtDocumentoCliente.Text,
                NombreCliente = txtNombreCliente.Text,
                MontoPago = pagaCon,
                MontoCambio = cambio,
                MontoTotal = Convert.ToDecimal(txtTotalPagar.Text)
            };

            string mensaje;
            int idVentaGenerada;
            bool respuesta = new CN_Venta().Registrar(oVenta, detalle_venta, out mensaje, out idVentaGenerada);

            if (respuesta)
            {
                if (MessageBox.Show($"Venta {numeroDocumento} registrada. ¿Generar Factura?", "Mensaje", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    string msjCorreo;
                    new CN_Factura().GenerarYEnviarFactura(idVentaGenerada, out msjCorreo);
                    MessageBox.Show(msjCorreo);
                }
                dgvData.Rows.Clear(); CalcularTotal(); txtPagaCon.Text = ""; txtCambio.Text = "";
            }
            else MessageBox.Show(mensaje);
        }
    }
}