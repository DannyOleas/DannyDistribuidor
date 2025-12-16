using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using MySql.Data.MySqlClient;

namespace DannyDistribuidor.CapaDatos
{
    public class ReporteVenta
    {
        public string FechaRegistro { get; set; }
        public string TipoDocumento { get; set; }
        public string NumeroDocumento { get; set; }
        public string MontoTotal { get; set; }
        public string UsuarioRegistro { get; set; }
        public string DocumentoCliente { get; set; }
        public string NombreCliente { get; set; }
        public string CodigoProducto { get; set; }
        public string NombreProducto { get; set; }
        public string Categoria { get; set; }
        public string PrecioVenta { get; set; }
        public string PrecioCompra { get; set; } // <--- NUEVO CAMPO
        public string Cantidad { get; set; }
        public string SubTotal { get; set; }
    }

    public class CD_Reporte
    {
        public List<ReporteVenta> Venta(string fechainicio, string fechafin, string idusuario)
        {
            List<ReporteVenta> lista = new List<ReporteVenta>();

            using (MySqlConnection oconexion = new MySqlConnection(CD_Conexion.cadena))
            {
                try
                {
                    StringBuilder query = new StringBuilder();

                    // SELECCIONAMOS TAMBIÉN EL PRECIO DE COMPRA (p.PrecioCompra)
                    // Usamos IFNULL por si el producto no tiene costo registrado, que ponga 0
                    query.AppendLine("SELECT v.FechaRegistro, v.TipoDocumento, v.NumeroDocumento, v.MontoTotal,");
                    query.AppendLine("u.NombreCompleto as UsuarioRegistro,");
                    query.AppendLine("v.DocumentoCliente, v.NombreCliente,");
                    query.AppendLine("p.Codigo as CodigoProducto, p.Nombre as NombreProducto,");
                    query.AppendLine("IFNULL(p.PrecioCompra, 0) as PrecioCompra,");
                    query.AppendLine("dv.PrecioVenta, dv.Cantidad, dv.SubTotal");
                    query.AppendLine("FROM VENTAS v");
                    query.AppendLine("INNER JOIN USUARIOS u ON u.IdUsuario = v.IdUsuario");
                    query.AppendLine("INNER JOIN DETALLE_VENTA dv ON dv.IdVenta = v.IdVenta");
                    query.AppendLine("INNER JOIN PRODUCTOS p ON p.IdProducto = dv.IdProducto");
                    query.AppendLine("WHERE DATE(v.FechaRegistro) BETWEEN @fechainicio AND @fechafin");

                    // LOGICA DE FILTRO POR USUARIO (SI ES 0 TRAE TODOS)
                    if (idusuario != "0")
                    {
                        query.AppendLine("AND u.IdUsuario = @idusuario");
                    }

                    MySqlCommand cmd = new MySqlCommand(query.ToString(), oconexion);
                    cmd.Parameters.AddWithValue("@fechainicio", fechainicio);
                    cmd.Parameters.AddWithValue("@fechafin", fechafin);
                    cmd.Parameters.AddWithValue("@idusuario", idusuario);
                    cmd.CommandType = CommandType.Text;

                    oconexion.Open();
                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new ReporteVenta()
                            {
                                FechaRegistro = dr["FechaRegistro"].ToString(),
                                TipoDocumento = dr["TipoDocumento"].ToString(),
                                NumeroDocumento = dr["NumeroDocumento"].ToString(),
                                MontoTotal = dr["MontoTotal"].ToString(),
                                UsuarioRegistro = dr["UsuarioRegistro"].ToString(),
                                DocumentoCliente = dr["DocumentoCliente"].ToString(),
                                NombreCliente = dr["NombreCliente"].ToString(),
                                CodigoProducto = dr["CodigoProducto"].ToString(),
                                NombreProducto = dr["NombreProducto"].ToString(),
                                PrecioCompra = dr["PrecioCompra"].ToString(), // <--- NUEVO
                                PrecioVenta = dr["PrecioVenta"].ToString(),
                                Cantidad = dr["Cantidad"].ToString(),
                                SubTotal = dr["SubTotal"].ToString()
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    lista = new List<ReporteVenta>();
                }
            }
            return lista;
        }
    }
}