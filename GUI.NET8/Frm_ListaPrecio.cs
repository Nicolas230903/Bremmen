using BE.Entidades;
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
    public partial class Frm_ListaPrecio : Form
    {
       
        BLL_ListasPrecioProveedores blllistas = new BLL_ListasPrecioProveedores();
        ListasPreciosProveedores ls = new ListasPreciosProveedores();
        public Frm_ListaPrecio()
        {
            InitializeComponent();
            CargarListas();
            
        }

        void CargarListas()
        {
            DataTable dt = blllistas.GetListas();
            dgvLstPrec.DataSource = dt;
        }
     

        void limpiar()
        {
            txtID.Clear();
            txtNomnre.Clear();
            txtDescripcion.Clear();
        }
        private void Frm_ListaPrecio_Load(object sender, EventArgs e)
        {

        }

        private void dgvLstPrec_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvLstPrec_SelectionChanged_1(object sender, EventArgs e)
        {
            if (dgvLstPrec.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvLstPrec.SelectedRows[0];


                txtNomnre.Text = row.Cells["Nombre"].Value.ToString();
                txtDescripcion.Text = row.Cells["Descuento"].Value.ToString();
                txtID.Text = Convert.ToInt32(row.Cells["ListaCosto_ID"].Value).ToString();
                txtActivo.Text = row.Cells["Activa"].Value.ToString();
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            
        
            ls.Nombre = txtNomnre.Text;
            ls.Descuento = Convert.ToDecimal(txtDescripcion.Text);

           blllistas.InsertListas(ls);
           
            MessageBox.Show("Datos Cargados correctamente");
            limpiar();
            

            CargarListas();
        }

        private void btnModificar_Click_1(object sender, EventArgs e)
        {


            ls.ListaCosto_ID = Convert.ToInt32(txtID.Text);
            ls.Nombre = txtNomnre.Text;
            ls.Descuento = Convert.ToDecimal(txtDescripcion.Text);

            blllistas.UpdateListas(ls);

            MessageBox.Show("Datos Modificados correctamente");
            limpiar();

            CargarListas();
        }

        private void btnEliminar_Click_1(object sender, EventArgs e)
        {
            int result;
            if (txtID.Text != "")
            {
                int id = Convert.ToInt32(txtID.Text);
                if (txtActivo.Text == "True")
                {

                    int estado = 0;

                    result = blllistas.DESACACT_Lista(id, estado);

                    if (result > 0)
                    {
                        MessageBox.Show("Lista desactivada correctamente");
                    }

                }
                else
                {
                    int estado = 1;

                    result = blllistas.DESACACT_Lista(id, estado);

                    if (result > 0)
                    {
                        MessageBox.Show("Lista Activa Nuevamente");
                    }
                }
            }

            limpiar();
            CargarListas();
        }
    }
}
