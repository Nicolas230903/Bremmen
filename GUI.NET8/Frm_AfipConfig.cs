using BE.Afip;
using BLL.AFIP;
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
    public partial class Frm_AfipConfig : Form
    {
        public Frm_AfipConfig()
        {
            InitializeComponent();
        }

        BLL_AfipConfig bll = new BLL_AfipConfig();

        void CargarDatos()
        {
            var af = bll.GetDatos(); // devuelve AfipConfig

            DataTable dt = new DataTable();
            dt.Columns.Add("Id");
            dt.Columns.Add("RutaCertificado");
            dt.Columns.Add("PasswordCertificado");
            dt.Columns.Add("Cuit");
            dt.Columns.Add("PuntoVenta");
            dt.Columns.Add("TaDirectory");
            dt.Columns.Add("EnviaAfip");

            dt.Rows.Add(
                af.ID,
                af.CertificadoPath,
                af.CertificadoPassword,
                af.Cuit,
                af.PuntoVenta,
                af.TaDirectory,
                af.EnviaAfip
            );

            dgvAfip.DataSource = dt;

        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (txtID.Text != null)
            {
                AfipConfig af = new AfipConfig();

                af.ID = Convert.ToInt32(txtID.Text);
                af.CertificadoPath = txtRutaCert.Text;
                af.CertificadoPassword = txtContra.Text;
                af.Cuit = Convert.ToInt64(txtCuit.Text);
                af.PuntoVenta = Convert.ToInt32(txtPtoVta.Text);
                af.TaDirectory = txtTa.Text;
                af.EnviaAfip = chkAfip.Checked;

                bll.Guardar(af);

                MessageBox.Show("Actualizado correctamente");

                CargarDatos();
            }
        }

        private void Frm_AfipConfig_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void btnSeleccionarCertificado_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Certificado PFX (*.pfx)|*.pfx";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                txtRutaCert.Text = ofd.FileName;
            }
        }

        private void btnSeleccionarTA_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog fbd = new FolderBrowserDialog();

            if (fbd.ShowDialog() == DialogResult.OK)
            {
                txtTa.Text = fbd.SelectedPath;
            }
        }


        private void dgvAfip_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvAfip.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvAfip.SelectedRows[0];


                txtRutaCert.Text = row.Cells["RutaCertificado"].Value.ToString();
                txtContra.Text = row.Cells["PasswordCertificado"].Value.ToString();
                txtCuit.Text = row.Cells["Cuit"].Value.ToString();
                txtPtoVta.Text = row.Cells["PuntoVenta"].Value.ToString();
                txtTa.Text = row.Cells["TaDirectory"].Value.ToString();
                txtID.Text = row.Cells["Id"].Value.ToString();
                chkAfip.Checked = Convert.ToBoolean(row.Cells["EnviaAfip"].Value);
            }
        }
    }
}
