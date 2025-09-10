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

namespace ReservaCarrosApp.Views.Auth
{
    public partial class Frmlogin : Form
    {
        private readonly AuthController _controller = new AuthController();

        public Frmlogin()
        {
            InitializeComponent();
            this.Text = "Iniciar sesión";
            this.AcceptButton = btnEntrar;

            // (Opcional) enganchar también por código:
            // btnEntrar.Click += btnEntrar_Click;
            // lnkCrearCuenta.Click += lnkCrearCuenta_Click;
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtEmail.Text) ||
                    string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    MessageBox.Show("Ingresa correo y contraseña.", "Login");
                    return;
                }

                _controller.Login(txtEmail.Text.Trim(), txtPassword.Text);
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Login",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        // ⬇⬇⬇ ESTE es el método que falta y que pide el Designer
        private void lnkCrearCuenta_Click(object sender, EventArgs e)
        {
            using (var r = new frmRegister())
            {
                if (r.ShowDialog(this) == DialogResult.OK)
                {
                    // opcional: autocompletar email
                    // txtEmail.Text = r.EmailRegistrado;
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
        }
    }
}