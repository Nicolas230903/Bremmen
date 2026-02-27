using BE.WhatsApp;
using BLL;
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

namespace Markbal
{
    public partial class Frm_Whatsapp : Form
    {
        BLL_WhatsApp bll = new BLL_WhatsApp();
        public Frm_Whatsapp()
        {
            InitializeComponent();
            CargarDatos();
        }

        void CargarDatos()
        {
            DataTable Dt = bll.GetDatos();
            dgvWSP.DataSource = Dt;
        }


        private void Frm_Whatsapp_Load(object sender, EventArgs e)
        {

        }


        private void btnModificar_Click(object sender, EventArgs e)
        {
            WhatsappConfig wp = new WhatsappConfig();
            wp.Id = Convert.ToInt32(txtID.Text);
            wp.PhoneID = txtPhoneID.Text;
            wp.accessToken = txtToken.Text;
            wp.BusinessId = txtBusinnesId.Text;

            bll.UpdateDatos(wp);

            MessageBox.Show("Datos actualizados");
            CargarDatos();
        }

        private void dgvWSP_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvWSP.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvWSP.SelectedRows[0];


                txtToken.Text = row.Cells["AccessToken"].Value.ToString();
                txtPhoneID.Text = row.Cells["PhoneNumberId"].Value.ToString();
                txtBusinnesId.Text = row.Cells["BusinessId"].Value.ToString();
                txtID.Text = row.Cells["Id"].Value.ToString();
            }
        }
    }
}
