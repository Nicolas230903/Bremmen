using BE.Afip;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using ZXing;
using ZXing.Common;
using System.Threading.Tasks;
//using BLL.PlantillaPDF;
using BE.NET8.PlantillasPDF;
using QuestPDF.Fluent;

namespace Markbal.Utilidades
{
    public class FacturaTicketPrinter
    {
        private FacturaTicket factura;
        
        public FacturaTicketPrinter(FacturaTicket factura)
        {
            this.factura = factura;
        }

        public void Imprimir()
        {
            
            PrintDocument printDoc = new PrintDocument();
            // Nombre de la impresora térmica real
            string impresoraPrincipal = "POS80 Printer";

            // Fallback (segundo intento)
            string impresoraPDF = "PDFCreator";

            // Lista de impresoras instaladas
            var printers = PrinterSettings.InstalledPrinters.Cast<string>().ToList();

            // ¿Existe y está disponible la térmica?
            bool termicaDisponible = printers.Any(p =>
                p.Equals(impresoraPrincipal, StringComparison.OrdinalIgnoreCase));

            if (termicaDisponible)
            {
                printDoc.PrinterSettings.PrinterName = impresoraPrincipal;
            }
            else
            {
                // Si la térmica no está → usar PDFCreator como fallback
                printDoc.PrinterSettings.PrinterName = impresoraPDF;
            }
            printDoc.DefaultPageSettings.PaperSize = new PaperSize("Ticket", 320, 1000);
            printDoc.PrintPage += PrintPage;

            printDoc.EndPrint += (s, e) =>
            {
                if (termicaDisponible)
                {
                    byte[] abrirCajon = new byte[] { 27, 112, 0, 60, 120 };
                    RawPrinterHelper.SendBytesToPrinter(impresoraPrincipal, abrirCajon);
                }
            };

            printDoc.Print();
        }

        public void ImprimirConCodigoDeBarras()
        {
            PrintDocument printDoc = new PrintDocument();
            printDoc.PrinterSettings.PrinterName = "POS80 Printer";
            printDoc.DefaultPageSettings.PaperSize = new PaperSize("Ticket", 320, 1000);
            printDoc.PrintPage += PrintPageSinAFIP;
            printDoc.Print();
        }


        private void PrintPageSinAFIP(object sender, PrintPageEventArgs e)
        {
            Font fontNormal = new Font("Consolas", 8);
            Font fontBold = new Font("Consolas", 9, FontStyle.Bold);
            float y = 10;
            int ancho = 280;

            // Encabezado (igual que antes)
            e.Graphics.DrawString("PAPEL KORN", fontBold, Brushes.Black, (ancho - e.Graphics.MeasureString("PAPEL KORN", fontBold).Width) / 2, y);
            y += 25;

            e.Graphics.DrawString("Factura pendiente de envío a AFIP", fontBold, Brushes.Black, 10, y);
            y += 25;

            // Datos básicos
            e.Graphics.DrawString($"N° Interno: {factura.NroComprobante}", fontNormal, Brushes.Black, 10, y); y += 15;
            e.Graphics.DrawString($"Fecha: {DateTime.Now:dd/MM/yyyy}", fontNormal, Brushes.Black, 10, y); y += 15;
            e.Graphics.DrawString($"Total: ${factura.Total:0.00}", fontNormal, Brushes.Black, 10, y); y += 25;

            // Detalle igual que el otro ticket
            e.Graphics.DrawString("Detalle:", fontBold, Brushes.Black, 10, y);
            y += 20;

            foreach (var item in factura.Detalles)
            {
                e.Graphics.DrawString($"{item.Cantidad} x {item.Nombre}", fontNormal, Brushes.Black, 10, y);
                y += 15;
            }
            y += 20;

            // ⚠️ Código de barras interno
            string datos = $"{factura.Operacion_ID}";
            //using (var barcodeImage = GenerarCodigoDeBarras(datos))
            //{
            //    e.Graphics.DrawImage(barcodeImage, (ancho - barcodeImage.Width) / 2, (int)y);
            //    y += barcodeImage.Height + 10;
            //}

            e.Graphics.DrawString("Escanee este código para reenviar a AFIP", fontNormal, Brushes.Black, 10, y);
        }

        //private Image GenerarCodigoDeBarras(string texto)
        //{
        //    //var writer = new ZXing.BarcodeWriter
        //    //{
        //    //    Format = ZXing.BarcodeFormat.CODE_128,
        //    //    Options = new ZXing.Common.EncodingOptions
        //    //    {
        //    //        Height = 70,
        //    //        Width = 250,
        //    //        Margin = 2
        //    //    }
        //    //};
        //    //return writer.Write(texto);
        //}

        private void PrintPage(object sender, PrintPageEventArgs e)
        {
            Font fontNormal = new Font("Consolas", 7);
            Font fontBold = new Font("Consolas", 8, FontStyle.Bold);
            Font fontTitle = new Font("Consolas", 11, FontStyle.Bold);

            float y = 10;
            int ancho = 280;

            // ---------- ENCABEZADO ----------
            string nombreFantasia = "PAPEL KORN";
            e.Graphics.DrawString(nombreFantasia, fontTitle, Brushes.Black,
                (ancho - e.Graphics.MeasureString(nombreFantasia, fontTitle).Width) / 2, y);
            y += 20;

            e.Graphics.DrawString(factura.EmpresaNombre, fontNormal, Brushes.Black, 10, y); y += 15;
            e.Graphics.DrawString(factura.EmpresaDireccion, fontNormal, Brushes.Black, 10, y); y += 15;
            e.Graphics.DrawString("CUIT: " + factura.EmpresaCuit, fontNormal, Brushes.Black, 10, y); y += 15;
            e.Graphics.DrawString("Cond.IVA: " + factura.CondicionIVA, fontNormal, Brushes.Black, 10, y); y += 15;
            e.Graphics.DrawString("Ing.Brutos: " + factura.IIBB, fontNormal, Brushes.Black, 10, y); y += 15;
            e.Graphics.DrawString("Inicio Activ.: " + factura.InicioActividades.ToString("dd/MM/yy"), fontNormal, Brushes.Black, 10, y); y += 25;

            // ---------- FACTURA ----------
            string letra = "";

            if (factura.CbteTipo == "1" || factura.CbteTipo == "2" || factura.CbteTipo == "3")
            {
                letra = "A";
            }
            else if (factura.CbteTipo == "11" || factura.CbteTipo == "12" || factura.CbteTipo == "13")
            {
                letra = "C";
            }
            else
            {
                letra = "B";
            }

            string codbasi = "";

            if (factura.CbteTipo == "1")
            {
                codbasi = "001";
            }
            else if (factura.CbteTipo == "2")
            {
                codbasi = "002";
            }
            else if (factura.CbteTipo == "3")
            {
                codbasi = "003";
            }
            else if (factura.CbteTipo == "11")
            {
                codbasi = "011";
            }
            else if (factura.CbteTipo == "12")
            {
                codbasi = "012";
            }
            else if (factura.CbteTipo == "13")
            {
                codbasi = "013";
            }
            else if (factura.CbteTipo == "6")
            {
                codbasi = "006";
            }
            else if (factura.CbteTipo == "7")
            {
                codbasi = "007";
            }
            else if (factura.CbteTipo == "8")
            {
                codbasi = "008";
            }

            string tipo = "";

            if (factura.CbteTipo == "1" || factura.CbteTipo == "11" || factura.CbteTipo == "6")
            {
                tipo = "FACTURA";
            }
            else if (factura.CbteTipo == "8" || factura.CbteTipo == "13" || factura.CbteTipo == "8")
            {
                tipo = "NOTA DE CREDITO";
            }
            else
            {
                tipo = "NOTA DE DEBITO";
            }

            string tipoFactura = tipo + " " + letra + "(" + codbasi + ")";

            e.Graphics.DrawString(tipoFactura, fontBold, Brushes.Black,
                (ancho - e.Graphics.MeasureString(tipoFactura, fontBold).Width) / 2, y);
            y += 20;

            e.Graphics.DrawString("Fecha: " + DateTime.Now.ToString("dd/MM/yy"), fontNormal, Brushes.Black, 10, y);
            e.Graphics.DrawString("Hora: " + DateTime.Now.ToString("HH:mm:ss"), fontNormal, Brushes.Black, 150, y);
            y += 15;

            e.Graphics.DrawString("Nro.Comp.: " + factura.NroComprobante, fontNormal, Brushes.Black, 10, y); y += 15;
            e.Graphics.DrawString("Cond.Venta: " + factura.FormaPago, fontNormal, Brushes.Black, 10, y); y += 20;

            if (letra == "B")
            {

                y += DrawStringMultiline(e.Graphics, "Cliente: " + factura.ClienteNombre, fontNormal, Brushes.Black, 10, y, 260);

                y += DrawStringMultiline(e.Graphics, "Domicilio: " + factura.ClienteDireecion, fontNormal, Brushes.Black, 10, y, 260);

            }
            string ivacliente = "";
            if (factura.ClienteIVA == "1")
            {
                ivacliente = "Inscripto";
            }
            else if (factura.ClienteIVA == "2")
            {
                ivacliente = "Monotributista";
            }
            else if (factura.ClienteIVA == "3")
            {
                ivacliente = "Exento";
            }
            else
            {
                ivacliente = "Consumidor Final";
            }
            // Si es factura A → mostrar datos del cliente
            if (letra == "A" || letra == "C")
            {

                y += DrawStringMultiline(e.Graphics, "Cliente: " + factura.ClienteNombre, fontNormal, Brushes.Black, 10, y, 260);

                e.Graphics.DrawString("CUIT/DNI: " + factura.ClienteCuit, fontNormal, Brushes.Black, 10, y);
                y += 15;

                e.Graphics.DrawString("Cond.IVA: " + ivacliente, fontNormal, Brushes.Black, 10, y);
                y += 15;

                e.Graphics.DrawString("Domicilio: " + factura.ClienteDireecion, fontNormal, Brushes.Black, 10, y);
                y += 25;
            }


            // ---------- DETALLE ----------
            e.Graphics.DrawString("Detalle:", fontBold, Brushes.Black, 10, y);
            y += 20;

            // Dibujar encabezados
            int colCant = 1;    // Cantidad
            int colProd = 40;    // Producto, aumentar espacio
            int colDesc = 180;    // Descuento
            int colSubt = 235;   // Subtotal

            e.Graphics.DrawString("Cant.", fontBold, Brushes.Black, colCant, y);
            e.Graphics.DrawString("Descripción", fontBold, Brushes.Black, colProd, y);
            e.Graphics.DrawString("Desc.%", fontBold, Brushes.Black, colDesc, y);
            e.Graphics.DrawString("Subt.", fontBold, Brushes.Black, colSubt, y);
            y += 20; // Es

            // Dibujar cada ítem
            if (tipo == "NOTA DE DEBITO")
            {
                foreach (var item in factura.Detalles)
                {
                    // 🔹 Agregar IVA al nombre si corresponde
                    string descripcion = item.Descripcion;
                    if (item.IvaPorcentaje == 21)
                    {
                        descripcion += " (21.00)";
                    }

                    // 🔹 Nombre con salto de línea automático
                    int anchoProd = 160;
                    float usadoY = DrawStringMultiline(e.Graphics, descripcion, fontNormal, Brushes.Black, colProd, y, anchoProd);

                    // 🔹 Cantidad alineada a la izquierda
                    e.Graphics.DrawString("1", fontNormal, Brushes.Black, colCant, y);

                    // 🔹 Subtotal alineado a la derecha
                    string subtotalTxt = item.Total.ToString("0.00");
                    e.Graphics.DrawString(subtotalTxt, fontNormal, Brushes.Black,
                        colSubt - (int)e.Graphics.MeasureString(subtotalTxt, fontNormal).Width, y);

                    y += usadoY + 5;
                }

            }
            else
            {
                foreach (var item in factura.Detalles)
                {
                    string descripcion = item.Descripcion;
                    string cantidad = item.Cantidad.ToString();
                    string descuento = item.DescuentoPorc > 0 ? item.DescuentoPorc.ToString("0.00") : "-";
                    string subtotal = item.Total.ToString("0.00");

                    // 1) SEPARAR LA PRIMERA LÍNEA DE LA DESCRIPCIÓN
                    string primeraLinea = descripcion;
                    string resto = "";

                    SizeF size = e.Graphics.MeasureString(primeraLinea, fontNormal);

                    while (size.Width > 130) // ancho de la primera línea
                    {
                        int lastSpace = primeraLinea.LastIndexOf(' ');
                        if (lastSpace <= 0) break;

                        // Cortamos la última palabra a "resto"
                        resto = primeraLinea.Substring(lastSpace) + resto;
                        primeraLinea = primeraLinea.Substring(0, lastSpace);

                        size = e.Graphics.MeasureString(primeraLinea, fontNormal);
                    }

                    // === 2) DIBUJAR PRIMERA LÍNEA ===
                    e.Graphics.DrawString(cantidad, fontNormal, Brushes.Black, colCant, y);
                    e.Graphics.DrawString(primeraLinea, fontNormal, Brushes.Black, colProd, y);
                    e.Graphics.DrawString(descuento, fontNormal, Brushes.Black, colDesc, y);
                    e.Graphics.DrawString(subtotal, fontNormal, Brushes.Black, colSubt, y);

                    y += 15; // bajar a la siguiente línea

                    // === 3) DIBUJAR EL RESTO DE LA DESCRIPCIÓN (SI LO HAY) ===

                    resto = resto.Trim();

                    while (resto.Length > 0)
                    {
                        string linea = resto;
                        SizeF lineSize = e.Graphics.MeasureString(linea, fontNormal);

                        while (lineSize.Width > 130)
                        {
                            int lastSpace = linea.LastIndexOf(' ');
                            if (lastSpace <= 0) break;

                            linea = linea.Substring(0, lastSpace);
                            lineSize = e.Graphics.MeasureString(linea, fontNormal);
                        }

                        // Dibujar solo descripción debajo
                        e.Graphics.DrawString(linea, fontNormal, Brushes.Black, colProd, y);

                        y += 15;

                        if (linea.Length >= resto.Length)
                            break;

                        resto = resto.Substring(linea.Length).Trim();
                    }

                    y += 5; // pequeño margen entre items
                }
            }


            e.Graphics.DrawLine(Pens.Black, 0, y, ancho, y);
            y += 20;

            // ---------- TOTALES ----------
            int colImporte = 275;

            // Subtotal
            string subTxt = "SUBTOTAL:";
            string subVal = factura.SubTotal.ToString("0.00");
            e.Graphics.DrawString(subTxt, fontNormal, Brushes.Black, 10, y);
            e.Graphics.DrawString(subVal, fontNormal, Brushes.Black,
                colImporte - (int)e.Graphics.MeasureString(subVal, fontNormal).Width, y);
            y += 20;

            decimal descVal = factura.DescuentoGenerar; // 👈 Sin "Porc"
                                                 // O prueba con:
            if (descVal > 0) // 👈 Solo mostrar si hay descuento
            {
                decimal totalOriginal = factura.Total / (1 - (descVal / 100m));

                // 🔹 El descuento es la diferencia
                decimal montoDescuento = totalOriginal - factura.Total;

                string descTxt = "DESCUENTO:";
                string totalDesc = montoDescuento.ToString("C");
                e.Graphics.DrawString(descTxt, fontBold, Brushes.Black, 10, y);
                e.Graphics.DrawString(totalDesc, fontBold, Brushes.Black,
                    colImporte - (int)e.Graphics.MeasureString(totalDesc, fontBold).Width, y);
                y += 25;
            }

            if (letra == "A")
            {
                string ivaTxt = "IVA:";
                string ivaVal = factura.IVA.ToString("0.00");
                e.Graphics.DrawString(ivaTxt, fontBold, Brushes.Black, 10, y);
                e.Graphics.DrawString(ivaVal, fontBold, Brushes.Black,
                    colImporte - (int)e.Graphics.MeasureString(ivaVal, fontBold).Width, y);
                y += 25;
            }
            // Total
            string totalTxt = "TOTAL:";
            string totalVal = factura.Total.ToString("0.00");
            e.Graphics.DrawString(totalTxt, fontBold, Brushes.Black, 10, y);
            e.Graphics.DrawString(totalVal, fontBold, Brushes.Black,
                colImporte - (int)e.Graphics.MeasureString(totalVal, fontBold).Width, y);
            y += 25;

            // Pagos
            if (factura.TipoVenta == "Contado")
            {
                // Mostrar forma de pago
                e.Graphics.DrawString("Forma de pago: " + factura.FormaPago, fontNormal, Brushes.Black, 10, y);
                y += 15;

                // Mostrar monto pagado
                string pagoVal = factura.Total.ToString("0.00");
                e.Graphics.DrawString("Pagado:", fontNormal, Brushes.Black, 10, y);
                e.Graphics.DrawString(pagoVal, fontNormal, Brushes.Black,
                    colImporte - (int)e.Graphics.MeasureString(pagoVal, fontNormal).Width, y);
                y += 20;
            }



            // Cantidad de ítems
            e.Graphics.DrawString("Cant. de ítems: " + factura.Detalles.Count, fontNormal, Brushes.Black, 10, y);
            y += 20;

            // Leyenda fiscal
            if (letra == "B")
            {
                string leyenda1 = "Régimen de Transparencia Fiscal al consumidor (Ley 27.743)";

                // Aquí usamos el método DrawStringMultiline para manejar el salto de línea
                int anchoLeyenda = 280; // Ancho para el texto (ajústalo según el espacio disponible)
                float usadoY = DrawStringMultiline(e.Graphics, leyenda1, fontNormal, Brushes.Black, 7, y, anchoLeyenda);
                y += usadoY + 5; // Ajustar la posición para el siguiente texto

                // IVA contenido
                e.Graphics.DrawString("IVA Contenido: " + factura.IVA.ToString("0.00"), fontNormal, Brushes.Black, 10, y);
                y += 15;

                // Otros impuestos
                e.Graphics.DrawString("Otros impuestos: $0.00", fontNormal, Brushes.Black, 10, y);
                y += 25;
            }

            // ---------- CAE ----------
            e.Graphics.DrawString("CAE: " + factura.CAE, fontNormal, Brushes.Black, 10, y);
            y += 15;

            e.Graphics.DrawString("Vto.CAE: " + factura.VtoCAE.ToString("dd/MM/yy"), fontNormal, Brushes.Black, 10, y);
            y += 25;


            // ---------- QR ----------
            if (!string.IsNullOrEmpty(factura.QrUrl))
            {
                try
                {
                    using (Image qrImage = GenerarQR(factura.QrUrl, 100, 100))
                    {
                        e.Graphics.DrawImage(qrImage, (ancho - 100) / 2, (int)y, 100, 100);
                        y += 110;
                    }
                }
                catch
                {
                    e.Graphics.DrawString("[QR no disponible]", fontNormal, Brushes.Black, 10, y);
                    y += 20;
                }
            }
        }


        /// <summary>
        /// Imprime texto con salto de línea automático.
        /// Devuelve el alto usado.
        /// </summary>
        private float DrawStringMultiline(Graphics g, string text, Font font, Brush brush, float x, float y, int maxWidth)
        {
            string[] palabras = text.Split(' ');
            string linea = "";
            float startY = y;

            foreach (string p in palabras)
            {
                string temp = (linea.Length == 0 ? "" : linea + " ") + p;
                SizeF size = g.MeasureString(temp, font);

                // Si el texto excede el ancho, dibuja la línea y salta a la siguiente
                if (size.Width > maxWidth)
                {
                    g.DrawString(linea, font, brush, x, y);
                    y += font.GetHeight() + 2;
                    linea = p;  // Empieza una nueva línea con la palabra actual
                }
                else
                {
                    linea = temp;  // Sigue agregando palabras a la línea
                }
            }

            // Dibuja la última línea, si hay texto restante
            if (!string.IsNullOrEmpty(linea))
            {
                g.DrawString(linea, font, brush, x, y);
                y += font.GetHeight() + 2;
            }

            return y - startY;  // Devuelve la altura usada para ajustar el espacio
        }


        private Image GenerarQR(string qrText, int width = 100, int height = 100)
        {
            var writer = new BarcodeWriterPixelData
            {
                Format = BarcodeFormat.QR_CODE,
                Options = new EncodingOptions
                {
                    Height = height,
                    Width = width,
                    Margin = 0
                }
            };

            var pixelData = writer.Write(qrText);

            // Convertir a Bitmap
            using (var bitmap = new Bitmap(pixelData.Width, pixelData.Height, System.Drawing.Imaging.PixelFormat.Format32bppRgb))
            {
                var bitmapData = bitmap.LockBits(new Rectangle(0, 0, pixelData.Width, pixelData.Height),
                                                 System.Drawing.Imaging.ImageLockMode.WriteOnly,
                                                 bitmap.PixelFormat);
                try
                {
                    System.Runtime.InteropServices.Marshal.Copy(pixelData.Pixels, 0, bitmapData.Scan0, pixelData.Pixels.Length);
                }
                finally
                {
                    bitmap.UnlockBits(bitmapData);
                }

                return new Bitmap(bitmap); // clonar para usar fuera del using
            }
        }
    } 
}
