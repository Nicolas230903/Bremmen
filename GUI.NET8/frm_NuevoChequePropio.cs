using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BE.Cheques;
using BLL.Negocio;

namespace Markbal
{
    public partial class frm_NuevoChequePropio : Form
    {
        private BLL_Cheques _chequeBLL;
        private string _usuarioActual;

        public frm_NuevoChequePropio(string usuario)
        {
            InitializeComponent();
            _chequeBLL = new BLL_Cheques();
            _usuarioActual = usuario;
        }

        private void frm_NuevoChequePropio_Load(object sender, EventArgs e)
        {
            ConfigurarFormulario();
            CargarCuentasBancarias();
        }

        private void ConfigurarFormulario()
        {
            txtFechaEmision.Value = DateTime.Today;
            txtFechaVencimiento.Value = DateTime.Today.AddDays(30);
            txtImporte.Value = 0;
        }

        private void CargarCuentasBancarias()
        {
            try
            {
                // Implementar carga de cuentas bancarias
                cmbCuentaBancaria.Items.Add("Cuenta 1 - Banco Galicia");
                cmbCuentaBancaria.Items.Add("Cuenta 2 - Banco Macro");
                cmbCuentaBancaria.Items.Add("Cuenta 3 - Banco Santander");
                
                if (cmbCuentaBancaria.Items.Count > 0)
                    cmbCuentaBancaria.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar cuentas bancarias: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidarFormulario())
                    return;

                var chequePropio = new ChequePropio
                {
                    NumeroCheque = txtNumeroCheque.Text.Trim(),
                    Importe = txtImporte.Value,
                    FechaEmision = txtFechaEmision.Value,
                    FechaVencimiento = txtFechaVencimiento.Value,
                    Banco = txtBanco.Text.Trim(),
                    Sucursal = txtSucursal.Text.Trim(),
                    CuentaBancaria = txtCuentaBancaria.Text.Trim(),
                    Titular = txtTitular.Text.Trim(),
                    CUITTitular = txtCUIT.Text.Trim(),
                    Observaciones = txtObservaciones.Text.Trim(),
                    NumeroCuentaEmpresa = txtCuentaBancaria.Text.Trim(),
                    Firmante = txtFirmante.Text.Trim(),
                    CargoFirmante = txtCargoFirmante.Text.Trim(),
                    AutorizadoPor = txtAutorizadoPor.Text.Trim(),
                    MotivoEmision = txtMotivoEmision.Text.Trim()
                };

                // Obtener el ID de la cuenta bancaria seleccionada
                if (cmbCuentaBancaria.SelectedIndex >= 0)
                {
                    chequePropio.CuentaBancariaEmpresa_ID = cmbCuentaBancaria.SelectedIndex + 1;
                }

                int chequeId = _chequeBLL.RegistrarChequePropio(chequePropio, _usuarioActual);
                
                MessageBox.Show($"Cheque propio registrado exitosamente con ID: {chequeId}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar cheque propio: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidarFormulario()
        {
            if (string.IsNullOrWhiteSpace(txtNumeroCheque.Text))
            {
                MessageBox.Show("Debe ingresar el número de cheque", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNumeroCheque.Focus();
                return false;
            }

            if (txtImporte.Value <= 0)
            {
                MessageBox.Show("El importe debe ser mayor a cero", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtImporte.Focus();
                return false;
            }

            if (txtFechaVencimiento.Value < DateTime.Today)
            {
                MessageBox.Show("La fecha de vencimiento no puede ser anterior a hoy", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFechaVencimiento.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtBanco.Text))
            {
                MessageBox.Show("Debe ingresar el banco", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBanco.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTitular.Text))
            {
                MessageBox.Show("Debe ingresar el titular", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitular.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtFirmante.Text))
            {
                MessageBox.Show("Debe ingresar el firmante", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFirmante.Focus();
                return false;
            }

            return true;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void txtNumeroCheque_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir solo números y guiones
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '-')
            {
                e.Handled = true;
            }
        }

        private void txtCUIT_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir solo números y guiones
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '-')
            {
                e.Handled = true;
            }
        }

        private void cmbCuentaBancaria_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Autocompletar datos de la cuenta bancaria seleccionada
            if (cmbCuentaBancaria.SelectedIndex >= 0)
            {
                // Aquí se podrían cargar los datos reales de la cuenta seleccionada
                txtCuentaBancaria.Text = "1234567890123456789012";
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNumeroCheque.Clear();
            txtImporte.Value = 0;
            txtFechaEmision.Value = DateTime.Today;
            txtFechaVencimiento.Value = DateTime.Today.AddDays(30);
            txtBanco.Clear();
            txtSucursal.Clear();
            txtCuentaBancaria.Clear();
            txtTitular.Clear();
            txtCUIT.Clear();
            txtObservaciones.Clear();
            txtFirmante.Clear();
            txtCargoFirmante.Clear();
            txtAutorizadoPor.Clear();
            txtMotivoEmision.Clear();
            
            txtNumeroCheque.Focus();
        }
    }
}
