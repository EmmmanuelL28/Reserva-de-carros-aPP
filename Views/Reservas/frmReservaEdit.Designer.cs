using System.Drawing;
using System.Windows.Forms;

namespace ReservaCarrosApp.Views.Reservas
{
    partial class frmReservaEdit
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblCliente;
        private Label lblCarro;
        private Label lblInicio;
        private Label lblFin;
        private Label lblEstado;
        private Label lblPrecio;
        private TextBox txtCliente;
        private TextBox txtCarro;
        private TextBox txtPrecio;
        private Button btnSelCliente;
        private Button btnSelCarro;
        private DateTimePicker dtpInicio;
        private DateTimePicker dtpFin;
        private ComboBox cmbEstado;
        private Button btnGuardar;
        private Button btnCancelar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblCliente = new System.Windows.Forms.Label();
            this.lblCarro = new System.Windows.Forms.Label();
            this.lblInicio = new System.Windows.Forms.Label();
            this.lblFin = new System.Windows.Forms.Label();
            this.lblEstado = new System.Windows.Forms.Label();
            this.lblPrecio = new System.Windows.Forms.Label();
            this.txtCliente = new System.Windows.Forms.TextBox();
            this.txtCarro = new System.Windows.Forms.TextBox();
            this.txtPrecio = new System.Windows.Forms.TextBox();
            this.btnSelCliente = new System.Windows.Forms.Button();
            this.btnSelCarro = new System.Windows.Forms.Button();
            this.dtpInicio = new System.Windows.Forms.DateTimePicker();
            this.dtpFin = new System.Windows.Forms.DateTimePicker();
            this.cmbEstado = new System.Windows.Forms.ComboBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // lblCliente
            this.lblCliente.AutoSize = true;
            this.lblCliente.Location = new System.Drawing.Point(20, 20);
            this.lblCliente.Name = "lblCliente";
            this.lblCliente.Size = new System.Drawing.Size(39, 13);
            this.lblCliente.TabIndex = 0;
            this.lblCliente.Text = "Cliente";
            // lblCarro
            this.lblCarro.AutoSize = true;
            this.lblCarro.Location = new System.Drawing.Point(20, 50);
            this.lblCarro.Name = "lblCarro";
            this.lblCarro.Size = new System.Drawing.Size(34, 13);
            this.lblCarro.TabIndex = 1;
            this.lblCarro.Text = "Carro";
            // lblInicio
            this.lblInicio.AutoSize = true;
            this.lblInicio.Location = new System.Drawing.Point(20, 80);
            this.lblInicio.Name = "lblInicio";
            this.lblInicio.Size = new System.Drawing.Size(34, 13);
            this.lblInicio.TabIndex = 2;
            this.lblInicio.Text = "Inicio";
            // lblFin
            this.lblFin.AutoSize = true;
            this.lblFin.Location = new System.Drawing.Point(20, 110);
            this.lblFin.Name = "lblFin";
            this.lblFin.Size = new System.Drawing.Size(22, 13);
            this.lblFin.TabIndex = 3;
            this.lblFin.Text = "Fin";
            // lblEstado
            this.lblEstado.AutoSize = true;
            this.lblEstado.Location = new System.Drawing.Point(20, 140);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(43, 13);
            this.lblEstado.TabIndex = 4;
            this.lblEstado.Text = "Estado";
            // lblPrecio
            this.lblPrecio.AutoSize = true;
            this.lblPrecio.Location = new System.Drawing.Point(20, 170);
            this.lblPrecio.Name = "lblPrecio";
            this.lblPrecio.Size = new System.Drawing.Size(67, 13);
            this.lblPrecio.TabIndex = 5;
            this.lblPrecio.Text = "Precio total";
            // txtCliente
            this.txtCliente.Location = new System.Drawing.Point(120, 17);
            this.txtCliente.Name = "txtCliente";
            this.txtCliente.ReadOnly = true;
            this.txtCliente.Size = new System.Drawing.Size(260, 20);
            this.txtCliente.TabIndex = 6;
            // btnSelCliente
            this.btnSelCliente.Location = new System.Drawing.Point(386, 16);
            this.btnSelCliente.Name = "btnSelCliente";
            this.btnSelCliente.Size = new System.Drawing.Size(28, 22);
            this.btnSelCliente.TabIndex = 7;
            this.btnSelCliente.Text = "…";
            this.btnSelCliente.UseVisualStyleBackColor = true;
            // txtCarro
            this.txtCarro.Location = new System.Drawing.Point(120, 47);
            this.txtCarro.Name = "txtCarro";
            this.txtCarro.ReadOnly = true;
            this.txtCarro.Size = new System.Drawing.Size(260, 20);
            this.txtCarro.TabIndex = 8;
            // btnSelCarro
            this.btnSelCarro.Location = new System.Drawing.Point(386, 46);
            this.btnSelCarro.Name = "btnSelCarro";
            this.btnSelCarro.Size = new System.Drawing.Size(28, 22);
            this.btnSelCarro.TabIndex = 9;
            this.btnSelCarro.Text = "…";
            this.btnSelCarro.UseVisualStyleBackColor = true;
            // dtpInicio
            this.dtpInicio.Location = new System.Drawing.Point(120, 77);
            this.dtpInicio.Name = "dtpInicio";
            this.dtpInicio.Size = new System.Drawing.Size(260, 20);
            this.dtpInicio.TabIndex = 10;
            // dtpFin
            this.dtpFin.Location = new System.Drawing.Point(120, 107);
            this.dtpFin.Name = "dtpFin";
            this.dtpFin.Size = new System.Drawing.Size(260, 20);
            this.dtpFin.TabIndex = 11;
            // cmbEstado
            this.cmbEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEstado.FormattingEnabled = true;
            this.cmbEstado.Items.AddRange(new object[] {
            "Pendiente",
            "Confirmada",
            "En curso",
            "Finalizada",
            "Cancelada"});
            this.cmbEstado.Location = new System.Drawing.Point(120, 137);
            this.cmbEstado.Name = "cmbEstado";
            this.cmbEstado.Size = new System.Drawing.Size(260, 21);
            this.cmbEstado.TabIndex = 12;
            // txtPrecio
            this.txtPrecio.Location = new System.Drawing.Point(120, 167);
            this.txtPrecio.Name = "txtPrecio";
            this.txtPrecio.Size = new System.Drawing.Size(260, 20);
            this.txtPrecio.TabIndex = 13;
            // btnGuardar
            this.btnGuardar.Location = new System.Drawing.Point(220, 205);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(80, 28);
            this.btnGuardar.TabIndex = 14;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = true;
            // btnCancelar
            this.btnCancelar.Location = new System.Drawing.Point(310, 205);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(80, 28);
            this.btnCancelar.TabIndex = 15;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            // frmReservaEdit
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(430, 250);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.txtPrecio);
            this.Controls.Add(this.cmbEstado);
            this.Controls.Add(this.dtpFin);
            this.Controls.Add(this.dtpInicio);
            this.Controls.Add(this.btnSelCarro);
            this.Controls.Add(this.txtCarro);
            this.Controls.Add(this.btnSelCliente);
            this.Controls.Add(this.txtCliente);
            this.Controls.Add(this.lblPrecio);
            this.Controls.Add(this.lblEstado);
            this.Controls.Add(this.lblFin);
            this.Controls.Add(this.lblInicio);
            this.Controls.Add(this.lblCarro);
            this.Controls.Add(this.lblCliente);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmReservaEdit";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Reserva";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}