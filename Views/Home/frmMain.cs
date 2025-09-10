using ReservaCarrosApp.Controllers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ReservaCarrosApp.Views.Carros;

namespace ReservaCarrosApp.Views.Home
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();

            // Enganchar eventos aquí (NO en el Designer)
            this.Load += frmMain_Load;
            carrosToolStripMenuItem.Click += carrosToolStripMenuItem_Click;
            salirToolStripMenuItem.Click += (s, e) => Close();
            cerrarSesionToolStripMenuItem.Click += cerrarSesionToolStripMenuItem_Click;
            acerdaDeToolStripMenuItem.Click += (s, e) =>
                MessageBox.Show("CarReservations\nPrimera entrega (CRUD Carros)", "Acerca de",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            // Mostrar usuario/rol en la barra de estado (si existe lblUsuario en el Designer)
            var u = AppSession.CurrentUser;
            if (lblUsuario != null)
                lblUsuario.Text = u != null
                    ? $"Usuario: {u.Email}  (Rol: {u.Role})"
                    : "Usuario: (no conectado)";
        }

        private void carrosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var f = new frmCarrosList())
                f.ShowDialog(this);
        }

        private void cerrarSesionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AppSession.Clear();
            Close(); // vuelve al flujo de Program.cs si lo manejas así
        }
    }
}

