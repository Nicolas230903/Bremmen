using BE.MercadoPago;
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

namespace Markbal
{
    public partial class Frm_MercadoPagoConf : Form
    {
        BLL_MercadoPago bll = new BLL_MercadoPago();
        public Frm_MercadoPagoConf()
        {
            InitializeComponent();
            cargarDatos();
        }

        void cargarDatos()
        {
            DataTable dataTable = bll.GetDatos();
            dgvMP.DataSource = dataTable;
        }

        private void Frm_MercadoPagoConf_Load(object sender, EventArgs e)
        {

        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAccesstoken.Text) || string.IsNullOrWhiteSpace(txtPublickey.Text))
            {
                MessageBox.Show("Completa los datos");
                return;
            }

            Mpconfig mp = new Mpconfig();

            mp.ID = int.TryParse(txtID.Text, out int id) ? id : 0;
            mp.AccessToken = txtAccesstoken.Text;
            mp.PublicKey = txtPublickey.Text;
            mp.integrado = true;
            mp.DeviceID = txtDeviceId.Text;

            bll.Guardar(mp);

            cargarDatos();
        }
        private void dgvMP_SelectionChanged_1(object sender, EventArgs e)
        {
            if (dgvMP.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvMP.SelectedRows[0];


                txtAccesstoken.Text = row.Cells["AccessToken"].Value.ToString();
                txtPublickey.Text = row.Cells["PublicKey"].Value.ToString();
                txtID.Text = row.Cells["Id"].Value.ToString();
            }
        }
    }
}
