using BE;
using BE.Entidades;
using DAL.Mapers;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLL.NET8.Contabilidad;
using BE.NET8.Entidades;
using Newtonsoft.Json;
using Service;
using Servicio;
using System.Diagnostics;
using BE.NET8.Contabilidad;

namespace BLL.Negocio
{
    public class BLL_NotasCredito
    {
        MP_NotaCredito dal = new MP_NotaCredito();
        BLL_CuentaCorrienteRevendedor bllrev = new BLL_CuentaCorrienteRevendedor();
        BLL_CuentaCorriente bllcc = new BLL_CuentaCorriente();

        public int InsertNotaCredito(NotaCredito nc, DataTable detalle)
        {
            int ncid =  dal.InsertNotaCredito(nc, detalle);

            var vendedor = dal.ObtenerVendedor(nc.Cliente_ID);

            if(vendedor == null ) return ncid;

            if(vendedor.TipoVendedor == "R" && vendedor.Vendedor_ID > 0)
            {
                decimal comision = nc.Importe * (vendedor.PorcentajeComisionVendedor / 100m);
                decimal importe = nc.Importe - comision;

                bllrev.RegistrarMovimiento(vendedor.Vendedor_ID,"H", importe, "NC Realizada", DateTime.Now);

            }
            else if (vendedor.TipoVendedor == "V" && vendedor.Vendedor_ID > 0)
            {
                decimal comision = nc.Importe * (vendedor.PorcentajeComisionVendedor / 100m);

                bllrev.RegistrarMovimiento(vendedor.Vendedor_ID,"D",comision,"NC Realizada",DateTime.Now);

            }

            return ncid;
        }

        public NotaCredito GETNCXID(int ncid)
        {
            return dal.ObtenerNC(ncid);
        }

        public DataTable GETDetalleNC(int ncid)
        {
            return dal.GetDetalleNCXId(ncid);
        }
        public int ConfirmarNC(NotaCredito nc, int ncid,int depositoid, bool enviaPDF = false)
        {
            int confirmar = dal.ConfirmarNC(ncid, depositoid);

            CrearYenviarPDF(nc, ncid, enviaPDF);

            return confirmar;
        }

        public async void CrearYenviarPDF(NotaCredito nc, int ncID, bool enviarPorWhatsApp = false)
        {

            var vendedor = dal.ObtenerVendedor(nc.Cliente_ID);
              string rutaSistema = AppDomain.CurrentDomain.BaseDirectory;
            string rutaBase = Path.Combine(rutaSistema, "PDF");
            // 📂 Carpetas del sistema
            string carpetaPresupuestos = Path.Combine(rutaBase, "NotaCredito");
            string carpetaCtasCorrientes = Path.Combine(rutaBase, "CtaCorrientes");
            string carpetaFinal = Path.Combine(rutaBase, "DocumentosFinales");
            string carpetaCtaCcRevendedor = Path.Combine(rutaBase, "CtaCorrienteRevendedor");
            string carpetaFinalRev = Path.Combine(rutaBase, "DocumentosFinaleRevendedor");
            // 📁 Crear carpetas
            Directory.CreateDirectory(carpetaPresupuestos);
            Directory.CreateDirectory(carpetaCtasCorrientes);
            Directory.CreateDirectory(carpetaFinal);
            Directory.CreateDirectory(carpetaCtaCcRevendedor);
            Directory.CreateDirectory(carpetaFinalRev);

            // 📅 Fecha
            string fecha = DateTime.Now.ToString("dd-MM-yyyy");

            // 🧹 Limpiar texto para archivos
            string Limpiar(string texto)
            {
                foreach (char c in Path.GetInvalidFileNameChars())
                    texto = texto.Replace(c, '_');
                return texto;
            }

            string razonLimpia = Limpiar(vendedor.RazonSocial);

            // 📄 PDFs individuales
            string rutaArchivo = Path.Combine(
                carpetaPresupuestos,
                $"NotaCredito{vendedor.NroComprobante}_Cliente_{razonLimpia}_{fecha}.pdf"
            );

            string rutaCC = Path.Combine(
                carpetaCtasCorrientes,
                $"CtaCorriente_{vendedor.NroComprobante}_Cliente_{razonLimpia}_{fecha}.pdf"
            );

            string rutaCCR = Path.Combine(
               carpetaCtaCcRevendedor,
               $"CtaCorrienteRevendedor_{vendedor.NroComprobante}_Revendedor_{vendedor.NombreVendedor}_{fecha}.pdf"
           );
            // Generar PDF
            GenerarPDFVenta(nc, rutaArchivo, vendedor.RazonSocial, ncID);

            DataTable dtcc = bllcc.GetCC(Convert.ToInt32(nc.Cliente_ID), true);

            List<CuentasCorrientes> eventosFiltrados = new List<CuentasCorrientes>();

            if (dtcc.Rows.Count > 0)
            {
                foreach (DataRow row in dtcc.Rows)
                {
                    eventosFiltrados.Add(new CuentasCorrientes
                    {
                        FechaRegistro = Convert.ToDateTime(row["FechaRegistro"]),
                        Descripcion = row["Descripcion"].ToString(),
                        Debe = Convert.ToDecimal(row["Debe"]),
                        Haber = Convert.ToDecimal(row["Haber"]),
                    });
                }

                if (eventosFiltrados.Count > 0)
                {
                    GenerarPDFCC(eventosFiltrados, rutaCC, vendedor.RazonSocial);
                }

                if (vendedor.TipoVendedor == "R")
                {
                    DataTable dt = bllrev.GetCCFiltrada(vendedor.Vendedor_ID, true);

                    List<CuentaCorrienteRevendedor> eventosFiltrados1 = new List<CuentaCorrienteRevendedor>();

                    foreach (DataRow row in dt.Rows)
                    {
                        eventosFiltrados1.Add(new CuentaCorrienteRevendedor
                        {
                            Fecha = Convert.ToDateTime(row["Fecha"]),
                            Referencia = row["Referencia"].ToString(),
                            Debe = Convert.ToDecimal(row["Debe"]),
                            Haber = Convert.ToDecimal(row["Haber"]),
                            Saldo = Convert.ToDecimal(row["Saldo"])
                        });
                    }

                    if (eventosFiltrados1.Count > 0)
                    {
                        GenerarPDFCCV(eventosFiltrados1, rutaCCR, vendedor.NombreVendedor);
                    }
                }

                // 📎 Unir PDFs
                List<string> pdfs = new List<string> { rutaArchivo, rutaCC };

                string rutaFinal = Path.Combine(
                    carpetaFinal,
                    $"Documentos_{razonLimpia}_{fecha}.pdf"
                );

                PdfHelper.UnirPdfs(pdfs, rutaFinal);

                string rutaFinalRev = "";

                if (vendedor.TipoVendedor == "R")
                {
                    List<string> pdfrev = new List<string> { rutaArchivo, rutaCCR };

                     rutaFinalRev = Path.Combine(
                     carpetaFinalRev,
                     $"DocumentosRev_{razonLimpia}_{fecha}.pdf"
                      );

                    PdfHelper.UnirPdfs(pdfrev, rutaFinalRev);
                }

                // Enviar por WhatsApp solo si se solicita explícitamente
                if (enviarPorWhatsApp)
                {
                    // Enviar por WhatsApp CLIENTE
                    try
                    {
                        var api = new WhatsAppService();

                        var uploadResult = await api.SubirArchivoWhatsApp(rutaFinal);

                        dynamic json = JsonConvert.DeserializeObject(uploadResult);
                        string mediaId = json.id;

                        string telefonoCliente = "54" + vendedor.Telefono;

                        var envio1 = await api.EnviarWhatsAppPDFTemplate(telefonoCliente, mediaId, vendedor.RazonSocial);
                    }
                    catch (Exception ex)
                    {

                    }

                    // Enviar por wsp REVENDEDOR
                    if (vendedor.TipoVendedor == "R" && vendedor.Vendedor_ID > 0)
                    {
                        try
                        {
                            var api = new WhatsAppService();

                            var uploadResult = await api.SubirArchivoWhatsApp(rutaFinalRev);
                            dynamic json = JsonConvert.DeserializeObject(uploadResult);

                            string mediaID = json.id;

                            string TelefonoVendedor = "54" + vendedor.TelefonoVendedor;

                            var envio2 = await api.EnviarWhatsAppPDFTemplate(TelefonoVendedor, mediaID, vendedor.NombreVendedor);
                        }
                        catch (Exception ex) { }
                    }
                }

            }
            else
            {
                if (vendedor.TipoVendedor == "R")
                {
                    DataTable dt = bllrev.GetCCFiltrada(vendedor.Vendedor_ID, true);

                    List<CuentaCorrienteRevendedor> eventosFiltrados1 = new List<CuentaCorrienteRevendedor>();

                    foreach (DataRow row in dt.Rows)
                    {
                        eventosFiltrados1.Add(new CuentaCorrienteRevendedor
                        {
                            Fecha = Convert.ToDateTime(row["Fecha"]),
                            Referencia = row["Referencia"].ToString(),
                            Debe = Convert.ToDecimal(row["Debe"]),
                            Haber = Convert.ToDecimal(row["Haber"]),
                            Saldo = Convert.ToDecimal(row["Saldo"])
                        });
                    }

                    if (eventosFiltrados1.Count > 0)
                    {
                        GenerarPDFCCV(eventosFiltrados1, rutaCCR, vendedor.NombreVendedor);
                    }
                }

                string rutaFinalRev = "";

                if (vendedor.TipoVendedor == "R")
                {
                    List<string> pdfrev = new List<string> { rutaArchivo, rutaCCR };

                    rutaFinalRev = Path.Combine(
                    carpetaFinalRev,
                    $"DocumentosRev_{razonLimpia}_{fecha}.pdf"
                     );

                    PdfHelper.UnirPdfs(pdfrev, rutaFinalRev);
                }

                if (enviarPorWhatsApp)
                {
                    // Enviar por WhatsApp CLIENTE
                    try
                    {
                        var api = new WhatsAppService();

                        var uploadResult = await api.SubirArchivoWhatsApp(rutaArchivo);

                        dynamic json = JsonConvert.DeserializeObject(uploadResult);
                        string mediaId = json.id;

                        string telefonoCliente = "54" + vendedor.Telefono;

                        var envio1 = await api.EnviarWhatsAppPDFTemplate(telefonoCliente, mediaId, vendedor.RazonSocial);
                    }
                    catch (Exception ex)
                    {

                    }

                    // Enviar por wsp REVENDEDOR
                    if (vendedor.TipoVendedor == "R" && vendedor.Vendedor_ID > 0)
                    {
                        try
                        {
                            var api = new WhatsAppService();

                            var uploadResult = await api.SubirArchivoWhatsApp(rutaFinalRev);
                            dynamic json = JsonConvert.DeserializeObject(uploadResult);

                            string mediaID = json.id;

                            string TelefonoVendedor = "54" + vendedor.TelefonoVendedor;

                            var envio2 = await api.EnviarWhatsAppPDFTemplate(TelefonoVendedor, mediaID, vendedor.NombreVendedor);
                        }
                        catch (Exception ex) { }
                    }
                }
            }
        }

        public int UPDATE_ESTADO(string estado, int ncid)
        {
            return dal.UpdateEstado(estado, ncid);
        }

        public int InsertCAE(int id, string cae, string vto, long num, string qr, string pvta, string cbte)
        {
            return dal.InsertarCAE(id, cae, vto, num, qr, pvta, cbte,DateTime.Now);
        }

        public DataTable GetClienteNC(int id)
        {
            return dal.GetClienteNC(id);
        }
        
        public DataTable GetNC()
        {
            return dal.GetNC();
        }
        public DataTable GetFacturasPorCliente(int clienteId,string tipoVenta)
        {
            return dal.GetFacturasPorCliente(clienteId,tipoVenta);
        }

        public DataTable GetDetalleFactura(int presupuestoId)
        {
            return dal.GetDetalleFactura(presupuestoId);
        }

        public async void RegenerarPDF(int ncid, bool enviaPorWhastApp = false)
        {
            var notacredito = dal.ObtenerNC(ncid);

            var vendedor = dal.ObtenerVendedor(notacredito.Cliente_ID);
            string rutaSistema = AppDomain.CurrentDomain.BaseDirectory;
            string rutaBase = Path.Combine(rutaSistema, "PDF");
            // 📂 Carpetas del sistema
            string carpetaPresupuestos = Path.Combine(rutaBase, "NotaCredito");
            string carpetaCtasCorrientes = Path.Combine(rutaBase, "CtaCorrientes");
            string carpetaFinal = Path.Combine(rutaBase, "DocumentosFinales");
            string carpetaCtaCcRevendedor = Path.Combine(rutaBase, "CtaCorrienteRevendedor");
            // 📁 Crear carpetas
            Directory.CreateDirectory(carpetaPresupuestos);
            Directory.CreateDirectory(carpetaCtasCorrientes);
            Directory.CreateDirectory(carpetaFinal);
            Directory.CreateDirectory(carpetaCtaCcRevendedor);
            // 📅 Fecha
            string fecha = DateTime.Now.ToString("dd-MM-yyyy");

            // 🧹 Limpiar texto para archivos
            string Limpiar(string texto)
            {
                foreach (char c in Path.GetInvalidFileNameChars())
                    texto = texto.Replace(c, '_');
                return texto;
            }

            string razonLimpia = Limpiar(vendedor.RazonSocial);

            // 📄 PDFs individuales
            string rutaArchivo = Path.Combine(
                carpetaPresupuestos,
                $"NotaCredito_{vendedor.NroComprobante}_Cliente_{razonLimpia}_{fecha}.pdf"
            );

            string rutaCC = Path.Combine(
                carpetaCtasCorrientes,
                $"CtaCorriente_{vendedor.NroComprobante}_Cliente_{razonLimpia}_{fecha}.pdf"
            );


            string rutaCCR = Path.Combine(
               carpetaCtaCcRevendedor,
               $"CtaCorrienteRevendedor_{vendedor.NroComprobante}_Revendedor_{vendedor.NombreVendedor}_{fecha}.pdf"
           );
            // Generar PDF
            GenerarPDFVenta(notacredito, rutaArchivo, vendedor.RazonSocial, ncid);

            DataTable dtcc = bllcc.GetCC(Convert.ToInt32(notacredito.Cliente_ID), true);



            List<CuentasCorrientes> eventosFiltrados = new List<CuentasCorrientes>();

            foreach (DataRow row in dtcc.Rows)
            {
                eventosFiltrados.Add(new CuentasCorrientes
                {
                    FechaRegistro = Convert.ToDateTime(row["FechaRegistro"]),
                    Descripcion = row["Descripcion"].ToString(),
                    Debe = Convert.ToDecimal(row["Debe"]),
                    Haber = Convert.ToDecimal(row["Haber"]),
                });
            }

            if (eventosFiltrados.Count > 0)
            {
                GenerarPDFCC(eventosFiltrados, rutaCC, vendedor.RazonSocial);
            }

            if (vendedor.TipoVendedor == "R")
            {
                DataTable dt = bllrev.GetCCFiltrada(vendedor.Vendedor_ID, true);

                List<CuentaCorrienteRevendedor> eventosFiltrados1 = new List<CuentaCorrienteRevendedor>();

                foreach (DataRow row in dt.Rows)
                {
                    eventosFiltrados1.Add(new CuentaCorrienteRevendedor
                    {
                        Fecha = Convert.ToDateTime(row["FechaRegistro"]),
                        Referencia = row["Descripcion"].ToString(),
                        Debe = Convert.ToDecimal(row["Debe"]),
                        Haber = Convert.ToDecimal(row["Haber"]),
                        Saldo = Convert.ToDecimal(row["Saldo"])
                    });
                }

                if (eventosFiltrados1.Count > 0)
                {
                    GenerarPDFCCV(eventosFiltrados1, rutaCCR, vendedor.NombreVendedor);
                }
            }

            // 📎 Unir PDFs
            List<string> pdfs = new List<string> { rutaArchivo, rutaCC };

            string rutaFinal = Path.Combine(
                carpetaFinal,
                $"Documentos_{razonLimpia}_{fecha}.pdf"
            );

            List<string> pdfrev = new List<string> { rutaArchivo, rutaCCR };

            string rutaFinalRev = Path.Combine(
             carpetaFinal,
             $"DocumentosRev_{razonLimpia}_{fecha}.pdf"
              );

            PdfHelper.UnirPdfs(pdfs, rutaFinal);
            // Enviar por WhatsApp solo si se solicita explícitamente
            if (enviaPorWhastApp)
            {
                // Enviar por WhatsApp CLIENTE
                try
                {
                    var api = new WhatsAppService();

                    var uploadResult = await api.SubirArchivoWhatsApp(rutaFinal);

                    dynamic json = JsonConvert.DeserializeObject(uploadResult);
                    string mediaId = json.id;

                    string telefonoCliente = "54" + vendedor.Telefono;

                    var envio1 = await api.EnviarWhatsAppPDFTemplate(telefonoCliente, mediaId, vendedor.RazonSocial);
                }
                catch (Exception ex)
                {

                }

                // Enviar por wsp REVENDEDOR
                if (vendedor.TipoVendedor == "R" && vendedor.Vendedor_ID > 0)
                {
                    try
                    {
                        var api = new WhatsAppService();

                        var uploadResult = await api.SubirArchivoWhatsApp(rutaFinalRev);
                        dynamic json = JsonConvert.DeserializeObject(uploadResult);

                        string mediaID = json.id;

                        string TelefonoVendedor = "54" + vendedor.TelefonoVendedor;

                        var envio2 = await api.EnviarWhatsAppPDFTemplate(TelefonoVendedor, mediaID, vendedor.NombreVendedor);
                    }
                    catch (Exception ex) { }
                }
            }
        }

        // PDF GENERAR
        public void GenerarPDFVenta(NotaCredito nc, string filePath, string clienteNombre, int ncid)
        {
            DataTable detalla = dal.GetDetalleNCXId(ncid);

            var vendedor = dal.ObtenerVendedor(nc.Cliente_ID);

            Document document = new Document(PageSize.A4, 20, 20, 20, 20);
            // 🔴 ESTO ES OBLIGATORIO
            PdfWriter writer = PdfWriter.GetInstance(
                document,
                new FileStream(filePath, FileMode.Create, FileAccess.Write)
            );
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

            // ================= ENCABEZADO PRINCIPAL =================
            PdfPTable encabezado = new PdfPTable(3);
            encabezado.WidthPercentage = 100;
            encabezado.SetWidths(new float[] { 45, 10, 45 });

            // ===== COLUMNA IZQUIERDA: LOGO + DATOS EMPRESA =====
            PdfPCell colIzq = new PdfPCell();
            colIzq.BorderWidth = 1.4f;

            string rutaLogo = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logo.png");
            if (File.Exists(rutaLogo))
            {
                Image logo = Image.GetInstance(rutaLogo);
                logo.ScaleAbsolute(110, 60);
                colIzq.AddElement(logo);
            }

            colIzq.AddElement(new Paragraph("VACC Distribuidora", fBold12));
            colIzq.AddElement(new Paragraph("WEB: www.vacc.com.ar", fText9));

            encabezado.AddCell(colIzq);

            // ===== COLUMNA CENTRAL: X =====
            Font fx = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 42);
            PdfPCell colCentro = new PdfPCell(new Phrase("X", fx));
            colCentro.BorderWidth = 1.4f;
            colCentro.HorizontalAlignment = Element.ALIGN_CENTER;
            colCentro.VerticalAlignment = Element.ALIGN_MIDDLE;
            colCentro.FixedHeight = 90;

            encabezado.AddCell(colCentro);

            // ===== COLUMNA DERECHA: PRESUPUESTO =====
            PdfPCell colDer = new PdfPCell();
            colDer.BorderWidth = 1.4f;

            colDer.AddElement(new Paragraph("NOTA DE CREDITO", fBold14));
            colDer.AddElement(new Paragraph($"Nº {vendedor.NroComprobante:00000}", fBold10));
            colDer.AddElement(new Paragraph($"FECHA {nc.FechaNC:dd/MM/yyyy}", fText9));

            encabezado.AddCell(colDer);

            document.Add(encabezado);
            document.Add(new Paragraph("\n"));

            // ================= CLIENTE / VENDEDOR =================
            PdfPTable datos = new PdfPTable(2);
            datos.WidthPercentage = 100;
            datos.SetWidths(new float[] { 50, 50 });

            PdfPCell clienteCell = new PdfPCell();
            clienteCell.BorderWidth = 1.2f;
            clienteCell.AddElement(new Paragraph("DATOS DEL CLIENTE", fBold10));
            clienteCell.AddElement(new Paragraph($"Nombre: {clienteNombre}", fText9));
            clienteCell.AddElement(new Paragraph($"Domicilio: {vendedor.Direccion}", fText9));
            clienteCell.AddElement(new Paragraph($"Teléfono: {vendedor.Telefono}", fText9));
            clienteCell.AddElement(new Paragraph($"CUIT/DNI: {vendedor.CUIT}", fText9));
            datos.AddCell(clienteCell);

            PdfPCell vendedorCell = new PdfPCell();
            vendedorCell.BorderWidth = 1.2f;
            vendedorCell.AddElement(new Paragraph("DATOS DEL VENDEDOR", fBold10));
            vendedorCell.AddElement(new Paragraph($"Nombre: {vendedor.NombreVendedor}", fText9));
            vendedorCell.AddElement(new Paragraph($"Telefono: {vendedor.TelefonoVendedor}", fText9));
            datos.AddCell(vendedorCell);

            document.Add(datos);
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

            foreach (DataRow r in detalla.AsEnumerable().OrderBy(r => r["Codigo"].ToString()))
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

                // Usar la descripción editada si existe, sino usar el nombre del producto
                string descripcionMostrar = "";
                if (r.Table.Columns.Contains("Descripcion") && r["Descripcion"] != DBNull.Value && !string.IsNullOrWhiteSpace(r["Descripcion"].ToString()))
                {
                    descripcionMostrar = r["Descripcion"].ToString();
                }
                else
                {
                    descripcionMostrar = r["Nombre"].ToString();
                }
                tabla.AddCell(new PdfPCell(new Phrase(descripcionMostrar, fText9)));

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
            for (int i = detalla.Rows.Count; i < 20; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    tabla.AddCell(new PdfPCell(new Phrase(" ")) { FixedHeight = 17 });
                }
            }

            document.Add(tabla);
            document.Add(new Paragraph("\n"));

            // ================= OBSERVACIONES =================
            PdfPTable tbObs = new PdfPTable(1);
            tbObs.WidthPercentage = 100;

            PdfPCell celObsTitulo = new PdfPCell(new Phrase("OBSERVACIONES", fBold10));
            celObsTitulo.BorderWidth = 1.2f;
            celObsTitulo.BackgroundColor = new BaseColor(240, 240, 240);
            tbObs.AddCell(celObsTitulo);

            string textoObservacion = string.IsNullOrWhiteSpace(nc.Observaciones)
                ? "—"
                : nc.Observaciones;

            PdfPCell celObs = new PdfPCell(new Phrase(textoObservacion, fText9));
            celObs.BorderWidth = 1.2f;
            celObs.MinimumHeight = 50; // espacio cómodo
            tbObs.AddCell(celObs);

            document.Add(tbObs);
            document.Add(new Paragraph("\n"));

            // Total final
            decimal totalFinal = totalGeneral;

            document.Add(new Paragraph("\n"));

            // ====== TOTAL FINAL ======
            PdfPTable tbTotal = new PdfPTable(1);
            tbTotal.WidthPercentage = 100;

            PdfPCell celTot = new PdfPCell(new Phrase($"TOTAL $ {nc.Importe:N2}", fBold14));
            celTot.HorizontalAlignment = Element.ALIGN_RIGHT;
            celTot.BorderWidth = 1.8f;
            celTot.FixedHeight = 30;
            tbTotal.AddCell(celTot);

            document.Add(tbTotal);

            document.Close();
        }

        private void GenerarPDFCC(List<CuentasCorrientes> CC, string filePath, string clienteInfo)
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
    }
}
