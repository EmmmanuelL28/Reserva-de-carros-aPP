using System;
using System.ComponentModel;
using System.Reflection;
using System.Windows.Forms;
using ReservaCarrosApp.Controllers;
using ReservaCarrosApp.Models;

namespace ReservaCarrosApp.Views.Pagos
{
    public partial class frmPagoEdit : Form
    {
        private readonly PagosController _ctrl = new PagosController();

        private int _reservaId;
        private decimal _monto;
        private Pago _pago;

        
        public frmPagoEdit(int reservaId, decimal monto)
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            _reservaId = reservaId;
            _monto = monto;

            this.Load += frmPagoEdit_Load;
            btnPagar.Click += (s, e) => Pagar();
            btnCancelar.Click += (s, e) => this.DialogResult = DialogResult.Cancel;
        }

        
        public frmPagoEdit() : this(0, 0) { }

        private void frmPagoEdit_Load(object sender, EventArgs e)
        {
       
            cmbMetodo.Items.Clear();
            cmbMetodo.Items.AddRange(new object[] { "Efectivo", "Tarjeta", "Transferencia", "PSE", "Nequi", "Daviplata" });
            if (cmbMetodo.SelectedIndex < 0) cmbMetodo.SelectedIndex = 0;

         
            _pago = (_reservaId > 0 ? _ctrl.ObtenerPorReserva(_reservaId) : null)
                    ?? (_reservaId > 0 ? _ctrl.CrearPendiente(_reservaId, _monto) : null);

            Pintar();
        }

        private static T GetProp<T>(object o, string[] names, T fallback = default)
        {
            if (o == null) return fallback;
            var t = o.GetType();
            foreach (var n in names)
            {
                var p = t.GetProperty(n, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                if (p != null && p.CanRead)
                {
                    var v = p.GetValue(o);
                    try
                    {
                        if (v is T ok) return ok;
                        if (v != null) return (T)Convert.ChangeType(v, typeof(T));
                    }
                    catch { }
                }
            }
            return fallback;
        }


        private void Pintar()
        {
            txtReserva.Text = _reservaId > 0 ? _reservaId.ToString() : "-";
            txtMonto.Text = _monto.ToString("0.00");

            var estado = GetProp<string>(_pago, new[] { "Estado", "Status", "EstadoPago" }, "Pendiente");
            txtEstado.Text = estado;

            var pagado = estado.Equals("Pagado", StringComparison.OrdinalIgnoreCase)
                      || estado.Equals("Confirmado", StringComparison.OrdinalIgnoreCase)
                      || estado.Equals("Confirmada", StringComparison.OrdinalIgnoreCase);

            btnPagar.Enabled = !pagado && _pago != null;
            cmbMetodo.Enabled = !pagado;
            txtReferencia.Enabled = !pagado;
        }

        private void Pagar()
        {
            if (_pago == null || _pago.Id <= 0)
            {
                MessageBox.Show("No hay pago para procesar.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtReferencia.Text))
            {
                MessageBox.Show("Ingresa una referencia/comprobante del pago.");
                return;
            }

            _ctrl.Pagar(_pago.Id, cmbMetodo.Text, txtReferencia.Text.Trim());

            // recargar pago y refrescar UI
            _pago = _ctrl.Obtener(_pago.Id);
            Pintar();

            MessageBox.Show("Pago registrado correctamente.");
            this.DialogResult = DialogResult.OK;
        }
    }
}