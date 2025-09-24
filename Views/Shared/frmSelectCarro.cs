using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ReservaCarrosApp.Services;

namespace ReservaCarrosApp.Views.Shared
{
    public partial class frmSelectCarro : Form
    {
        private readonly CarroService _svc = new CarroService();
        public int SelectedCarroId { get; private set; }
        public string SelectedCarroNombre { get; private set; }

        public frmSelectCarro()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            if (cmbFiltroEstado.Items.Count == 0)
                cmbFiltroEstado.Items.AddRange(new object[] { "Disponibles", "Todos" });
            cmbFiltroEstado.SelectedIndex = 0;

            Cargar();
            btnBuscar.Click += (s, e) => Cargar();
            btnRefrescar.Click += (s, e) => { txtBuscar.Clear(); Cargar(); };
            btnSeleccionar.Click += (s, e) => Seleccionar();
            btnCancelar.Click += (s, e) => DialogResult = DialogResult.Cancel;
            dgvCarros.DoubleClick += (s, e) => Seleccionar();
        }

        private void Cargar()
        {
            var lista = _svc.Buscar(txtBuscar.Text);

            // Filtrado "Disponibles" solo si el modelo tiene propiedad Estado == "Disponible"
            if (cmbFiltroEstado.SelectedItem?.ToString() == "Disponibles")
            {
                lista = lista.Where(c =>
                {
                    var p = c.GetType().GetProperty("Estado");
                    var v = p?.GetValue(c)?.ToString() ?? "";
                    return v.Equals("Disponible", StringComparison.OrdinalIgnoreCase);
                }).ToList();
            }

            dgvCarros.AutoGenerateColumns = true;
            dgvCarros.DataSource = lista;
            if (dgvCarros.Columns["Id"] != null) dgvCarros.Columns["Id"].Visible = false;
        }

        private void Seleccionar()
        {
            if (dgvCarros.CurrentRow == null) return;

            SelectedCarroId = Convert.ToInt32(dgvCarros.CurrentRow.Cells["Id"].Value);

            var carro = dgvCarros.CurrentRow.DataBoundItem;
            var t = carro.GetType();
            var marca = t.GetProperty("Marca")?.GetValue(carro)?.ToString() ?? "";
            var modelo = t.GetProperty("Modelo")?.GetValue(carro)?.ToString() ?? "";
            var placa = t.GetProperty("Placa")?.GetValue(carro)?.ToString(); 

            SelectedCarroNombre = (placa != null && placa.Trim() != "")
                ? $"{marca} {modelo} ({placa})"
                : $"{marca} {modelo}";

            DialogResult = DialogResult.OK;
        }
    }
}
