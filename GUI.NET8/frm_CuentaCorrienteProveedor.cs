using BLL.Compras;
using BLL.Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Markbal
{
    public partial class frm_CuentaCorrienteProveedor : Form
    {
        BLL_CuentaCorriente cc = new BLL_CuentaCorriente();
        BLL_Proveedores bllproveedor = new BLL_Proveedores();
        public frm_CuentaCorrienteProveedor()
        {
            InitializeComponent();
        }

        private void frm_CuentaCorrienteProveedor_Load(object sender, EventArgs e)
        {

        }


        DataTable dt;
        void GetProveedores()
        {
            dt = bllproveedor.GetProveedores();
            cmbClientes.DataSource = dt;
            cmbClientes.DisplayMember = "Nombre";
            cmbClientes.ValueMember = "Proveedor_ID";
        }

        void Calcular(DataTable dt)
        {
            decimal totalDebe = 0;
            decimal totalHaber = 0;

            foreach (DataRow row in dt.Rows)
            {
                if (decimal.TryParse(row["Debe"]?.ToString(), out decimal rowDebe))
                {
                    totalDebe += rowDebe;
                }
                if (decimal.TryParse(row["Haber"]?.ToString(), out decimal rowHaber))
                {
                    totalHaber += rowHaber;
                }
            }

            decimal diferencia = totalDebe - totalHaber;

            txtTotalDebe.Text = totalDebe.ToString("N2");
            txtTotalHaber.Text = totalHaber.ToString("N2");
            txtDiferencia.Text = diferencia.ToString("N2");
        }

        private void cmbClientes_SelectedIndexChanged_1(object sender, EventArgs e)
        {

            if (cmbClientes.SelectedItem is DataRowView row)
            {
                txtCliente_ID.Text = row["Proveedor_ID"].ToString();
                txtDNI.Text = row["CUIT"].ToString();
                txtRazonSocial.Text = row["Nombre"].ToString();
                txtCodigoCliente.Text = row["Codigo"].ToString();

                // cargar la cuenta corriente
                lblCCVacio.Text = "";

                int proveedorid;
                if (int.TryParse(txtCliente_ID.Text, out proveedorid))
                {
                    DataTable dt = cc.GetCCProv(proveedorid);
                    dgvCC.DataSource = null;
                    dgvCC.DataSource = dt;

                    Calcular(dt);

                    if (dt.Rows.Count <= 0)
                    {
                        lblCCVacio.Text = "El Proveedor no tiene movimientos registrados en la Cta Corriente por el momento";
                    }
                }
            }
        }

        private void frm_CuentaCorrienteProveedor_Load_1(object sender, EventArgs e)
        {
            GetProveedores();
        }


        private void txtBusquedaCliente_TextChanged(object sender, EventArgs e)
        {
            string filtro = txtBusquedaCliente.Text.Trim().ToLower();

            DataView dv = new DataView(dt);

            if (!string.IsNullOrEmpty(filtro))
            {
                // filtrar por razón social, código, CUIT o DNI
                dv.RowFilter = string.Format(
                    "Nombre LIKE '%{0}%'  OR Codigo LIKE '%{0}%' OR CUIT LIKE '%{0}%' OR Codigo LIKE '%{0}%'",
                    filtro.Replace("'", "''"));
            }

            cmbClientes.DataSource = dv;
            cmbClientes.DisplayMember = "Nombre";
            cmbClientes.ValueMember = "Proveedor_ID";
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {

        }

        private void btnExportarPdf_Click(object sender, EventArgs e)
        {

        }
    }
}
