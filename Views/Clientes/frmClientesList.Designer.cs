using System.Windows.Forms;
using System.Drawing;

namespace ReservaCarrosApp.Views.Clientes
{
    partial class frmClientesList
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitulo;
        private TextBox txtBuscar;
        private Button btnBuscar;
        private Button btnRefrescar;
        private DataGridView dgvClientes;
        private Button btnNuevo;
        private Button btnEditar;
        private Button btnEliminar;
        private Label lblTotal;

        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            this.lblTitulo = new Label();
            this.txtBuscar = new TextBox();
            this.btnBuscar = new Button();
            this.btnRefrescar = new Button();
            this.dgvClientes = new DataGridView();
            this.btnNuevo = new Button();
            this.btnEditar = new Button();
            this.btnEliminar = new Button();
            this.lblTotal = new Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClientes)).BeginInit();
            this.SuspendLayout();
            // lblTitulo
            this.lblTitulo.AutoSize = true; this.lblTitulo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblTitulo.Location = new Point(12, 9); this.lblTitulo.Text = "Clientes";
            // txtBuscar
            this.txtBuscar.Location = new Point(16, 40); this.txtBuscar.Size = new Size(300, 20);
            // btnBuscar
            this.btnBuscar.Location = new Point(322, 38); this.btnBuscar.Size = new Size(75, 23); this.btnBuscar.Text = "Buscar";
            // btnRefrescar
            this.btnRefrescar.Location = new Point(403, 38); this.btnRefrescar.Size = new Size(75, 23); this.btnRefrescar.Text = "Refrescar";
            // dgvClientes
            this.dgvClientes.AllowUserToAddRows = false; this.dgvClientes.AllowUserToDeleteRows = false;
            this.dgvClientes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvClientes.Location = new Point(16, 69); this.dgvClientes.MultiSelect = false;
            this.dgvClientes.ReadOnly = true; this.dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvClientes.Size = new Size(656, 330);
            // btnNuevo
            this.btnNuevo.Anchor = AnchorStyles.Bottom | AnchorStyles.Left; this.btnNuevo.Location = new Point(16, 411); this.btnNuevo.Size = new Size(90, 30); this.btnNuevo.Text = "Nuevo";
            // btnEditar
            this.btnEditar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left; this.btnEditar.Location = new Point(112, 411); this.btnEditar.Size = new Size(90, 30); this.btnEditar.Text = "Editar";
            // btnEliminar
            this.btnEliminar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left; this.btnEliminar.Location = new Point(208, 411); this.btnEliminar.Size = new Size(90, 30); this.btnEliminar.Text = "Eliminar";
            // lblTotal
            this.lblTotal.Anchor = AnchorStyles.Bottom | AnchorStyles.Left; this.lblTotal.AutoSize = true; this.lblTotal.Location = new Point(315, 421); this.lblTotal.Text = "Total: 0";
            // frmClientesList
            this.AutoScaleDimensions = new SizeF(6F, 13F); this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(684, 461);
            this.Controls.Add(this.lblTotal); this.Controls.Add(this.btnEliminar); this.Controls.Add(this.btnEditar); this.Controls.Add(this.btnNuevo);
            this.Controls.Add(this.dgvClientes); this.Controls.Add(this.btnRefrescar); this.Controls.Add(this.btnBuscar); this.Controls.Add(this.txtBuscar); this.Controls.Add(this.lblTitulo);
            this.MinimumSize = new Size(700, 500); this.StartPosition = FormStartPosition.CenterParent; this.Text = "Clientes";
            ((System.ComponentModel.ISupportInitialize)(this.dgvClientes)).EndInit();
            this.ResumeLayout(false); this.PerformLayout();
        }
    }
}