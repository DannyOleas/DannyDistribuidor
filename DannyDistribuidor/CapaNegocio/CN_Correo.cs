using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Net.Mail;
using System.IO;

namespace DannyDistribuidor.CapaNegocio
{
    public class CN_Correo
    {
        // --- CONFIGURACIÓN DE TU CORREO ---
        // Si usas GMAIL, la clave NO es tu contraseña normal. 
        // Debes generar una "Contraseña de Aplicación" en tu cuenta Google.
        private static string _correo_emisor = "danny.oleas@tecnologicoliceocristiano.edu.ec";
        private static string _clave_emisor = "slyy ccsc efak hpca";
        private static string _alias = "Sistema de Ventas Danny";

        public static bool Enviar(string correo_receptor, string asunto, string mensaje_html, byte[] archivo_pdf = null)
        {
            try
            {
                MailMessage correo = new MailMessage();
                correo.From = new MailAddress(_correo_emisor, _alias);
                correo.To.Add(correo_receptor);
                correo.Subject = asunto;
                correo.Body = mensaje_html;
                correo.IsBodyHtml = true;

                // Adjuntar el PDF si existe
                if (archivo_pdf != null)
                {
                    MemoryStream ms = new MemoryStream(archivo_pdf);
                    correo.Attachments.Add(new Attachment(ms, "Factura_Compra.pdf"));
                }

                // Configuración del Servidor (Para Gmail es así)
                SmtpClient servidor = new SmtpClient("smtp.gmail.com", 587);
                servidor.Credentials = new NetworkCredential(_correo_emisor, _clave_emisor);
                servidor.EnableSsl = true;

                servidor.Send(correo);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al enviar correo: " + ex.Message);
                return false;
            }
        }
    }
}