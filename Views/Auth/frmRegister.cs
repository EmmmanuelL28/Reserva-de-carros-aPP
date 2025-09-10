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
    public partial class frmRegister : Form
    {
        private readonly UsersController _controller = new UsersController();

        // Opcional: útil si quieres autocompletar el email en el login después del registro
        public string EmailRegistrado { get; private set; }

        public frmRegister()
        {
            InitializeComponent();      // ← OBLIGATORIO: crea los controles
            this.Text = "Crear cuenta";
            this.AcceptButton = btnRegistrar;   // Enter = Registrar
            this.CancelButton = btnCancelar;    // Esc / Cancel = cerrar
        }

        private void frmRegister_Load(object sender, EventArgs e)
        {
            txtNombre.Focus();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                // Validaciones básicas (además de las del Controller)
                if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                    string.IsNullOrWhiteSpace(txtEmail.Text) ||
                    string.IsNullOrWhiteSpace(txtPassword.Text) ||
                    string.IsNullOrWhiteSpace(txtConfirm.Text))
                {
                    MessageBox.Show("Completa todos los campos.", "Registro");
                    return;
                }

                if (txtPassword.Text != txtConfirm.Text)
                {
                    MessageBox.Show("La confirmación de contraseña no coincide.", "Registro");
                    txtConfirm.Focus();
                    return;
                }

                // Lógica de registro (tu controller ya recibe confirm)
                _controller.RegistrarCliente(
                    txtNombre.Text.Trim(),
                    txtEmail.Text.Trim(),
                    txtPassword.Text,
                    txtConfirm.Text
                );

                EmailRegistrado = txtEmail.Text.Trim();
                MessageBox.Show("Cuenta creada. Ya puedes iniciar sesión.", "Registro");
                this.DialogResult = DialogResult.OK;   // cierra el form
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Registro",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}
