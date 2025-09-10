using System.Windows.Forms;
using System.Drawing;

namespace ReservaCarrosApp.Views.Shared
{
    partial class frmSelectCarro
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitulo;
        private ComboBox cmbFiltroEstado;
        private Label lblEstado;
        private TextBox txtBuscar;
        private Button btnBuscar, btnRefrescar, btnSeleccionar, btnCancelar;
        private DataGridView dgvCarros;

        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        private void InitializeComponent()
        {
            this.lblTitulo = new Label(); this.lblEstado = new Label(); this.cmbFiltroEstado = new ComboBox();
            this.txtBuscar = new TextBox(); this.btnBuscar = new Button(); this.btnRefrescar = new Button(); this.dgvCarros = new DataGridView(); this.btnSeleccionar = new Button(); this.btnCancelar = new Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCarros)).BeginInit(); this.SuspendLayout();
            this.lblTitulo.AutoSize = true; this.lblTitulo.Font = new Font("Segoe UI", 10F, FontStyle.Bold); this.lblTitulo.Location = new Point(12, 9); this.lblTitulo.Text = "Seleccionar carro";
            this.lblEstado.Location = new Point(16, 35); this.lblEstado.AutoSize = true; this.lblEstado.Text = "Estado";
            this.cmbFiltroEstado.DropDownStyle = ComboBoxStyle.DropDownList; this.cmbFiltroEstado.Items.AddRange(new object[] { "Disponibles", "Todos" });
            this.cmbFiltroEstado.Location = new Point(65, 32); this.cmbFiltroEstado.Size = new Size(120, 21);
            this.txtBuscar.Location = new Point(200, 32); this.txtBuscar.Size = new Size(200, 20);
            this.btnBuscar.Location = new Point(406, 30); this.btnBuscar.Size = new Size(75, 23); this.btnBuscar.Text = "Buscar";
            this.btnRefrescar.Location = new Point(487, 30); this.btnRefrescar.Size = new Size(75, 23); this.btnRefrescar.Text = "Refrescar";
            this.dgvCarros.AllowUserToAddRows = false; this.dgvCarros.AllowUserToDeleteRows = false; this.dgvCarros.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right; this.dgvCarros.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; this.dgvCarros.Location = new Point(16, 64); this.dgvCarros.Size = new Size(560, 300); this.dgvCarros.MultiSelect = false; this.dgvCarros.ReadOnly = true; this.dgvCarros.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.btnSeleccionar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right; this.btnSeleccionar.Location = new Point(385, 375); this.btnSeleccionar.Size = new Size(90, 28); this.btnSeleccionar.Text = "Seleccionar";
            this.btnCancelar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right; this.btnCancelar.Location = new Point(486, 375); this.btnCancelar.Size = new Size(90, 28); this.btnCancelar.Text = "Cancelar";
            this.ClientSize = new Size(592, 415); this.Controls.AddRange(new Control[] { lblTitulo, lblEstado, cmbFiltroEstado, txtBuscar, btnBuscar, btnRefrescar, dgvCarros, btnSeleccionar, btnCancelar }); this.StartPosition = FormStartPosition.CenterParent; this.Text = "Seleccionar carro";
            ((System.ComponentModel.ISupportInitialize)(this.dgvCarros)).EndInit(); this.ResumeLayout(false); this.PerformLayout();
        }
    }
}