using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using MySql.Data.MySqlClient;
using DannyDistribuidor.CapaDatos;

namespace DannyDistribuidor.CapaDatos
{
    public class CD_Venta
    {
        // Método para obtener el número de factura (ej: 00005)
        public int ObtenerCorrelativo()
        {
            int idcorrelativo = 0;
            using (MySqlConnection oconexion = new MySqlConnection(CD_Conexion.cadena))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    query.AppendLine("select count(*) + 1 from VENTAS");
                    MySqlCommand cmd = new MySqlCommand(query.ToString(), oconexion);
                    cmd.CommandType = CommandType.Text;
                    oconexion.Open();

                    idcorrelativo = Convert.ToInt32(cmd.ExecuteScalar());
                }
                catch (Exception ex)
                {
                    idcorrelativo = 1;
                }
            }
            return idcorrelativo;
        }

        // Método para Registrar Venta, Detalle y descontar Stock
        public int Registrar(Venta obj, DataTable DetalleVenta, out string Mensaje)
        {
            int idVentaGenerada = 0;
            Mensaje = string.Empty;

            using (MySqlConnection oconexion = new MySqlConnection(CD_Conexion.cadena))
            {
                try
                {
                    oconexion.Open();
                    // Usamos Transacción: Si falla un producto, se cancela toda la venta
                    MySqlTransaction transaccion = oconexion.BeginTransaction();

                    try
                    {
                        // 1. REGISTRAR VENTA (CABECERA)
                        StringBuilder queryVenta = new StringBuilder();
                        queryVenta.AppendLine("INSERT INTO VENTAS(IdUsuario,TipoDocumento,NumeroDocumento,DocumentoCliente,NombreCliente,MontoPago,MontoCambio,MontoTotal,FechaRegistro)");
                        queryVenta.AppendLine("VALUES(@idusuario,@tipodocumento,@numerodocumento,@documentocliente,@nombrecliente,@montopago,@montocambio,@montototal,NOW());");
                        queryVenta.AppendLine("SELECT LAST_INSERT_ID();");

                        MySqlCommand cmd = new MySqlCommand(queryVenta.ToString(), oconexion, transaccion);
                        cmd.Parameters.AddWithValue("@idusuario", obj.oUsuario.IdUsuario);
                        cmd.Parameters.AddWithValue("@tipodocumento", obj.TipoDocumento);
                        cmd.Parameters.AddWithValue("@numerodocumento", obj.NumeroDocumento);
                        cmd.Parameters.AddWithValue("@documentocliente", obj.DocumentoCliente);
                        cmd.Parameters.AddWithValue("@nombrecliente", obj.NombreCliente);
                        cmd.Parameters.AddWithValue("@montopago", obj.MontoPago);
                        cmd.Parameters.AddWithValue("@montocambio", obj.MontoCambio);
                        cmd.Parameters.AddWithValue("@montototal", obj.MontoTotal);

                        // Ejecutamos y obtenemos el ID de la venta recién creada
                        idVentaGenerada = Convert.ToInt32(cmd.ExecuteScalar());

                        // 2. REGISTRAR DETALLES (PRODUCTOS)
                        foreach (DataRow row in DetalleVenta.Rows)
                        {
                            StringBuilder queryDetalle = new StringBuilder();
                            queryDetalle.AppendLine("INSERT INTO DETALLE_VENTA(IdVenta,IdProducto,PrecioVenta,Cantidad,SubTotal,FechaRegistro)");
                            queryDetalle.AppendLine("VALUES(@idventa,@idproducto,@precioventa,@cantidad,@subtotal,NOW())");

                            MySqlCommand cmdDetalle = new MySqlCommand(queryDetalle.ToString(), oconexion, transaccion);
                            cmdDetalle.Parameters.AddWithValue("@idventa", idVentaGenerada);
                            cmdDetalle.Parameters.AddWithValue("@idproducto", Convert.ToInt32(row["IdProducto"]));
                            cmdDetalle.Parameters.AddWithValue("@precioventa", Convert.ToDecimal(row["PrecioVenta"]));
                            cmdDetalle.Parameters.AddWithValue("@cantidad", Convert.ToInt32(row["Cantidad"]));
                            cmdDetalle.Parameters.AddWithValue("@subtotal", Convert.ToDecimal(row["SubTotal"]));

                            cmdDetalle.ExecuteNonQuery();

                            // 3. DISMINUIR STOCK
                            MySqlCommand cmdStock = new MySqlCommand("UPDATE PRODUCTOS SET Stock = Stock - @cantidad WHERE IdProducto = @idproducto", oconexion, transaccion);
                            cmdStock.Parameters.AddWithValue("@cantidad", Convert.ToInt32(row["Cantidad"]));
                            cmdStock.Parameters.AddWithValue("@idproducto", Convert.ToInt32(row["IdProducto"]));
                            cmdStock.ExecuteNonQuery();
                        }

                        // Si todo salió bien, guardamos cambios permanentemente
                        transaccion.Commit();
                        Mensaje = "Venta Generada Correctamente";
                    }
                    catch (Exception ex)
                    {
                        // Si hubo error, deshacemos todo
                        transaccion.Rollback();
                        idVentaGenerada = 0;
                        Mensaje = ex.Message;
                    }
                }
                catch (Exception ex)
                {
                    idVentaGenerada = 0;
                    Mensaje = ex.Message;
                }
            }
            return idVentaGenerada;
        }
    }
}