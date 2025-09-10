using System.Windows.Forms;
using System.Drawing;

namespace ReservaCarrosApp.Views.Shared
{
    partial class frmSelectCliente
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitulo; private TextBox txtBuscar; private Button btnBuscar, btnRefrescar, btnSeleccionar, btnCancelar;
        private DataGridView dgvClientes;

        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            this.lblTitulo = new Label(); this.txtBuscar = new TextBox(); this.btnBuscar = new Button(); this.btnRefrescar = new Button(); this.dgvClientes = new DataGridView(); this.btnSeleccionar = new Button(); this.btnCancelar = new Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClientes)).BeginInit(); this.SuspendLayout();
            this.lblTitulo.AutoSize = true; this.lblTitulo.Font = new Font("Segoe UI", 10F, FontStyle.Bold); this.lblTitulo.Location = new Point(12, 9); this.lblTitulo.Text = "Seleccionar cliente";
            this.txtBuscar.Location = new Point(16, 35); this.txtBuscar.Size = new Size(300, 20);
            this.btnBuscar.Location = new Point(322, 33); this.btnBuscar.Size = new Size(75, 23); this.btnBuscar.Text = "Buscar";
            this.btnRefrescar.Location = new Point(403, 33); this.btnRefrescar.Size = new Size(75, 23); this.btnRefrescar.Text = "Refrescar";
            this.dgvClientes.AllowUserToAddRows = false; this.dgvClientes.AllowUserToDeleteRows = false; this.dgvClientes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right; this.dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; this.dgvClientes.Location = new Point(16, 64); this.dgvClientes.Size = new Size(560, 300); this.dgvClientes.MultiSelect = false; this.dgvClientes.ReadOnly = true; this.dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.btnSeleccionar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right; this.btnSeleccionar.Location = new Point(385, 375); this.btnSeleccionar.Size = new Size(90, 28); this.btnSeleccionar.Text = "Seleccionar";
            this.btnCancelar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right; this.btnCancelar.Location = new Point(486, 375); this.btnCancelar.Size = new Size(90, 28); this.btnCancelar.Text = "Cancelar";
            this.ClientSize = new Size(592, 415); this.Controls.AddRange(new Control[] { lblTitulo, txtBuscar, btnBuscar, btnRefrescar, dgvClientes, btnSeleccionar, btnCancelar }); this.StartPosition = FormStartPosition.CenterParent; this.Text = "Seleccionar cliente";
            ((System.ComponentModel.ISupportInitialize)(this.dgvClientes)).EndInit(); this.ResumeLayout(false); this.PerformLayout();
        }
    }
}