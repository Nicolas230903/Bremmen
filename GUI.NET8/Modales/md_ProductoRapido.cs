using BE;
using BLL.Negocio;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using BLL.Compras;

namespace Markbal.Modales
{
    public partial class md_ProductoRapido : Form
    {
        BLL_Productos pers = new BLL_Productos();
        Productos pr = new Productos();
        public Productos ProductoCreado => pr;
        public string _codbarras;
        BLL_Proveedores bllproveedor = new BLL_Proveedores();
        BLL_Rubros bll_rubro = new BLL_Rubros();

        public md_ProductoRapido(string codbarras)
        {
            InitializeComponent();
            _codbarras = codbarras;
            txtCodBarras.Text = _codbarras;
            CargarProveedores();
        }
        void CargarProveedores()
        {
            System.Data.DataTable dtp = bllproveedor.GetProveedores();
            cmbProveedor.DataSource = dtp;
            cmbProveedor.DisplayMember = "Nombre";
            cmbProveedor.ValueMember = "Proveedor_ID";
        }
        System.Data.DataTable dta;


        private void md_ProductoRapido_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true;
            this.ActiveControl = null;
            this.Shown += md_ProductoRapido_Shown;

            GetIvas();
            GetRubros();
        }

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

            if (string.IsNullOrEmpty(txtDescripcion.Text))
            {
                errores.AppendLine("Por favor, complete el campo Descripcion.");
            }

            if (string.IsNullOrEmpty(txtCodBarras.Text))
            {
                errores.AppendLine("Por favor, complete el campo Posicion Arancelaria.");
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
        void Limpiar()
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            txtDescripcion.Clear();
            txtPrecioCosto.Clear();

            txtUtilidad.Clear();
            cmbIva.SelectedIndex = -1;

            txtIDProductos.Clear();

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
        private void FormatoDecimal_Leave(object sender, EventArgs e)
        {
            if (sender is TextBox txt && decimal.TryParse(txt.Text, out decimal valor))
            {
                txt.Text = valor.ToString("0.00"); // fuerza siempre 2 decimales
            }
        }
        private void btnAgregar_Click(object sender, EventArgs e)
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

                // Validar si el nombre del producto ya existe
                if (pers.ExisteNombre(txtNombre.Text))
                {
                    MessageBox.Show("Este Nombre de Producto ya está registrado. Por favor, use otro.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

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

                pr.Imagen = new byte[0];
                pr.ExtencionImagen = string.Empty; // Valor por defecto


                pr.Codigo = txtCodigo.Text ?? "";
                pr.Nombre = txtNombre.Text ?? "";
                pr.Descripcion = txtDescripcion.Text ?? "";
                pr.Activo = true;
                pr.PrecioCosto = precioCosto;
                pr.Utilidad = precioVenta;
                pr.CodBarras = txtCodBarras.Text ?? "";
                pr.Rubro_ID = (cmbRubro.SelectedValue as int?) ?? 0;
              
                pr.FechaCreacion = DateTime.Now;
                pr.IdIva = (cmbIva.SelectedValue as int?) ?? 0;

                pr.PorcentajeX10 = Convert.ToDecimal(txtPorcX10.Text);
                pr.PorcentajeX20 = Convert.ToDecimal(txtPorcX20.Text);
                pr.PorcentajeX25 = Convert.ToDecimal(txtPorcX25.Text);
                pr.PorcentajeX50 = Convert.ToDecimal(txtPorcX50.Text);
                pr.PorcentajeX100 = Convert.ToDecimal(txtPorcX100.Text);
                pr.PorcentajeXBulto = Convert.ToDecimal(txtPorcXBulto.Text);

                pr.PrecioXUnidad = Convert.ToDecimal(txtPrecioXUni.Text);
                pr.PrecioX10 = Convert.ToDecimal(txtPrecioX10.Text);
                pr.PrecioX20 = Convert.ToDecimal(txtPrecioX20.Text);
                pr.PrecioX25 = Convert.ToDecimal(txtPrecioX25.Text);
                pr.PrecioX50 = Convert.ToDecimal(txtPrecioX50.Text);
                pr.PrecioX100 = Convert.ToDecimal(txtPrecioX100.Text);
                pr.PrecioXBulto = Convert.ToDecimal(txtPrecioXBulto.Text);


                pr.PrecioLista = decimal.TryParse(txtPrecioLista.Text, out decimal lista) ? lista : 0m;
                pr.Descuento = decimal.TryParse(txtDescuento.Text, out decimal desc) ? desc : 0m;
                pr.Proveedor_ID = (int)cmbProveedor.SelectedValue;
                pr.StockMinimo = decimal.TryParse(txtStockMinimo.Text, out decimal stockmin) ? stockmin : 0m;

                pr.Deposito = (cmbDeposito.SelectedIndex as int?) ?? 0;



                int id = pers.InsertProductos(pr); // suponiendo que InsertProductos devuelve el ID

                pr.Producto_ID = id;

                Limpiar();
                this.DialogResult = DialogResult.OK;
                this.Close();



            }
            catch (Exception er)
            {
                // Manejo de errores generales
                MessageBox.Show($"Ocurrió un error: {er.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCodBarras_Click(object sender, EventArgs e)
        {
            //// 🔹 Generar un código EAN-13 válido
            //string codigo = GenerarEAN13();
            //txtCodBarras.Text = codigo;

            //// Configuración del generador para EAN-13
            //var writer = new ZXing.BarcodeWriter
            //{
            //    Format = ZXing.BarcodeFormat.EAN_13,
            //    Options = new ZXing.Common.EncodingOptions
            //    {
            //        Height = 100,
            //        Width = 300,
            //        Margin = 2
            //    },
            //    Renderer = new ZXing.Rendering.BitmapRenderer()
            //};

            //Bitmap imagen = writer.Write(codigo);

            //// Crear carpeta destino
            //string rutaCarpeta = @"D:\Pini\Pini\CodBarras";
            //Directory.CreateDirectory(rutaCarpeta);

            //string rutaPDF = Path.Combine(rutaCarpeta, "CodigoBarras.pdf");

            //// Crear documento PDF
            //Document doc = new Document(PageSize.A4);
            //PdfWriter.GetInstance(doc, new FileStream(rutaPDF, FileMode.Create));
            //doc.Open();

            //// Insertar código de barras como imagen
            //using (MemoryStream ms = new MemoryStream())
            //{
            //    imagen.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
            //    iTextSharp.text.Image pdfImage = iTextSharp.text.Image.GetInstance(ms.ToArray());
            //    pdfImage.Alignment = Element.ALIGN_CENTER;
            //    doc.Add(pdfImage);
            //}

            //// Agregar el texto con el código
            //Paragraph p = new Paragraph("Código generado: " + codigo, FontFactory.GetFont(FontFactory.HELVETICA, 12));
            //p.Alignment = Element.ALIGN_CENTER;
            //doc.Add(p);

            //doc.Close();

            //// Abrir el PDF con visor predeterminado
            //Process.Start(rutaPDF);
        }

        private decimal AjustarPrecio(decimal costo, decimal precioConIva, decimal precioBaseSinIva, out decimal nuevaUtilidad)
        {
            // Tomamos solo los decimales del precio con IVA
            decimal parteEntera = Math.Floor(precioConIva);
            decimal parteDecimal = precioConIva - parteEntera;

            decimal precioAjustado;

            if (parteDecimal < 0.25m)
                precioAjustado = parteEntera;               // Redondea a .00
            else if (parteDecimal < 0.49m)
                precioAjustado = parteEntera + 1.00m;       // Redondea a .50
            else
                precioAjustado = parteEntera + 1.00m;       // Redondea al siguiente entero

            // Calcular utilidad sobre el precio sin IVA
            if (costo > 0)
                nuevaUtilidad = Math.Round(((precioBaseSinIva - costo) / costo) * 100, 2);
            else
                nuevaUtilidad = 0;

            return precioAjustado;
        }

        // 🔹 Método auxiliar para generar un EAN-13 válido
        private string GenerarEAN13()
        {
            Random rnd = new Random();

            // Prefijo 779 para Argentina (puede ser 780 también) + 9 dígitos random
            string base12 = "779";
            for (int i = base12.Length; i < 12; i++)
            {
                base12 += rnd.Next(0, 10).ToString();
            }

            // Calcular dígito verificador
            int suma = 0;
            for (int i = 0; i < 12; i++)
            {
                int digito = int.Parse(base12[i].ToString());
                suma += (i % 2 == 0) ? digito : digito * 3;
            }
            int checkDigit = (10 - (suma % 10)) % 10;

            return base12 + checkDigit;
        }

        private void CalcularPrecioVenta(bool ajusta)
        {
            if (decimal.TryParse(txtPrecioCosto.Text, out decimal costo) &&
                decimal.TryParse(txtUtilidad.Text, out decimal utilidad))
            {
                decimal precioBase = costo + (costo * (utilidad / 100));

                decimal porcentajeIva = 0;
                if (cmbIva.SelectedValue != null)
                {
                    int idIva = (int)cmbIva.SelectedValue;
                    porcentajeIva = (idIva == 1) ? 21 : (idIva == 2) ? 11 : 0;
                }

                decimal precioFinal = precioBase + (precioBase * (porcentajeIva / 100));


                txtPrecioXUni.Text = precioFinal.ToString("0.00");
            }
            else
            {
                txtPrecioXUni.Text = "0.00";
            }
        }



        private void CalcularX10(bool ajusta)
        {
            if (decimal.TryParse(txtPrecioCosto.Text, out decimal costo) &&
              decimal.TryParse(txtPorcX10.Text, out decimal utilidad))
            {
                // 🔹 Precio base (sin IVA)
                decimal precioBase = costo + (costo * (utilidad / 100));

                // 🔹 IVA
                decimal porcentajeIva = 0;
                if (cmbIva.SelectedValue != null)
                {
                    int idIva = (int)cmbIva.SelectedValue;
                    porcentajeIva = (idIva == 1) ? 21 : (idIva == 2) ? 11 : 0;
                }

                // 🔹 Precio final (con IVA)
                decimal precioFinal = precioBase + (precioBase * (porcentajeIva / 100));



                txtPrecioX10.Text = precioFinal.ToString("0.00");
            }
            else
            {
                txtPrecioX10.Text = "0.00";
            }
        }


        private void CalcularX20(bool ajujsta)
        {
            if (decimal.TryParse(txtPrecioCosto.Text, out decimal costo) &&
                decimal.TryParse(txtPorcX20.Text, out decimal utilidad))
            {
                decimal precioBase = costo + (costo * (utilidad / 100));

                decimal porcentajeIva = 0;
                if (cmbIva.SelectedValue != null)
                {
                    int idIva = (int)cmbIva.SelectedValue;
                    porcentajeIva = (idIva == 1) ? 21 : (idIva == 2) ? 11 : 0;
                }

                decimal precioFinal = precioBase + (precioBase * (porcentajeIva / 100));



                txtPrecioX20.Text = precioFinal.ToString("0.00");
            }
            else
            {
                txtPrecioX20.Text = "0.00";
            }
        }



        private void CalcularX25(bool ajusta)
        {
            if (decimal.TryParse(txtPrecioCosto.Text, out decimal costo) &&
              decimal.TryParse(txtPorcX25.Text, out decimal utilidad))
            {
                // Calculo base: costo + utilidad
                decimal precioBase = costo + (costo * (utilidad / 100));

                decimal porcentajeIva = 0;
                if (cmbIva.SelectedValue != null)
                {
                    int idIva = (int)cmbIva.SelectedValue;
                    porcentajeIva = (idIva == 1) ? 21 : (idIva == 2) ? 11 : 0;
                }

                decimal precioFinal = precioBase + (precioBase * (porcentajeIva / 100));

                txtPrecioX25.Text = precioFinal.ToString("0.00");
            }
            else
            {
                txtPrecioX25.Text = "0.00";
            }
        }

        private void CalcularX50(bool ajustaUtilidad)
        {
            if (decimal.TryParse(txtPrecioCosto.Text, out decimal costo) &&
              decimal.TryParse(txtPorcX50.Text, out decimal utilidad))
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


                precioFinal = Math.Round(precioFinal, 0, MidpointRounding.AwayFromZero);

                txtPrecioX50.Text = precioFinal.ToString("0.00");
            }
            else
            {
                txtPrecioX50.Text = "0.00";
            }
        }

        private void CalcularX100(bool ajustaUtilidad)
        {
            if (decimal.TryParse(txtPrecioCosto.Text, out decimal costo) &&
                decimal.TryParse(txtPorcX100.Text, out decimal utilidad))
            {   // Calculo base: costo + utilidad
                decimal precioBase = costo + (costo * (utilidad / 100));

                decimal porcentajeIva = 0;
                if (cmbIva.SelectedValue != null)
                {
                    int idIva = (int)cmbIva.SelectedValue;
                    porcentajeIva = (idIva == 1) ? 21 : (idIva == 2) ? 11 : 0;
                }

                decimal precioFinal = precioBase + (precioBase * (porcentajeIva / 100));


                txtPrecioX100.Text = precioFinal.ToString("0.00");
            }
            else
            {
                txtPrecioX100.Text = "0.00";
            }

        }

        private void CalcularXBulto(bool ajusta)
        {
            if (decimal.TryParse(txtPrecioCosto.Text, out decimal costo) &&
              decimal.TryParse(txtPorcXBulto.Text, out decimal utilidad))
            {
                // Calculo base: costo + utilidad
                decimal precioBase = costo + (costo * (utilidad / 100));

                decimal porcentajeIva = 0;
                if (cmbIva.SelectedValue != null)
                {
                    int idIva = (int)cmbIva.SelectedValue;
                    porcentajeIva = (idIva == 1) ? 21 : (idIva == 2) ? 11 : 0;
                }

                decimal precioFinal = precioBase + (precioBase * (porcentajeIva / 100));


                txtPrecioXBulto.Text = precioFinal.ToString("0.00");
            }
            else
            {
                txtPrecioXBulto.Text = "0.00";
            }
        }

        private void txtPrecioCosto_TextChanged(object sender, EventArgs e)
        {
            CalcularPrecioVenta(false);
            CalcularX10(false);
            CalcularX20(false);
            CalcularX25(false);
            CalcularX50(false);
            CalcularX100(false);
            CalcularXBulto(false);
        }

        private void cmbIva_SelectedIndexChanged(object sender, EventArgs e)
        {

            CalcularPrecioVenta(true);
            CalcularX10(true);
            CalcularX20(true);
            CalcularX25(true);
            CalcularX50(true);
            CalcularX100(true);
            CalcularXBulto(true);
        }

        private void txtUtilidad_TextChanged(object sender, EventArgs e)
        {
            CalcularPrecioVenta(false);
        }

        private void txtPorcX10_TextChanged(object sender, EventArgs e)
        {
            CalcularX10(false);
        }

        private void txtPorcX20_TextChanged(object sender, EventArgs e)
        {
            CalcularX20(false);
        }

        private void txtPorcX25_TextChanged(object sender, EventArgs e)
        {
            CalcularX25(false);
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

        private void btnEliminar_Click(object sender, EventArgs e)
        {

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
            return Math.Round(utilidad, 2);
        }

        private void txtPrecioX10_Leave(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtPrecioCosto.Text, out decimal costo) &&
             decimal.TryParse(txtPrecioX10.Text, out decimal precioX10))
            {
                // ✅ Calcular utilidad a partir del precio ingresado
                decimal utilidad = CalcularUtilidadDesdePrecio(costo, precioX10);
                txtPorcX10.Text = utilidad.ToString("0.00");
            }
        }

        private void txtPrecioX20_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPrecioX25_Leave(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtPrecioCosto.Text, out decimal costo) &&
             decimal.TryParse(txtPrecioX25.Text, out decimal precioX10))
            {
                // ✅ Calcular utilidad a partir del precio ingresado
                decimal utilidad = CalcularUtilidadDesdePrecio(costo, precioX10);
                txtPorcX25.Text = utilidad.ToString("0.00");
            }
        }

        private void txtPrecioX20_Leave(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtPrecioCosto.Text, out decimal costo) &&
            decimal.TryParse(txtPrecioX20.Text, out decimal precioX10))
            {
                // ✅ Calcular utilidad a partir del precio ingresado
                decimal utilidad = CalcularUtilidadDesdePrecio(costo, precioX10);
                txtPorcX20.Text = utilidad.ToString("0.00");
            }
        }

        private void txtPrecioX50_Leave(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtPrecioCosto.Text, out decimal costo) &&
             decimal.TryParse(txtPrecioX50.Text, out decimal precioX10))
            {
                // ✅ Calcular utilidad a partir del precio ingresado
                decimal utilidad = CalcularUtilidadDesdePrecio(costo, precioX10);
                txtPorcX50.Text = utilidad.ToString("0.00");
            }
        }

        private void txtPrecioX100_Leave(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtPrecioCosto.Text, out decimal costo) &&
            decimal.TryParse(txtPrecioX50.Text, out decimal precioX10))
            {
                // ✅ Calcular utilidad a partir del precio ingresado
                decimal utilidad = CalcularUtilidadDesdePrecio(costo, precioX10);
                txtPorcX50.Text = utilidad.ToString("0.00");
            }
        }

        private void txtPrecioXBulto_Leave(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtPrecioCosto.Text, out decimal costo) &&
            decimal.TryParse(txtPrecioXBulto.Text, out decimal precioX10))
            {
                // ✅ Calcular utilidad a partir del precio ingresado
                decimal utilidad = CalcularUtilidadDesdePrecio(costo, precioX10);
                txtPorcXBulto.Text = utilidad.ToString("0.00");
            }
        }

        private void txtPrecioXUni_Leave(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtPrecioCosto.Text, out decimal costo) &&
            decimal.TryParse(txtPrecioXUni.Text, out decimal precioX10))
            {
                // ✅ Calcular utilidad a partir del precio ingresado
                decimal utilidad = CalcularUtilidadDesdePrecio(costo, precioX10);
                txtUtilidad.Text = utilidad.ToString("0.00");
            }
        }

        private void txtPorcX10_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',')
            {
                e.Handled = true; // Bloquea la tecla
            }

            // ✅ Solo permitir una coma
            if (e.KeyChar == ',' && (sender as TextBox).Text.Contains(","))
            {
                e.Handled = true;
            }
        }

        private void txtPorcX20_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',')
            {
                e.Handled = true; // Bloquea la tecla
            }

            // ✅ Solo permitir una coma
            if (e.KeyChar == ',' && (sender as TextBox).Text.Contains(","))
            {
                e.Handled = true;
            }
        }

        private void txtPorcX25_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',')
            {
                e.Handled = true; // Bloquea la tecla
            }

            // ✅ Solo permitir una coma
            if (e.KeyChar == ',' && (sender as TextBox).Text.Contains(","))
            {
                e.Handled = true;
            }
        }

        private void txtPorcX50_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',')
            {
                e.Handled = true; // Bloquea la tecla
            }

            // ✅ Solo permitir una coma
            if (e.KeyChar == ',' && (sender as TextBox).Text.Contains(","))
            {
                e.Handled = true;
            }
        }

        private void txtPorcX100_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',')
            {
                e.Handled = true; // Bloquea la tecla
            }

            // ✅ Solo permitir una coma
            if (e.KeyChar == ',' && (sender as TextBox).Text.Contains(","))
            {
                e.Handled = true;
            }
        }

        private void txtPorcXBulto_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',')
            {
                e.Handled = true; // Bloquea la tecla
            }

            // ✅ Solo permitir una coma
            if (e.KeyChar == ',' && (sender as TextBox).Text.Contains(","))
            {
                e.Handled = true;
            }
        }

        private void txtPorcX10_Leave(object sender, EventArgs e)
        {
            CalcularX10(true);
        }

        private void txtPorcX20_Leave(object sender, EventArgs e)
        {
            CalcularX20(true);
        }

        private void txtPorcX25_Leave(object sender, EventArgs e)
        {
            CalcularX25(true);

        }

        private void txtPorcX50_Leave(object sender, EventArgs e)
        {
            CalcularX50(true);

        }

        private void txtPorcX100_Leave(object sender, EventArgs e)
        {
            CalcularX100(true);

        }

        private void txtPorcXBulto_Leave(object sender, EventArgs e)
        {
            CalcularXBulto(true);

        }

        private void md_ProductoRapido_Shown(object sender, EventArgs e)
        {
            this.KeyPreview = true;
            this.ActiveControl = null;
            this.Shown += md_ProductoRapido_Shown;

        }

        private void RecalcularDesdePrecioLista()
        {
            if (!decimal.TryParse(txtPrecioLista.Text, out decimal precioLista))
                precioLista = 0;

            if (!decimal.TryParse(txtDescuento.Text, out decimal descuento))
                descuento = 0;

            // 🔹 Normalizar descuento
            if (descuento < 0) descuento = 0;
            if (descuento > 100) descuento = 100;

            // 🔹 Precio de costo desde % de descuento
            decimal costo = precioLista * (1 - (descuento / 100m));
            if (costo < 0) costo = 0;

            txtPrecioCosto.Text = costo.ToString("0.00");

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
            RecalcularDesdePrecioLista();
        }

        private void txtDescuento_TextChanged(object sender, EventArgs e)
        {
            RecalcularDesdePrecioLista();
        }
    }
}
