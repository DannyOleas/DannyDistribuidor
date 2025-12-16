using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting; // Necesario para gráficos
using DannyDistribuidor.CapaNegocio;
using DannyDistribuidor.CapaDatos;

namespace DannyDistribuidor
{
    public partial class frmReportes : Form
    {
        public frmReportes()
        {
            InitializeComponent();
        }

        private void frmReportes_Load(object sender, EventArgs e)
        {
            // Cargar fechas por defecto
            txtFechaFin.Value = DateTime.Now;
            txtFechaInicio.Value = DateTime.Now.AddDays(-7);

            // Cargar Vendedores en el ComboBox
            List<Usuario> listaUsuarios = new CN_Usuario().Listar();

            // Agregamos una opción "Todos"
            listaUsuarios.Insert(0, new Usuario() { IdUsuario = 0, NombreCompleto = "TODOS LOS VENDEDORES" });

            cboVendedores.DataSource = listaUsuarios;
            cboVendedores.DisplayMember = "NombreCompleto";
            cboVendedores.ValueMember = "IdUsuario";
            cboVendedores.SelectedIndex = 0;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            // 1. OBTENER DATOS
            string idusuario = cboVendedores.SelectedValue.ToString();
            string fecha_inicio = txtFechaInicio.Value.ToString("yyyy-MM-dd");
            string fecha_fin = txtFechaFin.Value.ToString("yyyy-MM-dd");

            List<ReporteVenta> lista = new CN_Reporte().Venta(fecha_inicio, fecha_fin, idusuario);

            // 2. LLENAR TABLA
            dgvData.Rows.Clear();
            decimal totalVenta = 0;
            decimal totalCosto = 0;
            decimal totalGanancia = 0;

            foreach (ReporteVenta rv in lista)
            {
                decimal precioVenta = Convert.ToDecimal(rv.PrecioVenta);
                decimal precioCompra = Convert.ToDecimal(rv.PrecioCompra);
                int cantidad = Convert.ToInt32(rv.Cantidad);
                decimal subTotal = Convert.ToDecimal(rv.SubTotal);

                // Cálculos matemáticos
                decimal costo_fila = cantidad * precioCompra;
                decimal ganancia_fila = subTotal - costo_fila;

                totalVenta += subTotal;
                totalCosto += costo_fila;
                totalGanancia += ganancia_fila;

                dgvData.Rows.Add(new object[] {
                    rv.FechaRegistro,
                    rv.TipoDocumento,
                    rv.NumeroDocumento,
                    rv.UsuarioRegistro,
                    rv.NombreCliente,
                    rv.CodigoProducto,
                    rv.NombreProducto,
                    rv.PrecioVenta,
                    rv.Cantidad,
                    rv.SubTotal
                });
            }

            // 3. MOSTRAR INDICADORES EN TARJETAS
            lblTotalVenta.Text = "$ " + totalVenta.ToString("0.00");
            lblTotalCosto.Text = "$ " + totalCosto.ToString("0.00");
            lblTotalGanancia.Text = "$ " + totalGanancia.ToString("0.00");

            // 4. GENERAR GRÁFICO DE BARRAS
            chartVentas.Series.Clear();
            chartVentas.Titles.Clear();
            chartVentas.Titles.Add("Resumen Financiero");

            Series serie = new Series("Indicadores");
            serie.ChartType = SeriesChartType.Column; // Tipo Barras

            // Agregar puntos al gráfico
            serie.Points.AddXY("Ventas", totalVenta);
            serie.Points.AddXY("Costos", totalCosto);
            serie.Points.AddXY("Ganancia", totalGanancia);

            // Colores de las barras
            serie.Points[0].Color = Color.SteelBlue; // Ventas
            serie.Points[1].Color = Color.Firebrick; // Costos
            serie.Points[2].Color = Color.ForestGreen; // Ganancia

            // Mostrar valores encima de las barras
            serie.IsValueShownAsLabel = true;

            chartVentas.Series.Add(serie);

            if (lista.Count == 0)
            {
                MessageBox.Show("No se encontraron registros.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}