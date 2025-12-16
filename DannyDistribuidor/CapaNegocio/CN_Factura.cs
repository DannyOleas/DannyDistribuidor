using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using DannyDistribuidor.CapaDatos;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.tool.xml;

namespace DannyDistribuidor.CapaNegocio
{
    public class CN_Factura
    {
        public bool GenerarYEnviarFactura(int idVenta, out string Mensaje)
        {
            bool resultado = false;
            Mensaje = string.Empty;

            try
            {
                // SOLUCIÓN ERROR ENCODING 1252
                System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

                // 1. OBTENER DATOS DE LA VENTA
                DataTable dtVenta = new DataTable();
                string queryVenta = @"
                    SELECT v.NumeroDocumento, v.FechaRegistro, v.MontoTotal, 
                           v.NombreCliente, v.DocumentoCliente, 
                           IFNULL(c.Correo, '') as Correo 
                    FROM VENTAS v 
                    LEFT JOIN CLIENTES c ON c.Documento = v.DocumentoCliente 
                    WHERE v.IdVenta = @id";

                using (MySqlConnection oconexion = new MySqlConnection(CD_Conexion.cadena))
                {
                    MySqlCommand cmd = new MySqlCommand(queryVenta, oconexion);
                    cmd.Parameters.AddWithValue("@id", idVenta);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    da.Fill(dtVenta);
                }

                if (dtVenta.Rows.Count == 0)
                {
                    Mensaje = "No se encontró la venta.";
                    return false;
                }

                // 2. OBTENER PRODUCTOS
                DataTable dtDetalle = new DataTable();
                string queryDetalle = @"
                    SELECT p.Nombre, dv.PrecioVenta, dv.Cantidad, dv.SubTotal 
                    FROM DETALLE_VENTA dv
                    INNER JOIN PRODUCTOS p ON p.IdProducto = dv.IdProducto
                    WHERE dv.IdVenta = @id";

                using (MySqlConnection oconexion = new MySqlConnection(CD_Conexion.cadena))
                {
                    MySqlCommand cmd = new MySqlCommand(queryDetalle, oconexion);
                    cmd.Parameters.AddWithValue("@id", idVenta);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    da.Fill(dtDetalle);
                }

                // 3. CÁLCULOS
                decimal total_factura = Convert.ToDecimal(dtVenta.Rows[0]["MontoTotal"]);
                decimal subtotal_factura = total_factura / 1.15m;
                decimal iva_factura = total_factura - subtotal_factura;

                // 4. HTML
                string Texto_Html = @"
                <html>
                    <head>
                        <style>
                            body { font-family: Helvetica, sans-serif; }
                            table { border-collapse: collapse; width: 100%; margin-top: 20px; }
                            th, td { border: 1px solid #ddd; padding: 8px; text-align: left; }
                            th { background-color: #f2f2f2; }
                            .header { text-align: center; margin-bottom: 20px; }
                            .total { margin-top: 20px; text-align: right; }
                        </style>
                    </head>
                    <body>
                        <div class='header'>
                            <h2>FACTURA</h2>
                            <p>Nro: @NumeroDocumento</p>
                        </div>
                        <p><strong>Cliente:</strong> @NombreCliente</p>
                        <p><strong>RUC/DNI:</strong> @DocumentoCliente</p>
                        <table>
                            <thead><tr><th>Producto</th><th>Precio</th><th>Cant.</th><th>SubTotal</th></tr></thead>
                            <tbody>@Filas</tbody>
                        </table>
                        <div class='total'>
                            <p>SubTotal: $@SubTotal</p>
                            <p>IVA (15%): $@IVA</p>
                            <h3>Total: $@MontoTotal</h3>
                        </div>
                    </body>
                </html>";

                Texto_Html = Texto_Html.Replace("@NumeroDocumento", dtVenta.Rows[0]["NumeroDocumento"].ToString());
                Texto_Html = Texto_Html.Replace("@NombreCliente", dtVenta.Rows[0]["NombreCliente"].ToString());
                Texto_Html = Texto_Html.Replace("@DocumentoCliente", dtVenta.Rows[0]["DocumentoCliente"].ToString());
                Texto_Html = Texto_Html.Replace("@SubTotal", subtotal_factura.ToString("0.00"));
                Texto_Html = Texto_Html.Replace("@IVA", iva_factura.ToString("0.00"));
                Texto_Html = Texto_Html.Replace("@MontoTotal", total_factura.ToString("0.00"));

                string filas = "";
                foreach (DataRow row in dtDetalle.Rows)
                {
                    filas += $"<tr><td>{row["Nombre"]}</td><td>{row["PrecioVenta"]}</td><td>{row["Cantidad"]}</td><td>{row["SubTotal"]}</td></tr>";
                }
                Texto_Html = Texto_Html.Replace("@Filas", filas);

                // 5. PDF
                byte[] bytePdf;
                using (MemoryStream ms = new MemoryStream())
                {
                    Document pdfDoc = new Document(PageSize.A4, 25, 25, 25, 25);
                    PdfWriter writer = PdfWriter.GetInstance(pdfDoc, ms);
                    pdfDoc.Open();
                    using (StringReader sr = new StringReader(Texto_Html)) { XMLWorkerHelper.GetInstance().ParseXHtml(writer, pdfDoc, sr); }
                    pdfDoc.Close();
                    bytePdf = ms.ToArray();
                }

                string rutaTemporal = Path.Combine(Path.GetTempPath(), "Factura_" + dtVenta.Rows[0]["NumeroDocumento"] + ".pdf");
                File.WriteAllBytes(rutaTemporal, bytePdf);
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(rutaTemporal) { UseShellExecute = true });

                string correo = dtVenta.Rows[0]["Correo"].ToString();
                if (!string.IsNullOrEmpty(correo) && correo.Length > 5)
                {
                    if (MessageBox.Show($"¿Enviar a {correo}?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        if (CN_Correo.Enviar(correo, "Factura", "Adjunto factura", bytePdf)) Mensaje = "Enviado";
                        else Mensaje = "Error al enviar";
                    }
                }
                resultado = true;
            }
            catch (Exception ex) { Mensaje = ex.Message; resultado = false; }
            return resultado;
        }
    }
}