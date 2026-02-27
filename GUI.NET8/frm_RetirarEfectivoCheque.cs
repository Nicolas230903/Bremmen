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
    public partial class frm_RetirarEfectivoCheque : Form
    {
        private ChequeBLL _chequeBLL;
        private Cheque _cheque;
        private string _usuarioActual;

        public frm_RetirarEfectivoCheque(Cheque cheque, string usuario)
        {
            InitializeComponent();
            _chequeBLL = new ChequeBLL();
            _cheque = cheque;
            _usuarioActual = usuario;
        }

        private void frm_RetirarEfectivoCheque_Load(object sender, EventArgs e)
        {
            CargarDatosCheque();
        }

        private void CargarDatosCheque()
        {
            lblNumeroCheque.Text = _cheque.NumeroCheque;
            lblImporteTotal.Text = _cheque.Importe.ToString("C2");
            lblBanco.Text = _cheque.Banco;
            lblTitular.Text = _cheque.Titular;
            lblVencimiento.Text = _cheque.FechaVencimiento.ToShortDateString();
            
            txtMontoRetiro.Maximum = _cheque.Importe;
            txtMontoRetiro.Value = _cheque.Importe;
        }

        private void btnRetirar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidarFormulario())
                    return;

                decimal montoRetiro = txtMontoRetiro.Value;
                
                // Confirmación si es retiro parcial
                if (montoRetiro < _cheque.Importe)
                {
                    var resultado = MessageBox.Show(
                        $"Está por retirar ${montoRetiro:N2} de un total de ${_cheque.Importe:N2}. El cheque quedará con un saldo de ${(_cheque.Importe - montoRetiro):N2}. ¿Desea continuar?",
                        "Confirmar Retiro Parcial",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);
                    
                    if (resultado != DialogResult.Yes)
                        return;
                }

                bool exito = _chequeBLL.RetirarEfectivoDeCheque(_cheque.Cheque_ID, montoRetiro, _usuarioActual);
                
                if (exito)
                {
                    string mensaje = montoRetiro == _cheque.Importe 
                        ? "Cheque retirado completamente de cartera" 
                        : $"Retiro parcial de ${montoRetiro:N2} realizado exitosamente";
                    
                    MessageBox.Show(mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("No se pudo realizar el retiro del cheque", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al retirar efectivo del cheque: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidarFormulario()
        {
            if (txtMontoRetiro.Value <= 0)
            {
                MessageBox.Show("El monto a retirar debe ser mayor a cero", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMontoRetiro.Focus();
                return false;
            }

            if (txtMontoRetiro.Value > _cheque.Importe)
            {
                MessageBox.Show("El monto a retirar no puede ser mayor al importe del cheque", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMontoRetiro.Focus();
                return false;
            }

            return true;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void txtMontoRetiro_ValueChanged(object sender, EventArgs e)
        {
            decimal saldoRestante = _cheque.Importe - txtMontoRetiro.Value;
            lblSaldoRestante.Text = saldoRestante.ToString("C2");
            
            // Cambiar color según el tipo de retiro
            if (txtMontoRetiro.Value == _cheque.Importe)
            {
                lblTipoRetiro.Text = "Retiro Total";
                lblTipoRetiro.ForeColor = Color.DarkGreen;
            }
            else
            {
                lblTipoRetiro.Text = "Retiro Parcial";
                lblTipoRetiro.ForeColor = Color.DarkOrange;
            }
        }

        private void btnRetiroTotal_Click(object sender, EventArgs e)
        {
            txtMontoRetiro.Value = _cheque.Importe;
        }

        private void btnMitad_Click(object sender, EventArgs e)
        {
            txtMontoRetiro.Value = _cheque.Importe / 2;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtObservaciones.Clear();
            txtObservaciones.Focus();
        }
    }
}
