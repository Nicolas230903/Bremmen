using BE.Entidades;
using BLL.Negocio;
using Markbal.Utilidades;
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
    public partial class Frm_Empresa : Form
    {
        BLL_Empresa bllempresa = new BLL_Empresa();
        Empresa empre = new Empresa();
        public Frm_Empresa()
        {
            InitializeComponent();
        }

        private void Frm_Empresa_Load(object sender, EventArgs e)
        {
            CargarCondicionIVA();
            GetEmpresa();
        }

        void GetEmpresa()
        {
            dgvEmpresa.DataSource = null;
            dgvEmpresa.DataSource = bllempresa.GetEmpresa();
        }
        private void CargarCondicionIVA()
        {
            List<OpcionCombo> lista = new List<OpcionCombo>
            {
                new OpcionCombo { Valor = 1, Texto = "Inscripto" },
                new OpcionCombo { Valor = 2, Texto = "Monotributista" },
                new OpcionCombo { Valor = 3, Texto = "Exento" },
                new OpcionCombo { Valor = 4, Texto = "Consumidor Final" }
            };

            cmbIvas.DataSource = lista;
            cmbIvas.DisplayMember = "Texto";
            cmbIvas.ValueMember = "Valor";
        }

        private void cmbIvas_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        void Limpiar()
        {
            txtNombre.Clear();
            txtEmail.Clear();
            txtDireccion.Clear();
            txtCuit.Clear();
            txtIIBB.Clear();
            txtTelefono.Clear();
            txtIIBB.Clear();
            txtEmpresaID.Clear();
            cmbIvas.SelectedIndex = -1;

        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                empre.Nombre = txtNombre.Text;
                empre.Direccion = txtDireccion.Text;
                empre.CUIT = txtCuit.Text;
                empre.Telefono = txtTelefono.Text;
                empre.Email = txtEmail.Text;
                empre.CondicionIva = (int)cmbIvas.SelectedValue;
                empre.IIBB = txtIIBB.Text;
                empre.InicioActividaddes = dtpInicio.Value;
                empre.Empresa_ID = Convert.ToInt32(txtEmpresaID.Text);

                bllempresa.UpdateEmpresa(empre);

                GetEmpresa();

                Limpiar();

            }
            catch (Exception)
            {

                throw;
            }
        }

        private void dgvEmpresa_SelectionChanged(object sender, EventArgs e)
        {
         
        }

        private void Frm_Empresa_Load_1(object sender, EventArgs e)
        {
            CargarCondicionIVA();
            GetEmpresa();
        }

        private void btnModificar_Click_1(object sender, EventArgs e)
        {
            try
            {
                empre.Nombre = txtNombre.Text;
                empre.Direccion = txtDireccion.Text;
                empre.CUIT = txtCuit.Text;
                empre.Telefono = txtTelefono.Text;
                empre.Email = txtEmail.Text;
                empre.CondicionIva = (int)cmbIvas.SelectedValue;
                empre.IIBB = txtIIBB.Text;
                empre.InicioActividaddes = dtpInicio.Value;
                empre.Empresa_ID = Convert.ToInt32(txtEmpresaID.Text);

                bllempresa.UpdateEmpresa(empre);

                GetEmpresa();

                Limpiar();

            }
            catch (Exception)
            {

                throw;
            }
        }

        private void dgvEmpresa_SelectionChanged_1(object sender, EventArgs e)
        {
            if (dgvEmpresa.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvEmpresa.SelectedRows[0];


                txtNombre.Text = row.Cells["Nombre"].Value.ToString();
                txtDireccion.Text = row.Cells["Direccion"].Value.ToString();
                txtTelefono.Text = row.Cells["Telefono"].Value.ToString();
                txtEmail.Text = row.Cells["Email"].Value.ToString();
                txtCuit.Text = row.Cells["CUIT"].Value.ToString();
                txtEmpresaID.Text = row.Cells["Empresa_ID"].Value.ToString();
                txtIIBB.Text = row.Cells["IIBB"].Value.ToString();
                dtpInicio.Value = Convert.ToDateTime(row.Cells["InicioActividades"].Value.ToString());
                cmbIvas.SelectedValue = Convert.ToInt32(row.Cells["CondicionIva"].Value);


            }
        }
    }
}
