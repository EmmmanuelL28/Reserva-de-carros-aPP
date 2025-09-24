using ReservaCarrosApp.Controllers;
using ReservaCarrosApp.Models;
using ReservaCarrosApp.Views.Reservas;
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

            ConfigurarGrid();                
            this.Load += frmCarrosList_Load;

            
            btnBuscar.Click += (s, e) => Refrescar(!Authorization.IsAdmin);
            btnRefrescar.Click += (s, e) => { txtBuscar.Clear(); Refrescar(!Authorization.IsAdmin); };

            
            btnNuevo.Click += btnNuevo_Click;
            btnEditar.Click += btnEditar_Click;
            btnEliminar.Click += btnEliminar_Click;

            
            dgvCarros.CellDoubleClick += dgvCarros_CellDoubleClick;
        }

        private void ConfigurarGrid()
        {
            
            dgvCarros.ReadOnly = true;
            dgvCarros.MultiSelect = false;
            dgvCarros.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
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

            var filtro = txtBuscar.Text?.Trim();
            if (!string.IsNullOrWhiteSpace(filtro))
            {
                var f = filtro.ToLowerInvariant();
                data = data.Where(c => ($"{c.Marca} {c.Modelo}").ToLowerInvariant().Contains(f)).ToList();
            }

            dgvCarros.DataSource = data;
            dgvCarros.ClearSelection();
            lblTotal.Text = $"Total: {data.Count}";
        }

        private Carro Sel =>
            dgvCarros.SelectedRows.Count > 0
            ? dgvCarros.SelectedRows[0].DataBoundItem as Carro
            : null;

        
        private void btnNuevo_Click(object sender, EventArgs e)
        {
            using (var d = new frmCarroEdit())
            {
                if (d.ShowDialog(this) == DialogResult.OK)
                {
                    _controller.Crear(d.Resultado);
                    Refrescar(false);
                }
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (Sel == null) { MessageBox.Show("Seleccione un carro."); return; }

            using (var d = new frmCarroEdit(Sel))
            {
                if (d.ShowDialog(this) == DialogResult.OK)
                {
                    _controller.Actualizar(d.Resultado);
                    Refrescar(false);
                }
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (Sel == null) { MessageBox.Show("Seleccione un carro."); return; }

            if (MessageBox.Show("¿Eliminar este carro?", "Confirmar",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _controller.Eliminar(Sel.Id);
                Refrescar(false);
            }
        }

        // ---------- Doble clic: Admin edita / Cliente reserva ----------
        private void dgvCarros_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (Sel == null) return;

            if (Authorization.IsAdmin)
            {

                btnEditar.PerformClick();
                return;
            }

            // Cliente: abrir reserva con el carro preseleccionado
            try
            {
                int carroId = Sel.Id;

                
                string marca = Sel.Marca ?? "";
                string modelo = Sel.Modelo ?? "";
                string placa = null;

               
                var pPlaca = Sel.GetType().GetProperty("Placa");
                if (pPlaca != null)
                    placa = pPlaca.GetValue(Sel)?.ToString();

                string nombreVisible = !string.IsNullOrWhiteSpace(placa)
                    ? $"{marca} {modelo} ({placa})"
                    : $"{marca} {modelo}";

                using (var f = new frmReservaEdit())
                {
                    f.PreseleccionarCarro(carroId, nombreVisible); // método público del editor
                    f.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Reservar carro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
