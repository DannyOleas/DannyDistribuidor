using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DannyDistribuidor.CapaDatos;
using DannyDistribuidor.CapaNegocio;

namespace DannyDistribuidor
{
    public partial class Inicio : Form
    {
        private static Usuario usuarioActual;
        private static ToolStripMenuItem menuActivo = null;
        private static Form formularioActivo = null;

        public Inicio(Usuario objusuario = null)
        {
            if (objusuario == null)
                usuarioActual = new Usuario() { NombreCompleto = "ADMIN PREDEFINIDO", IdUsuario = 1 };
            else
                usuarioActual = objusuario;

            InitializeComponent();
        }

        private void Inicio_Load(object sender, EventArgs e)
        {
            if (usuarioActual != null)
            {
                // Intenta poner el nombre del usuario en el menú si existe el label
                try
                {
                    Control lbl = this.Controls.Find("lblUsuario", true).FirstOrDefault();
                    if (lbl != null) lbl.Text = usuarioActual.NombreCompleto;
                }
                catch { }
            }
        }

        private void AbrirFormulario(ToolStripMenuItem menu, Form formulario)
        {
            if (menuActivo != null) menuActivo.BackColor = Color.White;
            menu.BackColor = Color.Silver;
            menuActivo = menu;

            if (formularioActivo != null) formularioActivo.Close();

            formularioActivo = formulario;
            formulario.TopLevel = false;
            formulario.FormBorderStyle = FormBorderStyle.None;
            formulario.Dock = DockStyle.Fill;
            formulario.BackColor = Color.SteelBlue;

            // Busca el panel contenedor
            Panel pContainer = this.Controls.OfType<Panel>().FirstOrDefault(p => p.Name == "contenedor" || p.Name == "panel1");
            if (pContainer != null)
                pContainer.Controls.Add(formulario);
            else
                this.Controls.Add(formulario);

            formulario.Show();
        }

        // --- EVENTOS DE LOS BOTONES ---

        private void menuUsuarios_Click(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new frmUsuarios());
        }

        private void menuClientes_Click(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new frmClientes());
        }

        private void menuProductos_Click(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new frmProductos());
        }

        private void menuVentas_Click(object sender, EventArgs e)
        {
            AbrirFormulario((ToolStripMenuItem)sender, new frmVentas(usuarioActual));
        }

        private void menuReportes_Click(object sender, EventArgs e)
        {
            // ¡AQUÍ ESTABA EL CAMBIO! YA NO ESTÁ COMENTADO
            AbrirFormulario((ToolStripMenuItem)sender, new frmReportes());
        }

        private void menuSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // --- COMPATIBILIDAD CON NOMBRES EN MINÚSCULA (POR SI ACASO) ---
        private void menuusuarios_Click(object sender, EventArgs e) { menuUsuarios_Click(sender, e); }
        private void menuclientes_Click(object sender, EventArgs e) { menuClientes_Click(sender, e); }
        private void menuproductos_Click(object sender, EventArgs e) { menuProductos_Click(sender, e); }
        private void menuventas_Click(object sender, EventArgs e) { menuVentas_Click(sender, e); }

        private void menureportes_Click(object sender, EventArgs e)
        {
            // ¡TAMBIÉN AQUÍ LO ACTIVAMOS!
            AbrirFormulario((ToolStripMenuItem)sender, new frmReportes());
        }

        private void menusalir_Click(object sender, EventArgs e) { this.Close(); }
    }
}