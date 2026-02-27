using BE;
using BLL.Negocio;
using DocumentFormat.OpenXml.Office2010.PowerPoint;
using Markbal.Utilidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Markbal.Modales
{
    public partial class md_Productos : Form
    {

        public Productos _Prod;
        BLL_Productos pers = new BLL_Productos();
        private BindingSource bindingSource = new BindingSource();
        public md_Productos()
        {
            InitializeComponent();
            this.Shown += md_Productos_Shown;
        }

        private void md_Productos_Load(object sender, EventArgs e)
        {
    
            this.KeyPreview = true;

            DataTable dv = pers.GetProdcutosActivos();
            dtgvProductos.DataSource = null;
            dtgvProductos.DataSource = dv;

            bindingSource.DataSource = dv;  // Enlazar el BindingSource al DataTable
            dtgvProductos.DataSource = bindingSource; // Enlazar el DataGridView al BindingSource


            // Ocultar la columna "Id_Producto"
            if (dtgvProductos.Columns.Contains("Producto_ID")) // Verificar si existe la columna
            {
                dtgvProductos.Columns["Producto_ID"].Visible = false;
            }
            dtgvProductos.Columns["Nombre"].Width = 200; // o el valor que quieras

       
            dtgvProductos.Columns[4].Visible = false;
            dtgvProductos.Columns[6].Visible = false;
            dtgvProductos.Columns[9].Visible = false;
            dtgvProductos.Columns[9].Visible = false;
            dtgvProductos.Columns[10].Visible = false;
            dtgvProductos.Columns[11].Visible = false;
            dtgvProductos.Columns[12].Visible = false;
            dtgvProductos.Columns[13].Visible = false;
            dtgvProductos.Columns[14].Visible = false;
            dtgvProductos.Columns[23].Visible = false;
            dtgvProductos.Columns[15].Visible = false;

            dtgvProductos.ClearSelection();
            txtNroComp.Focus();
        }


        private void dgvProductos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                SeleccionarProducto(e.RowIndex);
            }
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

                // Construir condición para cada columna
                List<string> condiciones = new List<string>();

                foreach (DataColumn col in dt.Columns)
                {
                    if (col.DataType == typeof(string))
                    {
                        condiciones.Add($"{col.ColumnName} LIKE '%{textoBusqueda}%'");
                    }
                    else if (col.DataType == typeof(int) || col.DataType == typeof(decimal) || col.DataType == typeof(double))
                    {
                        if (decimal.TryParse(textoBusqueda, out decimal numericValue))
                        {
                            condiciones.Add($"{col.ColumnName} = {numericValue}");
                        }
                    }
                }

                // Unir condiciones con OR
                if (condiciones.Count > 0)
                {
                    bindingSource.Filter = string.Join(" OR ", condiciones);
                }
                else
                {
                    bindingSource.RemoveFilter();
                }
            }
        }
        private void txtNroComp_TextChanged(object sender, EventArgs e)
        {
            AplicarFiltroGlobal();
        }

        private void dtgvProductos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void SeleccionarProducto(int irow)
        {
            if (irow >= 0)
            {
                _Prod = new Productos
                {
                    Producto_ID = Convert.ToInt32(dtgvProductos.Rows[irow].Cells["Producto_ID"].Value),
                    Codigo = dtgvProductos.Rows[irow].Cells["Codigo"].Value.ToString(),
                    Nombre = dtgvProductos.Rows[irow].Cells["Nombre"].Value.ToString(),
                    Descripcion = dtgvProductos.Rows[irow].Cells["Descripcion"].Value.ToString(),
                    Utilidad = Convert.ToDecimal(dtgvProductos.Rows[irow].Cells["Utilidad"].Value),
                    PrecioCosto = Convert.ToDecimal(dtgvProductos.Rows[irow].Cells["Costo"].Value),
                    PorcentajeX10 = Convert.ToDecimal(dtgvProductos.Rows[irow].Cells["PorcentajeX10"].Value),
                    PorcentajeX20 = Convert.ToDecimal(dtgvProductos.Rows[irow].Cells["PorcentajeX20"].Value),
                    PorcentajeX25 = Convert.ToDecimal(dtgvProductos.Rows[irow].Cells["PorcentajeX25"].Value),
                    PorcentajeX50 = Convert.ToDecimal(dtgvProductos.Rows[irow].Cells["PorcentajeX50"].Value),
                    PorcentajeX100 = Convert.ToDecimal(dtgvProductos.Rows[irow].Cells["PorcentajeX100"].Value),
                    PorcentajeXBulto = Convert.ToDecimal(dtgvProductos.Rows[irow].Cells["PorcentajeXBulto"].Value),
                    PrecioXUnidad = Convert.ToDecimal(dtgvProductos.Rows[irow].Cells["Publico"].Value),
                    PrecioX10 = Convert.ToDecimal(dtgvProductos.Rows[irow].Cells["Distribuidor"].Value),
                    PrecioX100 = Convert.ToDecimal(dtgvProductos.Rows[irow].Cells["Obrador"].Value),
                    PrecioX20 = Convert.ToDecimal(dtgvProductos.Rows[irow].Cells["Lista1"].Value),
                    PrecioX25 = Convert.ToDecimal(dtgvProductos.Rows[irow].Cells["Lista2"].Value),
                    PrecioX50 = Convert.ToDecimal(dtgvProductos.Rows[irow].Cells["Lista3"].Value),
                    PrecioXBulto = Convert.ToDecimal(dtgvProductos.Rows[irow].Cells["Lista4"].Value),
                    IdIva = Convert.ToInt32(dtgvProductos.Rows[irow].Cells["IdIva"].Value),
                    Deposito = Convert.ToInt32(dtgvProductos.Rows[irow].Cells["Deposito"].Value),
                    StockMinimo = Convert.ToInt32(dtgvProductos.Rows[irow].Cells["StockMinimo"].Value),
                    Stock = Convert.ToInt32(dtgvProductos.Rows[irow].Cells["Stock"].Value),
                    PrecioLista = Convert.ToDecimal(dtgvProductos.Rows[irow].Cells["PrecioLista"].Value)
                };

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                this.Close();
                return true; // indica que la tecla fue manejada
            }

            if(keyData == Keys.Home)
            {
                txtNroComp.Focus();
                return true;
            }
           
            return base.ProcessCmdKey(ref msg, keyData);
        }


        private void dtgvProductos_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && dtgvProductos.CurrentRow != null)
            {
                SeleccionarProducto(dtgvProductos.CurrentRow.Index);
                e.Handled = true; // para que no baje de fila
            }
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void md_Productos_Shown(object sender, EventArgs e)
        {
            txtNroComp.Focus();
        }
    }
}
