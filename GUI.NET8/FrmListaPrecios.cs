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
using System.Globalization;
using System.Windows.Forms;
using Servicio;
using VACC.Modales;
using ClosedXML.Excel;

namespace GUI.NET8
{
    public partial class FrmListaPrecios : Form
    {
        BLL_Productos bllprd = new BLL_Productos();
        BLL_Rubros bllRubros = new BLL_Rubros();
        BLL_Proveedores bllprov = new BLL_Proveedores();
        public FrmListaPrecios()
        {
            InitializeComponent();
            CargarDatos();
            CargarCombos();
        }
        private void FrmListaPrecios_Load(object sender, EventArgs e)
        {
            dgvListaPrecios.Columns[0].Visible = false;

        }
        void CargarDatos()
        {
            int? proveedorId = cmbProveedores.SelectedValue as int?;
            int? rubroId = cmbRubros.SelectedValue as int?;
            string texto = txtBusqueda.Text.Trim();

            DataTable dt = bllprd.GetLista(proveedorId, rubroId, texto);
            dgvListaPrecios.DataSource = dt;
            bindingSource.DataSource = dt;
            dgvListaPrecios.DataSource = bindingSource;
        }
        void CargarCombos()
        {
            // 🔹 RUBROS
            DataTable dtr = bllRubros.GetRubros();

            DataRow rowRubro = dtr.NewRow();
            rowRubro["Rubro_ID"] = DBNull.Value;
            rowRubro["Nombre"] = "Todos";
            dtr.Rows.InsertAt(rowRubro, 0);

            cmbRubros.DataSource = dtr;
            cmbRubros.DisplayMember = "Nombre";
            cmbRubros.ValueMember = "Rubro_ID";
            cmbRubros.SelectedIndex = 0;

            // 🔹 PROVEEDORES
            DataTable dtpr = bllprov.GetProveedores();

            DataRow rowProv = dtpr.NewRow();
            rowProv["Proveedor_ID"] = DBNull.Value;
            rowProv["Nombre"] = "Todos";
            dtpr.Rows.InsertAt(rowProv, 0);

            cmbProveedores.DataSource = dtpr;
            cmbProveedores.DisplayMember = "Nombre";
            cmbProveedores.ValueMember = "Proveedor_ID";
            cmbProveedores.SelectedIndex = 0;
        }
        private void dgvListaPrecios_CellEndEdit_1(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvListaPrecios.Columns[e.ColumnIndex].Name != "PrecioLista")
                return;

            var cell = dgvListaPrecios.Rows[e.RowIndex].Cells["PrecioLista"];

            // 🔹 si no hay valor, salir
            if (cell.Value == null || cell.Value == DBNull.Value)
                return;

            // 🔹 parseo seguro
            if (!decimal.TryParse(
                    cell.Value.ToString(),
                    NumberStyles.Any,
                    CultureInfo.CurrentCulture,
                    out decimal nuevoPrecio))
            {
                MessageBox.Show("Precio inválido");
                CargarDatos(); // restaurar valor original
                return;
            }

            int productoId = Convert.ToInt32(
                dgvListaPrecios.Rows[e.RowIndex].Cells["Producto_ID"].Value);

            // 🔹 obtener precio original desde el DataTable
            decimal precioOriginal = Convert.ToDecimal(
                ((DataRowView)dgvListaPrecios.Rows[e.RowIndex].DataBoundItem)
                .Row["PrecioLista"]);

            // 🔹 si NO cambió, no hacer nada
            if (nuevoPrecio == precioOriginal)
                return;

            // 🔹 actualizar
            bllprd.ActualizarPrecioListaProducto(productoId, nuevoPrecio);

            CargarDatos();
        }
        private void btnGuardar_Click_1(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtPorcentaje.Text, out decimal porcentaje))
            {
                MessageBox.Show("Porcentaje inválido");
                return;
            }

            int? proveedorId = cmbProveedores.SelectedValue as int?;
            int? rubroId = cmbRubros.SelectedValue as int?;

            var confirm = MessageBox.Show(
                $"¿Aplicar aumento del {porcentaje}%?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                bllprd.ActualizarListaPrecios(proveedorId, rubroId, porcentaje);
                MessageBox.Show("Precios actualizados correctamente");
                CargarDatos(); // refrescar
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void cmbProveedores_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarDatos();
        }
        private void cmbRubros_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarDatos();
        }
        private BindingSource bindingSource = new BindingSource();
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

        private void btnImportar_Click(object sender, EventArgs e)
        {

            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Excel (*.xlsx)|*.xlsx";

            if (ofd.ShowDialog() != DialogResult.OK)
                return;

            FrmCargando frm = new FrmCargando();
            frm.Show();
            Application.DoEvents();

            try
            {
                PrecioService service = new PrecioService();
                int cantidad = service.ImportarPreciosDesdeExcelDuravit(ofd.FileName);

                frm.Close();

                MessageBox.Show(
                    "Precios actualizados correctamente Total" + cantidad,
                    "Finalizado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                frm.Close();
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Excel (*.xlsx)|*.xlsx";

            if (ofd.ShowDialog() != DialogResult.OK)
                return;

            FrmCargando frm = new FrmCargando();
            frm.Show();
            Application.DoEvents();

            try
            {
                PrecioService service = new PrecioService();
                int cantidad = service.ImportarPreciosDesdeExcelImplas(ofd.FileName);

                frm.Close();

                MessageBox.Show(
                    "Precios actualizados correctamente Total" + cantidad,
                    "Finalizado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                frm.Close();
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            using (var md = new md_ExportarExcel())
            {
                md.ShowDialog();
            }
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            try
            {
                using var dialog = new OpenFileDialog();
                dialog.Filter = "Excel (*.xlsx)|*.xlsx";
                dialog.Title = "Seleccionar archivo Excel";

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                string rutaExcel = dialog.FileName;

                PrecioService service = new PrecioService();

                service.ImportarDesdeExcel(rutaExcel);

                MessageBox.Show(
                    "Importación finalizada correctamente",
                    "OK",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void dgvListaPrecios_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {

        }
    }
}
