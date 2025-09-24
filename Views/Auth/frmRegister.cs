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

        public string EmailRegistrado { get; private set; }

        public frmRegister()
        {
            InitializeComponent();      
            this.Text = "Crear cuenta";
            this.AcceptButton = btnRegistrar;   
            this.CancelButton = btnCancelar;    
        }

        private void frmRegister_Load(object sender, EventArgs e)
        {
            txtNombre.Focus();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                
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

                
                _controller.RegistrarCliente(
                    txtNombre.Text.Trim(),
                    txtEmail.Text.Trim(),
                    txtPassword.Text,
                    txtConfirm.Text
                );

                EmailRegistrado = txtEmail.Text.Trim();
                MessageBox.Show("Cuenta creada. Ya puedes iniciar sesión.", "Registro");
                this.DialogResult = DialogResult.OK;   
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
