using BE;
using BLL.Negocio;
using Markbal.Modales;
using System;
using System.Data;
//using System.Drawing;
using System.Text;
using System.Windows.Forms;
using iTextSharp.tool.xml;
using System.IO;
using System.Collections.Generic;
using System.Diagnostics;
using Font = iTextSharp.text.Font;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Rectangle = iTextSharp.text.Rectangle;
using BE.Entidades;
//using Markbal.Properties;


namespace Markbal
{
    public partial class frm_CuentasCorrientes : Form
    {

        BLL_CuentaCorriente cc = new BLL_CuentaCorriente();
        BLL_Clientes ClienteBll = new BLL_Clientes();

        public frm_CuentasCorrientes()
        {
            InitializeComponent();

        }

        BLL_Recibo pers = new BLL_Recibo();
        BLL_Venta venta = new BLL_Venta();
        Recibo rc = new Recibo();

        private DataTable dtClientes;
        void GetClientes()
        {
            dtClientes = ClienteBll.GetClientesActivos();
            cmbClientes.DataSource = dtClientes;
            cmbClientes.DisplayMember = "Nombre";
            cmbClientes.ValueMember = "Cliente_ID";
        }

        string nroventa = "";

        private void dgvCC_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCC.SelectedRows.Count > 0)
            {
                DataGridViewRow SelectedRow = dgvCC.SelectedRows[0];

                string CuentaCorriente_ID = SelectedRow.Cells["CuentaCorriente_ID"].Value.ToString();
                txtCtaCteID.Text = CuentaCorriente_ID.ToString();
            }
        }

        void Calcular(DataTable dt)
        {
            decimal totalDebe = 0;
            decimal totalHaber = 0;

            foreach (DataRow row in dt.Rows)
            {
                if (decimal.TryParse(row["Debe"]?.ToString(), out decimal rowDebe))
                {
                    totalDebe += rowDebe;
                }
                if (decimal.TryParse(row["Haber"]?.ToString(), out decimal rowHaber))
                {
                    totalHaber += rowHaber;
                }
            }

            decimal diferencia = totalDebe - totalHaber;
            txtDiferencia.Text = diferencia.ToString("N2");
        }


        private void GenerarPDF(List<CuentasCorrientes> CC, string filePath, string clienteInfo)
        {
            Document document = new Document(PageSize.A4, 10, 10, 10, 10);
            PdfWriter.GetInstance(document, new FileStream(filePath, FileMode.Create));
            document.Open();

            // Fuentes
            // Fuentes
            Font titleFont = FontFactory.GetFont("Arial", 16, Convert.ToInt32(true), BaseColor.BLACK);
            Font headerFont = FontFactory.GetFont("Arial", 10, Convert.ToInt32(true), BaseColor.WHITE);
            Font cellFont = FontFactory.GetFont("Arial", 10, Convert.ToInt32(false), BaseColor.BLACK);
            Font smallFont = FontFactory.GetFont("Arial", 9, Convert.ToInt32(false), BaseColor.BLACK);


            // Tabla para el encabezado
            PdfPTable headerTable = new PdfPTable(2);
            headerTable.WidthPercentage = 100;
            headerTable.SetWidths(new float[] { 1, 2 }); // Proporción de columnas

            // Logo
            //System.Drawing.Image logoImg = Properties.Resources.MarkbalLogo;

            Paragraph title = new Paragraph("Movimientos de Cuenta", titleFont);
            title.Alignment = Element.ALIGN_RIGHT;
            document.Add(title);

            document.Add(new Paragraph("\n"));

            // Datos de la empresa
            //PdfPCell companyInfoCell = new PdfPCell(new Phrase("Markbal Company\n\nEmail: markbalcompanylatam@gmail.com | Mobile/WhatsApp/WeChat: 11 2290-8983 \nBanfield, Buenos Aires, Argentina", smallFont))
            //{
            //    Border = Rectangle.NO_BORDER,
            //    HorizontalAlignment = Element.ALIGN_RIGHT,
            //    VerticalAlignment = Element.ALIGN_MIDDLE
            //};
            //headerTable.AddCell(companyInfoCell);

            document.Add(headerTable);

            // Espacio debajo del encabezado
            document.Add(new Paragraph("\n"));

            // Información de cliente y fecha
            Paragraph clientInfo = new Paragraph($"Fecha: {DateTime.Now:MMMM dd, yyyy}\nCliente: {clienteInfo}", smallFont);
            clientInfo.Alignment = Element.ALIGN_LEFT;
            document.Add(clientInfo);

            // Espacio antes de la tabla
            document.Add(new Paragraph("\n"));

            // Tabla de datos
            PdfPTable table = new PdfPTable(5); // Cambia el número de columnas según lo que necesitas
            table.WidthPercentage = 100;
            table.SpacingBefore = 10f;
            table.SpacingAfter = 10f;

            // Colores
            BaseColor headerBackgroundColor = new BaseColor(173, 216, 230); // Verde oscuro

            // Encabezados
            PdfPCell[] headers = new PdfPCell[]
            {
                new PdfPCell(new Phrase("Fecha Registro", headerFont)),
                new PdfPCell(new Phrase("Descripción", headerFont)),
                new PdfPCell(new Phrase("Monto Total", headerFont)),
                new PdfPCell(new Phrase("Monto Abonado", headerFont)),
                new PdfPCell(new Phrase("Saldo Pendiente",headerFont)),
            };

            foreach (var header in headers)
            {
                header.BackgroundColor = headerBackgroundColor;
                header.HorizontalAlignment = Element.ALIGN_CENTER;
                header.Padding = 5;
                table.AddCell(header);
            }

            // Configuración de las columnas (5 columnas con ancho uniforme)
            table.SetWidths(new float[] { 2, 4, 2, 2, 2 });

            // Variables para sumatorias
            decimal totalMontoTotal = 0;
            decimal totalMontoAbonado = 0;
            decimal saldoPendiente = 0;
            // Datos
            foreach (var evento in CC)
            {


                // Suma de columnas
                totalMontoTotal += evento.Debe;
                totalMontoAbonado += evento.Haber;

                saldoPendiente = totalMontoTotal - totalMontoAbonado;

                table.AddCell(new PdfPCell(new Phrase(evento.FechaRegistro.ToString("dd/MM/yyyy"), cellFont)) { Padding = 5 });
                table.AddCell(new PdfPCell(new Phrase(evento.Descripcion, cellFont)) { Padding = 5 });
                table.AddCell(new PdfPCell(new Phrase(evento.Debe.ToString(), cellFont)) { Padding = 5 });
                table.AddCell(new PdfPCell(new Phrase(evento.Haber.ToString(), cellFont)) { Padding = 5 });
                table.AddCell(new PdfPCell(new Phrase(saldoPendiente.ToString(), cellFont)) { Padding = 5 });
            }

            // Agregar fila de sumatorias al final
            table.AddCell(new PdfPCell(new Phrase("TOTAL", headerFont))
            {
                Colspan = 2, // Combina las dos primeras columnas
                HorizontalAlignment = Element.ALIGN_RIGHT,
                BackgroundColor = headerBackgroundColor,
                Padding = 5
            });
            table.AddCell(new PdfPCell(new Phrase(totalMontoTotal.ToString(), cellFont)) { Padding = 5 });
            table.AddCell(new PdfPCell(new Phrase(totalMontoAbonado.ToString(), cellFont)) { Padding = 5 });
            table.AddCell(new PdfPCell(new Phrase(saldoPendiente.ToString(), cellFont)) { Padding = 5 }); // Celda vacía para "Saldo Pendiente"

            document.Add(table);

            // Pie de página
            Paragraph footer = new Paragraph("Generado por VACC", cellFont);
            footer.Alignment = Element.ALIGN_CENTER;
            document.Add(footer);

            document.Close();

            MessageBox.Show("PDF generado correctamente en " + filePath);
        }


        private void btnExportarPdf_Click(object sender, EventArgs e)
        {

            if (txtRazonSocial.Text != "")
            {
                using (SaveFileDialog saveFileDialog = new SaveFileDialog())
                {
                    string cliente = txtRazonSocial.Text;
                    saveFileDialog.Filter = "PDF Files (*.pdf)|*.pdf";
                    saveFileDialog.Title = "Guardar PDF";
                    saveFileDialog.FileName = $"Cta. Corriente {cliente}.pdf";

                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        string filePath = saveFileDialog.FileName;

                        // Verificar si el DataSource es un DataTable
                        if (dgvCC.DataSource is DataTable dataTable)
                        {
                            // Convertir el DataTable en una lista de objetos CuentasCorrientes
                            List<CuentasCorrientes> eventosFiltrados = new List<CuentasCorrientes>();

                            foreach (DataRow row in dataTable.Rows)
                            {
                                eventosFiltrados.Add(new CuentasCorrientes
                                {
                                    FechaRegistro = Convert.ToDateTime(row["FechaRegistro"]),
                                    Descripcion = row["Descripcion"].ToString(),
                                    Debe = Convert.ToDecimal(row["Debe"]),
                                    Haber = Convert.ToDecimal(row["Haber"]),

                                    //SaldoPendiente = Convert.ToDecimal(row["SaldoPendiente"])
                                });
                            }

                            string clienteInfo = txtRazonSocial.Text;
                            if (eventosFiltrados.Count > 0)
                            {
                                GenerarPDF(eventosFiltrados, filePath, clienteInfo);
                            }
                            else
                            {
                                MessageBox.Show("No hay datos para generar el PDF.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                        else
                        {
                            MessageBox.Show("El origen de datos no es válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Seleccione un cliente primero");
            }

        }

        private void FiltrarPorFechas()
        {
            lblCCVacio.Text = "";
            int cliente_id;

            // Verificar si el ID del cliente es válido
            if (int.TryParse(txtCliente_ID.Text, out cliente_id) && !string.IsNullOrEmpty(txtCliente_ID.Text))
            {
                bool desdeUltimoSaldoCero = chkSaldoCero.Checked;
                DataTable dt = cc.GetCC(cliente_id, desdeUltimoSaldoCero); // Obtener los datos de la cuenta corriente
                if (dt.Rows.Count > 0)
                {
                    // Definir las fechas de inicio y fin seleccionadas
                    DateTime fechaInicio = dtpInicio.Value;
                    DateTime fechaFin = dtpFin.Value;

                    // Crear una nueva tabla con los datos filtrados
                    DataTable dtFiltrado = dt.Clone(); // Clona la estructura de la tabla original

                    // Filtrar las filas por la fecha
                    foreach (DataRow row in dt.Rows)
                    {
                        DateTime fechaRegistro = Convert.ToDateTime(row["FechaRegistro"]);
                        if (fechaRegistro >= fechaInicio && fechaRegistro <= fechaFin)
                        {
                            dtFiltrado.ImportRow(row); // Agregar la fila filtrada a la nueva tabla
                        }
                    }

                    // Asignar los datos filtrados al DataGridView
                    dgvCC.DataSource = null;
                    dgvCC.DataSource = dtFiltrado;

                    // Llamar al método de cálculo
                    Calcular(dtFiltrado);

                    // Mostrar mensaje si no hay datos
                    if (dtFiltrado.Rows.Count <= 0)
                    {
                        lblCCVacio.Text = "El cliente no tiene movimientos registrados en la Cta Corriente en este rango de fechas.";
                    }
                }
            }
            else
            {
                MessageBox.Show("Ingrese un ID de cliente válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void CargarPeriodos()
        {
            cmbPeriodo.Items.Clear();

            cmbPeriodo.Items.Add("Hoy");
            cmbPeriodo.Items.Add("Mes actual");
            cmbPeriodo.Items.Add("Mes anterior");
            cmbPeriodo.Items.Add("Últimos 3 meses");
            cmbPeriodo.Items.Add("Últimos 6 meses");
            cmbPeriodo.Items.Add("Año actual");
            cmbPeriodo.Items.Add("Todo");

            cmbPeriodo.SelectedIndex = 1; // Mes actual por defecto
        }

        private void frm_CuentasCorrientes_Load_1(object sender, EventArgs e)
        {
            GetClientes();
            CargarPeriodos();
        }

        private void cmbClientes_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void txtBusquedaCliente_TextChanged_1(object sender, EventArgs e)
        {
            string filtro = txtBusquedaCliente.Text.Trim().ToLower();

            DataView dv = new DataView(dtClientes);

            if (!string.IsNullOrEmpty(filtro))
            {
                // filtrar por razón social, código, CUIT o DNI
                dv.RowFilter = string.Format(
                    "Nombre LIKE '%{0}%' OR RazonSocial LIKE '%{0}%' OR Codigo LIKE '%{0}%' OR CUIT LIKE '%{0}%' OR DNI LIKE '%{0}%'",
                    filtro.Replace("'", "''")); // escapar comillas simples
            }

            cmbClientes.DataSource = dv;
            cmbClientes.DisplayMember = "Nombre";
            cmbClientes.ValueMember = "Cliente_ID";
        }

        private void mainPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void cmbClientes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbClientes.SelectedItem is DataRowView row)
            {
                txtCliente_ID.Text = row["Cliente_ID"].ToString();
                txtDNI.Text = (row["CUIT"] != DBNull.Value && !string.IsNullOrEmpty(row["CUIT"].ToString()))
                    ? row["CUIT"].ToString()
                    : row["DNI"].ToString();
                txtRazonSocial.Text = row["RazonSocial"].ToString();
                txtCodigoCliente.Text = row["Codigo"].ToString();

                // cargar la cuenta corriente
                lblCCVacio.Text = "";
                int cliente_id;
                if (int.TryParse(txtCliente_ID.Text, out cliente_id))
                {
                    bool desdeUltimoSaldoCero = chkSaldoCero.Checked;
                    DataTable dt = cc.GetCC(cliente_id, desdeUltimoSaldoCero);
                    dgvCC.DataSource = null;
                    dgvCC.DataSource = dt;

                    Calcular(dt);

                    if (dt != null && dt.Rows.Count > 0 && dt.Columns.Contains("DiasDesdeUltimaFacturaImpaga"))
                    {
                        object valor = dt.Rows[0]["DiasDesdeUltimaFacturaImpaga"];

                        if (valor != DBNull.Value)
                        {
                            int dias = Convert.ToInt32(valor);

                            if (dias == 0)
                            {
                                lblCCVacio.Text = "No hay facturas impagas";
                                lblCCVacio.ForeColor = Color.Green;
                            }
                            else
                            {
                                lblCCVacio.Text = $"Última factura impaga: hace {dias} días";

                                if (dias > 30)
                                    lblCCVacio.ForeColor = Color.Red;
                                else if (dias > 15)
                                    lblCCVacio.ForeColor = Color.Orange;
                                else
                                    lblCCVacio.ForeColor = Color.Green;
                            }
                        }
                    }
                    else
                    {                 
                        lblCCVacio.Text = "No hay movimientos para mostrar";
                        lblCCVacio.ForeColor = Color.Gray;
                    }
                }
            }
        }

        private void btnFiltrar_Click_2(object sender, EventArgs e)
        {

            FiltrarPorFechas();

        }

        void CargarCuentaCorriente()
        {
            CargarCuentaCorriente();
        }
        private void chkSaldoCero_CheckedChanged(object sender, EventArgs e)
        {
            if (!int.TryParse(txtCliente_ID.Text, out int clienteId))
                return;

            bool desdeUltimoSaldoCero = chkSaldoCero.Checked;

            DataTable dt = cc.GetCC(clienteId, desdeUltimoSaldoCero);

            dgvCC.DataSource = null;
            dgvCC.DataSource = dt;

            Calcular(dt);

            lblCCVacio.Text = dt.Rows.Count == 0
                ? "No hay movimientos para mostrar."
                : "";
        }

        private void cmbPeriodo_SelectedIndexChanged(object sender, EventArgs e)
        {
            DateTime hoy = DateTime.Today;

            switch (cmbPeriodo.SelectedItem.ToString())
            {
                case "Hoy":
                    dtpInicio.Value = hoy;
                    dtpFin.Value = hoy;
                    break;

                case "Mes actual":
                    dtpInicio.Value = new DateTime(hoy.Year, hoy.Month, 1);
                    dtpFin.Value = dtpInicio.Value.AddMonths(1).AddDays(-1);
                    break;

                case "Mes anterior":
                    DateTime mesAnterior = hoy.AddMonths(-1);
                    dtpInicio.Value = new DateTime(mesAnterior.Year, mesAnterior.Month, 1);
                    dtpFin.Value = dtpInicio.Value.AddMonths(1).AddDays(-1);
                    break;

                case "Últimos 3 meses":
                    dtpInicio.Value = hoy.AddMonths(-3);
                    dtpFin.Value = hoy;
                    break;

                case "Últimos 6 meses":
                    dtpInicio.Value = hoy.AddMonths(-6);
                    dtpFin.Value = hoy;
                    break;

                case "Año actual":
                    dtpInicio.Value = new DateTime(hoy.Year, 1, 1);
                    dtpFin.Value = new DateTime(hoy.Year, 12, 31);
                    break;

                case "Todo":
                    dtpInicio.Value = new DateTime(2000, 1, 1);
                    dtpFin.Value = hoy;
                    break;
            }
        }
    }
}
