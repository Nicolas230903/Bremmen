using BE;
using BE.Entidades;
using DAL.Mapers;
using DocumentFormat.OpenXml.Bibliography;
using iTextSharp.text.pdf;
using iTextSharp.text;
using OfficeOpenXml.Packaging.Ionic.Zlib;
using Service;
using Servicio;
using System.Data;
using System.Globalization;
using BE.NET8.Entidades;

namespace BLL.Negocio
{
    public class BLL_Presupuesto
    {
        MP_Presupuesto obj = new MP_Presupuesto();
        MP_Clientes dalCl = new MP_Clientes();
        MP_Productos dalPr = new MP_Productos();

        public int InsertPresupuesto(Presupuesto pr, DataTable DetallePresupuesto,int userId)
        {
            int PresID = obj.InsertarPresupuesto(pr, DetallePresupuesto,userId);

            string rutaSistema = AppDomain.CurrentDomain.BaseDirectory;
            string rutaBase = Path.Combine(rutaSistema, "PDF");
            // 📂 Carpetas del sistema
            string carpetaNotaPedidos = Path.Combine(rutaBase, "NotaPedidos");

            Directory.CreateDirectory(carpetaNotaPedidos);

            string fecha = DateTime.Now.ToString("dd-MM-yyyy");

            string rutaArchivo = Path.Combine(
            carpetaNotaPedidos,
            $"NotaPedido_{pr.NroComrpobantes}_{fecha}.pdf"
        );

            GenerarPDFVenta(pr, rutaArchivo, PresID);

            return PresID;
        }

        public void ImportarVenta(DataTable csv)
        {
            var pedidos = csv.AsEnumerable()
            .Where(r =>
            {
                string estado = r["Estado del pedido"]
                    .ToString()
                    .Trim()
                    .ToLower();

                return estado == "procesando" || estado == "completado";
            })
        .GroupBy(r => r["Número de pedido"].ToString());

            foreach (var pedido in pedidos)
            {
                ImportarPedido(pedido);
            }
        }

        public void GenerarPDFVenta(Presupuesto vt, string filePath,int presid)
        {
            DataTable detalla = obj.GetProdPrint(presid);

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

            colDer.AddElement(new Paragraph("NOTA DE PEDIDO", fBold14));
            colDer.AddElement(new Paragraph($"Nº {vt.NroComrpobantes:00000}", fBold10));
            colDer.AddElement(new Paragraph($"FECHA {vt.FechaRegisto:dd/MM/yyyy}", fText9));

            encabezado.AddCell(colDer);

            document.Add(encabezado);
            document.Add(new Paragraph("\n"));


            // ====== TABLA DETALLE ======
            PdfPTable tabla = new PdfPTable(6);
            tabla.WidthPercentage = 100;
            tabla.SetWidths(new float[] { 5, 15, 40,10, 15, 15 });

            string[] headers = { "CANT", "COD", "DETALLE", "DEPOS.", "P. UNIT","TOTAL" };

            foreach (string h in headers)
            {
                PdfPCell hc = new PdfPCell(new Phrase(h, fBold10));
                hc.HorizontalAlignment = Element.ALIGN_CENTER;
                hc.BorderWidth = 1.2f;
                hc.FixedHeight = 18;
                tabla.AddCell(hc);
            }

            decimal totalGeneral = 0;

            var grupos = detalla.AsEnumerable()
            .OrderBy(r => r["Deposito"].ToString())
            .ThenBy(r => r["Codigo"].ToString())
            .GroupBy(r => r["Deposito"].ToString());

            int cantidadLineas = 0;
            int cantidadArticulos = 0;
            foreach (var grupo in grupos)
            {
                // 👉 Fila título del depósito
                PdfPCell depHeader = new PdfPCell(
                    new Phrase($"DEPÓSITO: {grupo.Key}", fBold10)
                );
                depHeader.Colspan = 6;
                depHeader.BackgroundColor = new BaseColor(230, 230, 230);
                depHeader.Padding = 5;
                tabla.AddCell(depHeader);

                foreach (DataRow r in grupo)
                {
                    int cant = Convert.ToInt32(r["Cantidad"]);
                    string codigo = r["Codigo"].ToString();
                    string deposito = r["Deposito"].ToString();
                    decimal precioMostrado = Convert.ToDecimal(r["PrecioUnitario"]);
                    decimal subtotal = precioMostrado * cant;

                    cantidadLineas++;
                    cantidadArticulos += cant;
                    totalGeneral += subtotal;

                    tabla.AddCell(new PdfPCell(new Phrase(cant.ToString(), fText9)) { NoWrap = true });
                    tabla.AddCell(new PdfPCell(new Phrase(codigo, fText9)) { NoWrap = true });
                    tabla.AddCell(new PdfPCell(new Paragraph(r["Nombre"].ToString(), fText9)));
                    tabla.AddCell(new PdfPCell(new Phrase(deposito, fText9)) { NoWrap = true });
                    tabla.AddCell(new PdfPCell(new Phrase($"$ {precioMostrado:N2}", fText9))
                    { HorizontalAlignment = Element.ALIGN_RIGHT, NoWrap = true });
                    tabla.AddCell(new PdfPCell(new Phrase($"$ {subtotal:N2}", fText9))
                    { HorizontalAlignment = Element.ALIGN_RIGHT, NoWrap = true });
                }
            }


            // Relleno de líneas para estética
            for (int i = detalla.Rows.Count; i < 20; i++)
            {
                for (int j = 0; j < 6; j++)
                {
                    tabla.AddCell(new PdfPCell(new Phrase(" ")) { FixedHeight = 17 });
                }
            }

            document.Add(tabla);
            document.Add(new Paragraph("\n"));


            PdfPTable tbCondCant = new PdfPTable(2);
            tbCondCant.WidthPercentage = 100;
            tbCondCant.SetWidths(new float[] { 70, 30 });

            // ===== CONDICIONES (IZQUIERDA) =====
            PdfPCell celCond = new PdfPCell(
                new Phrase(
                    "Cambios y devoluciones: 7 días desde la entrega.\n" +
                    "Luego del plazo NO aceptamos devoluciones de ningún tipo.\n" +
                    "Revise la mercadería y pruebe todo.\n" +
                    "Gracias.",
                    fText9
                )
            );
            celCond.BorderWidth = 1.2f;
            celCond.MinimumHeight = 45;
            celCond.Padding = 8;
            celCond.HorizontalAlignment = Element.ALIGN_LEFT;
            celCond.VerticalAlignment = Element.ALIGN_MIDDLE;

            tbCondCant.AddCell(celCond);

            // ===== CANTIDADES (DERECHA) =====
            Phrase phCant = new Phrase();
            phCant.Add(new Chunk($"Ítems: {cantidadLineas}\n", fBold10));
            phCant.Add(new Chunk($"Unidades: {cantidadArticulos}", fBold10));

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

            PdfPCell celTot = new PdfPCell(new Phrase($"TOTAL $ {vt.MontoTotal:N2}", fBold14));
            celTot.HorizontalAlignment = Element.ALIGN_RIGHT;
            celTot.BorderWidth = 1.8f;
            celTot.FixedHeight = 30;
            tbTotal.AddCell(celTot);

            document.Add(tbTotal);

            document.Close();
        }


        private DataTable CrearDetalleVentaTable()
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("Producto_ID", typeof(int));
            dt.Columns.Add("Cantidad", typeof(int));
            dt.Columns.Add("Total", typeof(decimal));
            dt.Columns.Add("Neto", typeof(decimal));
            dt.Columns.Add("IvaPorcentaje", typeof(decimal));
            dt.Columns.Add("Deposito_ID", typeof(int));
            dt.Columns.Add("DescuentoLineaPorc", typeof(decimal));

            return dt;
        }
        private void ImportarPedido(IGrouping<string, DataRow> pedido)
        {
            DataRow cab = pedido.First();
            string nroPedido = cab["Número de pedido"].ToString().Trim();

            // ✅ VALIDAR UNA SOLA VEZ
            if (obj.ExistePedido(nroPedido))
            {
                return; // ya fue importado
            }
            string nombre = cab["Nombre (facturación)"].ToString().Trim();
            string apellido = cab["Apellidos (facturación)"].ToString().Trim();
            string rsocial = cab["Empresa (facturación)"].ToString().Trim();
            string correo = cab["Correo electrónico (facturación)"].ToString().Trim();
            string telefono = cab["Teléfono (facturación)"].ToString().Trim();

            DateTime fechaPedido = DateTime.Parse(cab["Fecha del pedido"].ToString());
            //var cliente = dalCl.ObtenerClienteIdPorEmail(correo.Trim(), nombre, apellido, telefono, rsocial);

            Presupuesto vt = new Presupuesto
            {
                Cliente_ID = 1,
                FechaRegisto = DateTime.Parse(cab["Fecha del pedido"].ToString()),
                TipoPresupuesto = "Credito",
                NroComrpobantes = nroPedido
            };

            DataTable dtDetalle = CrearDetalleVentaTable();

            decimal TotalVenta = 0m;
            decimal netoVenta = 0m;
            decimal ivaVenta = 0m;

            foreach (DataRow row in pedido)
            {
                string sku = row["SKU"].ToString().Trim();

                var Producto = dalPr.ObtenerProductoPorCodigo(sku);

                decimal precioUnitario = decimal.Parse(
                    row["Coste de artículo"].ToString(),
                    CultureInfo.InvariantCulture
                );
                int cantidad = Convert.ToInt32(row["Cantidad (- reembolso)"]);

                // IVA del producto
                decimal ivaPorcentaje = Producto?.PorcentajeIva ?? 21m;

                decimal totalLinea = precioUnitario * cantidad;
                decimal netoLinea = totalLinea / (1 + ivaPorcentaje / 100m);
                decimal ivaLinea = totalLinea - netoLinea;

                TotalVenta += totalLinea;
                netoVenta += netoLinea;
                ivaVenta += ivaLinea;

                DataRow dr = dtDetalle.NewRow();

                dr["Producto_ID"] = Producto.Producto_ID;
                dr["Cantidad"] = cantidad;
                dr["Total"] = totalLinea;
                dr["Neto"] = netoLinea;
                dr["IvaPorcentaje"] = ivaPorcentaje;
                dr["Deposito_ID"] = Producto?.Deposito ?? 4;
                dr["DescuentoLineaPorc"] = 0m;

                dtDetalle.Rows.Add(dr);
            }

            vt.MontoTotal = TotalVenta;
            vt.SubTotal = netoVenta;
            vt.MontoIva = ivaVenta;

            //vt...c = cliente.Codigo;

            int VentaID = InsertPresupuesto(vt, dtDetalle, SessionManager.CajaAcutalID);
            //ConfirmarVenta(vt, VentaID, cliente.Codigo);
        }

        public DataTable GetImagenProducto(int id)
        {
            return obj.GetImagenProdcuto(id);
        }

        public DataTable GEtPresuXID(string id)
        {
           return obj.ObtenerPresupuestoPorID(id);
        }
        public void EliminarPresupuesto(string id)
        {
            obj.EliminarPresupuesto(id);
        }
        public void ActualizarPres(string id, DataTable detalle,int clienteID,string nro,decimal total)
        {
            obj.ActualizarPresupuesto(id,detalle,clienteID);


            int presid = Convert.ToInt32(id);

            string rutaSistema = AppDomain.CurrentDomain.BaseDirectory;
            string rutaBase = Path.Combine(rutaSistema, "PDF");
            // 📂 Carpetas del sistema
            string carpetaNotaPedidos = Path.Combine(rutaBase, "NotaPedidos");

            Directory.CreateDirectory(carpetaNotaPedidos);

            string fecha = DateTime.Now.ToString("dd-MM-yyyy");

            string rutaArchivo = Path.Combine(
            carpetaNotaPedidos,
            $"NotaPedido_{nro}_{fecha}.pdf"
        );


            GenerarPDFVenta1(nro,fecha,rutaArchivo,presid,total);
        }


        public void GenerarPDFVenta1(string nroPrdido, string fecha, string filePath, int presid, decimal total)
        {
            DataTable detalla = obj.GetProdPrint(presid);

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

            colDer.AddElement(new Paragraph("NOTA DE PEDIDO", fBold14));
            colDer.AddElement(new Paragraph($"Nº {nroPrdido:00000}", fBold10));
            colDer.AddElement(new Paragraph($"FECHA {fecha:dd/MM/yyyy}", fText9));

            encabezado.AddCell(colDer);

            document.Add(encabezado);
            document.Add(new Paragraph("\n"));


            // ====== TABLA DETALLE ======
            PdfPTable tabla = new PdfPTable(6);
            tabla.WidthPercentage = 100;
            tabla.SetWidths(new float[] { 5, 15, 40, 10, 15, 15 });

            string[] headers = { "CANT", "COD", "DETALLE", "DEPOS.", "P. UNIT", "TOTAL" };

            foreach (string h in headers)
            {
                PdfPCell hc = new PdfPCell(new Phrase(h, fBold10));
                hc.HorizontalAlignment = Element.ALIGN_CENTER;
                hc.BorderWidth = 1.2f;
                hc.FixedHeight = 18;
                tabla.AddCell(hc);
            }

            decimal totalGeneral = 0;

            var grupos = detalla.AsEnumerable()
            .OrderBy(r => r["Deposito"].ToString())
            .ThenBy(r => r["Codigo"].ToString())
            .GroupBy(r => r["Deposito"].ToString());

            foreach (var grupo in grupos)
            {
                // 👉 Fila título del depósito
                PdfPCell depHeader = new PdfPCell(
                    new Phrase($"DEPÓSITO: {grupo.Key}", fBold10)
                );
                depHeader.Colspan = 6;
                depHeader.BackgroundColor = new BaseColor(230, 230, 230);
                depHeader.Padding = 5;
                tabla.AddCell(depHeader);

                foreach (DataRow r in grupo)
                {
                    int cant = Convert.ToInt32(r["Cantidad"]);
                    string codigo = r["Codigo"].ToString();
                    string deposito = r["Deposito"].ToString();
                    decimal precioMostrado = Convert.ToDecimal(r["PrecioUnitario"]);
                    decimal subtotal = precioMostrado * cant;

                    totalGeneral += subtotal;

                    tabla.AddCell(new PdfPCell(new Phrase(cant.ToString(), fText9)) { NoWrap = true });
                    tabla.AddCell(new PdfPCell(new Phrase(codigo, fText9)) { NoWrap = true });
                    tabla.AddCell(new PdfPCell(new Paragraph(r["Nombre"].ToString(), fText9)));
                    tabla.AddCell(new PdfPCell(new Phrase(deposito, fText9)) { NoWrap = true });
                    tabla.AddCell(new PdfPCell(new Phrase($"$ {precioMostrado:N2}", fText9))
                    { HorizontalAlignment = Element.ALIGN_RIGHT, NoWrap = true });
                    tabla.AddCell(new PdfPCell(new Phrase($"$ {subtotal:N2}", fText9))
                    { HorizontalAlignment = Element.ALIGN_RIGHT, NoWrap = true });
                }
            }


            // Relleno de líneas para estética
            for (int i = detalla.Rows.Count; i < 20; i++)
            {
                for (int j = 0; j < 6; j++)
                {
                    tabla.AddCell(new PdfPCell(new Phrase(" ")) { FixedHeight = 17 });
                }
            }

            document.Add(tabla);
            document.Add(new Paragraph("\n"));


            PdfPTable tbCondiciones = new PdfPTable(1);
            tbCondiciones.WidthPercentage = 100;

            PdfPCell celCond = new PdfPCell(
                new Phrase(
                    "Cambios y devoluciones: 7 días desde la entrega.\n" +
                    "Luego del plazo NO aceptamos devoluciones de ningún tipo.\n" +
                    "Revise la mercadería y pruebe todo.\n" +
                    "Gracias.",
                    fText9
                )
            );

            celCond.BorderWidth = 1.2f;
            celCond.MinimumHeight = 45;
            celCond.Padding = 8;

            tbCondiciones.AddCell(celCond);

            document.Add(tbCondiciones);
            document.Add(new Paragraph("\n"));

            // ====== TOTAL FINAL ======
            PdfPTable tbTotal = new PdfPTable(1);
            tbTotal.WidthPercentage = 100;

            PdfPCell celTot = new PdfPCell(new Phrase($"TOTAL $ {total:N2}", fBold14));
            celTot.HorizontalAlignment = Element.ALIGN_RIGHT;
            celTot.BorderWidth = 1.8f;
            celTot.FixedHeight = 30;
            tbTotal.AddCell(celTot);

            document.Add(tbTotal);

            document.Close();
        }

        public DataTable GetPresupuestos()
        {
            return obj.GetPresupuestos();
        }
        public DataTable GetEstados()
        {
            return obj.GetEstados();
        }

        public DataTable GetProdPrint(int id)
        {
            return obj.GetProdPrint(id);
        }

        public DataTable GetPDFPres(string nroseg)
        {
            return obj.GetPDFPres(nroseg);
        }
        public DataTable GetDetallePresupuesto(string presupuestoID)
        {
            return obj.GetDetallePresupuesto(presupuestoID);
        }

        public DataTable GetDetPres(string presupuestoID)
        {
            return obj.GetDetPres(presupuestoID);
        }

        public DataTable GetDatosClientPres(int presupuestoID)
        {
            return obj.GetDatosClientePres(presupuestoID);
        }

        public int ObtenerCorrelativo()
        {
            return obj.ObtenerCorrelativo();
        }
    }
}
