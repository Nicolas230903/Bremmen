using BE;
using BE.Entidades;
using BE.NET8.Contabilidad;
using BE.NET8.Entidades;
using BLL.NET8.Contabilidad;
using DAL.Mapers;
using DocumentFormat.OpenXml.Bibliography;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.tool.xml.css;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Service;
using Servicio;
using System;
using System.Data;
using System.Diagnostics;
using System.Globalization;

namespace BLL.Negocio
{
    public class BLL_Venta
    {
        public MP_Venta obj = new MP_Venta();
        BLL_CuentaCorrienteRevendedor bllccRev = new BLL_CuentaCorrienteRevendedor();
        BLL_CuentaCorriente bllcc = new BLL_CuentaCorriente();
        BLL_CuentaCorrienteRevendedor bllccv = new BLL_CuentaCorrienteRevendedor();
        MP_Clientes dalCl = new MP_Clientes();
        MP_Productos dalPr = new MP_Productos();

        public int InsertarVenta(Venta vt, DataTable detalleVenta, int userid)
        {
            int VentaID = obj.InsertarVenta(vt, detalleVenta, userid);

            var vendedor = obj.ObtenerVendedor(vt.Cliente_ID);

            if (vendedor == null) return VentaID;

            if (vendedor.TipoVendedor == "R" && vendedor.Vendedor_ID > 0)
            {
                decimal comision = vt.Total * (vendedor.PorcentajeComisionVendedor / 100m);
                decimal deuda = vt.Total - comision;

                bllccRev.RegistrarVentaRevendedor(vendedor.Vendedor_ID, vt.Total, vendedor.PorcentajeComisionVendedor, vendedor.NroComprobante);
            }
            else if(vendedor.TipoVendedor == "V" && vendedor.Vendedor_ID > 0)
            {
                decimal comision = vt.Total * (vendedor.PorcentajeComisionVendedor / 100m);
                decimal deuda = vt.Total - comision;

                bllccRev.RegistrarVentaVendedor(vendedor.Vendedor_ID, vt.Total, vendedor.PorcentajeComisionVendedor, vendedor.NroComprobante);

            }

            return VentaID;

        }
        public int ConvertirPresAVenta(int PresId, int cajaId)
        {
            return obj.ConvertirPresAVenta(PresId, cajaId);
        }

        public int ObtenerCorrelativo()
        {
            return obj.ObtenerCorrelativo();
        }
        private DataTable MapearCSVaStaging(DataTable csv)
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("NroPedido");
            dt.Columns.Add("Fecha", typeof(DateTime));
            dt.Columns.Add("SKU");
            dt.Columns.Add("Cantidad", typeof(int));
            dt.Columns.Add("PrecioLinea"); // 👈 precio unitario
            dt.Columns.Add("TotalPedido");
            dt.Columns.Add("Estado");
            dt.Columns.Add("ClienteCodigo");
            dt.Columns.Add("Deposito_ID", typeof(int));
            dt.Columns.Add("EmailCliente ");
            dt.Columns.Add("TelefonoCliente");
            dt.Columns.Add("NombreCliente");
            dt.Columns.Add("TipoVenta");

            foreach (DataRow r in csv.Rows)
            {

                DataRow n = dt.NewRow();

                n["NroPedido"] = r["Número de pedido"];
                n["Fecha"] = DateTime.Parse(r["Fecha del pedido"].ToString());
                n["SKU"] = r["SKU"];
                n["Cantidad"] = int.Parse(r["Cantidad (- reembolso)"].ToString());
                n["EmailCliente"] = r["Correo electrónico (facturación)"];
                n["TelefonoCliente"] = r["Teléfono (facturación)"];
                n["NombreCliente"] =
                    r["Nombre (facturación)"] + " " + r["Apellidos (facturación)"];
                n["PrecioLinea"] = r["Coste de artículo"]; // 👈 precio unitario
                n["TotalPedido"] = r["Importe total del pedido"];
                n["Estado"] = "EMITIDO";
                n["ClienteCodigo"] = r["ID cliente"];
                n["Deposito_ID"] = 1;
                n["TipoVenta"] = "Credito"; // regla de negocio

                dt.Rows.Add(n);
            }

            return dt;
        }

        public DataTable GetCAEInfo(int ventaid)
        {
            return obj.GetCAEInfo(ventaid);
        }
        public int ConfirmarVenta(Venta vt, int ventaid, string codcliente, bool enviarPDF = false)
        {
            int ConfirmacionID = obj.ConfirmarVenta(ventaid, codcliente);

            // Siempre generamos los PDFs, pero solo los enviamos si se solicita
            CrearYenviarPDF(vt, ventaid, enviarPDF);

            return ConfirmacionID;
        }

        public DataTable ObtenerPendientes()
        {
            return obj.GetPendientes();
        }

        //public void SincronizarPendientes()
        //{
        //    var acc = new DAL.Acceso();
        //    acc.SincronizarPendientes();
        //}

        public Venta ObtenerVentaPorId(int idventa)
        {
            return obj.ObtenerVentaPorId(idventa);
        }

        public DataTable OtenerDetalleVenta(int idventa)
        {
            return obj.ObtenerDetalleVenta(idventa);
        }

        public DataTable GetFPTicket(int idventa)
        {
            return obj.GetFpTicket(idventa);
        }

        public void InsertarFormaPago(FormaPago fp, string tipomov, int cajaId)
        {
            obj.InsertarFormaPago(fp, tipomov, cajaId);
        }
        public int InsertCAE(int id, string cae, string vto, long num, string qr, string pvta, string cbte)
        {
            return obj.InsertarCAE(id, cae, vto, num, qr, pvta, cbte);
        }

        public DataTable GetClienteFac(int presid)
        {
            return obj.GetClienteFac(presid);
        }



        public DataTable GetEmpresa()
        {
            return obj.GetEmpresa();
        }

        public DataTable GetFacturas()
        {
            return obj.GetFacturas();
        }

        public DataTable GetTickets()
        {
            return obj.GetTickets();
        }
        public DataTable GetProdPrint(int id)
        {
            return obj.GetProdPrint(id);
        }

        public int UpdateEstado(string estado, int id)
        {
            return obj.UpdateEstado(estado, id);
        }
        public DataTable GetArchivosVentas(int venta_ID)
        {
            return obj.GetArchivosVenta(venta_ID);
        }
        public DataTable GetVentas(string NroComprobante)
        {
            return obj.GetVentas(NroComprobante);
        }
        public DataTable GetVenta()
        {
            return obj.GetVenta();
        }

        public DataTable ventasPorFecha(DateTime fechaInicio, DateTime fechaFin)
        {
            return obj.ventasPorFecha(fechaInicio, fechaFin);
        }

        public DataTable VentasPorFechaYCliente(DateTime fechaInicio, DateTime fechaFin, int Cliente_ID)
        {
            return obj.VentaPorFechayCliente(fechaInicio, fechaFin, Cliente_ID);
        }


        public async void CrearYenviarPDF(Venta vt, int VentaID, bool enviarPorWhatsApp = false)
        {
            var vendedor = obj.ObtenerVendedor(vt.Cliente_ID);

            // 📂 Ruta base fija
            string rutaSistema = AppDomain.CurrentDomain.BaseDirectory;
            string rutaBase = Path.Combine(rutaSistema, "PDF");
            // 📂 Carpetas del sistema
            string carpetaPresupuestos = Path.Combine(rutaBase, "Presupuestos");
            string carpetaCtasCorrientes = Path.Combine(rutaBase, "CtaCorrientes");
            string carpetaFinal = Path.Combine(rutaBase, "DocumentosFinales");
            string carpetaFinalRev = Path.Combine(rutaBase, "DocumentosFinaleRevendedor");
            string carpetaCtaCcRevendedor = Path.Combine(rutaBase, "CtaCorrienteRevendedor");

            // 📁 Crear carpetas
            Directory.CreateDirectory(carpetaPresupuestos);
            Directory.CreateDirectory(carpetaCtasCorrientes);
            Directory.CreateDirectory(carpetaFinal);
            Directory.CreateDirectory(carpetaFinalRev);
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
                $"Presupuesto_{vendedor.NroComprobante}_Cliente_{razonLimpia}_{fecha}.pdf"
            );

            string rutaCC = Path.Combine(
                carpetaCtasCorrientes,
                $"CtaCorriente_{vendedor.NroComprobante}_Cliente_{razonLimpia}_{fecha}.pdf"
            );

            string rutaCCR = Path.Combine(
               carpetaCtaCcRevendedor,
               $"CtaCorrienteRevendedor_{vendedor.NroComprobante}_Revendedor_{vendedor.NombreVendedor}_{fecha}.pdf"
           );
            // 🧾 Generar PDFs
            GenerarPDFVenta(vt, rutaArchivo, vendedor.RazonSocial, VentaID);

            DataTable dtcc = bllcc.GetCC(Convert.ToInt32(vt.Cliente_ID), true);

            if(dtcc.Rows.Count > 0)
            {
                List<CuentasCorrientes> eventosFiltrados = new List<CuentasCorrientes>();

                foreach (DataRow row in dtcc.Rows)
                {
                    eventosFiltrados.Add(new CuentasCorrientes
                    {
                        FechaRegistro = Convert.ToDateTime(row["FechaRegistro"]),
                        Descripcion = row["Descripcion"].ToString(),
                        Debe = Convert.ToDecimal(row["Debe"]),
                        Haber = Convert.ToDecimal(row["Haber"])
                    });
                }

                if (eventosFiltrados.Count > 0)
                {
                    GenerarPDFCC(eventosFiltrados, rutaCC, vendedor.RazonSocial);
                }

                if (vendedor.TipoVendedor == "R")
                {
                    DataTable dt = bllccv.GetCCFiltrada(vendedor.Vendedor_ID, true);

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

                // 📲 Enviar por WhatsApp (opcional)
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

                            var uploadResult = "";

                            if (vendedor.TipoVendedor == "R")
                            {
                                uploadResult = await api.SubirArchivoWhatsApp(rutaFinalRev);
                            }
                            else
                            {
                                uploadResult = await api.SubirArchivoWhatsApp(rutaArchivo);
                            }

                            dynamic json = JsonConvert.DeserializeObject(uploadResult);

                            string mediaID = json.id;

                            string TelefonoVendedor = "54" + vendedor.TelefonoVendedor;

                            var envio2 = await api.EnviarWhatsAppPDFTemplate(TelefonoVendedor, mediaID, vendedor.NombreVendedor);
                        }
                        catch (Exception ex) { }
                    }
                }
                else
                {
                    if (vendedor.TipoVendedor == "R")
                    {
                        DataTable dt = bllccv.GetCCFiltrada(vendedor.Vendedor_ID, true);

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

                    string rutaFinalReva = "";

                    if (vendedor.TipoVendedor == "R")
                    {
                        List<string> pdfrev = new List<string> { rutaArchivo, rutaCCR };

                        rutaFinalReva = Path.Combine(
                        carpetaFinalRev,
                        $"DocumentosRev_{razonLimpia}_{fecha}.pdf"
                         );

                        PdfHelper.UnirPdfs(pdfrev, rutaFinalReva);
                    }

                    // 📲 Enviar por WhatsApp (opcional)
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

                                var uploadResult = "";

                                if (vendedor.TipoVendedor == "R")
                                {
                                    uploadResult = await api.SubirArchivoWhatsApp(rutaFinalRev);
                                }
                                else
                                {
                                    uploadResult = await api.SubirArchivoWhatsApp(rutaArchivo);
                                }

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
        }



        public async void RegenerarPDF(int ventaID, bool enviaPorWhastApp = false)
        {
            var venta = obj.GetVentaXID(ventaID);

            var vendedor = obj.ObtenerVendedor(venta.Cliente_ID);

            string rutaSistema = AppDomain.CurrentDomain.BaseDirectory;
            string rutaBase = Path.Combine(rutaSistema, "PDF");
            // 📂 Carpetas del sistema
            string carpetaPresupuestos = Path.Combine(rutaBase, "Presupuestos");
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
                $"Presupuesto_{vendedor.NroComprobante}_Cliente_{razonLimpia}_{fecha}.pdf"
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
            GenerarPDFVenta(venta, rutaArchivo, vendedor.RazonSocial, ventaID);

            DataTable dtcc = bllcc.GetCC(Convert.ToInt32(venta.Cliente_ID), true);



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
                DataTable dt = bllccv.GetCCFiltrada(vendedor.Vendedor_ID, true);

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

            PdfHelper.UnirPdfs(pdfs, rutaFinal);

            List<string> pdfrev = new List<string> { rutaArchivo, rutaCCR };

            string rutaFinalRev = Path.Combine(
             carpetaFinalRev,
             $"DocumentosRev_{razonLimpia}_{fecha}.pdf"
              );

            PdfHelper.UnirPdfs(pdfrev,rutaFinalRev);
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
        public void GenerarPDFVenta(Venta vt, string filePath, string clienteNombre,int ventaid)
        {
            DataTable detalla = obj.GetProdPrint(ventaid);

            var vendedor = obj.ObtenerVendedor(vt.Cliente_ID);

            Document document = new Document(PageSize.A4, 20, 20, 20, 20);
            // 🔴 ESTO ES OBLIGATORIO
            PdfWriter writer = PdfWriter.GetInstance(
                 document,
                 new FileStream(filePath, FileMode.Create, FileAccess.Write)
             );

            writer.PageEvent = new PdfFooterEvent();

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
            marco.BorderWidth = 1.5f;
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

            colDer.AddElement(new Paragraph("PRESUPUESTO", fBold14));
            colDer.AddElement(new Paragraph($"Nº {vt.NroComrpobantes:00000}", fBold10));
            colDer.AddElement(new Paragraph($"FECHA {vt.FechaRegisto:dd/MM/yyyy}", fText9));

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
            PdfPTable tabla = new PdfPTable(6);
            tabla.WidthPercentage = 100;
            tabla.SetWidths(new float[] { 5,15, 40, 15, 10, 15 });

            string[] headers = { "CANT", "COD", "DETALLE", "P. UNIT", "DESC.", "TOTAL" };

            foreach (string h in headers)
            {
                PdfPCell hc = new PdfPCell(new Phrase(h, fBold10));
                hc.HorizontalAlignment = Element.ALIGN_CENTER;
                hc.BorderWidth = 1.2f;
                hc.FixedHeight = 18;
                tabla.AddCell(hc);
            }

            decimal totalGeneral = 0;
            int cantidadLineas = 0;
            int cantidadTotalUnidades = 0;


            foreach (DataRow r in detalla.AsEnumerable().OrderBy(r => r["Codigo"].ToString()))
            {
                int cant = Convert.ToInt32(r["Cantidad"]);

                cantidadTotalUnidades += cant;
                cantidadLineas++;

                string codigo = r["Codigo"].ToString();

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

                tabla.AddCell(new PdfPCell(new Phrase(codigo, fText9)));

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
            for (int i = detalla.Rows.Count; i < 15; i++)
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

            string textoObservacion = string.IsNullOrWhiteSpace(vt.Observacion)
                ? ""
                : vt.Observacion;

            PdfPCell celObs = new PdfPCell(new Phrase(textoObservacion, fText9));
            celObs.BorderWidth = 1.2f;
            celObs.MinimumHeight = 50; // espacio cómodo
            tbObs.AddCell(celObs);

            document.Add(tbObs);
            document.Add(new Paragraph("\n"));

            PdfPTable tbCondCant = new PdfPTable(2);
            tbCondCant.WidthPercentage = 100;
            tbCondCant.SetWidths(new float[] { 70, 30 });

            // ===== CELDA CONDICIONES (IZQUIERDA) =====
            PdfPCell celCond = new PdfPCell(
                new Phrase(
                    "IMPORTANTE:Cambios y devoluciones: 7 días desde la entrega.\n" +
                    "Luego del plazo NO aceptamos devoluciones de ningún tipo.\n" +
                    "Revise la mercadería y pruebe todo.\n" +
                    "Gracias.",
                    fText9
                )
            );
            celCond.BorderWidth = 1.2f;
            celCond.Padding = 8;
            celCond.MinimumHeight = 45;
            celCond.HorizontalAlignment = Element.ALIGN_LEFT;
            celCond.VerticalAlignment = Element.ALIGN_MIDDLE;

            tbCondCant.AddCell(celCond);

            // ===== CELDA CANTIDADES (DERECHA) =====
            Phrase phCant = new Phrase();
            phCant.Add(new Chunk($"Ítems: {cantidadLineas}\n", fBold10));
            phCant.Add(new Chunk($"Unidades: {cantidadTotalUnidades}", fBold10));

            PdfPCell celCant = new PdfPCell(phCant);
            celCant.BorderWidth = 1.2f;
            celCant.Padding = 8;
            celCant.HorizontalAlignment = Element.ALIGN_RIGHT;
            celCant.VerticalAlignment = Element.ALIGN_MIDDLE;

            tbCondCant.AddCell(celCant);

            document.Add(tbCondCant);
            document.Add(new Paragraph("\n"));


            // ====== DESCUENTO GENERAL ======
            decimal descuentoGeneral = vt.DescGeneral; // valor absoluto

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

            PdfPCell celTot = new PdfPCell(new Phrase($"TOTAL $ {vt.Total:N2}", fBold14));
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
