using System.Drawing;
using System.Windows.Forms;

namespace ReservaCarrosApp.Views.Clientes
{
    partial class frmClienteEdit
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblNombre, lblEmail, lblTelefono, lblDocumento, lblLicencia, lblVence, lblDireccion, lblCiudad, lblEstado;
        private TextBox txtNombre, txtEmail, txtTelefono, txtDocumento, txtLicencia, txtDireccion, txtCiudad;
        private DateTimePicker dtpLicenciaVence;
        private ComboBox cmbEstado;
        private Button btnGuardar, btnCancelar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblTelefono = new System.Windows.Forms.Label();
            this.lblDocumento = new System.Windows.Forms.Label();
            this.lblLicencia = new System.Windows.Forms.Label();
            this.lblVence = new System.Windows.Forms.Label();
            this.lblDireccion = new System.Windows.Forms.Label();
            this.lblCiudad = new System.Windows.Forms.Label();
            this.lblEstado = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtTelefono = new System.Windows.Forms.TextBox();
            this.txtDocumento = new System.Windows.Forms.TextBox();
            this.txtLicencia = new System.Windows.Forms.TextBox();
            this.dtpLicenciaVence = new System.Windows.Forms.DateTimePicker();
            this.txtDireccion = new System.Windows.Forms.TextBox();
            this.txtCiudad = new System.Windows.Forms.TextBox();
            this.cmbEstado = new System.Windows.Forms.ComboBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // Etiquetas
            this.lblNombre.Location = new System.Drawing.Point(20, 20);
            this.lblNombre.AutoSize = true;
            this.lblNombre.Text = "Nombre";
            this.lblEmail.Location = new System.Drawing.Point(20, 48);
            this.lblEmail.AutoSize = true;
            this.lblEmail.Text = "Correo";
            this.lblTelefono.Location = new System.Drawing.Point(20, 76);
            this.lblTelefono.AutoSize = true;
            this.lblTelefono.Text = "Teléfono";
            this.lblDocumento.Location = new System.Drawing.Point(20, 104);
            this.lblDocumento.AutoSize = true;
            this.lblDocumento.Text = "Documento";
            this.lblLicencia.Location = new System.Drawing.Point(20, 132);
            this.lblLicencia.AutoSize = true;
            this.lblLicencia.Text = "Licencia #";
            this.lblVence.Location = new System.Drawing.Point(20, 160);
            this.lblVence.AutoSize = true;
            this.lblVence.Text = "Vence";
            this.lblDireccion.Location = new System.Drawing.Point(20, 188);
            this.lblDireccion.AutoSize = true;
            this.lblDireccion.Text = "Dirección";
            this.lblCiudad.Location = new System.Drawing.Point(20, 216);
            this.lblCiudad.AutoSize = true;
            this.lblCiudad.Text = "Ciudad";
            this.lblEstado.Location = new System.Drawing.Point(20, 244);
            this.lblEstado.AutoSize = true;
            this.lblEstado.Text = "Estado";
            // Entradas
            this.txtNombre.Location = new System.Drawing.Point(140, 20);
            this.txtNombre.Size = new System.Drawing.Size(260, 20);
            this.txtEmail.Location = new System.Drawing.Point(140, 48);
            this.txtEmail.Size = new System.Drawing.Size(260, 20);
            this.txtTelefono.Location = new System.Drawing.Point(140, 76);
            this.txtTelefono.Size = new System.Drawing.Size(260, 20);
            this.txtDocumento.Location = new System.Drawing.Point(140, 104);
            this.txtDocumento.Size = new System.Drawing.Size(260, 20);
            this.txtLicencia.Location = new System.Drawing.Point(140, 132);
            this.txtLicencia.Size = new System.Drawing.Size(260, 20);
            this.dtpLicenciaVence.Location = new System.Drawing.Point(140, 160);
            this.dtpLicenciaVence.Size = new System.Drawing.Size(260, 20);
            this.txtDireccion.Location = new System.Drawing.Point(140, 188);
            this.txtDireccion.Size = new System.Drawing.Size(260, 20);
            this.txtCiudad.Location = new System.Drawing.Point(140, 216);
            this.txtCiudad.Size = new System.Drawing.Size(260, 20);
            this.cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbEstado.Items.AddRange(new object[] { "Activo", "Inactivo", "Bloqueado" });
            this.cmbEstado.Location = new System.Drawing.Point(140, 244);
            this.cmbEstado.Size = new System.Drawing.Size(260, 21);
            // Botones
            this.btnGuardar.Location = new System.Drawing.Point(224, 280);
            this.btnGuardar.Size = new System.Drawing.Size(80, 28);
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnCancelar.Location = new System.Drawing.Point(314, 280);
            this.btnCancelar.Size = new System.Drawing.Size(80, 28);
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            // Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(420, 350);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.lblTelefono);
            this.Controls.Add(this.lblDocumento);
            this.Controls.Add(this.lblLicencia);
            this.Controls.Add(this.lblVence);
            this.Controls.Add(this.lblDireccion);
            this.Controls.Add(this.lblCiudad);
            this.Controls.Add(this.lblEstado);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.txtTelefono);
            this.Controls.Add(this.txtDocumento);
            this.Controls.Add(this.txtLicencia);
            this.Controls.Add(this.dtpLicenciaVence);
            this.Controls.Add(this.txtDireccion);
            this.Controls.Add(this.txtCiudad);
            this.Controls.Add(this.cmbEstado);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.btnCancelar);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmClienteEdit";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Cliente";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}