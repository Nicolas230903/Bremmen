using BE;
using BE.Entidades;
using BLL.Negocio;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Font = iTextSharp.text.Font;
using BE.Compras;
using Markbal.Modales;
using VACC.Modales;
using BLL.Compras;
using Service;
using Guna.UI2.WinForms;
using BE.NET8.Entidades;
using Newtonsoft.Json;
using DocumentFormat.OpenXml.Spreadsheet;
using Color = System.Drawing.Color;
using Control = System.Windows.Forms.Control;

namespace VACC
{
    public partial class FrmCuentaCorienteCliente : Form
    {
        BLL_Clientes bllcliente = new BLL_Clientes();
        BLL_CuentaCorriente bllcc = new BLL_CuentaCorriente();
        BLL_Recibo bllrecibo = new BLL_Recibo();
        BLL_Venta bllVenta = new BLL_Venta();
        Recibo rc = new Recibo();
        string nroVenta = "";
        bool cargando = true;

        public FrmCuentaCorienteCliente()
        {
            InitializeComponent();
            GetClientes();
            CargarPeriodos();
        }
        #region configuracion
        private void FiltrarPorFechas()
        {
            lblCCVacio.Text = "";

            // 🔴 Si todavía no hay cliente, salir sin mostrar nada
            if (!int.TryParse(txtClienteID.Text, out int cliente_id))
                return;

            bool desdeUltimoSaldoCero = chkUltimo.Checked;
            DataTable dt = bllcc.GetCC(cliente_id, desdeUltimoSaldoCero);

            DateTime fechaInicio = dtpDesde.Value.Date;
            DateTime fechaFin = dtpHasta.Value.Date;

            DataTable dtFiltrado = dt.Clone();

            foreach (DataRow row in dt.Rows)
            {
                DateTime fechaRegistro = Convert.ToDateTime(row["FechaRegistro"]).Date;

                if (fechaRegistro >= fechaInicio && fechaRegistro <= fechaFin)
                    dtFiltrado.ImportRow(row);
            }

            dgvCC.DataSource = null;
            dgvCC.DataSource = dtFiltrado;

            Calcular(dtFiltrado);

            if (dtFiltrado.Rows.Count == 0)
            {
                lblCCVacio.Text = "El cliente no tiene movimientos en este período.";
                lblCCVacio.ForeColor = System.Drawing.Color.Gray;
            }
        }
        private void CargarPeriodos()
        {
            cmbFiltro.Items.Clear();

            cmbFiltro.Items.Add("Hoy");
            cmbFiltro.Items.Add("Mes actual");
            cmbFiltro.Items.Add("Mes anterior");
            cmbFiltro.Items.Add("Últimos 3 meses");
            cmbFiltro.Items.Add("Últimos 6 meses");
            cmbFiltro.Items.Add("Año actual");
            cmbFiltro.Items.Add("Todo");

            cmbFiltro.SelectedIndex = 1; // Mes actual por defecto
        }
        #endregion

        private DataTable dt = null;
        void GetClientes()
        {
            dt = bllcliente.GetClientesActivos();
            cmbClientes.DataSource = dt;
            cmbClientes.DisplayMember = "Nombre";
            cmbClientes.ValueMember = "Cliente_ID";
        }
        void CargarDatos(int clienteid, bool ultimocero)
        {
            dt = bllcc.GetCC(clienteid, ultimocero);

            dgvCC.DataSource = dt;
            dgvCC.Columns[0].Visible = false;
            dgvCC.Columns[1].Visible = false;
            dgvCC.Columns[2].Visible = false;
            dgvCC.Columns[5].Visible = false;
            Calcular(dt);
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
            txtSaldoActual.Text = diferencia.ToString("N2");
        }

        //PDF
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
        private async void btnPdf_Click(object sender, EventArgs e)
        {

            if (cmbClientes.Text != "")
            {

                string rutaSistema = AppDomain.CurrentDomain.BaseDirectory;
                string rutaBase = Path.Combine(rutaSistema, "PDF");

                string carpetaCtasCorrientes = Path.Combine(rutaBase, "CtaCorrientes");

                string nombre = cmbClientes.Text;
                // 📁 Crear carpetas

                Directory.CreateDirectory(carpetaCtasCorrientes);
                // 📅 Fecha
                string fecha = DateTime.Now.ToString("dd-MM-yyyy");



                // 📄 PDFs individuales
                string rutaArchivo = Path.Combine(
                carpetaCtasCorrientes,
                    $"CTACorriente_Cliente_{nombre}_{fecha}.pdf"
                );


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

                    string clienteInfo = cmbClientes.Text;
                    if (eventosFiltrados.Count > 0)
                    {
                        GenerarPDF(eventosFiltrados, rutaArchivo, clienteInfo);


                        DialogResult resultado = MessageBox.Show(
                           "¿Desea enviar el PDF por WhatsApp?",
                           "Envío de PDF",
                           MessageBoxButtons.YesNo,
                           MessageBoxIcon.Question
                       );

                        bool enviarPDF = resultado == DialogResult.Yes;

                        if (enviarPDF)
                        {
                            // Enviar por WhatsApp CLIENTE
                            try
                            {
                                var api = new WhatsAppService();

                                var uploadResult = await api.SubirArchivoWhatsApp(rutaArchivo);

                                dynamic json = JsonConvert.DeserializeObject(uploadResult);
                                string mediaId = json.id;

                                string telefonoCliente = "54" + txtTelefono.Text;

                                var envio1 = await api.EnviarWhatsAppPDFTemplate(telefonoCliente, mediaId, txtClienteNombre.Text);
                            }
                            catch (Exception ex)
                            {

                            }
                        }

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
            else
            {
                MessageBox.Show("Seleccione un cliente primero");
            }
        }

        private void FrmCuentaCorienteCliente_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true;
            this.ActiveControl = null; // Ningún control con foco
            dtpFechaRecibo.Value = DateTime.Now;
            dtpDesde.Value = DateTime.Today.AddMonths(-1);
            dtpHasta.Value = DateTime.Today.AddDays(1).AddSeconds(-1);
            cmbFiltro.SelectedIndex = 2;
            cmbTipoMovimiento.SelectedIndex = 2;
            chkUltimo.Checked = false;
            txtImportePago.Focus();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            System.Windows.Forms.Control ctrl = this.ActiveControl;
            if (ctrl == null) return base.ProcessCmdKey(ref msg, keyData);

            // ❌ No entrar en botones ni grillas
            if (ctrl is System.Windows.Forms.Button || ctrl is System.Windows.Forms.DataGridView)
                return base.ProcessCmdKey(ref msg, keyData);

            // ✅ Mantener ↑ ↓ en ComboBox
            if (ctrl is System.Windows.Forms.ComboBox)
            {
                if (keyData == Keys.Up || keyData == Keys.Down)
                    return base.ProcessCmdKey(ref msg, keyData);
            }

            switch (keyData)
            {
                case Keys.Left:
                    MoverDireccion(ctrl, Direccion.Izquierda);
                    return true;
                case Keys.Right:
                    MoverDireccion(ctrl, Direccion.Derecha);
                    return true;
                case Keys.Up:
                    MoverDireccion(ctrl, Direccion.Arriba);
                    return true;
                case Keys.Down:
                    MoverDireccion(ctrl, Direccion.Abajo);
                    return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private enum Direccion { Izquierda, Derecha, Arriba, Abajo }

        private void MoverDireccion(System.Windows.Forms.Control actual, Direccion dir)
        {
            var todos = GetAllControls(this)
                .Where(c => EsVisibleEnPantalla(c) && c.Enabled && c.CanSelect && !(c is System.Windows.Forms.Button) && !(c is System.Windows.Forms.DataGridView))
                .ToList();

            var actualPos = actual.PointToScreen(System.Drawing.Point.Empty);
            System.Windows.Forms.Control candidato = null;
            double mejorDistancia = double.MaxValue;

            foreach (var c in todos)
            {
                if (c == actual) continue;
                var pos = c.PointToScreen(System.Drawing.Point.Empty);
                double dx = pos.X - actualPos.X;
                double dy = pos.Y - actualPos.Y;

                switch (dir)
                {
                    case Direccion.Izquierda:
                        if (dx < 0 && Math.Abs(dy) < actual.Height * 1.2)
                        {
                            double dist = Math.Sqrt(dx * dx + dy * dy);
                            if (dist < mejorDistancia)
                            {
                                mejorDistancia = dist;
                                candidato = c;
                            }
                        }
                        break;

                    case Direccion.Derecha:
                        if (dx > 0 && Math.Abs(dy) < actual.Height * 1.2)
                        {
                            double dist = Math.Sqrt(dx * dx + dy * dy);
                            if (dist < mejorDistancia)
                            {
                                mejorDistancia = dist;
                                candidato = c;
                            }
                        }
                        break;


                }
            }

            if (candidato != null)
                candidato.Focus();
        }

        private IEnumerable<System.Windows.Forms.Control> GetAllControls(System.Windows.Forms.Control container)
        {
            foreach (System.Windows.Forms.Control c in container.Controls)
            {
                yield return c;
                foreach (System.Windows.Forms.Control child in GetAllControls(c))
                    yield return child;
            }
        }

        private bool EsVisibleEnPantalla(System.Windows.Forms.Control ctrl)
        {
            if (!ctrl.Visible) return false;
            System.Windows.Forms.Control parent = ctrl.Parent;
            while (parent != null)
            {
                if (!parent.Visible)
                    return false;
                parent = parent.Parent;
            }
            return true;
        }

        // ======================================================
        // 🔹 COLORES DE FOCO PARA TEXTBOX
        // ======================================================

        private void AplicarEventosFoco(System.Windows.Forms.Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                // 🔹 Guna2TextBox (foco + formato decimal)
                if (ctrl is Guna2TextBox gunaTxt)
                {
                    gunaTxt.Enter += TextBox_Enter;
                    gunaTxt.Leave += TextBox_Leave;

                }

                if (ctrl.HasChildren)
                    AplicarEventosFoco(ctrl);
            }
        }


        private void TextBox_Enter(object sender, EventArgs e)
        {
            if (sender is Guna2TextBox txt)
            {
                txt.BackColor = System.Drawing.Color.White;
                txt.SelectAll(); // ✅ Selecciona todo el texto cuando recibe el foco
            }
        }

        private void TextBox_Leave(object sender, EventArgs e)
        {
            if (sender is Guna2TextBox txt)
                txt.BackColor = System.Drawing.Color.FromArgb(74, 144, 226);
        }

        private void dgvCC_SelectionChanged(object sender, EventArgs e)
        {

        }

        private void dtpDesde_ValueChanged(object sender, EventArgs e)
        {
            if (cargando) return;
            FiltrarPorFechas();
        }

        private void dtpHasta_ValueChanged(object sender, EventArgs e)
        {
            if (cargando) return;
            FiltrarPorFechas();
        }

        private void chkUltimo_CheckedChanged(object sender, EventArgs e)
        {
            if (!int.TryParse(txtClienteID.Text, out int clienteId))
                return;

            bool desdeUltimoSaldoCero = chkUltimo.Checked;

            DataTable dt = bllcc.GetCC(clienteId, desdeUltimoSaldoCero);

            dgvCC.DataSource = null;
            dgvCC.DataSource = dt;

            Calcular(dt);

            lblCCVacio.Text = dt.Rows.Count == 0
                ? "No hay movimientos para mostrar."
                : "";
        }

        private void cmbFiltro_SelectedIndexChanged(object sender, EventArgs e)
        {
            DateTime hoy = DateTime.Today;

            switch (cmbFiltro.SelectedItem.ToString())
            {
                case "Hoy":
                    dtpDesde.Value = hoy;
                    dtpHasta.Value = hoy;
                    break;

                case "Mes actual":
                    dtpDesde.Value = new DateTime(hoy.Year, hoy.Month, 1);
                    dtpHasta.Value = dtpDesde.Value.AddMonths(1).AddDays(-1);
                    break;

                case "Mes anterior":
                    DateTime mesAnterior = hoy.AddMonths(-1);
                    dtpDesde.Value = new DateTime(mesAnterior.Year, mesAnterior.Month, 1);
                    dtpHasta.Value = dtpDesde.Value.AddMonths(1).AddDays(-1);
                    break;

                case "Últimos 3 meses":
                    dtpDesde.Value = hoy.AddMonths(-3);
                    dtpHasta.Value = hoy;
                    break;

                case "Últimos 6 meses":
                    dtpDesde.Value = hoy.AddMonths(-6);
                    dtpHasta.Value = hoy;
                    break;

                case "Año actual":
                    dtpDesde.Value = new DateTime(hoy.Year, 1, 1);
                    dtpHasta.Value = new DateTime(hoy.Year, 12, 31);
                    break;

                case "Todo":
                    dtpDesde.Value = new DateTime(2000, 1, 1);
                    dtpHasta.Value = hoy;
                    break;
            }
        }

        private (int MovimientoId, string TipoMovimiento, decimal Importe, int? ReciboId)? ObtenerMovimiento()
        {
            if (dgvCC.SelectedRows.Count == 0)
                return null;

            DataGridViewRow row = dgvCC.SelectedRows[0];

            int movimientoId = Convert.ToInt32(row.Cells["CuentaCorriente_ID"].Value);

            int? reciboId = row.Cells["Recibo_ID"].Value != DBNull.Value
                ? Convert.ToInt32(row.Cells["Recibo_ID"].Value)
                : (int?)null;

            decimal debe = row.Cells["Debe"].Value != DBNull.Value
                ? Convert.ToDecimal(row.Cells["Debe"].Value)
                : 0m;

            decimal haber = row.Cells["Haber"].Value != DBNull.Value
                ? Convert.ToDecimal(row.Cells["Haber"].Value)
                : 0m;

            string tipoMovimiento;
            decimal importe;

            if (debe > 0)
            {
                tipoMovimiento = "D";
                importe = debe;
            }
            else
            {
                tipoMovimiento = "H";
                importe = haber;
            }

            return (movimientoId, tipoMovimiento, importe, reciboId);
        }


        private void btnRegistrarPago_Click(object sender, EventArgs e)
        {
            if (cmbClientes.SelectedValue == null)
                return;

            // 🔹 CONFIRMACIÓN ANTES DE PROCESAR
            DialogResult confirmResult = MessageBox.Show(
                  "¿Deseas confirmar?",
                  "Confirmar venta",
                  MessageBoxButtons.YesNoCancel,       // ✅ Incluye Cancelar (ESC, X, retroceder)
                  MessageBoxIcon.Question,
                  MessageBoxDefaultButton.Button1      // ENTER = Sí
              );

            // 🔸 Si no elige “Sí” explícitamente, se considera cancelado
            if (confirmResult != DialogResult.Yes)
            {
                return;
            }


            if (dtpFechaRecibo.Value.Date > DateTime.Today)
            {
                MessageBox.Show("La fecha del recibo no puede ser futura");
                return;
            }

            string TipoMov = "";
            string extencion = "";

            if (cmbTipoMovimiento.SelectedIndex == 0)
            {
                TipoMov = "D";
            }
            else if (cmbTipoMovimiento.SelectedIndex == 1)
            {
                TipoMov = "H";
            }
            else
            {
                TipoMov = "H";
                extencion = "RC-";
            }


            if (!decimal.TryParse(txtImportePago.Text, out decimal importe) || importe <= 0)
            {
                MessageBox.Show("Importe inválido");
                return;
            }

            int vendedorId = Convert.ToInt32(cmbClientes.SelectedValue);

            DateTime FechaPago = dtpFechaRecibo.Value.Date;

            if (cmbTipoMovimiento.SelectedIndex == 2)
            {
                using (var frm = new md_SeleccionarVentaPendiente(
                  Convert.ToInt32(txtClienteID.Text), Convert.ToDecimal(txtImportePago.Text)))
                {
                    if (frm.ShowDialog() != DialogResult.OK)
                        return;

                    var seleccion = frm.Seleccion;

                    Recibo rp = new Recibo
                    {
                        Cliente_ID = Convert.ToInt32(txtClienteID.Text),
                        FechaRecibo = FechaPago,
                        Importe = Convert.ToDecimal(txtImportePago.Text),
                        CodigoCliente = "CL-" + txtClienteID.Text,
                        Observaciones = txtReferencia.Text
                    };

                    txtImportePago.Text = rp.Importe.ToString();

                    DataTable dtDetalle = new DataTable();
                    dtDetalle.Columns.Add("Operacion_ID", typeof(int));
                    dtDetalle.Columns.Add("ImporteAplicado", typeof(decimal));
                    dtDetalle.Columns.Add("NroVenta", typeof(string));

                    foreach (var item in seleccion)
                    {
                        dtDetalle.Rows.Add(item.OperacionId, item.ImporteAplicado, item.NroVenta);
                    }

                    bllrecibo.InsertRecibo(rp, dtDetalle, SessionManager.CajaAcutalID);
                }
            }
            else if (cmbTipoMovimiento.SelectedIndex == 3)
            {
                Recibo rp = new Recibo
                {
                    Cliente_ID = Convert.ToInt32(txtClienteID.Text),
                    FechaRecibo = FechaPago,
                    Importe = importe,
                    CodigoCliente = "PR-" + Convert.ToInt32(txtClienteID.Text),
                    Observaciones = "Pago de saldo inicial",
                };

                bllrecibo.GuardarReciboSinDetalle(rp);
            }
            else
            {
                int reciboID = bllcc.RegistrarMovimiento("C",
                     vendedorId,
                     TipoMov,
                     importe,
                     extencion + txtReferencia.Text,
                     FechaPago
                 );
            }

            MessageBox.Show("Movimiento registrado correctamente");

            txtImportePago.Clear();
            txtReferencia.Clear();


            int.TryParse(txtClienteID.Text, out int cliente_id);

            bool desdeUltimoSaldoCero = chkUltimo.Checked;

            CargarDatos(cliente_id, desdeUltimoSaldoCero);
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            // 🔹 CONFIRMACIÓN ANTES DE PROCESAR
            DialogResult confirmResult = MessageBox.Show(
                  "¿Deseas confirmar?",
                  "Confirmar venta",
                  MessageBoxButtons.YesNoCancel,       // ✅ Incluye Cancelar (ESC, X, retroceder)
                  MessageBoxIcon.Question,
                  MessageBoxDefaultButton.Button1      // ENTER = Sí
              );

            // 🔸 Si no elige “Sí” explícitamente, se considera cancelado
            if (confirmResult != DialogResult.Yes)
            {
                return;
            }


            var mov = ObtenerMovimiento();

            if (mov == null)
            {
                MessageBox.Show("Seleccione un movimiento");
                return;
            }

            int clienteID = Convert.ToInt32(cmbClientes.SelectedValue);
            bool desdeUltimoSaldoCero = chkUltimo.Checked;

            if (mov.Value.ReciboId.HasValue)
            {
                if (MessageBox.Show(
              "El recibo seleccionado NO puede editarse.\n" +
              "Será ANULADO y deberá cargarse uno nuevo.\n\n¿Desea continuar?",
              "Modificar recibo",
              MessageBoxButtons.YesNo,
              MessageBoxIcon.Warning) != DialogResult.Yes)
                    return;

                // 1️⃣ Anular el recibo
                bllrecibo.AnularRecibo(mov.Value.ReciboId.Value);

                // 2️⃣ Preparar la UI para cargar uno nuevo
                PrepararNuevoRecibo(mov.Value.Importe);

                // 3️⃣ Refrescar grilla
                CargarDatos(clienteID, desdeUltimoSaldoCero);

                return;
            }

            if (MessageBox.Show(
                "¿Confirma la Modificacion el movimiento?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
                return;



            bllcc.UpdateMov(clienteID, Convert.ToDecimal(txtImportePago.Text), txtReferencia.Text, dtpFechaRecibo.Value, mov.Value.MovimientoId, mov.Value.TipoMovimiento, "C");

            CargarDatos(clienteID, desdeUltimoSaldoCero);

            txtImportePago.Clear();
            txtReferencia.Clear();
        }


        private void PrepararNuevoRecibo(decimal importeAnterior)
        {
            txtImportePago.Text = importeAnterior.ToString("0.00");
            txtReferencia.Clear();
            txtMovID.Clear();

            // Forzar tipo recibo
            cmbTipoMovimiento.SelectedIndex = 2; // el índice de "Recibo"

            MessageBox.Show(
                "Ingrese los datos del nuevo recibo y confirme.",
                "Nuevo recibo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            // 🔹 CONFIRMACIÓN ANTES DE PROCESAR
            DialogResult confirmResult = MessageBox.Show(
                  "¿Deseas confirmar?",
                  "Confirmar venta",
                  MessageBoxButtons.YesNoCancel,       // ✅ Incluye Cancelar (ESC, X, retroceder)
                  MessageBoxIcon.Question,
                  MessageBoxDefaultButton.Button1      // ENTER = Sí
              );

            // 🔸 Si no elige “Sí” explícitamente, se considera cancelado
            if (confirmResult != DialogResult.Yes)
            {
                return;
            }

            var mov = ObtenerMovimiento();

            if (mov == null)
            {
                MessageBox.Show("Seleccione un movimiento");
                return;
            }
            int clienteID = Convert.ToInt32(cmbClientes.SelectedValue);

            bool desdeUltimoSaldoCero = chkUltimo.Checked;

            if (mov.Value.ReciboId.HasValue)
            {
                if (MessageBox.Show(
                  "El recibo será ANULADO.\n¿Desea continuar?",
                  "Confirmar",
                  MessageBoxButtons.YesNo,
                  MessageBoxIcon.Warning) != DialogResult.Yes)
                    return;

                bllrecibo.AnularRecibo(mov.Value.ReciboId.Value);
            }
            else
            {
                if (MessageBox.Show(
                   "¿Confirma eliminar el movimiento?",
                   "Confirmar",
                   MessageBoxButtons.YesNo,
                   MessageBoxIcon.Question) != DialogResult.Yes)
                    return;


                bllcc.DeleteMov(clienteID, mov.Value.MovimientoId, "C");
            }

            CargarDatos(clienteID, desdeUltimoSaldoCero);
            txtImportePago.Clear();
            txtReferencia.Clear();
        }

        private void dgvCC_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvCC.Rows[e.RowIndex];

            string descripcion = row.Cells["Descripcion"].Value?.ToString() ?? "";

            if (descripcion.Contains("VT"))
            {
                MessageBox.Show("Solo pueden editarse movimientos");
                return;
            }

            int movimientoId = Convert.ToInt32(row.Cells["CuentaCorriente_ID"].Value);

            decimal debe = row.Cells["Debe"].Value != DBNull.Value
                            ? Convert.ToDecimal(row.Cells["Debe"].Value)
                            : 0m;

            decimal haber = row.Cells["Haber"].Value != DBNull.Value
                            ? Convert.ToDecimal(row.Cells["Haber"].Value)
                            : 0m;

            decimal importe;
            int tipoMovimiento;

            if (debe > 0)
            {
                importe = debe;
                tipoMovimiento = 0;
            }
            else
            {
                importe = haber;
                tipoMovimiento = 1;
            }

            txtMovID.Text = movimientoId.ToString();
            txtImportePago.Text = importe.ToString("0.00");
            txtReferencia.Text = descripcion;
            dtpFechaRecibo.Value = Convert.ToDateTime(row.Cells["FechaRegistro"].Value);

            // Si tenés combo o radio button
            cmbTipoMovimiento.SelectedIndex = tipoMovimiento;
        }

        private void cmbClientes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbClientes.SelectedItem is DataRowView row)
            {
                txtClienteID.Text = row["Cliente_ID"].ToString();
                txtTelefono.Text = row["Telefono"].ToString();
                txtClienteNombre.Text = row["Nombre"].ToString();

                // cargar la cuenta corriente
                lblCCVacio.Text = "";
                int cliente_id;
                if (int.TryParse(txtClienteID.Text, out cliente_id))
                {
                    bool desdeUltimoSaldoCero = chkUltimo.Checked;
                    CargarDatos(cliente_id, desdeUltimoSaldoCero);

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

        private void panelFiltros_Paint(object sender, PaintEventArgs e)
        {

        }

        private void FrmCuentaCorienteCliente_Shown(object sender, EventArgs e)
        {
            this.KeyPreview = true;
            this.ActiveControl = null; // Ningún control con foco
            txtImportePago.Focus();
        }

        private void txtImportePago_Leave_1(object sender, EventArgs e)
        {
            string nroBien = txtImportePago.Text.Replace(".", ",");

            txtImportePago.Text = nroBien;
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            txtImportePago.Clear();
            txtReferencia.Clear();
        }
    }
}
