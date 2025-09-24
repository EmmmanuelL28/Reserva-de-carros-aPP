using System;
using System.Linq;
using System.Windows.Forms;
using ReservaCarrosApp.Controllers;

namespace ReservaCarrosApp.Views.Shared
{
    public partial class frmSelectCliente : Form
    {
        private readonly ClientesController _ctrl = new ClientesController();

        public int SelectedClienteId { get; private set; }
        public string SelectedClienteNombre { get; private set; }

        public frmSelectCliente()
        {
            InitializeComponent();

            
            dgvClientes.ReadOnly = true;
            dgvClientes.MultiSelect = false;
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.AutoGenerateColumns = false;
            dgvClientes.Columns.Clear();

            dgvClientes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colNombre",
                HeaderText = "Nombre",
                DataPropertyName = "Nombre",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            dgvClientes.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colEmail",
                HeaderText = "Email",
                DataPropertyName = "Email",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            
            btnBuscar.Click += (s, e) => Cargar();
            btnRefrescar.Click += (s, e) => { txtBuscar.Clear(); Cargar(); };
            btnSeleccionar.Click += (s, e) => Seleccionar();
            btnCancelar.Click += (s, e) => DialogResult = DialogResult.Cancel;
            dgvClientes.DoubleClick += (s, e) => Seleccionar();

            Cargar();
        }

        private void Cargar()
        {
            var lista = _ctrl.Buscar(txtBuscar.Text);
            dgvClientes.DataSource = lista;
            dgvClientes.ClearSelection();
        }

        private void Seleccionar()
        {
            if (dgvClientes.CurrentRow == null) return;

            var row = dgvClientes.CurrentRow.DataBoundItem;
            var t = row.GetType();
            SelectedClienteId = (int)t.GetProperty("Id").GetValue(row);
            SelectedClienteNombre = (string)t.GetProperty("Nombre").GetValue(row);

            DialogResult = DialogResult.OK;
        }
    }
}