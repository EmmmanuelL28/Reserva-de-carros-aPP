using ReservaCarrosApp.Controllers;
using ReservaCarrosApp.Data;
using ReservaCarrosApp.Models;
using ReservaCarrosApp.Services;
using ReservaCarrosApp.Views.Pagos;
using ReservaCarrosApp.Views.Shared;
using System;
using System.ComponentModel; 
using System.Linq;
using System.Windows.Forms;

namespace ReservaCarrosApp.Views.Reservas
{
    public partial class frmReservaEdit : Form
    {
        private readonly ReservasController _ctrl = new ReservasController();
        private int? _clienteId, _carroId;

       
        public Reserva Model { get; private set; } = new Reserva();

        public frmReservaEdit()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            this.Load += frmReservaEdit_Load;

            btnSelCliente.Click += (s, e) => PickCliente();
            btnSelCarro.Click += (s, e) => PickCarro();

            dtpInicio.ValueChanged += (s, e) => Recalcular();
            dtpFin.ValueChanged += (s, e) => Recalcular();

            btnGuardar.Click += (s, e) => Guardar();
            btnCancelar.Click += (s, e) => DialogResult = DialogResult.Cancel;

            if (cmbEstado.Items.Count == 0)
                cmbEstado.Items.AddRange(new object[] { "Pendiente", "Confirmada", "EnCurso", "Finalizada", "Cancelada" });
            if (cmbEstado.SelectedIndex < 0) cmbEstado.SelectedIndex = 0;

            txtPrecio.ReadOnly = !Authorization.IsAdmin;
        }

        
        private void frmReservaEdit_Load(object sender, EventArgs e)
        {
            bool isAdmin = Authorization.IsAdmin;

            
            btnSelCliente.Enabled = isAdmin;
            cmbEstado.Enabled = isAdmin;
            txtCliente.ReadOnly = true;
            txtPrecio.ReadOnly = !isAdmin;

            if (!isAdmin)
                SetClienteFromCurrentUser();

            if (dtpFin.Value.Date <= dtpInicio.Value.Date)
            {
                dtpInicio.Value = DateTime.Today;
                dtpFin.Value = DateTime.Today.AddDays(1);
            }

            
            if (Authorization.IsAdmin && (Model == null || Model.Id == 0))
            {
                int idx = cmbEstado.FindStringExact("Confirmada");
                if (idx >= 0) cmbEstado.SelectedIndex = idx;
            }
            

            Recalcular();
        }

        
        private void SetClienteFromCurrentUser()
        {
            var u = AppSession.CurrentUser;
            if (u == null) return;

            using (var db = new AppDbContext())
            {
                var cli = db.Clientes.FirstOrDefault(c => c.Email == u.Email);
                if (cli == null)
                {
                    cli = new Cliente { Nombre = string.IsNullOrWhiteSpace(u.Nombre) ? u.Email : u.Nombre, Email = u.Email };
                    db.Clientes.Add(cli);
                    db.SaveChanges();
                }

                _clienteId = cli.Id;
                txtCliente.Text = cli.Nombre;
            }

           
            int i = cmbEstado.FindStringExact("Pendiente");
            if (i >= 0) cmbEstado.SelectedIndex = i;
        }

        
        public void CargarModelo(Reserva r)
        {
            Model = r ?? new Reserva();
            _clienteId = Model.ClienteId == 0 ? (int?)null : Model.ClienteId;
            _carroId = Model.CarroId == 0 ? (int?)null : Model.CarroId;

            if (_clienteId.HasValue)
                txtCliente.Text = Model.Cliente?.Nombre ?? $"Cliente #{_clienteId}";

            if (_carroId.HasValue)
            {
                var c = Model.Carro;
                var placa = c?.GetType().GetProperty("Placa")?.GetValue(c)?.ToString();
                txtCarro.Text = c != null
                    ? (!string.IsNullOrWhiteSpace(placa) ? $"{c.Marca} {c.Modelo} ({placa})" : $"{c.Marca} {c.Modelo}")
                    : $"Carro #{_carroId}";
            }

            dtpInicio.Value = Model.FechaInicio == default ? DateTime.Today : Model.FechaInicio;
            dtpFin.Value = Model.FechaFin == default ? DateTime.Today.AddDays(1) : Model.FechaFin;

            var estadoActual = typeof(Reserva).GetProperty("Estado")?.GetValue(Model)?.ToString();
            if (!string.IsNullOrEmpty(estadoActual) && cmbEstado.Items.Contains(estadoActual))
                cmbEstado.SelectedItem = estadoActual;

            txtPrecio.Text = GetPrecioTotal(Model).ToString("0.00");
            Recalcular();
        }

      
        private void PickCliente()
        {
            using (var dlg = new frmSelectCliente())
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    _clienteId = dlg.SelectedClienteId;
                    txtCliente.Text = dlg.SelectedClienteNombre;
                }
            }
        }

        private void PickCarro()
        {
            using (var dlg = new frmSelectCarro())
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    _carroId = dlg.SelectedCarroId;
                    txtCarro.Text = dlg.SelectedCarroNombre;
                    Recalcular();
                }
            }
        }

        /// Usado desde frmCarrosList (doble clic cliente).
        public void PreseleccionarCarro(int carroId, string nombreVisible)
        {
            _carroId = carroId;
            txtCarro.Text = nombreVisible;
            dtpInicio.Value = DateTime.Today;
            dtpFin.Value = DateTime.Today.AddDays(1);
            Recalcular();
        }

       
        private void Recalcular()
        {
            if (!_carroId.HasValue) return;
            try
            {
                var total = _ctrl.CalcularPrecio(_carroId.Value, dtpInicio.Value.Date, dtpFin.Value.Date);
                txtPrecio.Text = total.ToString("0.00");
            }
            catch
            {
               
            }
        }

     
        private void Guardar()
        {
            if (!_clienteId.HasValue) { MessageBox.Show("Seleccione un cliente."); return; }
            if (!_carroId.HasValue) { MessageBox.Show("Seleccione un carro."); return; }

            var ini = dtpInicio.Value.Date;
            var fin = dtpFin.Value.Date;
            if (fin <= ini) { MessageBox.Show("Rango de fechas inválido."); return; }

            if (!_ctrl.CarroDisponible(_carroId.Value, ini, fin, Model.Id == 0 ? (int?)null : Model.Id))
            {
                var dbg = new ReservasService().DebugDisponibilidad(_carroId.Value, ini, fin);
                MessageBox.Show(dbg);

                MessageBox.Show("El carro no está disponible en ese rango.");
                return;
            }

            Model.ClienteId = _clienteId.Value;
            Model.CarroId = _carroId.Value;
            Model.FechaInicio = ini;
            Model.FechaFin = fin;

           
            string estadoText = Authorization.IsAdmin
                ? (cmbEstado.SelectedItem?.ToString() ?? "Pendiente")
                : "Pendiente";

            var pEstado = typeof(Reserva).GetProperty("Estado");
            if (pEstado != null)
            {
                if (pEstado.PropertyType == typeof(string))
                    pEstado.SetValue(Model, estadoText);
                else
                {
                    try { pEstado.SetValue(Model, Enum.Parse(pEstado.PropertyType, estadoText, true)); } catch { }
                }
            }

            
            if (decimal.TryParse(txtPrecio.Text, out var precioCalc))
                SetPrecioTotal(Model, precioCalc);

            try
            {
                // Guarda (crea/actualiza) y obtén el Id definitivo
                Model.Id = _ctrl.Guardar(Model);

                // Monto a pagar para el diálogo de pago
                decimal monto = 0m;
                decimal.TryParse(txtPrecio.Text, out monto);

               
                var preguntar = !Authorization.IsAdmin;
                if (preguntar)
                {
                    var r = MessageBox.Show(
                        "La reserva quedó Pendiente. ¿Deseas registrar el pago ahora?",
                        "Pago",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (r == DialogResult.Yes)
                    {
                        using (var pfrm = new frmPagoEdit(Model.Id, monto))
                        {
                            pfrm.ShowDialog(this);
                        }
                    }
                }

                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Reserva", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

      
        private static decimal GetPrecioTotal(Reserva r)
        {
            var t = r.GetType();
            foreach (var name in new[] { "PrecioTotal", "Precio", "Total", "Importe" })
            {
                var p = t.GetProperty(name);
                if (p != null && p.PropertyType == typeof(decimal))
                {
                    var val = (decimal?)p.GetValue(r);
                    if (val.HasValue) return val.Value;
                }
            }
            return 0m;
        }

        private static void SetPrecioTotal(Reserva r, decimal valor)
        {
            var t = r.GetType();
            foreach (var name in new[] { "PrecioTotal", "Precio", "Total", "Importe" })
            {
                var p = t.GetProperty(name);
                if (p != null && p.PropertyType == typeof(decimal))
                {
                    p.SetValue(r, valor);
                    return;
                }
            }
           
        }
    }
}