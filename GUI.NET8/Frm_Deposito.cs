using BE.NET8.Entidades;
using BLL.NET8.Negocio;
using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VACC;
using Control = System.Windows.Forms.Control;

namespace GUI.NET8
{
    public partial class Frm_Deposito : Form,IconfirmarSalida
    {
        BLL_Depositos blldepo = new BLL_Depositos();
        public Frm_Deposito()
        {
            InitializeComponent();

            CargarDatos();
        }

        public void CargarDatos()
        {
            DataTable dt = blldepo.GetDepositos();
            dgvDeposito.DataSource = dt;

        }
        public bool hayCambios = false;
        private void Frm_Deposito_Load(object sender, EventArgs e)
        {
            foreach (Control c in this.Controls)
            {
                if (c is TextBox txt)
                    txt.TextChanged += (s, ev) => hayCambios = true;
            }
            dgvDeposito.DataBindingComplete += dgvDeposito_DataBindingComplete;
            dgvDeposito.Columns[0].Visible = false;

        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            new Depositos
            {
                Nombre = txtNombre.Text,
                ID = int.TryParse(txtId.Text, out int id) ? id : 0,
            };

            blldepo.Guardar(id, txtNombre.Text);

            CargarDatos();

            txtId.Clear();
            txtNombre.Clear();
        }

        private void dgvDeposito_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvDeposito_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDeposito.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvDeposito.SelectedRows[0];

                txtId.Text = row.Cells["Deposito_ID"].Value.ToString();
                txtNombre.Text = row.Cells["Nombre"].Value.ToString();
            }

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            dgvDeposito.ClearSelection();
            txtNombre.Clear();
            txtId.Clear();
        }

        private void dgvDeposito_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvDeposito.ClearSelection();
            dgvDeposito.CurrentCell = null;
        }

        public bool PuedeCerrar()
        {

            if (!hayCambios)
                return true;

            var result = MessageBox.Show(
                "Hay cambios sin guardar. ¿Seguro que desea salir?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            return result == DialogResult.Yes;
        }
    }
}
