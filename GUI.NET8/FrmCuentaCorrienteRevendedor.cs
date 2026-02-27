using BLL.NET8.Contabilidad;
using BLL.NET8.Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Windows.Forms;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using Paragraph = iTextSharp.text.Paragraph;
using BE.NET8.Contabilidad;
using BE;
using Font = iTextSharp.text.Font;
using BE.NET8.Entidades;
using Guna.UI2.WinForms;

namespace GUI.NET8
{
    public partial class FrmCuentaCorrienteRevendedor : Form
    {
        BLL_Vendedor bllVendedor = new BLL_Vendedor();
        BLL_CuentaCorrienteRevendedor bllcc = new BLL_CuentaCorrienteRevendedor();
        public FrmCuentaCorrienteRevendedor()
        {
            InitializeComponent();
            cmbRevendedores.DropDownStyle = ComboBoxStyle.DropDownList;

            CargarPeriodos();
            CargarRevendedores();
        }
        void CargarRevendedores()
        {
            DataTable dt = bllVendedor.GetVendedores();

            cmbRevendedores.DisplayMember = "Nombre";
            cmbRevendedores.ValueMember = "Vendedor_ID";
            cmbRevendedores.DataSource = dt;


        }
        void CargarPeriodos()
        {
            cmbFiltro.Items.Clear();
            cmbFiltro.Items.Add("Hoy");
            cmbFiltro.Items.Add("Esta semana");
            cmbFiltro.Items.Add("Este mes");
            cmbFiltro.Items.Add("Otro");

            cmbFiltro.SelectedIndex = 2;
        }
        private void FrmCuentaCorrienteRevendedor_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true;
            this.ActiveControl = null; // Ningún control con foco
            dtpFechaRecibo.Value = DateTime.Now;
            dtpDesde.Value = DateTime.Today.AddMonths(-1);
            dtpHasta.Value = DateTime.Today.AddDays(1).AddSeconds(-1);
            cmbFiltro.SelectedIndex = 2;

            chkUltimo.Checked = false;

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


        private void cmbRevendedores_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbRevendedores.SelectedValue == null)
                return;

            if (cmbRevendedores.SelectedItem is DataRowView row)
            {
                if (row["Tipo"].ToString() == "V")
                {
                    cmbTipoMovimiento.SelectedIndex = 0;
                }
                else
                {
                    cmbTipoMovimiento.SelectedIndex = 2;
                }

                int vendedorId = Convert.ToInt32(cmbRevendedores.SelectedValue);
                CargarCuentaCorriente(vendedorId);
            }
        }

        private void CargarCuentaCorriente(int vendedorId)
        {
            DataTable dt = bllcc.GetCCFiltrada(vendedorId, chkUltimo.Checked);

            dgvCuentaCorriente.DataSource = dt;
            dgvCuentaCorriente.ClearSelection();
            dgvCuentaCorriente.ReadOnly = true;
            dgvCuentaCorriente.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            CalcularSaldo(dt);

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

        private void FiltrarPorFechas()
        {
            int vendedorId = Convert.ToInt32(cmbRevendedores.SelectedValue);

            // Verificar si el ID del cliente es válido
            if (!string.IsNullOrEmpty(vendedorId.ToString()))
            {
                bool desdeUltimoSaldoCero = chkUltimo.Checked;
                DataTable dt = bllcc.GetCCFiltrada(vendedorId, desdeUltimoSaldoCero); // Obtener los datos de la cuenta corriente
                if (dt.Rows.Count > 0)
                {
                    // Definir las fechas de inicio y fin seleccionadas
                    DateTime fechaInicio = dtpDesde.Value;
                    DateTime fechaFin = dtpHasta.Value;

                    // Crear una nueva tabla con los datos filtrados
                    DataTable dtFiltrado = dt.Clone(); // Clona la estructura de la tabla original

                    // Filtrar las filas por la fecha
                    foreach (DataRow row in dt.Rows)
                    {
                        DateTime fechaRegistro = Convert.ToDateTime(row["Fecha"]);
                        if (fechaRegistro >= fechaInicio && fechaRegistro <= fechaFin)
                        {
                            dtFiltrado.ImportRow(row); // Agregar la fila filtrada a la nueva tabla
                        }
                    }

                    // Asignar los datos filtrados al DataGridView
                    dgvCuentaCorriente.DataSource = null;
                    dgvCuentaCorriente.DataSource = dtFiltrado;

                    // Llamar al método de cálculo
                    CalcularSaldo(dtFiltrado);
                }
            }
            else
            {
                MessageBox.Show("Ingrese un ID de cliente válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GenerarPDFCCV(List<CuentaCorrienteRevendedor> CC, string filePath, string clienteInfo)
        {
            Document document = new Document(PageSize.A4, 10, 10, 10, 10);
            // 🔴 ESTO ES OBLIGATORIO
            PdfWriter writer = PdfWriter.GetInstance(
                document,
                new FileStream(filePath, FileMode.Create, FileAccess.Write)
            );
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

            document.Add(headerTable);

            // Espacio debajo del encabezado
            document.Add(new Paragraph("\n"));

            // Información de cliente y fecha
            Paragraph clientInfo = new Paragraph($"Fecha: {DateTime.Now:MMMM dd, yyyy}\nRevendedor: {clienteInfo}", smallFont);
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
                new PdfPCell(new Phrase("Fecha", headerFont)),
                new PdfPCell(new Phrase("Referencia", headerFont)),
                new PdfPCell(new Phrase("Debe", headerFont)),
                new PdfPCell(new Phrase("Haber", headerFont)),
                new PdfPCell(new Phrase("Saldo",headerFont)),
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

                saldoPendiente = evento.Saldo;

                table.AddCell(new PdfPCell(new Phrase(evento.Fecha.ToString("dd/MM/yyyy"), cellFont)) { Padding = 5 });
                table.AddCell(new PdfPCell(new Phrase(evento.Referencia, cellFont)) { Padding = 5 });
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

        }


        private void CalcularSaldo(DataTable dt)
        {
            if (dt.Rows.Count == 0)
            {
                txtSaldoActual.Text = "0.00";
                return;
            }

            decimal saldo = Convert.ToDecimal(
                dt.Rows[dt.Rows.Count - 1]["Saldo"]
            );

            txtSaldoActual.Text = saldo.ToString("0.00");
        }

        private void btnRegistrarPago_Click(object sender, EventArgs e)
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

            if (cmbRevendedores.SelectedValue == null)
                return;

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

            int vendedorId = Convert.ToInt32(cmbRevendedores.SelectedValue);

            DateTime FechaPago = dtpFechaRecibo.Value.Date;

            int reciboID = bllcc.RegistrarMovimiento(
                vendedorId,
                TipoMov,
                importe,
                extencion + txtReferencia.Text,
                FechaPago
            );


            GenerarReciboPagoPDF(
                cmbRevendedores.Text,
                importe,
                txtReferencia.Text,
                FechaPago,
                reciboID
            );

            MessageBox.Show("Pago registrado correctamente");

            txtImportePago.Clear();
            txtReferencia.Clear();

            CargarCuentaCorriente(vendedorId);
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            FiltrarPorFechas();
        }

        private void chkUltimo_CheckedChanged(object sender, EventArgs e)
        {
            if (chkUltimo.Checked)
            {
                cmbFiltro.SelectedItem = "Otro";
                dtpDesde.Enabled = false;
            }
        }

        private void cmbFiltro_SelectedIndexChanged(object sender, EventArgs e)
        {
            DateTime hoy = DateTime.Today;

            switch (cmbFiltro.SelectedItem.ToString())
            {
                case "Hoy":
                    dtpDesde.Value = hoy;
                    dtpHasta.Value = hoy;
                    dtpDesde.Enabled = false;
                    dtpHasta.Enabled = false;
                    break;

                case "Esta semana":
                    // Lunes como inicio de semana
                    int diff = (7 + (hoy.DayOfWeek - DayOfWeek.Monday)) % 7;
                    DateTime inicioSemana = hoy.AddDays(-diff);

                    dtpDesde.Value = inicioSemana;
                    dtpHasta.Value = hoy;
                    dtpDesde.Enabled = false;
                    dtpHasta.Enabled = false;
                    break;

                case "Este mes":
                    DateTime inicioMes = new DateTime(hoy.Year, hoy.Month, 1);

                    dtpDesde.Value = inicioMes;
                    dtpHasta.Value = hoy;
                    dtpDesde.Enabled = false;
                    dtpHasta.Enabled = false;
                    break;

                case "Otro":
                    dtpDesde.Enabled = true;
                    dtpHasta.Enabled = true;
                    break;
            }
        }

        private void GenerarReciboPagoPDF(string revendedor, decimal importe, string referencia, DateTime fechaPago, int reciboID)
        {
            string carpeta = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string archivo = Path.Combine(
                carpeta,
                $"ReciboPago_{revendedor}_{fechaPago:yyyyMMdd}_Nro{reciboID}.pdf"
            );

            Document doc = new Document(PageSize.A4, 30, 30, 30, 30);
            PdfWriter.GetInstance(doc, new FileStream(archivo, FileMode.Create));
            doc.Open();

            doc.Add(new Paragraph("RECIBO DE PAGO",
                FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16)));

            doc.Add(new Paragraph($"Fecha: {fechaPago:dd/MM/yyyy}"));
            doc.Add(new Paragraph($"Revendedor: {revendedor}"));
            doc.Add(new Paragraph($"Importe: $ {importe:0.00}"));
            doc.Add(new Paragraph($"Referencia: {referencia}"));

            doc.Add(new Paragraph("\nFirma: ___________________________"));

            doc.Close();
        }

        private void btnPdf_Click(object sender, EventArgs e)
        {
            string rutaSistema = AppDomain.CurrentDomain.BaseDirectory;
            string rutaBase = Path.Combine(rutaSistema, "PDF");
            // 📂 Carpetas del sistema

            string carpetaCtaCcRevendedor = Path.Combine(rutaBase, "CtaCorrienteRevendedor");
            // 📁 Crear carpetas
            Directory.CreateDirectory(carpetaCtaCcRevendedor);

            string fecha = DateTime.Now.ToString("dd-MM-yyyy");

            string nombre = cmbRevendedores.Text;

            string rutaCCR = Path.Combine(
                carpetaCtaCcRevendedor,
                $"CtaCorrienteRevendedor_{nombre}_{fecha}.pdf"
               );
            // Verificar si el DataSource es un DataTable
            if (dgvCuentaCorriente.DataSource is DataTable dataTable)
            {
                // Convertir el DataTable en una lista de objetos CuentasCorrientes
                List<CuentaCorrienteRevendedor> eventosFiltrados = new List<CuentaCorrienteRevendedor>();

                foreach (DataRow row in dataTable.Rows)
                {
                    eventosFiltrados.Add(new CuentaCorrienteRevendedor
                    {
                        Fecha = Convert.ToDateTime(row["Fecha"]),
                        Referencia = row["Referencia"].ToString(),
                        Debe = Convert.ToDecimal(row["Debe"]),
                        Haber = Convert.ToDecimal(row["Haber"]),
                        Saldo = Convert.ToDecimal(row["saldo"])

                        //SaldoPendiente = Convert.ToDecimal(row["SaldoPendiente"])
                    });
                }

                string clienteInfo = cmbRevendedores.Text;
                if (eventosFiltrados.Count > 0)
                {
                    GenerarPDFCCV(eventosFiltrados, rutaCCR, clienteInfo);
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

        private void chkUltimo_CheckedChanged_1(object sender, EventArgs e)
        {
            int vendedorId = Convert.ToInt32(cmbRevendedores.SelectedValue);

            bool desdeSaldoCero = chkUltimo.Checked;

            DataTable dt = bllcc.GetCCFiltrada(vendedorId, desdeSaldoCero);

            dgvCuentaCorriente.DataSource = dt;
            dgvCuentaCorriente.ClearSelection();

            CalcularSaldo(dt);

            lblCCVacio.Text = dt.Rows.Count == 0
                ? "No hay movimientos para mostrar"
                : "";
        }

        private (int MovimientoId, string TipoMovimiento)? ObtenerMovimiento()
        {
            if (dgvCuentaCorriente.SelectedRows.Count == 0)
                return null;

            return (
                Convert.ToInt32(dgvCuentaCorriente.SelectedRows[0].Cells["Movimiento_ID"].Value),
                dgvCuentaCorriente.SelectedRows[0].Cells["Haber"].Value.ToString()
            );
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



            if (MessageBox.Show(
                "¿Confirma la Modificacion el movimiento?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            int vendedorId = Convert.ToInt32(cmbRevendedores.SelectedValue);

            int resultado = bllcc.UpdateMov(vendedorId, Convert.ToDecimal(txtImportePago.Text), txtReferencia.Text, dtpFechaRecibo.Value, mov.Value.MovimientoId);

            CargarCuentaCorriente(vendedorId);
            Limpiar();
        }

        void Limpiar()
        {
            txtMovID.Clear();
            txtImportePago.Clear();
            txtReferencia.Clear();
        }

        private void dgvCuentaCorriente_SelectionChanged(object sender, EventArgs e)
        {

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

            if (MessageBox.Show(
                "¿Confirma eliminar el movimiento?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            int vendedorId = Convert.ToInt32(cmbRevendedores.SelectedValue);

            int resultado = bllcc.DeleteMov(vendedorId, mov.Value.MovimientoId);

            CargarCuentaCorriente(vendedorId);
            Limpiar();
        }

        private void dgvCuentaCorriente_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvCuentaCorriente.Rows[e.RowIndex];

            string tipo = row.Cells["Referencia"].Value.ToString();


            if (tipo.Contains("VT"))
            {
                MessageBox.Show("Solo pueden editarse recibos");
                return;
            }

            int movimientoId = Convert.ToInt32(row.Cells["Movimiento_ID"].Value);

            txtMovID.Text = movimientoId.ToString();
            txtImportePago.Text = Convert.ToDecimal(row.Cells["Haber"].Value).ToString();
            txtReferencia.Text = row.Cells["Referencia"].Value.ToString();

        }

        private void panelFiltros_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panelHeader_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dtpHasta_ValueChanged(object sender, EventArgs e)
        {
            FiltrarPorFechas();
        }

        private void dtpDesde_ValueChanged(object sender, EventArgs e)
        {
            FiltrarPorFechas();
        }

        private void FrmCuentaCorrienteRevendedor_Shown(object sender, EventArgs e)
        {
            this.KeyPreview = true;
            this.ActiveControl = null; // Ningún control con foco
            txtImportePago.Focus();
        }

        private void txtImportePago_Leave(object sender, EventArgs e)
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
