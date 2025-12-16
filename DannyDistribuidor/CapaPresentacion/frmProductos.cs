using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DannyDistribuidor.CapaDatos;
using DannyDistribuidor.CapaNegocio;

namespace DannyDistribuidor
{
    public partial class frmProductos : Form
    {
        public frmProductos()
        {
            InitializeComponent();
        }

        private void frmProductos_Load(object sender, EventArgs e)
        {
            // 1. CARGAR COMBO ESTADO
            cboEstado.Items.Add(new OpcionCombo() { Valor = 1, Texto = "Activo" });
            cboEstado.Items.Add(new OpcionCombo() { Valor = 0, Texto = "No Activo" });
            cboEstado.DisplayMember = "Texto";
            cboEstado.ValueMember = "Valor";
            cboEstado.SelectedIndex = 0;

            // 2. CARGAR COMBO CATEGORIA
            cboCategoria.Items.Clear();
            List<Categoria> listaCategoria = new CN_Categoria().Listar();

            if (listaCategoria.Count > 0)
            {
                foreach (Categoria item in listaCategoria)
                {
                    if (item.Estado)
                        cboCategoria.Items.Add(new OpcionCombo() { Valor = item.IdCategoria, Texto = item.Descripcion });
                }
            }
            else
            {
                cboCategoria.Items.Add(new OpcionCombo() { Valor = 0, Texto = "Sin Categorias" });
            }
            cboCategoria.DisplayMember = "Texto";
            cboCategoria.ValueMember = "Valor";
            cboCategoria.SelectedIndex = 0;

            // 3. CARGAR COMBO BUSQUEDA
            foreach (DataGridViewColumn columna in dgvData.Columns)
            {
                if (columna.Visible == true && columna.Name != "btnSeleccionar")
                {
                    cboBusqueda.Items.Add(new OpcionCombo() { Valor = columna.Name, Texto = columna.HeaderText });
                }
            }
            cboBusqueda.DisplayMember = "Texto";
            cboBusqueda.ValueMember = "Valor";
            if (cboBusqueda.Items.Count > 0) cboBusqueda.SelectedIndex = 0;

            // 4. LISTAR PRODUCTOS
            List<Producto> lista = new CN_Producto().Listar();
            foreach (Producto item in lista)
            {
                dgvData.Rows.Add(new object[] {
                    "",
                    item.IdProducto,
                    item.Codigo,
                    item.Nombre,
                    item.Descripcion,
                    item.oCategoria.IdCategoria,
                    item.oCategoria.Descripcion,
                    item.Stock,
                    item.PrecioCompra.ToString("0.00"), // PRECIO COMPRA
                    item.PrecioVenta.ToString("0.00"),  // PRECIO VENTA
                    item.Estado == true ? 1 : 0,
                    item.Estado == true ? "Activo" : "No Activo"
                });
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string mensaje = string.Empty;

            // --- CORRECCIÓN DE ERROR "Input string was not in a correct format" ---
            // Validamos que si el campo está vacío, le asignamos "0" o "0.00"
            if (string.IsNullOrWhiteSpace(txtStock.Text)) txtStock.Text = "0";
            if (string.IsNullOrWhiteSpace(txtPrecioCompra.Text)) txtPrecioCompra.Text = "0.00";
            if (string.IsNullOrWhiteSpace(txtPrecioVenta.Text)) txtPrecioVenta.Text = "0.00";
            if (string.IsNullOrWhiteSpace(txtId.Text)) txtId.Text = "0";

            // Validación de Categoría
            if (cboCategoria.SelectedIndex == -1 || cboCategoria.SelectedItem == null)
            {
                MessageBox.Show("Seleccione una categoría válida", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            // CREAR OBJETO
            Producto obj = new Producto()
            {
                IdProducto = Convert.ToInt32(txtId.Text),
                Codigo = txtCodigo.Text,
                Nombre = txtNombre.Text,
                Descripcion = txtDescripcion.Text,
                oCategoria = new Categoria() { IdCategoria = Convert.ToInt32(((OpcionCombo)cboCategoria.SelectedItem).Valor) },
                Stock = Convert.ToInt32(txtStock.Text),
                PrecioCompra = Convert.ToDecimal(txtPrecioCompra.Text),
                PrecioVenta = Convert.ToDecimal(txtPrecioVenta.Text),
                Estado = Convert.ToInt32(((OpcionCombo)cboEstado.SelectedItem).Valor) == 1 ? true : false
            };

            // LOGICA GUARDAR / EDITAR
            if (obj.IdProducto == 0)
            {
                int idgenerado = new CN_Producto().Registrar(obj, out mensaje);

                if (idgenerado != 0)
                {
                    dgvData.Rows.Add(new object[] {
                        "",
                        idgenerado,
                        txtCodigo.Text,
                        txtNombre.Text,
                        txtDescripcion.Text,
                        ((OpcionCombo)cboCategoria.SelectedItem).Valor,
                        ((OpcionCombo)cboCategoria.SelectedItem).Texto,
                        txtStock.Text,
                        txtPrecioCompra.Text,
                        txtPrecioVenta.Text,
                        ((OpcionCombo)cboEstado.SelectedItem).Valor,
                        ((OpcionCombo)cboEstado.SelectedItem).Texto
                    });
                    Limpiar();
                    MessageBox.Show("Producto registrado con éxito", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else { MessageBox.Show(mensaje, "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
            else
            {
                bool resultado = new CN_Producto().Editar(obj, out mensaje);
                if (resultado)
                {
                    DataGridViewRow row = dgvData.Rows[Convert.ToInt32(txtIndice.Text)];
                    row.Cells["Id"].Value = txtId.Text;
                    row.Cells["Codigo"].Value = txtCodigo.Text;
                    row.Cells["Nombre"].Value = txtNombre.Text;
                    row.Cells["Descripcion"].Value = txtDescripcion.Text;
                    row.Cells["IdCategoria"].Value = ((OpcionCombo)cboCategoria.SelectedItem).Valor;
                    row.Cells["Categoria"].Value = ((OpcionCombo)cboCategoria.SelectedItem).Texto;
                    row.Cells["Stock"].Value = txtStock.Text;
                    row.Cells["PrecioCompra"].Value = txtPrecioCompra.Text;
                    row.Cells["PrecioVenta"].Value = txtPrecioVenta.Text;
                    row.Cells["EstadoValor"].Value = ((OpcionCombo)cboEstado.SelectedItem).Valor;
                    row.Cells["Estado"].Value = ((OpcionCombo)cboEstado.SelectedItem).Texto;
                    Limpiar();
                    MessageBox.Show("Producto editado con éxito", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else { MessageBox.Show(mensaje, "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        private void Limpiar()
        {
            txtIndice.Text = "-1";
            txtId.Text = "0";
            txtCodigo.Text = "";
            txtNombre.Text = "";
            txtDescripcion.Text = "";
            if (cboCategoria.Items.Count > 0) cboCategoria.SelectedIndex = 0;
            txtStock.Text = "0";
            txtPrecioCompra.Text = "0.00";
            txtPrecioVenta.Text = "0.00";
            cboEstado.SelectedIndex = 0;
            txtCodigo.Select();
        }

        private void dgvData_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvData.Columns[e.ColumnIndex].Name == "btnSeleccionar")
            {
                int indice = e.RowIndex;
                if (indice >= 0)
                {
                    txtIndice.Text = indice.ToString();
                    txtId.Text = dgvData.Rows[indice].Cells["Id"].Value.ToString();
                    txtCodigo.Text = dgvData.Rows[indice].Cells["Codigo"].Value.ToString();
                    txtNombre.Text = dgvData.Rows[indice].Cells["Nombre"].Value.ToString();
                    txtDescripcion.Text = dgvData.Rows[indice].Cells["Descripcion"].Value.ToString();
                    txtStock.Text = dgvData.Rows[indice].Cells["Stock"].Value.ToString();
                    txtPrecioCompra.Text = dgvData.Rows[indice].Cells["PrecioCompra"].Value.ToString();
                    txtPrecioVenta.Text = dgvData.Rows[indice].Cells["PrecioVenta"].Value.ToString();

                    foreach (OpcionCombo oc in cboCategoria.Items)
                    {
                        if (Convert.ToInt32(oc.Valor) == Convert.ToInt32(dgvData.Rows[indice].Cells["IdCategoria"].Value))
                        {
                            cboCategoria.SelectedIndex = cboCategoria.Items.IndexOf(oc); break;
                        }
                    }
                    foreach (OpcionCombo oc in cboEstado.Items)
                    {
                        if (Convert.ToInt32(oc.Valor) == Convert.ToInt32(dgvData.Rows[indice].Cells["EstadoValor"].Value))
                        {
                            cboEstado.SelectedIndex = cboEstado.Items.IndexOf(oc); break;
                        }
                    }
                }
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (Convert.ToInt32(txtId.Text) != 0)
            {
                if (MessageBox.Show("¿Desea eliminar el producto?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    string mensaje = string.Empty;
                    bool respuesta = new CN_Producto().Eliminar(Convert.ToInt32(txtId.Text), out mensaje);

                    if (respuesta)
                    {
                        dgvData.Rows.RemoveAt(Convert.ToInt32(txtIndice.Text));
                        Limpiar();
                        MessageBox.Show("Producto eliminado", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else MessageBox.Show(mensaje, "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string columnaFiltro = ((OpcionCombo)cboBusqueda.SelectedItem).Valor.ToString();
            foreach (DataGridViewRow row in dgvData.Rows)
            {
                if (row.Cells[columnaFiltro].Value.ToString().Trim().ToUpper().Contains(txtBusqueda.Text.Trim().ToUpper()))
                    row.Visible = true;
                else
                    row.Visible = false;
            }
        }

        private void btnLimpiarBuscador_Click(object sender, EventArgs e)
        {
            txtBusqueda.Text = "";
            foreach (DataGridViewRow row in dgvData.Rows) row.Visible = true;
        }

        private void btnLimpiar_Click(object sender, EventArgs e) { Limpiar(); }

        // EVENTOS TECLADO (SOLO NUMEROS)
        private void txtPrecioCompra_KeyPress(object sender, KeyPressEventArgs e) { SoloNumeros(sender, e); }
        private void txtPrecioVenta_KeyPress(object sender, KeyPressEventArgs e) { SoloNumeros(sender, e); }

        private void SoloNumeros(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.')) e.Handled = true;
            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1)) e.Handled = true;
        }

        // PINTADO SIMPLE (SIN IMAGEN)
        private void dgvData_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (e.ColumnIndex == 0)
            {
                e.Paint(e.CellBounds, DataGridViewPaintParts.All);
                e.Handled = true;
            }
        }
    }
}