using BLL.Compras;
using BLL.Negocio;
using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VACC.Modales
{
    public partial class md_ExportarExcel : Form
    {
        BLL_Rubros bllRubros = new BLL_Rubros();
        BLL_Proveedores bllProveedores = new BLL_Proveedores();

        public md_ExportarExcel()
        {
            InitializeComponent();
            this.Load += md_ExportarExcel_Load;
        }
        private List<int> ObtenerSeleccionados(CheckedListBox clb)
        {
            return clb.CheckedItems
                      .Cast<DataRowView>()
                      .Select(r => Convert.ToInt32(r.Row[clb.ValueMember]))
                      .ToList();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            var rubros = ObtenerSeleccionados(checkedListBoxRubros);
            var proveedores = ObtenerSeleccionados(checkedListBoxProveedores);

            try
            {
                // 📁 Ruta base de la aplicación


                string rutaSistema = AppDomain.CurrentDomain.BaseDirectory;
                string rutaBase = Path.Combine(rutaSistema, "PDF");

                // 📁 Carpeta "Listado precios"
                string carpeta = Path.Combine(rutaBase, "Listado precios");

                // Crear carpeta si no existe
                if (!Directory.Exists(carpeta))
                    Directory.CreateDirectory(carpeta);

                // 📄 Nombre del archivo
                string archivo = Path.Combine(
                    carpeta,
                    $"ListaPrecios_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
                );

                // 🔹 Obtener datos
                BLL_Productos bllProductos = new BLL_Productos();
                DataTable dt = bllProductos.GetListaPreciosParaExcel(rubros, proveedores);

                // 🔹 Exportar
                ExportarExcelAgrupadoPorRubro(dt, archivo);

                MessageBox.Show(
                    $"Excel exportado correctamente en:\n{archivo}",
                    "Exportación finalizada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al exportar: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        private void ExportarExcelAgrupadoPorRubro(DataTable dt, string ruta)
        {
            // 🔹 Ordenar por Rubro y Código
            DataView dv = dt.DefaultView;
            dv.Sort = "Rubro ASC, Codigo ASC";
            DataTable dtOrdenado = dv.ToTable();

            using var wb = new ClosedXML.Excel.XLWorkbook();
            var ws = wb.Worksheets.Add("Lista de Precios");

            // Logo más chico
            string rutaLogo = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logo.png");
            if (File.Exists(rutaLogo))
            {
                var picture = ws.AddPicture(rutaLogo)
                    .MoveTo(ws.Cell(1, 1));

                picture.Width = 120;
                picture.Height = 60;
            }

            int fila = 6;
            string rubroActual = "";

            foreach (DataRow row in dtOrdenado.Rows)
            {
                string rubro = row["Rubro"].ToString();

                if (rubro != rubroActual)
                {
                    if (fila > 6)
                        fila++;

                    ws.Cell(fila, 1).Value = $"RUBRO: {rubro}";
                    ws.Range(fila, 1, fila, 4).Merge();
                    ws.Cell(fila, 1).Style.Font.Bold = true;
                    ws.Cell(fila, 1).Style.Font.FontSize = 13;
                    ws.Cell(fila, 1).Style.Fill.BackgroundColor = XLColor.LightGray;
                    fila++;

                    ws.Cell(fila, 1).Value = "Código";
                    ws.Cell(fila, 2).Value = "Producto";
                    ws.Cell(fila, 3).Value = "Proveedor";
                    ws.Cell(fila, 4).Value = "Público";

                    ws.Range(fila, 1, fila, 4).Style.Font.Bold = true;
                    ws.Range(fila, 1, fila, 4).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    fila++;

                    rubroActual = rubro;
                }

                ws.Cell(fila, 1).Value = row["Codigo"]?.ToString();
                ws.Cell(fila, 2).Value = row["Producto"]?.ToString();
                ws.Cell(fila, 3).Value = row["Proveedor"]?.ToString();

                var culturaAr = new CultureInfo("es-AR");
                decimal publico = 0;

                if (row["Publico"] != DBNull.Value)
                {
                    decimal.TryParse(row["Publico"].ToString(),
                                     NumberStyles.Number,
                                     culturaAr,
                                     out publico);
                }

                ws.Cell(fila, 4).Value = publico;
                ws.Cell(fila, 4).Style.NumberFormat.Format = "#,##0.000";

                fila++;
            }

            ws.Columns().AdjustToContents();
            wb.SaveAs(ruta);
        }



        private void md_ExportarExcel_Load(object sender, EventArgs e)
        {
            checkedListBoxRubros.DataSource = bllRubros.GetRubros();
            checkedListBoxRubros.DisplayMember = "Nombre";
            checkedListBoxRubros.ValueMember = "Rubro_ID";

            checkedListBoxProveedores.DataSource = bllProveedores.GetProveedores();
            checkedListBoxProveedores.DisplayMember = "RazonSocial";
            checkedListBoxProveedores.ValueMember = "Proveedor_ID";
        }
    }
}
