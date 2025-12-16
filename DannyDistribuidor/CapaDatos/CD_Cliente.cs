using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;
using System.Text;

namespace DannyDistribuidor.CapaDatos
{
    public class CD_Cliente
    {
        private CD_Conexion conexion = new CD_Conexion();

        // 1. LISTAR
        public List<Cliente> Listar()
        {
            List<Cliente> lista = new List<Cliente>();
            try
            {
                using (MySqlConnection conn = conexion.GetConexion())
                {
                    string query = "SELECT IdCliente, Documento, NombreCompleto, Correo, Telefono, Estado FROM clientes";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.CommandType = CommandType.Text;
                    conn.Open();
                    using (MySqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Cliente()
                            {
                                IdCliente = Convert.ToInt32(dr["IdCliente"]),
                                Documento = dr["Documento"].ToString(),
                                NombreCompleto = dr["NombreCompleto"].ToString(),
                                Correo = dr["Correo"].ToString(),
                                Telefono = dr["Telefono"].ToString(),
                                Estado = Convert.ToBoolean(dr["Estado"])
                            });
                        }
                    }
                }
            }
            catch (Exception) { lista = new List<Cliente>(); }
            return lista;
        }

        // 2. REGISTRAR
        public int Registrar(Cliente obj, out string Mensaje)
        {
            int idGenerado = 0;
            Mensaje = string.Empty;
            try
            {
                using (MySqlConnection conn = conexion.GetConexion())
                {
                    conn.Open();
                    string query = "INSERT INTO clientes(Documento, NombreCompleto, Correo, Telefono, Estado) VALUES (@doc, @nom, @correo, @tel, @estado); SELECT LAST_INSERT_ID();";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@doc", obj.Documento);
                    cmd.Parameters.AddWithValue("@nom", obj.NombreCompleto);
                    cmd.Parameters.AddWithValue("@correo", obj.Correo);
                    cmd.Parameters.AddWithValue("@tel", obj.Telefono);
                    cmd.Parameters.AddWithValue("@estado", obj.Estado);
                    idGenerado = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                idGenerado = 0;
                Mensaje = ex.Message;
            }
            return idGenerado;
        }

        // 3. EDITAR
        public bool Editar(Cliente obj, out string Mensaje)
        {
            bool respuesta = false;
            Mensaje = string.Empty;
            try
            {
                using (MySqlConnection conn = conexion.GetConexion())
                {
                    conn.Open();
                    string query = "UPDATE clientes SET Documento = @doc, NombreCompleto = @nom, Correo = @correo, Telefono = @tel, Estado = @estado WHERE IdCliente = @id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@doc", obj.Documento);
                    cmd.Parameters.AddWithValue("@nom", obj.NombreCompleto);
                    cmd.Parameters.AddWithValue("@correo", obj.Correo);
                    cmd.Parameters.AddWithValue("@tel", obj.Telefono);
                    cmd.Parameters.AddWithValue("@estado", obj.Estado);
                    cmd.Parameters.AddWithValue("@id", obj.IdCliente);
                    respuesta = cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                respuesta = false;
                Mensaje = ex.Message;
            }
            return respuesta;
        }

        // 4. ELIMINAR
        public bool Eliminar(Cliente obj, out string Mensaje)
        {
            bool respuesta = false;
            Mensaje = string.Empty;
            try
            {
                using (MySqlConnection conn = conexion.GetConexion())
                {
                    conn.Open();
                    string query = "DELETE FROM clientes WHERE IdCliente = @id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", obj.IdCliente);
                    respuesta = cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (Exception ex)
            {
                respuesta = false;
                Mensaje = ex.Message;
            }
            return respuesta;
        }
    }
}