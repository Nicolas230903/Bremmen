using BLL.Contabilidad;
using Service;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Markbal.Modales
{
    public partial class frmArqueoCaja : Form
    {
        public decimal efectivoContado {  get; set; }
        BLL_Caja bllCaja = new BLL_Caja();
        public frmArqueoCaja()
        {
            InitializeComponent();
        }

        private decimal ObtenerSaldoEsperadoEfectivo()
        {
            DataTable dt = bllCaja.GET_Totales(SessionManager.CajaAcutalID);
            if (dt.Rows.Count > 0)
            {
                return Convert.ToDecimal(dt.Rows[0]["TotalEfectivo"]);
            }
            return 0;
        }


        private void btnAceptar_Click(object sender, EventArgs e)
        {
            decimal saldoEsperado = ObtenerSaldoEsperadoEfectivo();

            if (string.IsNullOrWhiteSpace(txtEfectivoContado.Text))
            {
                MessageBox.Show("⚠️ El monto no puede estar vacío.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtEfectivoContado.Text, out decimal efectivoIngresado))
            {
                MessageBox.Show("⚠️ Ingrese un valor numérico válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (efectivoIngresado <= 0)
            {
                MessageBox.Show("⚠️ El monto no puede ser 0 o negativo.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal diferencia = efectivoIngresado - saldoEsperado;

            if (diferencia != 0)
            {
                DialogResult result = MessageBox.Show(
                    $"El sistema esperaba ${saldoEsperado:N2}, pero se ingresó ${efectivoIngresado:N2}.\n" +
                    $"Hay una diferencia de ${Math.Abs(diferencia):N2}.\n\n¿Desea continuar de todos modos?",
                    "Diferencia en arqueo",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.No)
                {
                    return; // ❌ Usuario cancela
                }
            }

            // ✅ Si todo está ok (o el usuario acepta la diferencia)
            efectivoContado = efectivoIngresado;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void frmArqueoCaja_Load(object sender, EventArgs e)
        {
            txtEfectivoContado.Focus();
            this.KeyPreview = true;        // el form escucha primero
            this.ActiveControl = null;
            this.Shown += frmArqueoCaja_Shown;
        }


        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if(keyData == Keys.Enter)
            {
                btnAceptar.PerformClick();
                return true;
            }    

            if(keyData == Keys.Escape)
            {
                btnCancelar.PerformClick();
                return true;
            }

            if(keyData == Keys.Return)
            {
                this.Close();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void frmArqueoCaja_Shown(object sender, EventArgs e)
        {
            this.KeyPreview = true;
            this.ActiveControl = null; // Ningún control con foco
        }
    }
}
