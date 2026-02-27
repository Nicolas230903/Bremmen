using BLL.Compras;
using Markbal.Utilidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;


namespace Markbal
{
    public partial class Frm_DetalleCompras : Form
    {
        private BindingSource bindingSource = new BindingSource();
        BLL_Compras bllcompras = new BLL_Compras();
        private string _tipo;
        public Frm_DetalleCompras()
        {
            InitializeComponent();
     
        }

        private void AplicarFiltroGlobal()
        {
            string textoBusqueda = txtNroComp.Text.Trim();

            if (bindingSource.DataSource is DataTable dt)
            {
                if (string.IsNullOrWhiteSpace(textoBusqueda))
                {
                    bindingSource.RemoveFilter();
                    return;
                }

                List<string> condiciones = new List<string>();

                foreach (DataColumn col in dt.Columns)
                {
                    if (col.DataType == typeof(string))
                    {
                        condiciones.Add($"[{col.ColumnName}] LIKE '%{textoBusqueda}%'");
                    }
                    else if (col.DataType == typeof(int) || col.DataType == typeof(decimal) || col.DataType == typeof(double))
                    {
                        if (decimal.TryParse(textoBusqueda, out decimal numericValue))
                        {
                            condiciones.Add($"[{col.ColumnName}] = {numericValue}");
                        }
                    }
                    else if (col.DataType == typeof(DateTime))
                    {
                        // 🔹 Convertimos fecha a string para poder buscar con LIKE
                        condiciones.Add($"CONVERT([{col.ColumnName}], System.String) LIKE '%{textoBusqueda}%'");
                    }
                }

                bindingSource.Filter = condiciones.Count > 0
                    ? string.Join(" OR ", condiciones)
                    : "";
            }
        }

        DataTable dt;

        private void limpiar()
        {
      
            txtCUIT.Clear();
            txtRazonSocial.Clear();
            txtMontoTotal.Clear();
            txtFormaPago.Clear();
            txtPago.Clear();
            txtFechaRegistro.Clear();
        }
        private void dgvComprobantes_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        //private void Frm_DetalleCompras_Load(object sender, EventArgs e)
        //{
        //    DataTable dv = per.GetCompras();
        //    dgvComprobantes.DataSource = null;
        //    dgvComprobantes.DataSource = dv;

        //    bindingSource.DataSource = dv;  // Enlazar el BindingSource al DataTable
        //    dgvComprobantes.DataSource = bindingSource; // Enlazar el DataGridView al BindingSource

        //    foreach (DataGridViewColumn columna in dgvComprobantes.Columns)
        //    {
        //        if (columna.Visible)
        //        {
        //            cmbBuscar.Items.Add(new OpcionCombo { Valor = columna.Name, Texto = columna.HeaderText });
        //        }
        //    }
        //    cmbBuscar.DisplayMember = "Texto";
        //    cmbBuscar.ValueMember = "Valor";
        //    if (cmbBuscar.Items.Count > 0)
        //    {
        //        cmbBuscar.SelectedIndex = 0;
        //    }
        //}

      

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            bindingSource.RemoveFilter(); // Elimina el filtro aplicado
            txtNroComp.Clear(); // Limpia el cuadro de texto de búsqueda
        }

        private void dgvComprobantes_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvComprobantes.SelectedRows.Count > 0)
            {
                DataGridViewRow SelectedRow = dgvComprobantes.SelectedRows[0];

                string numero = SelectedRow.Cells["Id_Compra"].Value.ToString();
                string total = SelectedRow.Cells["Total"].Value.ToString();
                string fecha = SelectedRow.Cells["FechaRegistro"].Value.ToString();

            

                txtCompraID.Text = numero;
                txtMontoTotal.Text = total;
                txtFechaRegistro.Text = fecha;
                
            }
        }

        private void cmbBuscar_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtNroComp_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblRazonSocial_Click(object sender, EventArgs e)
        {

        }

        private void Frm_DetalleCompras_Load(object sender, EventArgs e)
        {
         
            dt = bllcompras.GetCompras();

            bindingSource.DataSource = dt;
            dgvComprobantes.DataSource = null;
            dgvComprobantes.DataSource = dt;

            dgvComprobantes.ClearSelection();
        }

        private void txtNroComp_TextChanged_1(object sender, EventArgs e)
        {
            AplicarFiltroGlobal();
        }

        private void dgvComprobantes_SelectionChanged_1(object sender, EventArgs e)
        {
            if (dgvComprobantes.SelectedRows.Count > 0)
            {
                DataGridViewRow SelectedRow = dgvComprobantes.SelectedRows[0];

      

                    txtCompraID.Text = SelectedRow.Cells["Compra_ID"].Value.ToString();
                    txtComprobante.Text = SelectedRow.Cells["NroComprobante"].Value.ToString();
                    txtFechaRegistro.Text = SelectedRow.Cells["Fecha"].Value.ToString();
                    txtRazonSocial.Text = SelectedRow.Cells["Nombre"].Value.ToString();
                    txtCUIT.Text = SelectedRow.Cells["CUIT"].Value.ToString();
                    txtMontoTotal.Text = SelectedRow.Cells["Total"].Value.ToString();
                    txtPago.Text = SelectedRow.Cells["Pago"].Value.ToString();
                    txtFormaPago.Text = SelectedRow.Cells["FormaPago"].Value.ToString();
    
            }
        }

        private void btnDeseleccionar_Click(object sender, EventArgs e)
        {
            limpiar();
            dgvComprobantes.ClearSelection();
        }
    }
}
