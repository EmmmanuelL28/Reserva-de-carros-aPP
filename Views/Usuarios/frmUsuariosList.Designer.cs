using System.Windows.Forms;
using System.Drawing;

namespace ReservaCarrosApp.Views.Usuarios
{
    partial class frmUsuariosList
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitulo;
        private TextBox txtBuscar;
        private ComboBox cmbRol;
        private Label lblRol;
        private Button btnBuscar, btnRefrescar, btnNuevo, btnEditar, btnEliminar;
        private DataGridView dgvUsuarios;
        private Label lblTotal;

        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            this.lblTitulo = new Label(); this.txtBuscar = new TextBox(); this.lblRol = new Label(); this.cmbRol = new ComboBox();
            this.btnBuscar = new Button(); this.btnRefrescar = new Button(); this.dgvUsuarios = new DataGridView();
            this.btnNuevo = new Button(); this.btnEditar = new Button(); this.btnEliminar = new Button(); this.lblTotal = new Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsuarios)).BeginInit(); this.SuspendLayout();
            this.lblTitulo.AutoSize = true; this.lblTitulo.Font = new Font("Segoe UI", 12F, FontStyle.Bold); this.lblTitulo.Location = new Point(12, 9); this.lblTitulo.Text = "Usuarios";
            this.txtBuscar.Location = new Point(16, 40); this.txtBuscar.Size = new Size(220, 20);
            this.lblRol.Location = new Point(245, 42); this.lblRol.AutoSize = true; this.lblRol.Text = "Rol";
            this.cmbRol.DropDownStyle = ComboBoxStyle.DropDownList; this.cmbRol.Items.AddRange(new object[] { "Todos", "Admin", "Cliente" }); this.cmbRol.Location = new Point(275, 39); this.cmbRol.Size = new Size(100, 21);
            this.btnBuscar.Location = new Point(385, 38); this.btnBuscar.Size = new Size(75, 23); this.btnBuscar.Text = "Buscar";
            this.btnRefrescar.Location = new Point(466, 38); this.btnRefrescar.Size = new Size(75, 23); this.btnRefrescar.Text = "Refrescar";
            this.dgvUsuarios.AllowUserToAddRows = false; this.dgvUsuarios.AllowUserToDeleteRows = false; this.dgvUsuarios.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.dgvUsuarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; this.dgvUsuarios.Location = new Point(16, 69); this.dgvUsuarios.Size = new Size(656, 330); this.dgvUsuarios.MultiSelect = false; this.dgvUsuarios.ReadOnly = true; this.dgvUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.btnNuevo.Anchor = AnchorStyles.Bottom | AnchorStyles.Left; this.btnNuevo.Location = new Point(16, 411); this.btnNuevo.Size = new Size(90, 30); this.btnNuevo.Text = "Nuevo";
            this.btnEditar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left; this.btnEditar.Location = new Point(112, 411); this.btnEditar.Size = new Size(90, 30); this.btnEditar.Text = "Editar";
            this.btnEliminar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left; this.btnEliminar.Location = new Point(208, 411); this.btnEliminar.Size = new Size(90, 30); this.btnEliminar.Text = "Eliminar";
            this.lblTotal.Anchor = AnchorStyles.Bottom | AnchorStyles.Left; this.lblTotal.AutoSize = true; this.lblTotal.Location = new Point(315, 421); this.lblTotal.Text = "Total: 0";
            this.ClientSize = new Size(684, 461);
            this.Controls.AddRange(new Control[] { lblTitulo, txtBuscar, lblRol, cmbRol, btnBuscar, btnRefrescar, dgvUsuarios, btnNuevo, btnEditar, btnEliminar, lblTotal });
            this.MinimumSize = new Size(700, 500); this.StartPosition = FormStartPosition.CenterParent; this.Text = "Usuarios";
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsuarios)).EndInit(); this.ResumeLayout(false); this.PerformLayout();
        }
    }
}