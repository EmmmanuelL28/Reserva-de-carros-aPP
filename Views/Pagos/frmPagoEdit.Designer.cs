using System.Windows.Forms;
using System.Drawing;

namespace ReservaCarrosApp.Views.Pagos
{
    partial class frmPagoEdit
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblReserva;
        private TextBox txtReserva;
        private Label lblMonto;
        private TextBox txtMonto;
        private Label lblEstado;
        private TextBox txtEstado;
        private Label lblMetodo;
        private ComboBox cmbMetodo;
        private Label lblReferencia;
        private TextBox txtReferencia;
        private Button btnPagar;
        private Button btnCancelar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblReserva = new Label();
            this.txtReserva = new TextBox();
            this.lblMonto = new Label();
            this.txtMonto = new TextBox();
            this.lblEstado = new Label();
            this.txtEstado = new TextBox();
            this.lblMetodo = new Label();
            this.cmbMetodo = new ComboBox();
            this.lblReferencia = new Label();
            this.txtReferencia = new TextBox();
            this.btnPagar = new Button();
            this.btnCancelar = new Button();
            this.SuspendLayout();
            
            this.lblReserva.AutoSize = true;
            this.lblReserva.Location = new Point(18, 18);
            this.lblReserva.Name = "lblReserva";
            this.lblReserva.Size = new Size(47, 13);
            this.lblReserva.Text = "Reserva";
           
            this.txtReserva.Location = new Point(95, 15);
            this.txtReserva.Name = "txtReserva";
            this.txtReserva.ReadOnly = true;
            this.txtReserva.Size = new Size(120, 20);
            
            this.lblMonto.AutoSize = true;
            this.lblMonto.Location = new Point(18, 49);
            this.lblMonto.Name = "lblMonto";
            this.lblMonto.Size = new Size(37, 13);
            this.lblMonto.Text = "Monto";
            
            this.txtMonto.Location = new Point(95, 46);
            this.txtMonto.Name = "txtMonto";
            this.txtMonto.ReadOnly = true;
            this.txtMonto.Size = new Size(120, 20);
            
            this.lblEstado.AutoSize = true;
            this.lblEstado.Location = new Point(18, 80);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new Size(40, 13);
            this.lblEstado.Text = "Estado";
           
            this.txtEstado.Location = new Point(95, 77);
            this.txtEstado.Name = "txtEstado";
            this.txtEstado.ReadOnly = true;
            this.txtEstado.Size = new Size(200, 20);
            
            this.lblMetodo.AutoSize = true;
            this.lblMetodo.Location = new Point(18, 114);
            this.lblMetodo.Name = "lblMetodo";
            this.lblMetodo.Size = new Size(46, 13);
            this.lblMetodo.Text = "Método";
             
            this.cmbMetodo.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbMetodo.Location = new Point(95, 111);
            this.cmbMetodo.Name = "cmbMetodo";
            this.cmbMetodo.Size = new Size(200, 21);
           
            this.lblReferencia.AutoSize = true;
            this.lblReferencia.Location = new Point(18, 146);
            this.lblReferencia.Name = "lblReferencia";
            this.lblReferencia.Size = new Size(61, 13);
            this.lblReferencia.Text = "Referencia";
            
            this.txtReferencia.Location = new Point(95, 143);
            this.txtReferencia.Name = "txtReferencia";
            this.txtReferencia.Size = new Size(300, 20);
            
            this.btnPagar.Location = new Point(214, 182);
            this.btnPagar.Name = "btnPagar";
            this.btnPagar.Size = new Size(90, 28);
            this.btnPagar.Text = "Pagar";
            this.btnPagar.UseVisualStyleBackColor = true;
            
            this.btnCancelar.Location = new Point(310, 182);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new Size(90, 28);
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            
            this.AcceptButton = this.btnPagar;
            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(416, 226);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnPagar);
            this.Controls.Add(this.txtReferencia);
            this.Controls.Add(this.lblReferencia);
            this.Controls.Add(this.cmbMetodo);
            this.Controls.Add(this.lblMetodo);
            this.Controls.Add(this.txtEstado);
            this.Controls.Add(this.lblEstado);
            this.Controls.Add(this.txtMonto);
            this.Controls.Add(this.lblMonto);
            this.Controls.Add(this.txtReserva);
            this.Controls.Add(this.lblReserva);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmPagoEdit";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Pago";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
