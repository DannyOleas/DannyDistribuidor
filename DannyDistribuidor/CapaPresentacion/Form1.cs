using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq; // Necesario para buscar en la lista (Where/FirstOrDefault)
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using DannyDistribuidor.CapaNegocio;
using DannyDistribuidor.CapaDatos;

namespace DannyDistribuidor
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            // 1. Obtenemos la lista de usuarios desde la base de datos
            List<Usuario> lista = new CN_Usuario().Listar();

            // 2. Buscamos si hay coincidencias con lo que escribiste en las cajas de texto
            Usuario ousuario = lista.Where(u => u.Documento == txtDocumento.Text && u.Clave == txtClave.Text).FirstOrDefault();

            if (ousuario != null)
            {
                // SI ENCONTRÓ AL USUARIO:
                // Le pasamos el objeto 'ousuario' al formulario de Inicio
                Inicio form = new Inicio(ousuario);

                form.Show();
                this.Hide(); // Ocultamos el login

                // Esto asegura que si cierras el menú principal, reaparezca el login
                form.FormClosing += Frm_Closing;
            }
            else
            {
                // SI NO LO ENCONTRÓ:
                MessageBox.Show("Usuario o Contraseña incorrectos", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Evento para que reaparezca el login al cerrar el menú principal
        private void Frm_Closing(object sender, FormClosingEventArgs e)
        {
            txtDocumento.Text = "";
            txtClave.Text = "";
            this.Show();
        }
    }
}