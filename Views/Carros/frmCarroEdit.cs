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
    public partial class frmCarroEdit : Form
    {
        public Carro Resultado { get; private set; }

        public frmCarroEdit(Carro editar = null)
        {
            InitializeComponent();

            // Items del combo
            cmbEstado.Items.AddRange(new object[] { "Disponible", "Reservado", "Mantenimiento" });

            // Enganche de eventos (evita Designer)
            btnGuardar.Click += btnGuardar_Click;
            btnCancelar.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

            // Accept/Cancel
            this.AcceptButton = btnGuardar;
            this.CancelButton = btnCancelar;

            // Si viene un carro para editar, cargamos datos
            if (editar != null)
            {
                txtMarca.Text = editar.Marca;
                txtModelo.Text = editar.Modelo;
                nudAnio.Value = editar.Anio < nudAnio.Minimum ? nudAnio.Minimum :
                                editar.Anio > nudAnio.Maximum ? nudAnio.Maximum : editar.Anio;
                cmbEstado.Text = editar.Estado;
                Resultado = editar;
                this.Text = "Editar carro";
            }
            else
            {
                this.Text = "Nuevo carro";
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMarca.Text) ||
                string.IsNullOrWhiteSpace(txtModelo.Text) ||
                string.IsNullOrWhiteSpace(cmbEstado.Text))
            {
                MessageBox.Show("Complete todos los campos.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var c = Resultado ?? new Carro();
            c.Marca = txtMarca.Text.Trim();
            c.Modelo = txtModelo.Text.Trim();
            c.Anio = (int)nudAnio.Value;
            c.Estado = cmbEstado.Text;

            Resultado = c;
            this.DialogResult = DialogResult.OK;
        }
    }
}
