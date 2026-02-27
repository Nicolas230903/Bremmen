using BE;
using BE.Entidades;
using BE.NET8.Entidades;
using BLL.Negocio;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Markbal.Modales;
using Service;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;

//using System.Web.ModelBinding;
using System.Windows.Forms;
using VACC;
using Font = iTextSharp.text.Font;
using Rectangle = iTextSharp.text.Rectangle;

namespace Markbal
{
    public partial class frm_Recibo : Form, IconfirmarSalida
    {
        BLL_Recibo reciboBll = new BLL_Recibo();
        Recibo rc = new Recibo();
        BLL_Clientes ClienteBll = new BLL_Clientes();
        public bool hayCambios = false;
        DataTable dt;
        public frm_Recibo()
        {
            InitializeComponent();
        }

        void GetClientes()
        {
            dt = ClienteBll.GetClientesActivos();
            cmbClientes.DataSource = dt;
            cmbClientes.DisplayMember = "Nombre";
            cmbClientes.ValueMember = "Cliente_ID";
        }

        void GetPresupuestos(int clienteid)
        {
            DataTable dtPendientes = reciboBll.GetFacturasPendientes(clienteid);

            dgvPresupuestos.DataSource = null;
            dgvPresupuestos.DataSource = dtPendientes;

            // Ajustar columnas

            dgvPresupuestos.Columns["Operacion_ID"].Visible = false;
            dgvPresupuestos.Columns["Tipo"].HeaderText = "Tipo";
            dgvPresupuestos.Columns["NroComprobante"].HeaderText = "Nro";
            dgvPresupuestos.Columns["FechaRegistro"].HeaderText = "Fecha";
            dgvPresupuestos.Columns["Total"].HeaderText = "Monto";
            dgvPresupuestos.Columns["Pagado"].HeaderText = "Pagado";
            dgvPresupuestos.Columns["Pendiente"].HeaderText = "Pendiente";
            dgvPresupuestos.Columns["Estado"].HeaderText = "Estado";

            // 🔹 Agregar columna editable para importe aplicado
            if (!dgvPresupuestos.Columns.Contains("ImporteAplicado"))
            {
                DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
                col.Name = "ImporteAplicado";
                col.HeaderText = "Importe a pagar";
                col.ValueType = typeof(decimal);
                dgvPresupuestos.Columns.Add(col);
            }

            if (!dgvPresupuestos.Columns.Contains("FechaRecibo"))
            {
                DataGridViewTextBoxColumn colFecha = new DataGridViewTextBoxColumn();
                colFecha.Name = "FechaRecibo";
                colFecha.HeaderText = "Fecha Recibo";
                colFecha.DataPropertyName = "FechaRecibo"; // si viene del DataSource
                colFecha.Width = 100;
                colFecha.DefaultCellStyle.Format = "dd/MM/yyyy";
                colFecha.ValueType = typeof(DateTime);

                dgvPresupuestos.Columns.Add(colFecha);
            }

        }

        private void frm_Venta_Shown(object sender, EventArgs e)
        {
            this.KeyPreview = true;
            this.ActiveControl = null;
        }
        //private DateTime _ultimoEnter = DateTime.MinValue;
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {

            // ⚡️ Teclas funcionales originales del presupuesto
            if (keyData == Keys.Enter)
            {

                btnAgregar.PerformClick();

                return true;
            }

            if (keyData == Keys.Escape)
            {
                var result = MessageBox.Show("¿Seguro que quieres limpiar?",
                                             "Cancelar",
                                             MessageBoxButtons.YesNo,
                                             MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    GetClientes();
                    txtImporte.Clear();
                }
                return true;
            }


            return base.ProcessCmdKey(ref msg, keyData);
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

                // 🔹 Cargar los presupuestos pendientes
                int clienteId = Convert.ToInt32(row["Cliente_ID"]);

                GetPresupuestos(clienteId);
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)

        {
            if (cmbClientes.SelectedItem == null) return;
            if (string.IsNullOrEmpty(txtImporte.Text)) return;

            var cellValue = dgvPresupuestos.SelectedRows[0].Cells["FechaRecibo"].Value;

            if (cellValue == null || cellValue == DBNull.Value)
            {
                MessageBox.Show("Ingrese la fecha correspondiente.");
                return;
            }

            DateTime fechaRecibo = Convert.ToDateTime(cellValue);

            decimal ImportePagado;
            // Tomar el ID del recibo de la fila seleccionada

            int reciboId = 0;

            if (dgvPresupuestos.SelectedRows.Count > 0)
            {
                object valor = dgvPresupuestos.SelectedRows[0].Cells["Recibo_ID"].Value;

                if (valor != null && valor != DBNull.Value)
                {
                    reciboId = Convert.ToInt32(valor);
                }
            }

            if (reciboId > 0)
            {
                var confirm = MessageBox.Show("¿Está seguro que desea modificar este recibo?",
                                                       "Confirmar modificacion",
                                                       MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    try
                    {
                        if (txtImporte.Text == "0,00")
                        {
                            ImportePagado = Convert.ToDecimal(dgvPresupuestos.SelectedRows[0].Cells["Pagado"].Value);
                        }
                        else
                        {
                            ImportePagado = Convert.ToDecimal(txtImporte.Text);
                        }

                        Recibo rc = new Recibo
                        {
                            Cliente_ID = Convert.ToInt32(txtCliente_ID.Text),
                            FechaRecibo = fechaRecibo,
                            Importe = Convert.ToDecimal(txtImporte.Text),
                            NroRecibo = Guid.NewGuid().ToString().Substring(0, 8),
                            CodigoCliente = txtCodigoCliente.Text.ToString(),
                            Observaciones = "Generado desde el sistema"
                        };

                        DataTable dtDetalle = new DataTable();
                        dtDetalle.Columns.Add("Operacion_ID", typeof(int));
                        dtDetalle.Columns.Add("ImporteAplicado", typeof(decimal));
                        dtDetalle.Columns.Add("NroVenta", typeof(string));

                        foreach (DataGridViewRow row in dgvPresupuestos.Rows)
                        {
                            if (row.IsNewRow) continue;

                            // leer el importe aplicado
                            decimal importeAplicado = 0;
                            if (row.Cells["ImporteAplicado"].Value != null &&
                             decimal.TryParse(row.Cells["ImporteAplicado"].Value.ToString(), out importeAplicado) &&
                             importeAplicado != 0)   // 👈 ahora aceptamos negativos
                            {
                                decimal Total = Convert.ToDecimal(row.Cells["Total"].Value);

                                // solo validás cuando es positivo que no supere el pendiente
                                if (importeAplicado > 0 && importeAplicado > Total)
                                {
                                    MessageBox.Show($"El importe ingresado ({importeAplicado:N2}) supera el saldo Total ({Total:N2}) en el comprobante {row.Cells["NroComprobante"].Value}.",
                                                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    return;
                                }

                                dtDetalle.Rows.Add(
                                    Convert.ToInt32(row.Cells["Operacion_ID"].Value),
                                    importeAplicado,
                                    row.Cells["NroComprobante"].Value
                                );
                            }

                        }

                        reciboBll.ModificarRecibo(reciboId, ImportePagado, fechaRecibo);

                        MessageBox.Show("Recibo modificado correctamente.",
                                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        GetPresupuestos(Convert.ToInt32(txtCliente_ID.Text));
                        txtImporte.Text = "0,00";

                        Generar(
                           rc,
                           dtDetalle,
                           cmbClientes.Text
                       );
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al anular el recibo: " + ex.Message,
                                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {


                Recibo rc = new Recibo
                {
                    Cliente_ID = Convert.ToInt32(txtCliente_ID.Text),
                    FechaRecibo = fechaRecibo,
                    Importe = Convert.ToDecimal(txtImporte.Text),
                    NroRecibo = Guid.NewGuid().ToString().Substring(0, 8), // 👈 reemplazar por correlativo real más adelante
                    CodigoCliente = txtCodigoCliente.Text.ToString(),
                    Observaciones = "Generado desde el sistema"
                };

                // detalle → armo desde el grid
                DataTable dtDetalle = new DataTable();
                dtDetalle.Columns.Add("Operacion_ID", typeof(int));
                dtDetalle.Columns.Add("ImporteAplicado", typeof(decimal));
                dtDetalle.Columns.Add("NroVenta", typeof(string));

                foreach (DataGridViewRow row in dgvPresupuestos.Rows)
                {
                    if (row.IsNewRow) continue;

                    // leer el importe aplicado
                    decimal importeAplicado = 0;
                    if (row.Cells["ImporteAplicado"].Value != null &&
                     decimal.TryParse(row.Cells["ImporteAplicado"].Value.ToString(), out importeAplicado) &&
                     importeAplicado != 0)   // 👈 ahora aceptamos negativos
                    {
                        decimal pendiente = Convert.ToDecimal(row.Cells["Pendiente"].Value);

                        // solo validás cuando es positivo que no supere el pendiente
                        if (importeAplicado > 0 && importeAplicado > pendiente)
                        {
                            MessageBox.Show($"El importe ingresado ({importeAplicado:N2}) supera el saldo pendiente ({pendiente:N2}) en el comprobante {row.Cells["NroComprobante"].Value}.",
                                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        dtDetalle.Rows.Add(
                            Convert.ToInt32(row.Cells["Operacion_ID"].Value),
                            importeAplicado,
                            row.Cells["NroComprobante"].Value
                        );
                    }

                }

                if (dtDetalle.Rows.Count == 0)
                {
                    MessageBox.Show("Debe ingresar al menos un importe válido en la columna 'Importe a pagar'.",
                                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string tipo = "RC";

                using (var modal = new md_formaPago(tipo, rc, dtDetalle))
                {
                    if (modal.ShowDialog() == DialogResult.OK)
                    {

                        MessageBox.Show($"Recibo guardado correctamente", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);


                    }
                }

                txtImporte.Clear();

                GetPresupuestos(Convert.ToInt32(txtCliente_ID.Text));

                Generar(
                            rc,
                            dtDetalle,
                            cmbClientes.Text
                        );


            }
        }

        public static void Generar(Recibo rc, DataTable detalle,string cc)
        {
            BLL_Recibo bllrecibo = new BLL_Recibo();

            var Recibo = bllrecibo.GetRecibo(rc.Cliente_ID);


            string rutaBase = Path.Combine(
                         Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                         "Google Drive",
                         "Mi unidad",
                         "PDF"
                     );

            // 📂 Carpetas del sistema
            string carpetaRecibo = Path.Combine(rutaBase, "Recibo");

            // 📁 Crear carpetas
            Directory.CreateDirectory(carpetaRecibo);

            // 📅 Fecha
            string fecha = DateTime.Now.ToString("dd-MM-yyyy");

            // 📄 PDFs individuales
            string rutaArchivo = Path.Combine(
            carpetaRecibo,
                $"Recibo_{Recibo.NroRecibo}_{fecha}.pdf"
            );


            Document doc = new Document(PageSize.A4, 40, 40, 40, 40);
            PdfWriter writer = PdfWriter.GetInstance(doc, new FileStream(rutaArchivo, FileMode.Create));
            doc.Open();

            // ================= FUENTES =================
            Font titulo = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16);
            Font normal = FontFactory.GetFont(FontFactory.HELVETICA, 10);
            Font bold = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10);

            // ================= ENCABEZADO =================
            PdfPTable head = new PdfPTable(2);
            head.WidthPercentage = 100;
            head.SetWidths(new float[] { 70, 30 });

            PdfPCell cIzq = new PdfPCell();
            cIzq.Border = Rectangle.NO_BORDER;
            cIzq.AddElement(new Paragraph("VACC Distribuidora", bold));
            cIzq.AddElement(new Paragraph("RECIBO DE COBRANZA", titulo));

            PdfPCell cDer = new PdfPCell();
            cDer.Border = Rectangle.NO_BORDER;
            cDer.HorizontalAlignment = Element.ALIGN_RIGHT;
            cDer.AddElement(new Paragraph($"Nº {Recibo.NroRecibo}", bold));
            cDer.AddElement(new Paragraph($"Fecha: {rc.FechaRecibo:dd/MM/yyyy}", normal));

            head.AddCell(cIzq);
            head.AddCell(cDer);

            doc.Add(head);
            doc.Add(new Paragraph(" "));

            // ================= DATOS CLIENTE =================
            PdfPTable tblCabecera = new PdfPTable(2);
            tblCabecera.WidthPercentage = 100;
            tblCabecera.SetWidths(new float[] { 30, 70 });

            tblCabecera.AddCell(Celda("Cliente:", bold, false));
            tblCabecera.AddCell(Celda(Recibo.ClienteRs, normal, false));

            doc.Add(tblCabecera);
            doc.Add(new Paragraph(" "));

            // ================= DETALLE DE PAGOS =================
            PdfPTable tblDetalle = new PdfPTable(2);
            tblDetalle.WidthPercentage = 100;
            tblDetalle.SetWidths(new float[] { 70, 30 });

            tblDetalle.HeaderRows = 1;

            tblDetalle.AddCell(Celda("VENTA / COMPROBANTE", bold, true));
            tblDetalle.AddCell(Celda("IMPORTE APLICADO", bold, true, Element.ALIGN_RIGHT));

            foreach (DataRow row in detalle.Rows)
            {
                string venta = $"{row["NroVenta"]}";
                decimal importe = Convert.ToDecimal(row["ImporteAplicado"]);

                tblDetalle.AddCell(Celda(venta, normal, true));
                tblDetalle.AddCell(Celda(importe.ToString("N2"), normal, true, Element.ALIGN_RIGHT));
            }

            doc.Add(tblDetalle);
            doc.Add(new Paragraph(" "));

            // ================= TOTAL =================
            PdfPTable tbTotal = new PdfPTable(1);
            tbTotal.WidthPercentage = 100;

            PdfPCell cTotal = new PdfPCell(
                new Phrase($"TOTAL RECIBIDO: $ {rc.Importe:N2}", bold)
            );
            cTotal.HorizontalAlignment = Element.ALIGN_RIGHT;
            cTotal.BorderWidth = 1.5f;
            cTotal.FixedHeight = 30;

            tbTotal.AddCell(cTotal);
            doc.Add(tbTotal);

            doc.Add(new Paragraph(" "));

            // ================= OBSERVACIONES =================
            if (!string.IsNullOrWhiteSpace(rc.Observaciones))
            {
                PdfPCell cObs = new PdfPCell(
                    new Phrase("Observaciones:\n" + rc.Observaciones, normal)
                );
                cObs.BorderWidth = 1.2f;
                cObs.MinimumHeight = 50;

                PdfPTable tbObs = new PdfPTable(1);
                tbObs.WidthPercentage = 100;
                tbObs.AddCell(cObs);

                doc.Add(tbObs);
            }

            doc.Add(new Paragraph("\n\nFirma: ____________________________"));

            doc.Close();
        }

        private static PdfPCell Celda(
            string texto,
            Font fuente,
            bool borde,
            int align = Element.ALIGN_LEFT
        )
        {
            PdfPCell c = new PdfPCell(new Phrase(texto, fuente));
            c.Border = borde ? Rectangle.BOX : Rectangle.NO_BORDER;
            c.HorizontalAlignment = align;
            c.Padding = 5;
            return c;
        }

        private void CalcularImporteTotal()
        {
            decimal total = 0;

            foreach (DataGridViewRow row in dgvPresupuestos.Rows)
            {
                if (row.IsNewRow) continue;

                if (row.Cells["ImporteAplicado"].Value != null &&
                decimal.TryParse(row.Cells["ImporteAplicado"].Value.ToString(), out decimal importe) &&
                importe != 0)   // 👈 ahora suma o resta
                {
                    total += importe;
                }
            }

            txtImporte.Text = total.ToString("N2"); // actualiza el total automáticamente
        }

        private void txtBusquedaCliente_TextChanged(object sender, EventArgs e)
        {
            string filtro = txtBusquedaCliente.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(filtro))
                return;

            foreach (DataRowView item in cmbClientes.Items)
            {
                string razonsocial = item["RazonSocial"].ToString().ToLower();
                string id = item["Cliente_ID"].ToString().ToLower();
                string Cuit = item["CUIT"].ToString().ToLower();
                string DNI = item["DNI"].ToString().ToLower();
                string Codigo = item["Codigo"].ToString().ToLower();

                if (razonsocial.Contains(filtro) || Codigo.Contains(filtro) || Cuit.Contains(filtro) || DNI.Contains(filtro))
                {
                    cmbClientes.SelectedItem = item;
                    break;
                }
            }
        }

        private void dgvPresupuestos_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            CalcularImporteTotal();
        }
        DateTimePicker dtpFecha = new DateTimePicker();

        private void frm_Recibo_Load_1(object sender, EventArgs e)
        {
            foreach (Control c in this.Controls)
            {
                if (c is TextBox txt)
                    txt.TextChanged += (s, ev) => hayCambios = true;
            }
            GetClientes();

            dtpFecha.Format = DateTimePickerFormat.Custom;
            dtpFecha.CustomFormat = "dd/MM/yyyy";
            dtpFecha.Value = DateTime.Now;
            dtpFecha.Visible = false;

            dtpFecha.CloseUp += dtpFecha_CloseUp;
            dtpFecha.TextChanged += dtpFecha_TextChanged;

            dgvPresupuestos.Controls.Add(dtpFecha);
        }

        private void buttonsContainer_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            if (dgvPresupuestos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un recibo para anular.",
                                "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Tomar el ID del recibo de la fila seleccionada
            int reciboId = Convert.ToInt32(dgvPresupuestos.SelectedRows[0].Cells["Recibo_ID"].Value);

            var confirm = MessageBox.Show("¿Está seguro que desea anular este recibo?",
                                          "Confirmar anulación",
                                          MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    // Llamada a la capa de negocio
                    reciboBll.AnularRecibo(reciboId, SessionManager.CajaAcutalID);

                    MessageBox.Show("Recibo anulado correctamente.",
                                    "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Refrescar la grilla
                    GetPresupuestos(Convert.ToInt32(txtCliente_ID.Text));  // 👈 método que recargue los recibos del cliente
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al anular el recibo: " + ex.Message,
                                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void mainPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void clientInfoContainer_Paint(object sender, PaintEventArgs e)
        {

        }

        private void frm_Recibo_Shown(object sender, EventArgs e)
        {
            this.KeyPreview = true;
            this.ActiveControl = null;
            this.Shown += frm_Recibo_Shown;
        }

        private void dgvPresupuestos_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (dgvPresupuestos.Columns[e.ColumnIndex].Name == "FechaRecibo")
            {
                System.Drawing.Rectangle rect =
                    dgvPresupuestos.GetCellDisplayRectangle(
                        e.ColumnIndex,
                        e.RowIndex,
                        true
                    );

                dtpFecha.Size = rect.Size;
                dtpFecha.Location = rect.Location;

                object valor = dgvPresupuestos.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;

                if (valor != null && valor != DBNull.Value)
                    dtpFecha.Value = Convert.ToDateTime(valor);
                else
                    dtpFecha.Value = DateTime.Today;

                dtpFecha.Visible = true;   // 🔥 CLAVE
                dtpFecha.BringToFront();  // 🔥 MUY IMPORTANTE
            }
        }
        private void dtpFecha_CloseUp(object sender, EventArgs e)
        {
            dtpFecha.Visible = false;
        }
        private void dtpFecha_TextChanged(object sender, EventArgs e)
        {
            dgvPresupuestos.CurrentCell.Value = dtpFecha.Value;
        }

        private void dgvPresupuestos_CellLeave(object sender, DataGridViewCellEventArgs e)
        {
            dtpFecha.Visible = false;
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

        private void btnExportarPdf_Click(object sender, EventArgs e)
        {

        }
    }
}
