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

namespace VACC
{
    public partial class FrmStock : Form
    {

        BLL_Productos bllprod = new BLL_Productos();
        public FrmStock()
        {
            InitializeComponent();
            CargarGrilla();
        }

        void CargarGrilla()
        {
            DataTable dt = bllprod.GetProdCant();

            if (!dt.Columns.Contains("CantidadAjuste"))
                dt.Columns.Add("CantidadAjuste", typeof(int));
            bindingSource.DataSource = dt;
            dgvStock.DataSource = bindingSource;

            dgvStock.Columns["Producto_ID"].Visible = false;
            dgvStock.Columns["Deposito_ID"].Visible = false;

            dgvStock.Columns["Codigo"].HeaderText = "CODIGO";
            dgvStock.Columns["Nombre"].HeaderText = "PRODUCTO";
            dgvStock.Columns["CantidadAjuste"].HeaderText = "CANTIDAD A SUMAR";
            dgvStock.Columns["StockActual"].HeaderText = "STOCK ACTUAL";
            dgvStock.Columns["StockMinimo"].HeaderText = "STOCK MINIMO";

            dgvStock.Columns["CantidadAjuste"].ReadOnly = false;
            dgvStock.Columns["StockActual"].ReadOnly = true;
            dgvStock.Columns["StockMinimo"].ReadOnly = true;

            dgvStock.AllowUserToAddRows = false;
        }

        private void FrmStock_Load(object sender, EventArgs e)
        {

        }

        private void dgvStock_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvStock.Columns[e.ColumnIndex].Name != "CantidadAjuste")
                return;

            var row = dgvStock.Rows[e.RowIndex];

            int stockActual = Convert.ToInt32(row.Cells["StockActual"].Value);
            int ajuste = 0;

            int.TryParse(row.Cells["CantidadAjuste"].Value?.ToString(), out ajuste);

            int nuevoStock = stockActual + ajuste;

            if (nuevoStock < 0)
            {
                MessageBox.Show("El stock no puede quedar negativo.");
                row.Cells["CantidadAjuste"].Value = 0;
                return;
            }

            // 🔹 SOLO VISUAL
            row.Cells["StockActual"].Value = nuevoStock;
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Confirmar ajustes de stock?",
                       "Confirmación",
                       MessageBoxButtons.YesNo,
                       MessageBoxIcon.Question) != DialogResult.Yes)
                return;


            foreach (DataGridViewRow row in dgvStock.Rows)
            {
                int ajuste = 0;
                int.TryParse(row.Cells["CantidadAjuste"].Value?.ToString(), out ajuste);

                if (ajuste == 0)
                    continue; // nada que guardar

                int productoId = Convert.ToInt32(row.Cells["Producto_ID"].Value);
                int depositoId = Convert.ToInt32(row.Cells["Deposito_ID"].Value);

                // 🔥 ACÁ SE APLICA EL AJUSTE REAL
                bllprod.AjusteStock(productoId, depositoId, ajuste, "Ajuste manual grilla");
            }

            MessageBox.Show("Stock actualizado correctamente.");

            CargarGrilla(); // recarga desde DB (estado real)
        }
        BindingSource bindingSource = new BindingSource();
        private void AplicarFiltroGlobal()
        {
            string textoBusqueda = txtBusqueda.Text.Trim();

            if (bindingSource.DataSource is System.Data.DataTable dt)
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

        private void txtBusqueda_TextChanged(object sender, EventArgs e)
        {
            AplicarFiltroGlobal();
        }
    }
}
