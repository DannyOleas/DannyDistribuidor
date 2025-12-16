using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using MySql.Data.MySqlClient;

namespace DannyDistribuidor.CapaDatos
{
    public class CD_Producto
    {
        // METODO PARA LISTAR
        public List<Producto> Listar()
        {
            List<Producto> lista = new List<Producto>();
            using (MySqlConnection oconexion = new MySqlConnection(CD_Conexion.cadena))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    query.AppendLine("SELECT p.IdProducto, p.Codigo, p.Nombre, p.Descripcion,");
                    query.AppendLine("c.IdCategoria, c.Descripcion as DescripcionCategoria,");
                    // Leemos PrecioCompra (usamos IFNULL por si es nulo poner 0)
                    query.AppendLine("p.Stock, IFNULL(p.PrecioCompra, 0) as PrecioCompra, p.PrecioVenta, p.Estado");
                    query.AppendLine("FROM PRODUCTOS p");
                    // CORRECCIÓN: Join con 'categorias' en plural
                    query.AppendLine("INNER JOIN categorias c ON c.IdCategoria = p.IdCategoria");

                    MySqlCommand cmd = new MySqlCommand(query.ToString(), oconexion);
                    cmd.CommandType = CommandType.Text;
                    oconexion.Open();

                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Producto()
                            {
                                IdProducto = Convert.ToInt32(dr["IdProducto"]),
                                Codigo = dr["Codigo"].ToString(),
                                Nombre = dr["Nombre"].ToString(),
                                Descripcion = dr["Descripcion"].ToString(),
                                oCategoria = new Categoria() { IdCategoria = Convert.ToInt32(dr["IdCategoria"]), Descripcion = dr["DescripcionCategoria"].ToString() },
                                Stock = Convert.ToInt32(dr["Stock"]),
                                PrecioCompra = Convert.ToDecimal(dr["PrecioCompra"]), // <--- CAMPO NUEVO
                                PrecioVenta = Convert.ToDecimal(dr["PrecioVenta"]),
                                Estado = Convert.ToBoolean(dr["Estado"])
                            });
                        }
                    }
                }
                catch (Exception ex) { lista = new List<Producto>(); }
            }
            return lista;
        }

        // METODO REGISTRAR
        public int Registrar(Producto obj, out string Mensaje)
        {
            int idproductogenerado = 0;
            Mensaje = string.Empty;
            try
            {
                using (MySqlConnection oconexion = new MySqlConnection(CD_Conexion.cadena))
                {
                    MySqlCommand cmd = new MySqlCommand("SP_REGISTRARPRODUCTO", oconexion);
                    cmd.Parameters.AddWithValue("p_Codigo", obj.Codigo);
                    cmd.Parameters.AddWithValue("p_Nombre", obj.Nombre);
                    cmd.Parameters.AddWithValue("p_Descripcion", obj.Descripcion);
                    cmd.Parameters.AddWithValue("p_IdCategoria", obj.oCategoria.IdCategoria);
                    cmd.Parameters.AddWithValue("p_Stock", obj.Stock);
                    cmd.Parameters.AddWithValue("p_PrecioCompra", obj.PrecioCompra); // <--- CAMPO NUEVO
                    cmd.Parameters.AddWithValue("p_PrecioVenta", obj.PrecioVenta);
                    cmd.Parameters.AddWithValue("p_Estado", obj.Estado);
                    cmd.Parameters.Add("p_IdProducto", MySqlDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("p_Mensaje", MySqlDbType.VarChar, 500).Direction = ParameterDirection.Output;
                    cmd.CommandType = CommandType.StoredProcedure;

                    oconexion.Open();
                    cmd.ExecuteNonQuery();

                    idproductogenerado = Convert.ToInt32(cmd.Parameters["p_IdProducto"].Value);
                    Mensaje = cmd.Parameters["p_Mensaje"].Value.ToString();
                }
            }
            catch (Exception ex) { idproductogenerado = 0; Mensaje = ex.Message; }
            return idproductogenerado;
        }

        // METODO EDITAR
        public bool Editar(Producto obj, out string Mensaje)
        {
            bool respuesta = false;
            Mensaje = string.Empty;
            try
            {
                using (MySqlConnection oconexion = new MySqlConnection(CD_Conexion.cadena))
                {
                    MySqlCommand cmd = new MySqlCommand("SP_EDITARPRODUCTO", oconexion);
                    cmd.Parameters.AddWithValue("p_IdProducto", obj.IdProducto);
                    cmd.Parameters.AddWithValue("p_Codigo", obj.Codigo);
                    cmd.Parameters.AddWithValue("p_Nombre", obj.Nombre);
                    cmd.Parameters.AddWithValue("p_Descripcion", obj.Descripcion);
                    cmd.Parameters.AddWithValue("p_IdCategoria", obj.oCategoria.IdCategoria);
                    cmd.Parameters.AddWithValue("p_Stock", obj.Stock);
                    cmd.Parameters.AddWithValue("p_PrecioCompra", obj.PrecioCompra); // <--- CAMPO NUEVO
                    cmd.Parameters.AddWithValue("p_PrecioVenta", obj.PrecioVenta);
                    cmd.Parameters.AddWithValue("p_Estado", obj.Estado);
                    cmd.Parameters.Add("p_Resultado", MySqlDbType.Bit).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("p_Mensaje", MySqlDbType.VarChar, 500).Direction = ParameterDirection.Output;
                    cmd.CommandType = CommandType.StoredProcedure;

                    oconexion.Open();
                    cmd.ExecuteNonQuery();

                    respuesta = Convert.ToBoolean(cmd.Parameters["p_Resultado"].Value);
                    Mensaje = cmd.Parameters["p_Mensaje"].Value.ToString();
                }
            }
            catch (Exception ex) { respuesta = false; Mensaje = ex.Message; }
            return respuesta;
        }

        // METODO ELIMINAR
        public bool Eliminar(int id, out string Mensaje)
        {
            bool respuesta = false;
            Mensaje = string.Empty;
            try
            {
                using (MySqlConnection oconexion = new MySqlConnection(CD_Conexion.cadena))
                {
                    MySqlCommand cmd = new MySqlCommand("delete from PRODUCTOS where IdProducto = @id", oconexion);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.CommandType = CommandType.Text;
                    oconexion.Open();
                    respuesta = cmd.ExecuteNonQuery() > 0 ? true : false;
                }
            }
            catch (Exception ex) { respuesta = false; Mensaje = ex.Message; }
            return respuesta;
        }
    }
}