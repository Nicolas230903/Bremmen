using BE;
using BLL.Negocio;
using iTextSharp.text.pdf;
using iTextSharp.text;
using Markbal.Utilidades;
using System;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using ZXing;
//using ZXing.Presentation;
using ZXing.Rendering;
using System.Collections.Generic;
using System.Data.SqlClient;
using DocumentFormat.OpenXml.Drawing.Charts;
using System.Drawing.Printing;
using MessageBox = System.Windows.Forms.MessageBox;
using BE.Afip;
using BLL.AFIP;
using System.Runtime.InteropServices;
using System.Linq;
using Point = System.Drawing.Point;
using BLL.Compras;
using DataTable = System.Data.DataTable;
using Microsoft.VisualBasic.FileIO;
using BLL.NET8.Negocio;
using BE.Entidades;
using VACC;
using System.Globalization;


namespace Markbal
{
    public partial class frm_Productos : Form, IconfirmarSalida
    {
        BLL_Productos pers = new BLL_Productos();
        Productos pr = new Productos();
        BLL_Rubros bll_rubro = new BLL_Rubros();
        BLL_Proveedores bllproveedor = new BLL_Proveedores();
        BLL_Depositos blldepo = new BLL_Depositos();
        private BindingSource bindingSource = new BindingSource();
        private bool cargando = false;
        public frm_Productos()
        {
            InitializeComponent();
            GetRubros();
            GetIvas();
            CargarProveedores();
            CargarDepositos();
        }

        public void CargarDepositos()
        {
            DataTable dtDepo = blldepo.GetDepositos();
            cmbDeposito.DataSource = dtDepo;

            cmbDeposito.DisplayMember = "Nombre";
            cmbDeposito.ValueMember = "Deposito_ID";
        }
        private bool TryParseDecimalUI(string input, out decimal value)
        {
            value = 0m;

            if (string.IsNullOrWhiteSpace(input))
                return false;

            // Normaliza: . o , → ,
            input = input.Replace('.', ',');

            return decimal.TryParse(
                input,
                NumberStyles.Number,
                CultureInfo.GetCultureInfo("es-AR"),
                out value
            );
        }
        void CargarProveedores()
        {
            System.Data.DataTable dtp = bllproveedor.GetProveedores();
            cmbProveedor.DataSource = dtp;
            cmbProveedor.DisplayMember = "Nombre";
            cmbProveedor.ValueMember = "Proveedor_ID";
        }
        System.Data.DataTable dta;

        void GetRubros()
        {
            dta = bll_rubro.GetRubros();
            cmbRubro.DataSource = null;
            cmbRubro.DataSource = dta;
            cmbRubro.DisplayMember = "Nombre";
            cmbRubro.ValueMember = "Rubro_ID";
        }

        void GetIvas()
        {
            dta = pers.GetIva();
            cmbIva.DataSource = null;
            cmbIva.DataSource = dta;
            cmbIva.DisplayMember = "Nombre";
            cmbIva.ValueMember = "IDIva";
        }


        string rutaImagen = "";

        public bool Errores()
        {

            bool Resultado;
            StringBuilder errores = new StringBuilder();

            if (string.IsNullOrEmpty(txtCodigo.Text))
            {
                errores.AppendLine("Por favor, complete el campo Código.");
            }

            if (string.IsNullOrEmpty(txtNombre.Text))
            {
                errores.AppendLine("Por favor, complete el campo Nombre.");
            }

            if (string.IsNullOrEmpty(txtPrecioCosto.Text))
            {
                errores.AppendLine("Por favor, complete el campo Precio.");
            }

            if (string.IsNullOrEmpty(cmbRubro.Text))
            {
                errores.AppendLine("Por favor, complete el campo Rubro.");
            }

            if (errores.Length > 0)
            {
                MessageBox.Show(errores.ToString(), "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Resultado = true;
            }
            else
            {
                Resultado = false;
            }

            return Resultado;
        }

        // Método auxiliar para procesar archivos adjuntos
        private (byte[], string) ProcesarArchivo(OpenFileDialog opfd)
        {
            if (opfd.FileName != string.Empty)
            {
                using (Stream myStream = opfd.OpenFile())
                {
                    using (MemoryStream memoryStream = new MemoryStream())
                    {
                        myStream.CopyTo(memoryStream);
                        return (memoryStream.ToArray(), opfd.SafeFileName);
                    }
                }
            }

            return (new byte[0], "");
        }

        System.Data.DataTable dt;

        void Limpiar()
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            txtDescripcion.Clear();
            txtPrecioCosto.Clear();
            txtStock.Clear();
            txtUtilidad.Clear();
            cmbIva.SelectedValue = 4;

            txtPrecioLista.Clear();
            txtDescuento.Clear();
            txtStockMinimo.Clear();
            cmbProveedor.SelectedValue = 2;

            txtImagen.Clear();
            opfdImagen.Reset();
            txtIDProductos.Clear();
            txtNroComp.Clear();

            txtPorcX10.Clear();
            txtPorcX25.Clear();
            txtPorcX20.Clear();
            txtPorcX50.Clear();
            txtPorcX100.Clear();
            txtPorcXBulto.Clear();
            txtPrecioX10.Clear();
            txtPrecioX20.Clear();
            txtPrecioX25.Clear();
            txtPrecioX50.Clear();
            txtPrecioX100.Clear();
            txtPrecioXBulto.Clear();
            txtPrecioXUni.Clear();

            txtCodBarras.Clear();
        }

        bool imagenModificada = false;

        private System.Windows.Forms.Timer timerBusqueda;
        private bool buscando = false;
        private string textoBusqueda = "";

        private void txtNroComp_TextChanged(object sender, EventArgs e)
        {
            timerBusqueda.Stop();
            timerBusqueda.Start();
        }

        private async void TimerBusqueda_Tick(object sender, EventArgs e)
        {
            timerBusqueda.Stop();

            string texto = txtNroComp.Text.Trim();
            paginaActual = 1;

            await Task.Run(() =>
            {
                if (!string.IsNullOrWhiteSpace(texto))
                {
                    buscando = true;
                    totalRegistros = pers.ContarProductosBuscados(texto);
                }
                else
                {
                    buscando = false;
                    totalRegistros = pers.ObtenerTotalProductos();
                }
            });

            totalPaginas = (int)Math.Ceiling((double)totalRegistros / registrosPorPagina);

            await CargarProductosAsync();
        }

        private void CalcularPrecioVenta(bool ajustaUtilidad)
        {
            if (editandoPrecioPublico) return;

            string costoTxt = txtPrecioCosto.Text.Replace('.', ',');
            string utilidadTxt = txtUtilidad.Text.Replace('.', ',');

            if (decimal.TryParse(costoTxt, out decimal costo) &&
                decimal.TryParse(utilidadTxt, out decimal utilidad))
            {
                decimal precioBase = costo + (costo * (utilidad / 100));

                decimal porcentajeIva = 0;
                if (cmbIva.SelectedValue != null)
                {
                    int idIva = (int)cmbIva.SelectedValue;
                    porcentajeIva = (idIva == 1) ? 21m :
                                    (idIva == 2) ? 11m :
                                    (idIva == 3) ? 10.5m :
                                    0m;
                }


                decimal precioFinal = precioBase + (precioBase * (porcentajeIva / 100));



                precioFinal = Math.Round(precioFinal, 4, MidpointRounding.AwayFromZero);

                txtPrecioXUni.Text = precioFinal.ToString("0.0000");
                txtUtilidad.Text = utilidadTxt;
            }
            else
            {
                txtPrecioXUni.Text = "0.0000";
            }
        }

        private void CalcularX10(bool ajustaUtilidad)
        {
            string costoTxt = txtPrecioCosto.Text.Replace('.', ',');
            string utilidadTxt = txtPorcX10.Text.Replace('.', ',');


            if (decimal.TryParse(costoTxt, out decimal costo) &&
              decimal.TryParse(utilidadTxt, out decimal utilidad))
            {
                // 🔹 Precio base (sin IVA)
                decimal precioBase = costo + (costo * (utilidad / 100));
                decimal porcentajeIva = 0;
                // 🔹 IVA
                if (cmbIva.SelectedValue != null)
                {
                    int idIva = (int)cmbIva.SelectedValue;
                    porcentajeIva = (idIva == 1) ? 21m :
                                    (idIva == 2) ? 11m :
                                    (idIva == 3) ? 10.5m :
                                    0m;
                }

                // 🔹 Precio final (con IVA)
                decimal precioFinal = precioBase + (precioBase * (porcentajeIva / 100));



                precioFinal = Math.Round(precioFinal, 4, MidpointRounding.AwayFromZero);

                txtPrecioX10.Text = precioFinal.ToString("0.0000");
            }
            else
            {
                txtPrecioX10.Text = "0.0000";
            }
        }


        private void CalcularX20(bool ajustaUtilidad)
        {
            string costoTxt = txtPrecioCosto.Text.Replace('.', ',');
            string utilidadTxt = txtPorcX20.Text.Replace('.', ',');


            if (decimal.TryParse(costoTxt, out decimal costo) &&
              decimal.TryParse(utilidadTxt, out decimal utilidad))
            {
                decimal precioBase = costo + (costo * (utilidad / 100));

                decimal porcentajeIva = 0;
                if (cmbIva.SelectedValue != null)
                {
                    int idIva = (int)cmbIva.SelectedValue;
                    porcentajeIva = (idIva == 1) ? 21m :
                                    (idIva == 2) ? 11m :
                                    (idIva == 3) ? 10.5m :
                                    0m;
                }

                decimal precioFinal = precioBase + (precioBase * (porcentajeIva / 100));



                precioFinal = Math.Round(precioFinal, 4, MidpointRounding.AwayFromZero);


                txtPrecioX20.Text = precioFinal.ToString("0.0000");
            }
            else
            {
                txtPrecioX20.Text = "0.0000";
            }
        }

        private void CalcularX25(bool ajustaUtilidad)
        {
            string costoTxt = txtPrecioCosto.Text.Replace('.', ',');
            string utilidadTxt = txtPorcX25.Text.Replace('.', ',');


            if (decimal.TryParse(costoTxt, out decimal costo) &&
              decimal.TryParse(utilidadTxt, out decimal utilidad))
            {
                // Calculo base: costo + utilidad
                decimal precioBase = costo + (costo * (utilidad / 100));

                decimal porcentajeIva = 0;
                if (cmbIva.SelectedValue != null)
                {
                    int idIva = (int)cmbIva.SelectedValue;
                    porcentajeIva = (idIva == 1) ? 21m :
                                    (idIva == 2) ? 11m :
                                    (idIva == 3) ? 10.5m :
                                    0m;
                }

                decimal precioFinal = precioBase + (precioBase * (porcentajeIva / 100));



                precioFinal = Math.Round(precioFinal, 4, MidpointRounding.AwayFromZero);

                txtPrecioX25.Text = precioFinal.ToString("0.0000");
            }
            else
            {
                txtPrecioX25.Text = "0.0000";
            }
        }

        private void CalcularX50(bool ajustaUtilidad)
        {
            string costoTxt = txtPrecioCosto.Text.Replace('.', ',');
            string utilidadTxt = txtPorcX50.Text.Replace('.', ',');


            if (decimal.TryParse(costoTxt, out decimal costo) &&
              decimal.TryParse(utilidadTxt, out decimal utilidad))
            {
                // Calculo base: costo + utilidad
                decimal precioBase = costo + (costo * (utilidad / 100));

                decimal porcentajeIva = 0;
                if (cmbIva.SelectedValue != null)
                {
                    int idIva = (int)cmbIva.SelectedValue;
                    porcentajeIva = (idIva == 1) ? 21m :
                                    (idIva == 2) ? 11m :
                                    (idIva == 3) ? 10.5m :
                                    0m;
                }

                decimal precioFinal = precioBase + (precioBase * (porcentajeIva / 100));


                precioFinal = Math.Round(precioFinal, 4, MidpointRounding.AwayFromZero);

                txtPrecioX50.Text = precioFinal.ToString("0.0000");
            }
            else
            {
                txtPrecioX50.Text = "0.0000";
            }
        }

        private void CalcularX100(bool ajustaUtilidad)
        {
            string costoTxt = txtPrecioCosto.Text.Replace('.', ',');
            string utilidadTxt = txtPorcX100.Text.Replace('.', ',');


            if (decimal.TryParse(costoTxt, out decimal costo) &&
              decimal.TryParse(utilidadTxt, out decimal utilidad))
            {   // Calculo base: costo + utilidad
                decimal precioBase = costo + (costo * (utilidad / 100));

                decimal porcentajeIva = 0;
                if (cmbIva.SelectedValue != null)
                {
                    int idIva = (int)cmbIva.SelectedValue;
                    porcentajeIva = (idIva == 1) ? 21m :
                                    (idIva == 2) ? 11m :
                                    (idIva == 3) ? 10.5m :
                                    0m;
                }

                decimal precioFinal = precioBase + (precioBase * (porcentajeIva / 100));



                precioFinal = Math.Round(precioFinal, 4, MidpointRounding.AwayFromZero);

                txtPrecioX100.Text = precioFinal.ToString("0.0000");
            }
            else
            {
                txtPrecioX100.Text = "0.0000";
            }

        }

        private void CalcularXBulto(bool ajustaUtilidad)
        {
            string costoTxt = txtPrecioCosto.Text.Replace('.', ',');
            string utilidadTxt = txtPorcXBulto.Text.Replace('.', ',');


            if (decimal.TryParse(costoTxt, out decimal costo) &&
              decimal.TryParse(utilidadTxt, out decimal utilidad))
            {
                // Calculo base: costo + utilidad
                decimal precioBase = costo + (costo * (utilidad / 100));

                decimal porcentajeIva = 0;
                if (cmbIva.SelectedValue != null)
                {
                    int idIva = (int)cmbIva.SelectedValue;
                    porcentajeIva = (idIva == 1) ? 21m :
                                    (idIva == 2) ? 11m :
                                    (idIva == 3) ? 10.5m :
                                    0m;
                }

                decimal precioFinal = precioBase + (precioBase * (porcentajeIva / 100));


                precioFinal = Math.Round(precioFinal, 2, MidpointRounding.AwayFromZero);

                txtPrecioXBulto.Text = precioFinal.ToString("0.0000");
            }
            else
            {
                txtPrecioXBulto.Text = "0.0000";
            }
        }


        private void txtNroComp_KeyDown(object sender, KeyEventArgs e)
        {
        }

        int totalRegistros = 0;
        private void frm_Productos_Shown(object sender, EventArgs e)
        {
            this.KeyPreview = true;
            this.ActiveControl = null; // ningún control con foco
            txtNroComp.Focus();

            timerBusqueda = new System.Windows.Forms.Timer();
            timerBusqueda.Interval = 400; // ms (ajustable)
            timerBusqueda.Tick += TimerBusqueda_Tick;


            totalRegistros = pers.ObtenerTotalProductos();
            totalPaginas = (int)Math.Ceiling(
                (double)totalRegistros / registrosPorPagina);

            cargarProductos();
        }


        private void FormatoDecimal_Leave(object sender, EventArgs e)
        {
            if (sender is TextBox txt && decimal.TryParse(txt.Text, out decimal valor))
            {
                txt.Text = valor.ToString("0.0000");
            }
        }


        private void guna2Button1_Click(object sender, EventArgs e)
        {
            if (dtgvProductos.SelectedRows.Count > 0)
            {// Obtener el valor seleccionado del ComboBox o DataGridView
                int Producto_ID = Convert.ToInt32(txtIDProductos.Text);

                // Llamar al método que obtiene los datos desde la base de datos
                System.Data.DataTable resultado = pers.GetArchivos(Producto_ID);

                // Solo procesar el primer registro
                if (resultado.Rows.Count > 0)
                {
                    DataRow row = resultado.Rows[0];  // Obtener solo la primera fila

                    string extencion = row["ExtencionImagen"].ToString();
                    byte[] Imagen = (byte[])row["Imagen"];

                    string direccion = AppDomain.CurrentDomain.BaseDirectory;
                    string carpeta = direccion + "/temp/";
                    string UbicacionCompleta = carpeta + extencion;

                    if (!Directory.Exists(carpeta))
                    {
                        Directory.CreateDirectory(carpeta);
                    }

                    if (File.Exists(UbicacionCompleta))
                    {
                        File.Delete(UbicacionCompleta);
                    }

                    if (txtImagen.Text != "")
                    {
                        File.WriteAllBytes(UbicacionCompleta, Imagen);
                        Process.Start(UbicacionCompleta);
                    }
                    else
                    {
                        MessageBox.Show("No hay imagen cargada");
                    }

                }
                else
                {
                    MessageBox.Show("No se encontró ningún archivo para el número de seguimiento seleccionado.");
                }
            }
            else
            {
                MessageBox.Show("Debe selecionar una fila para ver la imagen");
            }
        }

        private void btnImagen_Click_1(object sender, EventArgs e)
        {
            opfdImagen.Filter = "Todos los archivos (*.*)|*.*";
            try
            {
                if (opfdImagen.ShowDialog() == DialogResult.OK)
                {
                    txtImagen.Text = opfdImagen.FileName;
                    imagenModificada = true;
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        private void btnImportar_Click_1(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog
            {
                Filter = "CSV (*.csv)|*.csv"
            };

            if (ofd.ShowDialog() != DialogResult.OK)
                return;

            System.Data.DataTable dt = LeerCSV(ofd.FileName);

            DataTable staging = MapearProductosCSVaStaging(dt);

            pers.ImportarProductos(staging);

            MessageBox.Show("importacion finalizada correctamente");
            cargarProductos();
        }

        private string ObtenerRubroDesdeCategoria(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
                return null;

            // 🔒 Regla clave: sin jerarquía NO hay rubro
            if (!valor.Contains(">"))
                return null;

            string rubro;

            if (valor.Contains(">>>"))
                rubro = valor.Split(new[] { ">>>" }, StringSplitOptions.None).Last();
            else
                rubro = valor.Split('>').Last();

            rubro = System.Text.RegularExpressions.Regex
                .Replace(rubro, @"^\d+\s*-\s*", "")
                .Trim();

            // 🔒 Filtro de seguridad
            if (rubro.Length == 0 || rubro.Length > 150)
                return null;

            return rubro;
        }


        private DataTable MapearProductosCSVaStaging(DataTable csv)
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("Codigo");
            dt.Columns.Add("Nombre");
            dt.Columns.Add("Descripcion");
            dt.Columns.Add("PrecioCosto");
            dt.Columns.Add("PrecioLista");
            dt.Columns.Add("StockMinimo");
            dt.Columns.Add("CodBarras");
            dt.Columns.Add("Activo");
            dt.Columns.Add("RubroNombre");
            dt.Columns.Add("Proveedor_ID");

            foreach (DataRow row in csv.Rows)
            {
                DataRow n = dt.NewRow();

                n["Codigo"] = row["SKU"];
                n["Nombre"] = row["Nombre"];
                n["Descripcion"] = "";
                n["PrecioCosto"] = row["Precio Normal"];
                n["PrecioLista"] = row["Precio Normal"];
                n["StockMinimo"] = "5";
                n["CodBarras"] = "";
                n["Activo"] = "1";

                string rubro = ObtenerRubroDesdeCategoria(
                    row["Categorías"]?.ToString()
                );


                if (string.IsNullOrWhiteSpace(rubro))
                    continue;

                n["RubroNombre"] = rubro;
                n["Proveedor_ID"] = "1";

                dt.Rows.Add(n);
            }

            return dt;
        }

        private DataTable LeerCSV(string path)
        {
            DataTable dt = new DataTable();

            using (TextFieldParser parser = new TextFieldParser(path))
            {
                parser.SetDelimiters(",");
                parser.HasFieldsEnclosedInQuotes = true;

                // Leer headers
                string[] headers = parser.ReadFields();
                foreach (string h in headers)
                    dt.Columns.Add(h);

                // Leer filas
                while (!parser.EndOfData)
                {
                    string[] fields = parser.ReadFields();
                    dt.Rows.Add(fields);
                }
            }

            return dt;
        }



        private void btnExportar_Click_1(object sender, EventArgs e)
        {

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Archivos Excel|*.xlsx";
            sfd.FileName = "ListaPrecios.xlsx";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // ⚡ Pedir a la BLL/DAL los datos
                    var dt = pers.GetProductsExport();

                    // Exportar al archivo elegidoS
                    pers.ExportarAExcel(dt, sfd.FileName);

                    MessageBox.Show("✅ Lista de precios exportada correctamente.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("❌ Error al exportar: " + ex.Message);
                }
            }
        }

        private void cmbIva_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            CalcularPrecioVenta(true);
            CalcularX10(true);
            CalcularX20(true);
            CalcularX25(true);
            CalcularX50(true);
            CalcularX100(true);
            CalcularXBulto(true);
        }

        private void txtUtilidad_TextChanged_1(object sender, EventArgs e)
        {
            //CalcularPrecioVenta(false);
        }

        private void txtPorcX10_TextChanged(object sender, EventArgs e)
        {
            CalcularX10(false);
        }

        private void txtPorcX50_TextChanged(object sender, EventArgs e)
        {
            CalcularX50(false);
        }

        private void txtPorcX100_TextChanged(object sender, EventArgs e)
        {
            CalcularX100(false);
        }

        private void txtPorcXBulto_TextChanged(object sender, EventArgs e)
        {
            CalcularXBulto(false);
        }

        private void txtPrecioCosto_TextChanged_1(object sender, EventArgs e)
        {
            CalcularPrecioVenta(false);
            CalcularX10(false);
            CalcularX20(false);
            CalcularX25(false);
            CalcularX50(false);
            CalcularX100(false);
            CalcularXBulto(false);
        }
        private void btnCodBarras_Click_1(object sender, EventArgs e)
        {
            //string codigo = GenerarEAN13();
            //txtCodBarras.Text = codigo;
            //string descripcion = txtDescripcion.Text;

            //// 🔹 Generar código de barras (ajustado)
            //var writer = new ZXing.BarcodeWriter
            //{
            //    Format = ZXing.BarcodeFormat.EAN_13,
            //    Options = new ZXing.Common.EncodingOptions
            //    {
            //        Height = 60,   // buena altura sin deformar
            //        Width = 180,
            //        Margin = 0
            //    },
            //    Renderer = new ZXing.Rendering.BitmapRenderer()
            //};

            //Bitmap imagen = writer.Write(codigo);

            //// 🔹 Configurar impresión
            //PrintDocument pd = new PrintDocument();
            //pd.PrinterSettings.PrinterName = "HPRT HT300 - EPL";
            //pd.DefaultPageSettings.PaperSize = new PaperSize("Etiqueta50x25", 200, 100);
            //pd.DefaultPageSettings.Margins = new Margins(1, 1, 1, 1);

            //pd.PrintPage += (s, ev) =>
            //{
            //    ev.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            //    float etiquetaAncho = 200;
            //    float y = 4; // padding superior

            //    // --- Dibujar código de barras ---
            //    float x = (etiquetaAncho - imagen.Width) / 2;
            //    ev.Graphics.DrawImage(imagen, x, y, imagen.Width, imagen.Height);
            //    y += imagen.Height + 3;

            //    // --- Descripción: salto de línea automático ---
            //    using (System.Drawing.Font f = new System.Drawing.Font("Tahoma", 7, System.Drawing.FontStyle.Bold))
            //    {
            //        RectangleF rect = new RectangleF(5, y, etiquetaAncho - 10, 100 - y);
            //        StringFormat sf = new StringFormat
            //        {
            //            Alignment = StringAlignment.Center,
            //            LineAlignment = StringAlignment.Near,
            //            FormatFlags = StringFormatFlags.LineLimit // 🔹 corta al final del espacio
            //        };
            //        ev.Graphics.DrawString(descripcion, f, Brushes.Black, rect, sf);
            //    }
            //};

            //try
            //{
            //    pd.Print();
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show("Error al imprimir: " + ex.Message);
            //}
        }
        // 🔹 Control de navegación con flechas y resaltado de TextBox activo 
        // 🔹 Control de navegación con flechas, evitando controles ocultos o invisibles
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            Control ctrl = this.ActiveControl;
            if (ctrl == null)
                return base.ProcessCmdKey(ref msg, keyData);

            // ✅ Solo aplicar navegación personalizada en TextBox, Guna2TextBox y ComboBox
            if (ctrl is TextBox || ctrl is Guna.UI2.WinForms.Guna2TextBox || ctrl is ComboBox)
            {
                // 🔹 Si es ComboBox:
                if (ctrl is ComboBox combo)
                {
                    // 🟢 Si la lista está desplegada, dejar ↑ ↓ nativos para navegar los ítems
                    if (combo.DroppedDown && (keyData == Keys.Up || keyData == Keys.Down))
                        return base.ProcessCmdKey(ref msg, keyData);

                    // 🟢 Si la lista NO está desplegada:
                    // Permitir que ↑ ↓ cambien el ítem seleccionado dentro del combo
                    if (!combo.DroppedDown && (keyData == Keys.Up || keyData == Keys.Down))
                    {
                        int index = combo.SelectedIndex;

                        if (keyData == Keys.Up && index > 0)
                            combo.SelectedIndex--;
                        else if (keyData == Keys.Down && index < combo.Items.Count - 1)
                            combo.SelectedIndex++;

                        return true; // ya manejamos nosotros
                    }
                }

                // 🔹 Navegación general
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
                    case Keys.Enter: // 🔹 ENTER actúa como flecha abajo
                        MoverDireccion(ctrl, Direccion.Abajo);
                        return true;
                }
            }

            // 🚫 Para todo lo demás (botones, grillas, etc.) → comportamiento normal
            return base.ProcessCmdKey(ref msg, keyData);
        }
        private enum Direccion { Izquierda, Derecha, Arriba, Abajo }

        private void MoverDireccion(System.Windows.Forms.Control actual, Direccion dir)
        {
            var todos = GetAllControls(this)
                .Where(c => EsVisibleEnPantalla(c) && c.Enabled && c.CanSelect && !(c is System.Windows.Forms.Button) && !(c is System.Windows.Forms.DataGridView) && !(c is Guna.UI2.WinForms.Guna2Button) && !(c is System.Windows.Forms.CheckBox))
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

                    case Direccion.Arriba:
                        if (dy < 0 && Math.Abs(dx) < actual.Width * 1.2)
                        {
                            double dist = Math.Sqrt(dx * dx + dy * dy);
                            if (dist < mejorDistancia)
                            {
                                mejorDistancia = dist;
                                candidato = c;
                            }
                        }
                        break;

                    case Direccion.Abajo:
                        // 🔹 Solo considerar candidatos razonablemente cerca (no más de 300 px abajo)
                        if (dy > 0 && dy < 300 && Math.Abs(dx) < actual.Width * 1.5)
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


        // 🔹 Devuelve todos los controles hijos de un formulario o contenedor
        private IEnumerable<System.Windows.Forms.Control> GetAllControls(System.Windows.Forms.Control container)
        {
            foreach (System.Windows.Forms.Control c in container.Controls)
            {
                yield return c;
                foreach (System.Windows.Forms.Control child in GetAllControls(c))
                    yield return child;
            }
        }

        // 🔹 Verifica visibilidad real (control y todos sus padres)
        private bool EsVisibleEnPantalla(System.Windows.Forms.Control ctrl)
        {
            if (!ctrl.Visible) return false;

            // Si alguno de sus padres está oculto, el control no se debe considerar
            System.Windows.Forms.Control parent = ctrl.Parent;
            while (parent != null)
            {
                if (!parent.Visible)
                    return false;
                parent = parent.Parent;
            }

            return true;
        }

        // 🔹 Asigna eventos de foco a todos los TextBox del formulario
        private void AplicarEventosFoco(System.Windows.Forms.Control parent)
        {
            foreach (System.Windows.Forms.Control ctrl in parent.Controls)
            {
                if (ctrl is TextBox)
                {
                    ctrl.Enter += TextBox_Enter;
                    ctrl.Leave += TextBox_Leave;
                }

                // Recorre recursivamente los hijos
                if (ctrl.HasChildren)
                    AplicarEventosFoco(ctrl);
            }
        }

        // 🔹 Evento cuando el TextBox gana foco
        private void TextBox_Enter(object sender, EventArgs e)
        {
            var txt = sender as TextBox;
            if (txt != null)
            {
                txt.BackColor = System.Drawing.Color.White; // Fondo blanco activo
            }
        }

        // 🔹 Evento cuando el TextBox pierde foco
        private void TextBox_Leave(object sender, EventArgs e)
        {
            var txt = sender as TextBox;
            if (txt != null)
            {
                txt.BackColor = System.Drawing.Color.Yellow; // Amarillo suave
            }
        }


        int paginaActual = 1;
        int registrosPorPagina = 0;
        int totalPaginas = 0;

        public void cargarProductos()
        {

            registrosPorPagina = Convert.ToInt32(cmbCantidadRegistros.SelectedItem);

            if (registrosPorPagina == 0)
            {
                registrosPorPagina = 25;
            }

            DataTable dt = buscando
             ? pers.BuscarProductos(textoBusqueda, paginaActual, registrosPorPagina)
             : pers.ObtenerProductosPaginados(paginaActual, registrosPorPagina);

            bindingSource.DataSource = dt;
            dtgvProductos.DataSource = bindingSource;

            lblPagina.Text = dt.Rows.Count == 0
                ? "No se encontraron productos"
                : $"Página {paginaActual} de {totalPaginas} Total Productos {totalRegistros}";

        }

        public void cargarProductosEliminados()
        {

            registrosPorPagina = Convert.ToInt32(cmbCantidadRegistros.SelectedItem);

            if (registrosPorPagina == 0)
            {
                registrosPorPagina = 25;
            }

            DataTable dt = buscando
             ? pers.BuscarProductos(textoBusqueda, paginaActual, registrosPorPagina)
             : pers.ObtenerProductosEliminados(paginaActual, registrosPorPagina);

            bindingSource.DataSource = dt;
            dtgvProductos.DataSource = bindingSource;

            lblPagina.Text = dt.Rows.Count == 0
                ? "No se encontraron productos"
                : $"Página {paginaActual} de {totalPaginas} Total Productos {totalRegistros}";

        }

        private async Task CargarProductosAsync()
        {
            DataTable dt = null;

            await Task.Run(() =>
            {
                dt = buscando
                    ? pers.BuscarProductos(txtNroComp.Text, paginaActual, registrosPorPagina)
                    : pers.ObtenerProductosPaginados(paginaActual, registrosPorPagina);
            });

            dtgvProductos.Invoke(() =>
            {

                bindingSource.DataSource = dt;
                dtgvProductos.DataSource = bindingSource;

                lblPagina.Text = $"Página {paginaActual} de {totalPaginas}";
            });
        }
        public bool hayCambios = false;
        private void frm_Productos_Load_1(object sender, EventArgs e)
        {
            cmbIva.SelectedValue = 4;
            cmbProveedor.SelectedValue = 2;
            foreach (Control c in this.Controls)
            {
                if (c is TextBox txt)
                    txt.TextChanged += (s, ev) => hayCambios = true;
            }
            this.KeyPreview = true;
            this.ActiveControl = null;
            this.Shown += frm_Productos_Shown;

            cargando = true;
            chkActivo.Checked = true;
            //chkAjuste.Checked = false;

            cargarProductos();
            dtgvProductos.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 11F, FontStyle.Bold);
            dtgvProductos.RowsDefaultCellStyle.Font =
            new System.Drawing.Font("Segoe UI", 11F, FontStyle.Bold);

            // Ocultar la columna "Id_Producto"
            if (dtgvProductos.Columns.Contains("Producto_ID")) // Verificar si existe la columna
            {
                dtgvProductos.Columns["Producto_ID"].Visible = false;
            }
            //dtgvProductos.Columns["Descripcion"].Width = 300 // o el valor que quieras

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

            dtgvProductos.ClearSelection();
            cargando = false;


            txtUtilidad.Leave += FormatoDecimal_Leave;
            txtPorcX10.Leave += FormatoDecimal_Leave;
            txtPorcX25.Leave += FormatoDecimal_Leave;
            txtPorcX20.Leave += FormatoDecimal_Leave;
            txtPorcX50.Leave += FormatoDecimal_Leave;
            txtPorcX100.Leave += FormatoDecimal_Leave;
            txtPorcXBulto.Leave += FormatoDecimal_Leave;

            AplicarEventosFoco(this);
        }

        private void btnEliminar_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtIDProductos.Text))
                {
                    MessageBox.Show("Seleccione un producto primero.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int productoId = Convert.ToInt32(txtIDProductos.Text);

                var result = MessageBox.Show("¿Seguro que desea eliminar este producto?",
                                             "Confirmación",
                                             MessageBoxButtons.YesNo,
                                             MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    int rows = pers.EliminarProductos(productoId);

                    if (rows > 0)
                    {
                        MessageBox.Show("Producto eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        cargarProductos();
                        Limpiar();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAgregar_Click_1(object sender, EventArgs e)
        {
            try
            {
                // Validar errores generales
                if (Errores()) return;

                // Validar si el código del producto ya existe
                if (pers.ExisteCodigo(txtCodigo.Text))
                {
                    MessageBox.Show("Este Código de Producto ya está registrado. Por favor, use otro.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                if (cmbProveedor.SelectedValue == null)
                {
                    MessageBox.Show("Seleecione un Proveedor ");
                    return;
                }

                //// Validar si el nombre del producto ya existe
                //if (pers.ExisteNombre(txtNombre.Text))
                //{
                //    MessageBox.Show("Este Nombre de Producto ya está registrado. Por favor, use otro.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                //    return;
                //}

                // Validar que el precio de costo sea un número válido
                if (!decimal.TryParse(txtPrecioCosto.Text, out decimal precioCosto))
                {
                    MessageBox.Show("El precio de costo debe ser un valor numérico.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!decimal.TryParse(txtUtilidad.Text, out decimal precioVenta))
                {
                    MessageBox.Show("El precio de venta debe ser un valor numérico.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Procesar la imagen principal si fue modificada
                if (imagenModificada)
                    (pr.Imagen, pr.ExtencionImagen) = ProcesarArchivo(opfdImagen);
                else
                    (pr.Imagen, pr.ExtencionImagen) = (new byte[0], string.Empty); // Valor por defecto


                // Asignar valores al objeto del producto
                pr.Codigo = txtCodigo.Text ?? "";
                pr.Nombre = txtNombre.Text ?? "";
                pr.Descripcion = txtDescripcion.Text ?? "";
                pr.Activo = true;
                pr.PrecioCosto = precioCosto;
                pr.Utilidad = precioVenta;
                pr.CodBarras = txtCodBarras.Text ?? "";
                pr.Rubro_ID = (cmbRubro.SelectedValue as int?) ?? 0;
                pr.Stock = decimal.TryParse(txtStock.Text, out decimal stock) ? stock : 0m;
                pr.FechaCreacion = DateTime.Now;
                pr.IdIva = (cmbIva.SelectedValue as int?) ?? 4;

                if (!decimal.TryParse(txtPorcX10.Text, out decimal porcX10)) porcX10 = 0m;
                if (!decimal.TryParse(txtPorcX20.Text, out decimal porcX20)) porcX20 = 0m;
                if (!decimal.TryParse(txtPorcX25.Text, out decimal porcX25)) porcX25 = 0m;
                if (!decimal.TryParse(txtPorcX50.Text, out decimal porcX50)) porcX50 = 0m;
                if (!decimal.TryParse(txtPorcX100.Text, out decimal porcX100)) porcX100 = 0m;
                if (!decimal.TryParse(txtPorcXBulto.Text, out decimal porcXBulto)) porcXBulto = 0m;

                if (!decimal.TryParse(txtPrecioXUni.Text, out decimal precioXUni)) precioXUni = 0m;
                if (!decimal.TryParse(txtPrecioX10.Text, out decimal precioX10)) precioX10 = 0m;
                if (!decimal.TryParse(txtPrecioX20.Text, out decimal precioX20)) precioX20 = 0m;
                if (!decimal.TryParse(txtPrecioX25.Text, out decimal precioX25)) precioX25 = 0m;
                if (!decimal.TryParse(txtPrecioX50.Text, out decimal precioX50)) precioX50 = 0m;
                if (!decimal.TryParse(txtPrecioX100.Text, out decimal precioX100)) precioX100 = 0m;
                if (!decimal.TryParse(txtPrecioXBulto.Text, out decimal precioXBulto)) precioXBulto = 0m;

                pr.PorcentajeX10 = porcX10;
                pr.PorcentajeX20 = porcX20;
                pr.PorcentajeX25 = porcX25;
                pr.PorcentajeX50 = porcX50;
                pr.PorcentajeX100 = porcX100;
                pr.PorcentajeXBulto = porcXBulto;

                pr.PrecioXUnidad = precioXUni;
                pr.PrecioX10 = precioX10;
                pr.PrecioX20 = precioX20;
                pr.PrecioX25 = precioX25;
                pr.PrecioX50 = precioX50;
                pr.PrecioX100 = precioX100;
                pr.PrecioXBulto = precioXBulto;


                pr.PrecioLista = decimal.TryParse(txtPrecioLista.Text, out decimal lista) ? lista : 0m;
                pr.Descuento = decimal.TryParse(txtDescuento.Text, out decimal desc) ? desc : 0m;
                pr.Proveedor_ID = (cmbProveedor.SelectedValue as int?) ?? 2;
                pr.StockMinimo = decimal.TryParse(txtStockMinimo.Text, out decimal stockmin) ? stockmin : 0m;


                pr.Deposito = (cmbDeposito.SelectedValue as int?) ?? 1;

                // Insertar el producto en la base de datos
                pers.InsertProductos(pr);

                // Mostrar mensaje de éxito y actualizar la lista de productos
                MessageBox.Show("Se insertó el producto correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                cargarProductos();
                Limpiar();
            }
            catch (Exception er)
            {
                // Manejo de errores generales
                MessageBox.Show($"Ocurrió un error: {er.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeseleccionar_Click_1(object sender, EventArgs e)
        {
            Limpiar();
            dtgvProductos.ClearSelection();
            btnAgregar.Enabled = true;
            chkActivo.Enabled = true;
            txtCodigo.Enabled = true;

            txtNroComp.Focus();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                if (Errores()) return;

                if (cmbProveedor.SelectedValue == null)
                {
                    MessageBox.Show("Seleccione un proveedor");
                    return;
                }

                // Procesar la imagen principal si fue modificada
                if (imagenModificada)
                {
                    (pr.Imagen, pr.ExtencionImagen) = ProcesarArchivo(opfdImagen);
                }
                else
                {
                    if (pr.Imagen == null) pr.Imagen = new byte[0];
                    if (pr.ExtencionImagen == null) pr.ExtencionImagen = "";
                }

                // Asignar valores al objeto del producto
                pr.Producto_ID = int.TryParse(txtIDProductos.Text, out int id) ? id : 0;
                pr.Nombre = txtNombre.Text ?? "";
                pr.Codigo = txtCodigo.Text ?? "";
                pr.PrecioCosto = decimal.TryParse(txtPrecioCosto.Text, out decimal costo) ? costo : 0m;
                pr.Utilidad = decimal.TryParse(txtUtilidad.Text, out decimal utilidad) ? utilidad : 0m;
                pr.Descripcion = txtDescripcion.Text ?? "";
                pr.Activo = chkActivo.Checked;
                pr.Rubro_ID = (cmbRubro.SelectedValue as int?) ?? 0;
                pr.CodBarras = txtCodBarras.Text ?? "";
                pr.Stock = decimal.TryParse(txtStock.Text, out decimal stock) ? stock : 0m;
                pr.IdIva = (cmbIva.SelectedValue as int?) ?? 4;
                if (!decimal.TryParse(txtPorcX10.Text, out decimal porcX10)) porcX10 = 0m;
                if (!decimal.TryParse(txtPorcX20.Text, out decimal porcX20)) porcX20 = 0m;
                if (!decimal.TryParse(txtPorcX25.Text, out decimal porcX25)) porcX25 = 0m;
                if (!decimal.TryParse(txtPorcX50.Text, out decimal porcX50)) porcX50 = 0m;
                if (!decimal.TryParse(txtPorcX100.Text, out decimal porcX100)) porcX100 = 0m;
                if (!decimal.TryParse(txtPorcXBulto.Text, out decimal porcXBulto)) porcXBulto = 0m;

                if (!decimal.TryParse(txtPrecioXUni.Text, out decimal precioXUni)) precioXUni = 0m;
                if (!decimal.TryParse(txtPrecioX10.Text, out decimal precioX10)) precioX10 = 0m;
                if (!decimal.TryParse(txtPrecioX20.Text, out decimal precioX20)) precioX20 = 0m;
                if (!decimal.TryParse(txtPrecioX25.Text, out decimal precioX25)) precioX25 = 0m;
                if (!decimal.TryParse(txtPrecioX50.Text, out decimal precioX50)) precioX50 = 0m;
                if (!decimal.TryParse(txtPrecioX100.Text, out decimal precioX100)) precioX100 = 0m;
                if (!decimal.TryParse(txtPrecioXBulto.Text, out decimal precioXBulto)) precioXBulto = 0m;

                pr.PorcentajeX10 = porcX10;
                pr.PorcentajeX20 = porcX20;
                pr.PorcentajeX25 = porcX25;
                pr.PorcentajeX50 = porcX50;
                pr.PorcentajeX100 = porcX100;
                pr.PorcentajeXBulto = porcXBulto;

                pr.PrecioXUnidad = precioXUni;
                pr.PrecioX10 = precioX10;
                pr.PrecioX20 = precioX20;
                pr.PrecioX25 = precioX25;
                pr.PrecioX50 = precioX50;
                pr.PrecioX100 = precioX100;
                pr.PrecioXBulto = precioXBulto;


                pr.PrecioLista = decimal.TryParse(txtPrecioLista.Text, out decimal lista) ? lista : 0m;
                pr.Descuento = decimal.TryParse(txtDescuento.Text, out decimal desc) ? desc : 0m;
                pr.Proveedor_ID = (cmbProveedor.SelectedValue as int?) ?? 2;
                pr.StockMinimo = decimal.TryParse(txtStockMinimo.Text, out decimal stockmin) ? stockmin : 0m;

                pr.Deposito = (cmbDeposito.SelectedValue as int?) ?? 1;

                // Actualizar el producto en la base de datos
                pers.UpdateProductos(pr, "Modificacion de producto");

                // Mostrar mensaje de éxito y actualizar la lista
                MessageBox.Show("Producto modificado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Limpiar();
                cargarProductos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error al modificar el producto: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void BloqueoTeclas(object sender, KeyPressEventArgs e)
        {
            TextBox txt = sender as TextBox;

            if (txt == null) return;

            // Permitir solo números, coma y punto
            if (!char.IsControl(e.KeyChar) &&
                !char.IsDigit(e.KeyChar) &&
                e.KeyChar != '.' &&
                e.KeyChar != ',')
            {
                e.Handled = true;
                return;
            }

            // ❗ Permitir SOLO un separador decimal
            if ((e.KeyChar == '.' || e.KeyChar == ',') &&
                (txt.Text.Contains('.') || txt.Text.Contains(',')))
            {
                e.Handled = true;
            }
        }
        private void txtCodBarras_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Bloquea la tecla
            }
        }

        private void txtPrecioCosto_KeyPress(object sender, KeyPressEventArgs e)
        {
            BloqueoTeclas(sender, e);
        }

        private void txtUtilidad_KeyPress(object sender, KeyPressEventArgs e)
        {
            BloqueoTeclas(sender, e);
        }

        private void txtPorcX10_KeyPress(object sender, KeyPressEventArgs e)
        {
            BloqueoTeclas(sender, e);
        }

        private void txtPorcX25_KeyPress(object sender, KeyPressEventArgs e)
        {
            BloqueoTeclas(sender, e);
        }

        private void txtPorcX20_KeyPress(object sender, KeyPressEventArgs e)
        {
            BloqueoTeclas(sender, e);
        }

        private void txtPorcX50_KeyPress(object sender, KeyPressEventArgs e)
        {
            BloqueoTeclas(sender, e);
        }

        private void txtPorcX100_KeyPress(object sender, KeyPressEventArgs e)
        {
            BloqueoTeclas(sender, e);
        }

        private void txtPorcXBulto_KeyPress(object sender, KeyPressEventArgs e)
        {
            BloqueoTeclas(sender, e);
        }

        private void txtPorcX20_TextChanged(object sender, EventArgs e)
        {
            CalcularX20(false);
        }

        private void txtPorcX25_TextChanged(object sender, EventArgs e)
        {
            CalcularX25(false);
        }

        private void txtPrecioCosto_Leave(object sender, EventArgs e)
        {
            CalcularPrecioVenta(true);
            CalcularX10(true);
            CalcularX20(true);
            CalcularX25(true);
            CalcularX50(true);
            CalcularX100(true);
            CalcularXBulto(true);
        }

        private void txtUtilidad_Leave(object sender, EventArgs e)
        {
            CalcularPrecioVenta(true);
        }

        private void txtPorcX10_Leave(object sender, EventArgs e)
        {
            string descuentoBien = txtPorcX10.Text.Replace(".", ",");
            txtPorcX10.Text = descuentoBien;
            CalcularX10(true);
        }

        private void txtPorcX20_Leave(object sender, EventArgs e)
        {
            string descuentoBien = txtPorcX20.Text.Replace(".", ",");
            txtPorcX20.Text = descuentoBien;
            CalcularX20(true);
        }

        private void txtPorcX25_Leave(object sender, EventArgs e)
        {
            string descuentoBien = txtPorcX25.Text.Replace(".", ",");
            txtPorcX25.Text = descuentoBien;
            CalcularX25(true);
        }

        private void txtPorcX50_Leave(object sender, EventArgs e)
        {
            string descuentoBien = txtPorcX50.Text.Replace(".", ",");
            txtPorcX50.Text = descuentoBien;
            CalcularX50(true);
        }

        private void txtPorcX100_Leave(object sender, EventArgs e)
        {
            string descuentoBien = txtPorcX100.Text.Replace(".", ",");
            txtPorcX100.Text = descuentoBien;
            CalcularX100(true);
        }

        private void txtPorcXBulto_Leave(object sender, EventArgs e)
        {
            string descuentoBien = txtPorcXBulto.Text.Replace(".", ",");
            txtPorcXBulto.Text = descuentoBien;
            CalcularXBulto(true);
        }

        private decimal CalcularUtilidadDesdePrecio(decimal costo, decimal precioVentaConIva)
        {
            if (costo <= 0) return 0;

            // IVA según el producto
            decimal porcentajeIva = 0;
            if (cmbIva.SelectedValue != null)
            {

                int idIva = (int)cmbIva.SelectedValue;
                porcentajeIva = (idIva == 1) ? 21m :
                                (idIva == 2) ? 11m :
                                (idIva == 3) ? 10.5m :
                                0m;
            }

            // 🔹 Precio SIN IVA (porque la utilidad se mide contra el costo real)
            decimal precioVentaSinIva = precioVentaConIva / (1 + (porcentajeIva / 100));

            // 🔹 Fórmula de utilidad
            decimal utilidad = ((precioVentaSinIva - costo) / costo) * 100;
            return Math.Round(utilidad, 4);
        }

        private void txtPrecioXUni_Leave(object sender, EventArgs e)
        {
            editandoPrecioPublico = false;

            string costoTxt = txtPrecioCosto.Text.Replace('.', ',');
            string presuni = txtPrecioXUni.Text.Replace('.', ',');

            if (decimal.TryParse(costoTxt, out decimal costo) &&
               decimal.TryParse(presuni, out decimal precio))
            {
                // ✅ Calcular utilidad a partir del precio ingresado
                txtUtilidad.Text = CalcularUtilidadDesdePrecio(costo, precio).ToString("0.0000");
            }
        }

        private void txtPrecioX10_Leave(object sender, EventArgs e)
        {
            string costoTxt = txtPrecioCosto.Text.Replace('.', ',');
            string presuni = txtPrecioX10.Text.Replace('.', ',');

            if (decimal.TryParse(costoTxt, out decimal costo) &&
               decimal.TryParse(presuni, out decimal precio))
            {
                // ✅ Calcular utilidad a partir del precio ingresado
                decimal utilidad = CalcularUtilidadDesdePrecio(costo, precio);
                txtPorcX10.Text = utilidad.ToString("0.0000");
            }
        }

        private void txtPrecioX20_Leave(object sender, EventArgs e)
        {
            string costoTxt = txtPrecioCosto.Text.Replace('.', ',');
            string presuni = txtPrecioX20.Text.Replace('.', ',');

            if (decimal.TryParse(costoTxt, out decimal costo) &&
               decimal.TryParse(presuni, out decimal precio))
            {
                // ✅ Calcular utilidad a partir del precio ingresado
                decimal utilidad = CalcularUtilidadDesdePrecio(costo, precio);
                txtPorcX20.Text = utilidad.ToString("0.0000");
            }
        }

        private void txtPrecioX25_Leave(object sender, EventArgs e)
        {
            string costoTxt = txtPrecioCosto.Text.Replace('.', ',');
            string presuni = txtPrecioX25.Text.Replace('.', ',');

            if (decimal.TryParse(costoTxt, out decimal costo) &&
               decimal.TryParse(presuni, out decimal precio))
            {
                // ✅ Calcular utilidad a partir del precio ingresado
                decimal utilidad = CalcularUtilidadDesdePrecio(costo, precio);
                txtPorcX25.Text = utilidad.ToString("0.0000");
            }
        }

        private void txtPrecioX50_Leave(object sender, EventArgs e)
        {
            string costoTxt = txtPrecioCosto.Text.Replace('.', ',');
            string presuni = txtPrecioX50.Text.Replace('.', ',');

            if (decimal.TryParse(costoTxt, out decimal costo) &&
               decimal.TryParse(presuni, out decimal precio))
            {
                // ✅ Calcular utilidad a partir del precio ingresado
                decimal utilidad = CalcularUtilidadDesdePrecio(costo, precio);
                txtPorcX50.Text = utilidad.ToString("0.0000");
            }
        }

        private void txtPrecioX100_Leave(object sender, EventArgs e)
        {
            string costoTxt = txtPrecioCosto.Text.Replace('.', ',');
            string presuni = txtPrecioX100.Text.Replace('.', ',');

            if (decimal.TryParse(costoTxt, out decimal costo) &&
               decimal.TryParse(presuni, out decimal precio))
            {
                // ✅ Calcular utilidad a partir del precio ingresado
                decimal utilidad = CalcularUtilidadDesdePrecio(costo, precio);
                txtPorcX100.Text = utilidad.ToString("0.0000");
            }
        }

        private void txtPrecioXBulto_Leave(object sender, EventArgs e)
        {
            string costoTxt = txtPrecioCosto.Text.Replace('.', ',');
            string presuni = txtPrecioXBulto.Text.Replace('.', ',');

            if (decimal.TryParse(costoTxt, out decimal costo) &&
               decimal.TryParse(presuni, out decimal precio))
            {
                // ✅ Calcular utilidad a partir del precio ingresado
                decimal utilidad = CalcularUtilidadDesdePrecio(costo, precio);
                txtPorcXBulto.Text = utilidad.ToString("0.0000");
            }
        }
        private void rdbProductos_CheckedChanged_1(object sender, EventArgs e)
        {
            cargarProductos();
        }

        private void rdbVerActivo_CheckedChanged(object sender, EventArgs e)
        {
            cargarProductosEliminados();
            chkActivo.Enabled = true;
            
        }

        private void row3Right_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtPrecioXUni_TextChanged(object sender, EventArgs e)
        {

        }

        private void dtgvProductos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dtgvProductos_SelectionChanged_1(object sender, EventArgs e)
        {

            if (cargando) return;

            if (dtgvProductos.SelectedRows.Count > 0)
            {
                DataGridViewRow SelectedRow = dtgvProductos.SelectedRows[0];

                string producto_ID = SelectedRow.Cells["Producto_ID"].Value.ToString() ?? "";
                string Nombre = SelectedRow.Cells["Nombre"].Value.ToString() ?? "";
                string Descripcion = SelectedRow.Cells["Descripcion"].Value.ToString() ?? "";
                string Codigo = SelectedRow.Cells["Codigo"].Value.ToString() ?? "";
                string PrecioCosto = SelectedRow.Cells["Costo"].Value.ToString() ?? "";
                string Activo = SelectedRow.Cells["Activo"].Value.ToString() ?? "";
                string codbarras = SelectedRow.Cells["CodBarras"].Value?.ToString() ?? "";
                txtPorcX10.Text = SelectedRow.Cells["PorcentajeX10"].Value?.ToString() ?? "";
                txtPorcX25.Text = SelectedRow.Cells["PorcentajeX20"].Value?.ToString() ?? "";
                txtPorcX20.Text = SelectedRow.Cells["PorcentajeX25"].Value?.ToString() ?? "";
                txtPorcX50.Text = SelectedRow.Cells["PorcentajeX50"].Value?.ToString() ?? "";
                txtPorcX100.Text = SelectedRow.Cells["PorcentajeX100"].Value?.ToString() ?? "";
                txtPorcXBulto.Text = SelectedRow.Cells["PorcentajeXBulto"].Value?.ToString() ?? "";
                txtPrecioXUni.Text = SelectedRow.Cells["Publico"].Value?.ToString() ?? "";
                txtPrecioX10.Text = SelectedRow.Cells["Distribuidor"].Value?.ToString() ?? "";
                txtPrecioX20.Text = SelectedRow.Cells["Obrador"].Value?.ToString() ?? "";
                txtPrecioX25.Text = SelectedRow.Cells["Lista1"].Value?.ToString() ?? "";
                txtPrecioX50.Text = SelectedRow.Cells["Lista2"].Value?.ToString() ?? "";
                txtPrecioXBulto.Text = SelectedRow.Cells["Lista3"].Value?.ToString() ?? "";
                txtPrecioX100.Text = SelectedRow.Cells["Lista4"].Value?.ToString() ?? "";
                txtStock.Text = SelectedRow.Cells["Stock"].Value.ToString() ?? "";
                cmbIva.SelectedValue = SelectedRow.Cells["IdIva"].Value != DBNull.Value
                    ? Convert.ToInt32(SelectedRow.Cells["IdIva"].Value)
                    : 4;
                txtUtilidad.Text = SelectedRow.Cells["Utilidad"].Value.ToString() ?? "";
                txtPrecioLista.Text = SelectedRow.Cells["PrecioLista"].Value.ToString() ?? "";
                txtDescuento.Text = SelectedRow.Cells["Descuento"].Value.ToString() ?? "";
                cmbProveedor.SelectedValue = SelectedRow.Cells["Proveedor_ID"].Value != DBNull.Value
                    ? Convert.ToInt32(SelectedRow.Cells["Proveedor_ID"].Value)
                    : 2;
                txtStockMinimo.Text = SelectedRow.Cells["StockMinimo"].Value.ToString() ?? "";

                cmbRubro.SelectedValue =
                    SelectedRow.Cells["Rubro_ID"].Value != DBNull.Value
                    ? Convert.ToInt32(SelectedRow.Cells["Rubro_ID"].Value)
                    : 1;

                cmbDeposito.SelectedValue =
                    SelectedRow.Cells["Deposito"].Value != DBNull.Value
                        ? Convert.ToInt32(SelectedRow.Cells["Deposito"].Value)
                        : 1;



                txtIDProductos.Text = producto_ID;
                txtNombre.Text = Nombre;
                txtDescripcion.Text = Descripcion;
                txtCodigo.Text = Codigo;
                chkActivo.Checked = Convert.ToBoolean(Activo);
                txtPrecioCosto.Text = PrecioCosto;
                txtCodBarras.Text = codbarras;

                guna2Button1.Visible = true;

                if (rdbVerActivo.Checked)
                {
                    chkActivo.Enabled = true;
                }
                else
                {
                    chkActivo.Enabled = false;
                }
            
                btnAgregar.Enabled = true;
                btnModificar.Enabled = true;
                btnEliminar.Enabled = true;


                System.Data.DataTable result = pers.GetArchivos(Convert.ToInt32(producto_ID));

                foreach (DataRow row in result.Rows)
                {

                    string extencionImg = row["ExtencionImagen"] != DBNull.Value
                                            ? row["ExtencionImagen"].ToString()
                                            : string.Empty;

                    byte[] Imagen = row["Imagen"] != DBNull.Value
                                            ? (byte[])row["Imagen"]
                                            : null;

                    pr.ExtencionImagen = extencionImg;
                    pr.Imagen = Imagen;

                    txtImagen.Text = extencionImg;
                }

            }
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
        }

        private void RecalcularDesdePrecioLista()
        {
            string listatxt = txtPrecioLista.Text.Replace('.', ',');
            string descuentotxt = txtDescuento.Text.Replace('.', ',');

            if (!decimal.TryParse(listatxt, out decimal precioLista))
                precioLista = 0;

            if (!decimal.TryParse(descuentotxt, out decimal descuento))
                descuento = 0;

            // 🔹 Normalizar descuento
            if (descuento < 0) descuento = 0;
            if (descuento > 100) descuento = 100;

            // 🔹 Precio de costo desde % de descuento
            decimal costo = precioLista * (1 - (descuento / 100m));
            if (costo < 0) costo = 0;

            txtPrecioLista.Text = precioLista.ToString("0.0000");
            txtPrecioCosto.Text = costo.ToString("0.00000");

            // 🔹 Recalcular TODAS las listas
            CalcularPrecioVenta(false);
            CalcularX10(false);
            CalcularX20(false);
            CalcularX25(false);
            CalcularX50(false);
            CalcularX100(false);
            CalcularXBulto(false);
        }


        private void txtPrecioLista_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtDescuento_TextChanged(object sender, EventArgs e)
        {

        }

        private void frm_Productos_Shown_1(object sender, EventArgs e)
        {

        }

        private void btnAnterior_Click(object sender, EventArgs e)
        {
            if (paginaActual > 1)
            {
                paginaActual--;
                cargarProductos();
            }
        }

        private void btnSiguiente_Click(object sender, EventArgs e)
        {
            if (paginaActual < totalPaginas)
            {
                paginaActual++;
                cargarProductos();
            }
        }

        private void cmbCantidadRegistros_SelectedIndexChanged(object sender, EventArgs e)
        {
            cargarProductos();
        }

        private void lblPagina_Click(object sender, EventArgs e)
        {

        }

        private void txtPrecioLista_Leave(object sender, EventArgs e)
        {
            RecalcularDesdePrecioLista();
        }

        private void txtDescuento_Leave(object sender, EventArgs e)
        {
            string descuentoBien = txtDescuento.Text.Replace(".", ",");
            txtDescuento.Text = descuentoBien;
            RecalcularDesdePrecioLista();
        }

        bool editandoPrecioPublico = false;

        private void txtPrecioXUni_Enter(object sender, EventArgs e)
        {
            editandoPrecioPublico = true;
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

        private void txtCodigo_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtCodigo_Leave(object sender, EventArgs e)
        {
            if (pers.ExisteCodigo(txtCodigo.Text))
            {
                MessageBox.Show("Este Código de Producto ya está registrado. Por favor, use otro.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
        }
    }
}
