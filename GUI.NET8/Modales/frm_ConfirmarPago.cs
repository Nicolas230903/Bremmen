using BLL.MercadoPago;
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
    public partial class frm_ConfirmarPago : Form
    {
        public bool PagoConfirmado { get; private set; } = false;

        public frm_ConfirmarPago(string metodo, decimal monto)
        {
            InitializeComponent();
            lblMetodo.Text = $"Método: {metodo}";
            lblMonto.Text = $"Monto esperado: {monto:C}";

            dgvPagos.AutoGenerateColumns = true;
            dgvPagos.AllowUserToAddRows = false;
            dgvPagos.ReadOnly = true;
        }

        private void frm_ConfirmarPago_Load(object sender, EventArgs e)
        {

        }

        private async void btnMercadoPago_Click(object sender, EventArgs e)
        {
            try
            {
                ApiMercadoPago api = new ApiMercadoPago();
                var dt = await api.ObtenerPagosAsync();
                dgvPagos.DataSource = dt;
            }
            catch (Exception ex)
            {

                MessageBox.Show("Error al consultar Mercado Pago: " + ex.Message);
            }

        }

        private async void btnGalicia_Click(object sender, EventArgs e)
        {
            try
            {
                var dt = await BLL.Galicia.ApiGalicia.ObtenerPagosAsync();
                dgvPagos.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al consultar Galicia: " + ex.Message);
            }
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            if (dgvPagos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un pago de la grilla para confirmar.");
                return;
            }

            PagoConfirmado = true;
            this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            PagoConfirmado = false;
            this.Close();
        }
    }
}
