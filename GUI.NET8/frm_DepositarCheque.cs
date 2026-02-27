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
using BLL.Cheques;

namespace Markbal
{
    public partial class frm_DepositarCheque : Form
    {
        private ChequeBLL _chequeBLL;
        private Cheque _cheque;
        private string _usuarioActual;

        public frm_DepositarCheque(Cheque cheque, string usuario)
        {
            InitializeComponent();
            _chequeBLL = new ChequeBLL();
            _cheque = cheque;
            _usuarioActual = usuario;
        }

        private void frm_DepositarCheque_Load(object sender, EventArgs e)
        {
            CargarDatosCheque();
            CargarBancos();
        }

        private void CargarDatosCheque()
        {
            lblNumeroCheque.Text = _cheque.NumeroCheque;
            lblImporte.Text = _cheque.Importe.ToString("C2");
            lblBanco.Text = _cheque.Banco;
            lblTitular.Text = _cheque.Titular;
            lblVencimiento.Text = _cheque.FechaVencimiento.ToShortDateString();
        }

        private void CargarBancos()
        {
            try
            {
                cmbBancoDestino.Items.Add("Banco Galicia");
                cmbBancoDestino.Items.Add("Banco Macro");
                cmbBancoDestino.Items.Add("Banco Santander");
                cmbBancoDestino.Items.Add("Banco Nación");
                cmbBancoDestino.Items.Add("Banco Provincia");
                cmbBancoDestino.Items.Add("Banco Ciudad");
                cmbBancoDestino.Items.Add("Banco ICBC");
                cmbBancoDestino.Items.Add("Banco HSBC");
                
                if (cmbBancoDestino.Items.Count > 0)
                    cmbBancoDestino.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar bancos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDepositar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidarFormulario())
                    return;

                string bancoDestino = cmbBancoDestino.SelectedItem.ToString();
                string cuentaDestino = txtCuentaDestino.Text.Trim();
                string numeroDeposito = txtNumeroDeposito.Text.Trim();

                bool resultado = _chequeBLL.DepositarCheque(_cheque.Cheque_ID, bancoDestino, cuentaDestino, numeroDeposito, _usuarioActual);
                
                if (resultado)
                {
                    MessageBox.Show("Cheque depositado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("No se pudo depositar el cheque", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al depositar cheque: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidarFormulario()
        {
            if (cmbBancoDestino.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar un banco destino", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbBancoDestino.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtCuentaDestino.Text))
            {
                MessageBox.Show("Debe ingresar la cuenta destino", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCuentaDestino.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtNumeroDeposito.Text))
            {
                MessageBox.Show("Debe ingresar el número de depósito", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNumeroDeposito.Focus();
                return false;
            }

            return true;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void cmbBancoDestino_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Autocompletar datos según el banco seleccionado
            if (cmbBancoDestino.SelectedIndex >= 0)
            {
                // Aquí se podrían cargar las cuentas predefinidas para cada banco
                txtCuentaDestino.Text = "";
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtCuentaDestino.Clear();
            txtNumeroDeposito.Clear();
            txtObservaciones.Clear();
            
            txtCuentaDestino.Focus();
        }
    }
}
