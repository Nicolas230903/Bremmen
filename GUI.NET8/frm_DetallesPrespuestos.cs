using BE;
using BLL.Negocio;
using iTextSharp.text.pdf;
using iTextSharp.text;
using Markbal.Modales;
using Markbal.Utilidades;
using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using System.Drawing;
using Font = iTextSharp.text.Font;
using Rectangle = iTextSharp.text.Rectangle;
using Image = iTextSharp.text.Image;
//using Markbal.Properties;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.Collections.Generic;
using System.Drawing.Printing;
using BE.Afip;
using BLL.AFIP;
using DocumentFormat.OpenXml.Vml;
using Service;
using iTextSharp.tool.xml.html.head;
using Microsoft.Extensions.Logging;

namespace Markbal
{
    public partial class frm_DetallesPrespuestos : Form
    {
        private BindingSource bindingSource = new BindingSource();
        BLL_Presupuesto bllpresup = new BLL_Presupuesto();
        BLL_Venta ventabll = new BLL_Venta();
        BLL_NotaDebito bllnd = new BLL_NotaDebito();
        BLL_NotasCredito bllnc = new BLL_NotasCredito();

        private string _tipo;

        public frm_DetallesPrespuestos(string tipos)
        {
            InitializeComponent();
            _tipo = tipos;


            if (_tipo == "Tickets")
            {
                rdbtFacturas.Visible = false;
                rdbtNC.Visible = false;
                rdbtND.Visible = false;
            }
            else
            {
                rdbtFacturas.Checked = true;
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

                        if(col.ColumnName.Equals("FechaRegistro", StringComparison.OrdinalIgnoreCase))
                        {
                            condiciones.Add($"CONVERT([{col.ColumnName}], System.String) LIKE '%{textoBusqueda}%'");
                        }                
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
            txtCantidad.Clear();
            txtCUIT.Clear();
            txtRazonSocial.Clear();
            txtEstado_ID.Clear();
            txtMontoTotal.Clear();
            txtFormaPago.Clear();
            txtPago.Clear();
            txtVuelto.Clear();
            txtSubTotal.Clear();
            txtPresupuesto_ID.Clear();
            txtFechaRegistro.Clear();
        }

        private void dgvComprobantes_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvComprobantes.SelectedRows.Count > 0)
            {
                DataGridViewRow SelectedRow = dgvComprobantes.SelectedRows[0];

                if (_tipo == "Tickets")
                {

                    txtPresupuesto_ID.Text = SelectedRow.Cells["Venta_ID"].Value.ToString();
                    txtComprobante.Text = SelectedRow.Cells["NroComprobante"].Value.ToString();
                    txtFechaRegistro.Text = SelectedRow.Cells["FechaRegistro"].Value.ToString();
                    txtRazonSocial.Text = SelectedRow.Cells["RazonSocial"].Value.ToString();
                    txtCUIT.Text = SelectedRow.Cells["CUIT"].Value.ToString();
                    txtSubTotal.Text = SelectedRow.Cells["Productos"].Value.ToString();
                    txtCantidad.Text = SelectedRow.Cells["TotalCantidad"].Value.ToString();
                    txtMontoTotal.Text = SelectedRow.Cells["Total"].Value.ToString();
                    txtProductoId.Text = SelectedRow.Cells["Producto_IDs"].Value.ToString();
                    txtTotalCantidad.Text = SelectedRow.Cells["Cantidades"].Value.ToString();
                    txtPago.Text = SelectedRow.Cells["Pago"].Value.ToString();
                    txtVuelto.Text = SelectedRow.Cells["Vuelto"].Value.ToString();
                    txtFormaPago.Text = SelectedRow.Cells["FormaPago"].Value.ToString();
                    txtCAE.Text = SelectedRow.Cells["CAE"].Value.ToString();
                    txtVtoCAE.Text = SelectedRow.Cells["VtoCae"].Value.ToString();
                }
                else
                {
                    if (rdbtND.Checked)
                    {
                        txtPresupuesto_ID.Text = SelectedRow.Cells["NotaDebito_ID"].Value.ToString();
                        txtComprobante.Text = SelectedRow.Cells["NroComprobante"].Value.ToString();
                        txtFechaRegistro.Text = SelectedRow.Cells["FechaND"].Value.ToString();
                        txtRazonSocial.Text = SelectedRow.Cells["RazonSocial"].Value.ToString();
                        txtCUIT.Text = SelectedRow.Cells["CUIT"].Value.ToString();
                        txtSubTotal.Text = SelectedRow.Cells["Observaciones"].Value.ToString();
                        txtMontoTotal.Text = SelectedRow.Cells["Total"].Value.ToString();
                        txtPago.Text = SelectedRow.Cells["Pago"].Value.ToString();
                        txtVuelto.Text = SelectedRow.Cells["Vuelto"].Value.ToString();
                        txtFormaPago.Text = SelectedRow.Cells["FormaPago"].Value.ToString();
                        txtCAE.Text = SelectedRow.Cells["CAE"].Value.ToString();
                        txtVtoCAE.Text = SelectedRow.Cells["VtoCae"].Value.ToString();
                    }
                    else if (rdbtNC.Checked)
                    {
                        txtPresupuesto_ID.Text = SelectedRow.Cells["NotaCredito_ID"].Value.ToString();
                        txtComprobante.Text = SelectedRow.Cells["NroNC"].Value.ToString();
                        txtFechaRegistro.Text = SelectedRow.Cells["FechaNC"].Value.ToString();
                        txtRazonSocial.Text = SelectedRow.Cells["RazonSocial"].Value.ToString();
                        txtCUIT.Text = SelectedRow.Cells["CUIT"].Value.ToString();
                        txtSubTotal.Text = SelectedRow.Cells["Productos"].Value.ToString();
                        txtCantidad.Text = SelectedRow.Cells["TotalCantidad"].Value.ToString();
                        txtMontoTotal.Text = SelectedRow.Cells["Total"].Value.ToString();
                        txtProductoId.Text = SelectedRow.Cells["Producto_IDs"].Value.ToString();
                        txtTotalCantidad.Text = SelectedRow.Cells["Cantidades"].Value.ToString();
                        txtPago.Text = SelectedRow.Cells["Pago"].Value.ToString();
                        txtVuelto.Text = SelectedRow.Cells["Vuelto"].Value.ToString();
                        txtFormaPago.Text = SelectedRow.Cells["FormaPago"].Value.ToString();
                        txtCAE.Text = SelectedRow.Cells["CAE"].Value.ToString();
                        txtVtoCAE.Text = SelectedRow.Cells["VencimientoCae"].Value.ToString();
                    }
                    else if (rdbtFacturas.Checked)
                    {
                        txtPresupuesto_ID.Text = SelectedRow.Cells["Venta_ID"].Value.ToString();
                        txtComprobante.Text = SelectedRow.Cells["NroComprobante"].Value.ToString();
                        txtFechaRegistro.Text = SelectedRow.Cells["FechaRegistro"].Value.ToString();
                        txtRazonSocial.Text = SelectedRow.Cells["RazonSocial"].Value.ToString();
                        txtCUIT.Text = SelectedRow.Cells["CUIT"].Value.ToString();
                        txtSubTotal.Text = SelectedRow.Cells["Productos"].Value.ToString();
                        txtCantidad.Text = SelectedRow.Cells["TotalCantidad"].Value.ToString();
                        txtMontoTotal.Text = SelectedRow.Cells["Total"].Value.ToString();
                        txtProductoId.Text = SelectedRow.Cells["Producto_IDs"].Value.ToString();
                        txtTotalCantidad.Text = SelectedRow.Cells["Cantidades"].Value.ToString();
                        txtPago.Text = SelectedRow.Cells["Pago"].Value.ToString();
                        txtVuelto.Text = SelectedRow.Cells["Vuelto"].Value.ToString();
                        txtFormaPago.Text = SelectedRow.Cells["FormaPago"].Value.ToString();
                        txtCAE.Text = SelectedRow.Cells["CAE"].Value.ToString();
                        txtVtoCAE.Text = SelectedRow.Cells["VtoCae"].Value.ToString();
                    }
                    else if (rdbPresupuestos.Checked)
                    {
                        txtPresupuesto_ID.Text = SelectedRow.Cells["Presupuesto_ID"].Value.ToString();
                        txtComprobante.Text = SelectedRow.Cells["NroComprobante"].Value.ToString();
                        txtFechaRegistro.Text = SelectedRow.Cells["FechaRegistro"].Value.ToString();
                        txtRazonSocial.Text = SelectedRow.Cells["RazonSocial"].Value.ToString();
                        txtCUIT.Text = SelectedRow.Cells["CUIT"].Value.ToString();
                        txtCodigoCliente.Text = SelectedRow.Cells["Codigo"].Value.ToString();
                        txtSubTotal.Text = SelectedRow.Cells["Productos"].Value.ToString();
                        txtCantidad.Text = SelectedRow.Cells["TotalCantidad"].Value.ToString();
                        txtMontoTotal.Text = SelectedRow.Cells["Total"].Value.ToString();
                        txtProductoId.Text = SelectedRow.Cells["Producto_IDs"].Value.ToString();
                        txtTotalCantidad.Text = SelectedRow.Cells["Cantidades"].Value.ToString();
                        txtBaseImpo.Text = SelectedRow.Cells["BaseImponible"].Value.ToString();
                        txtMontoIva.Text = SelectedRow.Cells["MontoIva"].Value.ToString();
                        txtDesccuentoGen.Text = SelectedRow.Cells["DescuentoGeneralPorc"].Value.ToString();
                    }
                }
            }
        }

        private void ImprimirTicketPresupuesto()
        {
            if (_tipo == "Tickets")
            {
                PrintDocument printDoc = new PrintDocument();
                printDoc.PrinterSettings.PrinterName = "POS80 Printer";

                // Ticket de 80 mm (300px) de ancho y alto 1000px
                PaperSize ticket = new PaperSize("Ticket", 300, 1000);
                printDoc.DefaultPageSettings.PaperSize = ticket;

                DataTable detalla = ventabll.GetProdPrint(Convert.ToInt32(txtPresupuesto_ID.Text));

                printDoc.PrintPage += (sender, e) =>
                {
                    // Fuentes
                    System.Drawing.Font fuenteTitulo = new System.Drawing.Font("Arial", 12, FontStyle.Bold);
                    System.Drawing.Font fuenteNormal = new System.Drawing.Font("Arial", 9, FontStyle.Regular);
                    System.Drawing.Font fuenteBold = new System.Drawing.Font("Arial", 9, FontStyle.Bold);
                    System.Drawing.Font fuenteItalica = new System.Drawing.Font("Arial", 9, FontStyle.Italic);

                    float y = 10;
                    int ancho = ticket.Width;

                    string fecha = "Fecha: " + txtFechaRegistro.Text;
                    e.Graphics.DrawString(fecha, fuenteNormal, Brushes.Black,
                        (ancho - e.Graphics.MeasureString(fecha, fuenteNormal).Width) / 2, y);
                    y += 25;

                    e.Graphics.DrawLine(Pens.Black, 0, y, ancho, y);
                    y += 15;

                    // ---------- ENCABEZADO PRODUCTOS ----------
                    int colProd = 10;   // inicio columna producto
                    int colCant = 130;  // columna cantidad
                    int colUnit = 180;  // columna precio unitario
                    int colSubt = 235;  // columna subtotal

                    e.Graphics.DrawString("Producto", fuenteBold, Brushes.Black, colProd, y);
                    e.Graphics.DrawString("Cant", fuenteBold, Brushes.Black, colCant, y);
                    e.Graphics.DrawString("P.Unit", fuenteBold, Brushes.Black, colUnit, y);
                    e.Graphics.DrawString("Subtot", fuenteBold, Brushes.Black, colSubt, y);
                    y += 25;

                    // ---------- DETALLE PRODUCTOS ----------
                    foreach (DataRow row in detalla.Rows)
                    {
                        string producto = row["Nombre"].ToString();
                        int cantidad = Convert.ToInt32(row["Cantidad"]);
                        decimal precioUnit = Convert.ToDecimal(row["PrecioUnitario"]);
                        decimal subtotal = cantidad * precioUnit;

                        // 🔹 Nombre con salto de línea automático
                        int anchoProd = 110; // ancho reservado para el producto
                        float usadoY = DrawStringMultiline(e.Graphics, producto, fuenteNormal, Brushes.Black, colProd, y, anchoProd);

                        // 🔹 Poner Cant, Precio y Subtotal en la PRIMERA línea del producto
                        e.Graphics.DrawString(cantidad.ToString(), fuenteNormal, Brushes.Black, colCant, y);
                        e.Graphics.DrawString(precioUnit.ToString("0.00"), fuenteNormal, Brushes.Black, colUnit, y);
                        e.Graphics.DrawString(subtotal.ToString("0.00"), fuenteNormal, Brushes.Black, colSubt, y);

                        // Mover Y según espacio usado
                        y += usadoY + 5;
                    }

                    e.Graphics.DrawLine(Pens.Black, 0, y, ancho, y);
                    y += 20;

                    // ---------- TOTALES ----------
                    int colLabel = 10;      // columna de texto
                    int colImporte = 230;   // columna donde terminan los importes

                    string totalTxt = "TOTAL:";
                    string totalVal = txtMontoTotal.Text;
                    e.Graphics.DrawString(totalTxt, fuenteBold, Brushes.Black, colLabel, y);
                    e.Graphics.DrawString(totalVal, fuenteBold, Brushes.Black,
                        colImporte - (int)e.Graphics.MeasureString(totalVal, fuenteBold).Width, y);
                    y += 25;

                    string pagoTxt = "PAGADO:";
                    string pagoVal = txtPago.Text;
                    e.Graphics.DrawString(pagoTxt, fuenteNormal, Brushes.Black, colLabel, y);
                    e.Graphics.DrawString(pagoVal, fuenteNormal, Brushes.Black,
                        colImporte - (int)e.Graphics.MeasureString(pagoVal, fuenteNormal).Width, y);
                    y += 20;

                    string vueltoTxt = "VUELTO:";
                    string vueltoVal = txtVuelto.Text;
                    e.Graphics.DrawString(vueltoTxt, fuenteNormal, Brushes.Black, colLabel, y);
                    e.Graphics.DrawString(vueltoVal, fuenteNormal, Brushes.Black,
                        colImporte - (int)e.Graphics.MeasureString(vueltoVal, fuenteNormal).Width, y);
                    y += 40;

                    // ---------- PIE ----------
                    string gracias = "¡Gracias por su compra!";
                    e.Graphics.DrawString(gracias, fuenteItalica, Brushes.Black,
                        (ancho - e.Graphics.MeasureString(gracias, fuenteItalica).Width) / 2, y);
                };

                printDoc.Print();
            }

        }

        private float DrawStringMultiline(Graphics g, string text, System.Drawing.Font font, Brush brush, float x, float y, int maxWidth)
        {
            string[] palabras = text.Split(' ');
            string linea = "";
            float startY = y;

            foreach (string p in palabras)
            {
                string temp = (linea.Length == 0 ? "" : linea + " ") + p;
                SizeF size = g.MeasureString(temp, font);

                if (size.Width > maxWidth)
                {
                    // Dibujar la línea actual y bajar
                    g.DrawString(linea, font, brush, x, y);
                    y += font.GetHeight() + 2;
                    linea = p;
                }
                else
                {
                    linea = temp;
                }
            }

            // Imprime lo que quedó pendiente
            if (!string.IsNullOrEmpty(linea))
            {
                g.DrawString(linea, font, brush, x, y);
                y += font.GetHeight() + 2;
            }

            return y - startY;
        }


        private void btnGenerarPDF_Click(object sender, EventArgs e)
        {
            if (_tipo == "Tickets")
            {
                if (string.IsNullOrEmpty(Convert.ToInt32(txtPresupuesto_ID.Text).ToString()))
                {
                    MessageBox.Show("Por favor para reimprimir primero tiene que seleccionar un Presupuesto");
                    return;
                }

                if (txtFormaPago.Text == "Efectivo")
                {
                    ImprimirTicketPresupuesto();
                }
                else if (txtFormaPago.Text == "Transferencia" || txtFormaPago.Text == "QR")
                {
                    if (rdbtFacturas.Checked)
                    {

                        BLL_AfipConfig bllafip = new BLL_AfipConfig();

                        var configafip = bllafip.GetDatos();

                        if (configafip != null && configafip.EnviaAfip)
                        {

                            FacturaTicketBLL TicketBLL = new FacturaTicketBLL();

                            FacturaTicket factura = TicketBLL.ObtenerFactura(Convert.ToInt32(txtPresupuesto_ID.Text));

                            FacturaTicketPrinter printer = new FacturaTicketPrinter(factura);

                            printer.Imprimir();
                        }
                        else
                        {
                            DialogResult resultado = MessageBox.Show(
                             "¿Desea enviar el PDF por WhatsApp automáticamente?",
                             "Envío de PDF",
                             MessageBoxButtons.YesNo,
                             MessageBoxIcon.Question
                            );

                            bool enviarPDF = resultado == DialogResult.Yes;
                            ventabll.RegenerarPDF(Convert.ToInt32(txtPresupuesto_ID.Text), enviarPDF);
                        }
                    } else if (rdbtNC.Checked)
                    {
                        FacturaTicketBLL TicketBLL = new FacturaTicketBLL();

                        FacturaTicket factura = TicketBLL.ObtenerNC(Convert.ToInt32(txtPresupuesto_ID.Text));

                        FacturaTicketPrinter printer = new FacturaTicketPrinter(factura);

                        printer.Imprimir();
                    }
                    else if (rdbtND.Checked)
                    {
                        FacturaTicketBLL TicketBLL = new FacturaTicketBLL();

                        FacturaTicket factura = TicketBLL.ObtenerND(Convert.ToInt32(txtPresupuesto_ID.Text));

                        FacturaTicketPrinter printer = new FacturaTicketPrinter(factura);

                        printer.Imprimir();
                    }

                }
            }
            else
            {
                if (string.IsNullOrEmpty(Convert.ToInt32(txtPresupuesto_ID.Text).ToString()))
                {
                    MessageBox.Show("Por favor para reimprimir primero tiene que seleccionar una Factura");
                    return;
                }

                if (rdbtFacturas.Checked)
                {

                    BLL_AfipConfig bllafip = new BLL_AfipConfig();

                    var configafip = bllafip.GetDatos();

                    if (configafip != null && configafip.EnviaAfip)
                    {

                        FacturaTicketBLL TicketBLL = new FacturaTicketBLL();

                        FacturaTicket factura = TicketBLL.ObtenerFactura(Convert.ToInt32(txtPresupuesto_ID.Text));

                        FacturaTicketPrinter printer = new FacturaTicketPrinter(factura);

                        printer.Imprimir();
                    }
                    else
                    {
                        DialogResult resultado = MessageBox.Show(
                         "¿Desea enviar el PDF por WhatsApp automáticamente?",
                         "Envío de PDF",
                         MessageBoxButtons.YesNo,
                         MessageBoxIcon.Question
                        );

                        bool enviarPDF = resultado == DialogResult.Yes;
                        ventabll.RegenerarPDF(Convert.ToInt32(txtPresupuesto_ID.Text), enviarPDF);
                    }
                }
                else if (rdbtNC.Checked)
                {
                    FacturaTicketBLL TicketBLL = new FacturaTicketBLL();

                    FacturaTicket factura = TicketBLL.ObtenerNC(Convert.ToInt32(txtPresupuesto_ID.Text));

                    FacturaTicketPrinter printer = new FacturaTicketPrinter(factura);

                    printer.Imprimir();
                }
                else if (rdbtND.Checked)
                {
                    FacturaTicketBLL TicketBLL = new FacturaTicketBLL();

                    FacturaTicket factura = TicketBLL.ObtenerND(Convert.ToInt32(txtPresupuesto_ID.Text));

                    FacturaTicketPrinter printer = new FacturaTicketPrinter(factura);

                    printer.Imprimir();
                }
                else if (rdbPresupuestos.Checked)
                {
                    if (string.IsNullOrEmpty(Convert.ToInt32(txtPresupuesto_ID.Text).ToString()))
                    {
                        MessageBox.Show("Por favor para descargar primero tiene que seleccionar un registro");
                        return;
                    }

                    SaveFileDialog saveFileDialog = new SaveFileDialog
                    {
                        Filter = "PDF Files (*.pdf)|*.pdf",
                        Title = "Guardar Presupuesto",
                        FileName = $"Presupuesto_{txtRazonSocial.Text}_{txtNroComp.Text}.pdf"
                    };
                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        string filePath = saveFileDialog.FileName;

                        // Generar el PDF del presupuesto
                        GenerarPDFPresupuesto(filePath, txtRazonSocial.Text, txtCUIT.Text, txtMontoIva.Text);

                        MessageBox.Show("Presupuesto guardado correctamente en:\n" + filePath, "PDF generado", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        //// Abrir el PDF automáticamente
                        //System.Diagnostics.Process.Start(filePath);
                    }
                }
            }
        }
        public void GenerarPDFPresupuesto(string filePath, string clienteNombre, string cuit, string codigo)
        {
            DataTable detalla = bllpresup.GetProdPrint(Convert.ToInt32(txtPresupuesto_ID.Text));

            Document document = new Document(PageSize.A4, 20, 20, 20, 20);
            PdfWriter writer = PdfWriter.GetInstance(document, new FileStream(filePath, FileMode.Create));
            document.Open();

            // ====== FUENTES ======
            Font fBold14 = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14);
            Font fBold12 = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12);
            Font fBold10 = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10);
            Font fText9 = FontFactory.GetFont(FontFactory.HELVETICA, 9);

            // ====== MARCO GENERAL ======
            Rectangle marco = new Rectangle(document.PageSize.Left + 10, document.PageSize.Bottom + 10,
                                            document.PageSize.Right - 10, document.PageSize.Top - 10);
            marco.Border = Rectangle.BOX;
            marco.BorderWidth = 1.7f;
            document.Add(marco);

            // ====== ENCABEZADO ======
            PdfPTable head = new PdfPTable(3);
            head.WidthPercentage = 100;
            head.SetWidths(new float[] { 15, 55, 30 });

            // Cuadro "X" centrada
            PdfPCell cX = new PdfPCell();
            cX.BorderWidth = 1.4f;
            cX.FixedHeight = 70;
            cX.HorizontalAlignment = Element.ALIGN_CENTER;
            cX.VerticalAlignment = Element.ALIGN_MIDDLE;

            Paragraph xText = new Paragraph("X", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 40));
            xText.Alignment = Element.ALIGN_CENTER;
            cX.AddElement(xText);

            head.AddCell(cX);

            // Título central
            PdfPCell tit = new PdfPCell();
            tit.BorderWidth = 1.4f;
            tit.AddElement(new Paragraph("PRESUPUESTO", fBold14));
            tit.AddElement(new Paragraph("NO VÁLIDO COMO FACTURA", fText9));
            tit.AddElement(new Paragraph($"Nº {txtNroComp.Text:00000}", fBold10));
            head.AddCell(tit);

            // Fecha normal
            PdfPCell fechaCell = new PdfPCell();
            fechaCell.BorderWidth = 1.4f;
            fechaCell.AddElement(new Paragraph("FECHA", fBold10));
            fechaCell.AddElement(new Paragraph(txtFechaRegistro.Text.ToString(), fText9));
            head.AddCell(fechaCell);

            document.Add(head);
            document.Add(new Paragraph("\n"));

            // ====== DATOS CLIENTE ======
            document.Add(new Paragraph($"Señor(es): {clienteNombre}", fText9));
            document.Add(new Paragraph("Domicilio: ____________________________________________", fText9));
            document.Add(new Paragraph("\n"));

            // ====== TABLA DETALLE ======
            PdfPTable tabla = new PdfPTable(5);
            tabla.WidthPercentage = 100;
            tabla.SetWidths(new float[] { 10, 50, 15, 10, 15 });

            string[] headers = { "CANT", "DETALLE", "P. UNIT", "DESC.", "TOTAL" };

            foreach (string h in headers)
            {
                PdfPCell hc = new PdfPCell(new Phrase(h, fBold10));
                hc.HorizontalAlignment = Element.ALIGN_CENTER;
                hc.BorderWidth = 1.2f;
                hc.FixedHeight = 18;
                tabla.AddCell(hc);
            }

            decimal totalGeneral = 0;

            foreach (DataRow r in detalla.Rows)
            {
                int cant = Convert.ToInt32(r["Cantidad"]);

                // Precio mostrado en tu sistema (ej 500)
                decimal precioMostrado = Convert.ToDecimal(r["PrecioUnitario"]);

                // Descuento como valor absoluto (ej 500 si es 50%)
                decimal descuentoPorcentaje = r.Table.Columns.Contains("Descuento")
                                         ? Convert.ToDecimal(r["Descuento"])
                                         : 0;

                // Precio unitario real que querés que muestre
                decimal precioUnitarioReal = precioMostrado / (1 - (descuentoPorcentaje / 100));

                decimal descuentoValor = precioUnitarioReal - precioMostrado;
                // Subtotal aplicado en el PDF
                decimal subtotal = precioMostrado * cant; // => da el precio final (500)

                // Acumula total GENERAL
                totalGeneral += subtotal;

                tabla.AddCell(new PdfPCell(new Phrase(cant.ToString(), fText9)));

                tabla.AddCell(new PdfPCell(new Phrase(r["Nombre"].ToString(), fText9)));

                // PRECIO UNITARIO REAL (1000)
                tabla.AddCell(new PdfPCell(new Phrase($"$ {precioUnitarioReal:N2}", fText9))
                { HorizontalAlignment = Element.ALIGN_RIGHT });

                // DESCUENTO (500)
                tabla.AddCell(new PdfPCell(new Phrase($"$ {descuentoValor:N2}", fText9))
                { HorizontalAlignment = Element.ALIGN_RIGHT });

                // TOTAL FINAL (500)
                tabla.AddCell(new PdfPCell(new Phrase($"$ {subtotal:N2}", fText9))
                { HorizontalAlignment = Element.ALIGN_RIGHT });
            }


            // Relleno de líneas para estética
            for (int i = detalla.Rows.Count; i < 18; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    tabla.AddCell(new PdfPCell(new Phrase(" ")) { FixedHeight = 17 });
                }
            }

            document.Add(tabla);
            document.Add(new Paragraph("\n"));

            // ====== DESCUENTO GENERAL ======
            decimal descuentoGeneral = Convert.ToDecimal(txtDesccuentoGen.Text); // valor absoluto

            decimal descuento = totalGeneral * (descuentoGeneral / 100);

            // Total final
            decimal totalFinal = totalGeneral - descuento;

            PdfPTable tbDesc = new PdfPTable(1);
            tbDesc.WidthPercentage = 100;

            PdfPCell celDesc = new PdfPCell(new Phrase($"DESCUENTO:  $ {descuento:N2}", fBold12));
            celDesc.HorizontalAlignment = Element.ALIGN_RIGHT;
            celDesc.BorderWidth = 1.5f;
            celDesc.FixedHeight = 25;

            tbDesc.AddCell(celDesc);
            document.Add(tbDesc);
            document.Add(new Paragraph("\n"));

            // ====== TOTAL FINAL ======
            PdfPTable tbTotal = new PdfPTable(1);
            tbTotal.WidthPercentage = 100;

            PdfPCell celTot = new PdfPCell(new Phrase($"TOTAL $ {totalFinal:N2}", fBold14));
            celTot.HorizontalAlignment = Element.ALIGN_RIGHT;
            celTot.BorderWidth = 1.8f;
            celTot.FixedHeight = 30;
            tbTotal.AddCell(celTot);

            document.Add(tbTotal);

            document.Close();
        }




        private void txtNroComp_TextChanged(object sender, EventArgs e)
        {
            AplicarFiltroGlobal();
        }

        private void frm_DetallesPrespuestos_Load_1(object sender, EventArgs e)
        {
            GetCompraobantes();

            if(_tipo == "Tickets")
            {
                guna2GroupBox1.Visible = false;

            }
        }

        void GetCompraobantes()
        {
            if (_tipo == "Tickets")
            {

                dt = ventabll.GetTickets();
            
            }
            else
            {
                if (rdbtFacturas.Checked)
                {
                    dt = ventabll.GetFacturas();
                }
                else if (rdbtNC.Checked)
                {
                    dt = bllnc.GetNC();
                }
                else if (rdbtND.Checked)
                {
                    dt = bllnd.GetND();
                }else if (rdbPresupuestos.Checked)
                {
                    dt = bllpresup.GetPresupuestos();
                }
            }

            bindingSource.DataSource = dt;
            dgvComprobantes.DataSource = null;
            dgvComprobantes.DataSource = dt;

            dgvComprobantes.ClearSelection();
        }
        private void btnDeseleccionar_Click_1(object sender, EventArgs e)
        {
            limpiar();
            dgvComprobantes.ClearSelection();
        }

        private void lblBusqueda_Click(object sender, EventArgs e)
        {

        }

        private void txtNroComp_TextChanged_1(object sender, EventArgs e)
        {
            AplicarFiltroGlobal();
        }

        private void rdbtFacturas_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbtFacturas.Checked)
            btnRealizarVenta.Visible = false;
            btnModificar.Visible = false;
            lblCae.Visible = true;
            lblVtoCae.Visible = true;
            lblformapago.Visible = true;
            txtCAE.Visible = true;
            txtVtoCAE.Visible = true;
            txtFormaPago.Visible = true;
            GetCompraobantes();
        }

        private void rdbtND_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbtND.Checked)
            btnRealizarVenta.Visible = false;
            btnModificar.Visible = false;

            lblCae.Visible = true;
            lblVtoCae.Visible = true;
            lblformapago.Visible = true;
            txtCAE.Visible = true;
            txtVtoCAE.Visible = true;
            txtFormaPago.Visible = true;
            GetCompraobantes();
        }

        private void rdbtNC_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbtNC.Checked)
                btnRealizarVenta.Visible = false;
            btnModificar.Visible = false;

            lblCae.Visible = true;
            lblVtoCae.Visible = true;
            lblformapago.Visible = true;
            txtCAE.Visible = true;
            txtVtoCAE.Visible = true;
            txtFormaPago.Visible = true;
            GetCompraobantes();
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void rdbPresupuestos_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbPresupuestos.Checked)
                btnRealizarVenta.Visible = true;
            btnModificar.Visible = true ;

            lblCae.Visible = false;
            lblVtoCae.Visible = false;
            lblformapago.Visible = false;
                txtCAE.Visible = false;
                txtVtoCAE.Visible = false;
                txtFormaPago.Visible = false;
           
                GetCompraobantes();
        }

        private void mainPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnRealizarVenta_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtPresupuesto_ID.Text))
                {
                    MessageBox.Show("Debe seleccionar un presupuesto");
                    return;
                }

                int VentaID = ventabll.ConvertirPresAVenta(Convert.ToInt32(txtPresupuesto_ID.Text), SessionManager.CajaAcutalID);

                Venta vt = ventabll.ObtenerVentaPorId(VentaID);
                vt.CodCliente = txtCodigoCliente.Text;
                vt.FechaRegisto = DateTime.Now;
                DataTable DetalleVenta = ventabll.OtenerDetalleVenta(VentaID);

                md_formaPago envio = new md_formaPago("FCA", vt, DetalleVenta);

                var result = envio.FacturaAfipA(VentaID);

                if (result == "Valido")
                {
                    // Preguntar si desea enviar el PDF automáticamente
                    DialogResult resultado = MessageBox.Show(
                        "¿Desea enviar el PDF por WhatsApp automáticamente?",
                        "Envío de PDF",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    );

                    bool enviarPDF = resultado == DialogResult.Yes;
                    ventabll.ConfirmarVenta(vt, VentaID, txtCodigoCliente.Text, enviarPDF);

                    FacturaTicketBLL TicketBLL = new FacturaTicketBLL();

                    FacturaTicket factura = TicketBLL.ObtenerFactura(VentaID);

                    FacturaTicketPrinter printer = new FacturaTicketPrinter(factura);

                    printer.Imprimir();
                }
                else
                {
                    MessageBox.Show("Error en AFIP, la venta quedó en estado PENDIENTE.",
                                  "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

            }
            catch (Exception)
            {

                throw;
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtPresupuesto_ID.Text))
            {
                MessageBox.Show("Seleccione un presupuesto para editar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string presupuestoID = txtPresupuesto_ID.Text;

            frm_Venta frm = new frm_Venta("Credito", presupuestoID);
            frm.ShowDialog();

            GetCompraobantes(); // refresca el listado después de editar
        }
    }
}
