using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ReservaCarrosApp.Controllers;

namespace ReservaCarrosApp.Views.Reservas
{
    public partial class frmReservasList : Form
    {
        private readonly ReservasController _ctrl = new ReservasController();

        public frmReservasList()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            
            if (cmbEstado.Items.Count == 0)
                cmbEstado.Items.AddRange(new object[] { "Todos", "Pendiente", "Confirmada", "EnCurso", "Finalizada", "Cancelada" });

            cmbEstado.SelectedIndex = 0;
            dtpDesde.Value = DateTime.Today.AddMonths(-1);
            dtpHasta.Value = DateTime.Today.AddMonths(1);

            btnBuscar.Click += (s, e) => Cargar();
            btnRefrescar.Click += (s, e) => { txtBuscarCliente.Clear(); txtBuscarCarro.Clear(); Cargar(); };
            btnNuevo.Click += (s, e) => Nueva();
            btnEditar.Click += (s, e) => Editar();
            btnCancelarReserva.Click += (s, e) => CambiarEstado("Cancelada");

            Cargar();
        }

        private void Cargar()
        {
            var data = _ctrl.Buscar(dtpDesde.Value.Date, dtpHasta.Value.Date, cmbEstado.Text, txtBuscarCliente.Text, txtBuscarCarro.Text);
            dgvReservas.AutoGenerateColumns = true;
            dgvReservas.DataSource = data;
            if (dgvReservas.Columns["Id"] != null) dgvReservas.Columns["Id"].Visible = false;
            if (lblTotal != null) lblTotal.Text = $"Total: {data.Count}";
        }

        private int? SelId() => dgvReservas.CurrentRow == null ? (int?)null : Convert.ToInt32(dgvReservas.CurrentRow.Cells["Id"].Value);

        private void Nueva()
        {
            using (var f = new frmReservaEdit())
            {
                f.CargarModelo(new Models.Reserva { FechaInicio = DateTime.Today, FechaFin = DateTime.Today.AddDays(1) });
                if (f.ShowDialog(this) == DialogResult.OK) Cargar();
            }
        }

        private void Editar()
        {
            var id = SelId(); if (!id.HasValue) return;
            var model = (Models.Reserva)dgvReservas.CurrentRow.DataBoundItem;
            using (var f = new frmReservaEdit())
            {
                f.CargarModelo(model);
                if (f.ShowDialog(this) == DialogResult.OK) Cargar();
            }
        }

        private void CambiarEstado(string estado)
        {
            var id = SelId(); if (!id.HasValue) return;
            if (MessageBox.Show($"¿Cambiar estado a {estado}?", "Reservas", MessageBoxButtons.YesNo) == DialogResult.Yes)
            { _ctrl.CambiarEstado(id.Value, estado); Cargar(); }
        }
    }
}
