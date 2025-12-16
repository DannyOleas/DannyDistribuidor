using System;
using MySql.Data.MySqlClient;
using System.Windows.Forms;

namespace DannyDistribuidor.CapaDatos
{
    public class CD_Conexion
    {
        // SOLUCIÓN FINAL:
        // 1. Quitamos CharSet (Para que el Login vuelva a funcionar)
        // 2. Ponemos CheckParameters=False (Para que al Guardar no revise el formato y no de error)
        public static string cadena = "Server=127.0.0.1; Database=DannyDistribuidor; Uid=root; Pwd=Valentina.2020; Port=3306; CheckParameters=False;";

        public MySqlConnection GetConexion()
        {
            try
            {
                MySqlConnection conexion = new MySqlConnection(cadena);
                return conexion;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar con la BD: " + ex.Message);
                return null;
            }
        }
    }
}