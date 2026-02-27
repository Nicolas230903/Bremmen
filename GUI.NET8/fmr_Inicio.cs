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
using BLL.Reportes;
using BE;
using Markbal.Modales;
using BE.Afip;
using BLL.AFIP;
using Markbal.Utilidades;

namespace Markbal
{
    public partial class fmr_Inicio : Form
    {

        private BindingSource bindingSource = new BindingSource();

        BLL_Reportes reportes = new BLL_Reportes();
        BLL_Venta ventabll = new BLL_Venta();

      
        public fmr_Inicio()
        {
            InitializeComponent();
            GetProductos();

            if (dtgvProductos.Columns.Contains("Producto_ID")) // Verificar si existe la columna
            {
                dtgvProductos.Columns["Producto_ID"].Visible = false;
            }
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

        }

        //void GetStockMinimo()
        //{
        //    DataTable dt = reportes.GetStockMinimo();

        //    dgvStockMinimo.DataSource = dt;
        //}
        //void GetFacturasPendientes()
        //{
        //    DataTable dt = reportes.GetFacPend();
        //    dgvFacturasPendientes.DataSource = dt;

        //    if (!dgvFacturasPendientes.Columns.Contains("Seleccionar"))
        //    {
        //        DataGridViewCheckBoxColumn chk = new DataGridViewCheckBoxColumn();
        //        chk.Name = "Seleccionar";
        //        chk.HeaderText = "✔";
        //        chk.Width = 50;
        //        chk.ReadOnly = false; // 👈 importante
        //        dgvFacturasPendientes.Columns.Insert(0, chk);
        //    }

        //    // 👇 asegurate que el grid y la columna permitan edición
        //    dgvFacturasPendientes.ReadOnly = false;
        //    dgvFacturasPendientes.Columns["Seleccionar"].ReadOnly = false;

        //    foreach (DataGridViewRow row in dgvFacturasPendientes.Rows)
        //    {
        //        row.Cells["Seleccionar"].Value = false;
        //    }

        //}

        private void fmr_Inicio_Load(object sender, EventArgs e)
        {
            txtNroComp.Focus();
        }

        void GetProductos()
        {
            BLL_Productos productosBLL = new BLL_Productos();
            DataTable dt = productosBLL.GetProdcutosActivos();
            bindingSource.DataSource = dt;
            dtgvProductos.DataSource = bindingSource;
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

        //private void btnEnviar_Click(object sender, EventArgs e)
        //{
        //    var seleccionadas = new List<Venta>();

        //    foreach (DataGridViewRow row in dgvFacturasPendientes.Rows)
        //    {
        //        if (row.Cells["Seleccionar"].Value != null && (bool)row.Cells["Seleccionar"].Value)
        //        {
        //            // 🔹 Construyo el objeto Venta directamente desde el DGV
        //            var vt = new Venta
        //            {
        //                Venta_ID = Convert.ToInt32(row.Cells["Venta_ID"].Value),
        //                Cliente_ID = Convert.ToInt32(row.Cells["Cliente_ID"].Value),
        //                FechaRegisto = Convert.ToDateTime(row.Cells["FechaRegistro"].Value),
        //                NroComrpobantes = row.Cells["NroComprobante"].Value.ToString(),
        //                Neto = Convert.ToDecimal(row.Cells["Neto"].Value),
        //                MontoIva = Convert.ToDecimal(row.Cells["MontoIva"].Value),
        //                Total = Convert.ToDecimal(row.Cells["Total"].Value),
        //                //Deposito = Convert.ToInt32(row.Cells["Deposito"].Value),
        //                TipoVenta = row.Cells["TipoVenta"].Value.ToString(),
        //                CodCliente = row.Cells["Codigo"].Value.ToString()
        //            };

        //            seleccionadas.Add(vt);
        //        }
        //    }

        //    if (seleccionadas.Count == 0)
        //    {
        //        MessageBox.Show("Seleccione al menos una factura para enviar.");
        //        return;
        //    }

        //    // 🔹 Recorro las facturas seleccionadas
        //    foreach (var venta in seleccionadas)
        //    {
        //        // Traigo el detalle desde la DB
        //        DataTable detalle = ventabll.OtenerDetalleVenta(venta.Venta_ID);

        //        if (venta.TipoVenta == "Contado")
        //        {
        //            using (var modal = new md_formaPago("PENDIENTE", venta, detalle))
        //            {
        //                if (modal.ShowDialog() == DialogResult.OK)
        //                {

        //                    var row = dgvFacturasPendientes.Rows
        //                    .Cast<DataGridViewRow>()
        //                    .FirstOrDefault(r => Convert.ToInt32(r.Cells["Venta_ID"].Value) == venta.Venta_ID);

        //                    if (row != null)
        //                        dgvFacturasPendientes.Rows.Remove(row);
        //                }
        //            }
        //        }
        //        else
        //        {
        //            // 👉 Acá ya tenés cabecera (venta) + detalle (detalle)
        //            md_formaPago envio = new md_formaPago("FCA", venta, detalle);

        //            var result = envio.FacturaAfipA(venta.Venta_ID);
        //            if (result == "Valido")
        //            {
        //                ventabll.ConfirmarVenta(venta.Venta_ID, venta.CodCliente);

        //                FacturaTicketBLL TicketBLL = new FacturaTicketBLL();

        //                FacturaTicket factura = TicketBLL.ObtenerFactura(venta.Venta_ID);

        //                FacturaTicketPrinter printer = new FacturaTicketPrinter(factura);

        //                printer.Imprimir();

        //                var row = dgvFacturasPendientes.Rows
        //                .Cast<DataGridViewRow>()
        //                .FirstOrDefault(r => Convert.ToInt32(r.Cells["Venta_ID"].Value) == venta.Venta_ID);

        //                if (row != null)
        //                    dgvFacturasPendientes.Rows.Remove(row);
        //            }
        //            else
        //            {
        //                MessageBox.Show("Error en AFIP, la venta quedó en estado PENDIENTE.",
        //                             "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //            }

        //        }
        //    }
        //}
    }
}
