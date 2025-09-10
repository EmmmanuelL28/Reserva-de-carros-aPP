using System.Windows.Forms;
using System.Drawing;

namespace ReservaCarrosApp.Views.Pagos
{
    partial class frmPagosList
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitulo;
        private TextBox txtBuscar;
        private Button btnBuscar, btnRefrescar, btnNuevo, btnEditar, btnEliminar;
        private DataGridView dgvPagos;
        private Label lblTotal;

        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            this.lblTitulo = new Label(); this.txtBuscar = new TextBox();
            this.btnBuscar = new Button(); this.btnRefrescar = new Button();
            this.dgvPagos = new DataGridView();
            this.btnNuevo = new Button(); this.btnEditar = new Button(); this.btnEliminar = new Button();
            this.lblTotal = new Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPagos)).BeginInit(); this.SuspendLayout();
            this.lblTitulo.AutoSize = true; this.lblTitulo.Font = new Font("Segoe UI", 12F, FontStyle.Bold); this.lblTitulo.Location = new Point(12, 9); this.lblTitulo.Text = "Pagos";
            this.txtBuscar.Location = new Point(16, 40); this.txtBuscar.Size = new Size(300, 20);
            this.btnBuscar.Location = new Point(322, 38); this.btnBuscar.Size = new Size(75, 23); this.btnBuscar.Text = "Buscar";
            this.btnRefrescar.Location = new Point(403, 38); this.btnRefrescar.Size = new Size(75, 23); this.btnRefrescar.Text = "Refrescar";
            this.dgvPagos.AllowUserToAddRows = false; this.dgvPagos.AllowUserToDeleteRows = false; this.dgvPagos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvPagos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; this.dgvPagos.Location = new Point(16, 69); this.dgvPagos.MultiSelect = false; this.dgvPagos.ReadOnly = true; this.dgvPagos.SelectionMode = DataGridViewSelectionMode.FullRowSelect; this.dgvPagos.Size = new Size(656, 330);
            this.btnNuevo.Anchor = AnchorStyles.Bottom | AnchorStyles.Left; this.btnNuevo.Location = new Point(16, 411); this.btnNuevo.Size = new Size(90, 30); this.btnNuevo.Text = "Nuevo";
            this.btnEditar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left; this.btnEditar.Location = new Point(112, 411); this.btnEditar.Size = new Size(90, 30); this.btnEditar.Text = "Editar";
            this.btnEliminar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left; this.btnEliminar.Location = new Point(208, 411); this.btnEliminar.Size = new Size(90, 30); this.btnEliminar.Text = "Eliminar";
            this.lblTotal.Anchor = AnchorStyles.Bottom | AnchorStyles.Left; this.lblTotal.AutoSize = true; this.lblTotal.Location = new Point(315, 421); this.lblTotal.Text = "Total: 0";
            this.ClientSize = new Size(684, 461);
            this.Controls.AddRange(new Control[] { lblTitulo, txtBuscar, btnBuscar, btnRefrescar, dgvPagos, btnNuevo, btnEditar, btnEliminar, lblTotal });
            this.MinimumSize = new Size(700, 500); this.StartPosition = FormStartPosition.CenterParent; this.Text = "Pagos";
            ((System.ComponentModel.ISupportInitialize)(this.dgvPagos)).EndInit(); this.ResumeLayout(false); this.PerformLayout();
        }
    }
}