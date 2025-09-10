using ReservaCarrosApp.Controllers;
using ReservaCarrosApp.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ReservaCarrosApp.Views.Carros
{
    public partial class frmCarrosList : Form
    {
        
        private readonly CarrosController _controller = new CarrosController();

        public frmCarrosList()
        {
            InitializeComponent();
            ConfigurarGrid(); // << crear columnas aquí (no en el Designer)

            this.Load += frmCarrosList_Load;
            btnBuscar.Click += (s, e) => Refrescar(!Authorization.IsAdmin);
            btnRefrescar.Click += (s, e) => Refrescar(!Authorization.IsAdmin);
            btnNuevo.Click += btnNuevo_Click;
            btnEditar.Click += btnEditar_Click;
            btnEliminar.Click += btnEliminar_Click;
            dgvCarros.CellDoubleClick += (s, e) => { if (Authorization.IsAdmin) btnEditar.PerformClick(); };
        }

        private void ConfigurarGrid()
        {
            dgvCarros.AutoGenerateColumns = false;
            dgvCarros.Columns.Clear();

            dgvCarros.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "colId", HeaderText = "ID", DataPropertyName = "Id", Width = 60, ReadOnly = true });

            dgvCarros.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "colMarca", HeaderText = "Marca", DataPropertyName = "Marca", ReadOnly = true });

            dgvCarros.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "colModelo", HeaderText = "Modelo", DataPropertyName = "Modelo", ReadOnly = true });

            dgvCarros.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "colAnio", HeaderText = "Año", DataPropertyName = "Anio", Width = 80, ReadOnly = true });

            dgvCarros.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "colEstado", HeaderText = "Estado", DataPropertyName = "Estado", Width = 120, ReadOnly = true });
        }

        private void frmCarrosList_Load(object sender, EventArgs e)
        {
            bool admin = Authorization.IsAdmin;
            btnNuevo.Enabled = btnEditar.Enabled = btnEliminar.Enabled = admin;
            Refrescar(!admin);
        }

        private void Refrescar(bool soloDisponibles)
        {
            var data = _controller.Listar(soloDisponibles);
            if (!string.IsNullOrWhiteSpace(txtBuscar.Text))
            {
                var f = txtBuscar.Text.Trim().ToLower();
                data = data.Where(c => ($"{c.Marca} {c.Modelo}").ToLower().Contains(f)).ToList();
            }
            dgvCarros.DataSource = data;
            dgvCarros.ClearSelection();
            lblTotal.Text = $"Total: {data.Count}";
        }

        private Carro Sel => dgvCarros.SelectedRows.Count > 0
            ? dgvCarros.SelectedRows[0].DataBoundItem as Carro : null;

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            using (var d = new frmCarroEdit())
                if (d.ShowDialog(this) == DialogResult.OK)
                { _controller.Crear(d.Resultado); Refrescar(false); }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (Sel == null) { MessageBox.Show("Seleccione un carro."); return; }
            using (var d = new frmCarroEdit(Sel))
                if (d.ShowDialog(this) == DialogResult.OK)
                { _controller.Actualizar(d.Resultado); Refrescar(false); }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (Sel == null) { MessageBox.Show("Seleccione un carro."); return; }
            if (MessageBox.Show("¿Eliminar?", "Confirmar",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            { _controller.Eliminar(Sel.Id); Refrescar(false); }
        }
    }
}
