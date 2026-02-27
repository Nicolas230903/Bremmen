using BE;
using BLL.Negocio;
using iTextSharp.text.pdf;
using iTextSharp.text;
using Markbal.Modales;
using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using Font = iTextSharp.text.Font;
using Rectangle = iTextSharp.text.Rectangle;
using System.Linq;
using TheArtOfDevHtmlRenderer.Adapters;
using System.Collections.Generic;
using iTextSharp.text.pdf.qrcode;
using Service;
using static QuestPDF.Helpers.Colors;
using DAL.Mapers;
using VACC;
using System.Globalization;

namespace Markbal
{
    public partial class frm_Presupuesto : Form, IconfirmarSalida
    {
        BLL_Presupuesto pers = new BLL_Presupuesto();
        BLL_Clientes clientesBLL = new BLL_Clientes();
        BLL_Productos productoBLL = new BLL_Productos();
        BLL_ListasPrecioProveedores bllprecios = new BLL_ListasPrecioProveedores();
        private Usuarios usuarioActual;
        public bool hayCambios = false;
        bool Calcular = false;

        void CargarListas()
        {
            DataTable dt = bllprecios.GetListasActivas();
            cmbListaPrecios.DataSource = dt;
            cmbListaPrecios.DisplayMember = "Nombre";
            cmbListaPrecios.ValueMember = "Descuento";
        }
        public frm_Presupuesto(Usuarios oUsuario = null)
        {
            usuarioActual = oUsuario; //para asignar que usuario es que va a generar el presupuesto
            InitializeComponent();
            this.KeyPreview = true;        // el form escucha primero
            this.ActiveControl = null;
            this.Shown += frm_Presupuesto_Shown;

            txtPrecioVenta1.KeyPress += SoloNumerosYComa;
            txtCant.KeyPress += SoloNumerosYComa;

            CargarListas();

            foreach (DataGridViewColumn col in dataGridView1.Columns)
            {
                col.ReadOnly = col.Name != "Cantidad"; // 🔹 Solo "Cantidad" editable
            }
        }

        private void frm_Presupuesto_Load_1(object sender, EventArgs e)
        {
            foreach (Control c in this.Controls)
            {
                if (c is TextBox txt)
                    txt.TextChanged += (s, ev) => hayCambios = true;
            }
            this.KeyPreview = true;        // el form escucha primero
            this.ActiveControl = null;
            this.Shown += frm_Presupuesto_Shown;

            txtCodigo.Focus();
            txtDescuento.Text = "0.00";
            txtDescGen.Text = "0.00";

            AplicarEventosFoco(this);

            txtPrecioVenta1.KeyPress += SoloNumerosYComa;
            txtCant.KeyPress += SoloNumerosYComa;

            dataGridView1.EditingControlShowing += dataGridView1_EditingControlShowing;

            txtCodigo.KeyUp += txtCodigo_KeyUp;
        }

        private bool TryParseDecimalAR(string texto, out decimal valor)
        {
            valor = 0;
            if (string.IsNullOrWhiteSpace(texto)) return false;
            texto = texto.Trim();
            int lastComma = texto.LastIndexOf(',');
            int lastPoint = texto.LastIndexOf('.');
            if (lastPoint > lastComma)
            {
                texto = texto.Replace(",", "");
                return decimal.TryParse(texto, NumberStyles.Any, CultureInfo.InvariantCulture, out valor);
            }
            texto = texto.Replace(".", "").Replace(",", ".");
            return decimal.TryParse(texto, NumberStyles.Any, CultureInfo.InvariantCulture, out valor);
        }

        private void CalcularTotal()
        {
            decimal total = 0;
            decimal neto = 0;
            decimal totalIva = 0;

            if (dataGridView1.Rows.Count > 0)
            {
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.Cells["SubTotal"].Value != null && !string.IsNullOrEmpty(row.Cells["SubTotal"].Value.ToString()))
                    {
                        if (!TryParseDecimalAR(row.Cells["SubTotal"].Value.ToString(), out decimal subtotal))
                            continue;

                        // IVA %
                        decimal iva = 0;
                        if (row.Cells["Iva"].Value != null)
                            TryParseDecimalAR(row.Cells["Iva"].Value.ToString(), out iva);

                        // Calcular neto e IVA de la línea
                        decimal netoLinea = subtotal / (1 + (iva / 100m));
                        decimal ivaLinea = subtotal - netoLinea;

                        total += subtotal;
                        neto += netoLinea;
                        totalIva += ivaLinea;
                    }
                }

                // 🔹 aplicar descuento general si existe (acepta 10.4 y 10,4)
                decimal descuentoGeneral = 0;
                if (!string.IsNullOrWhiteSpace(txtDescGen.Text))
                    TryParseDecimalAR(txtDescGen.Text, out descuentoGeneral);

                if (descuentoGeneral > 0)
                {
                    decimal montoDescuento = total * (descuentoGeneral / 100m);
                    total -= montoDescuento;

                    // recalcular neto e IVA en base al nuevo total con descuento
                    decimal factor = 1 - (descuentoGeneral / 100m);
                    neto *= factor;
                    totalIva *= factor;
                }

                // Mostrar resultados
                txtTotal.Text = total.ToString("N2");
                txtNeto.Text = neto.ToString("N2");
                txtMontoIva.Text = totalIva.ToString("N2");
            }
            else
            {
                txtTotal.Text = "0.00";
                txtNeto.Text = "0.00";
                txtMontoIva.Text = "0.00";
            }
        }
        private Productos productoActual;

        private void btnBuscarProducto_Click(object sender, EventArgs e)
        {
            using (var modal = new md_Productos())
            {
                var result = modal.ShowDialog();

                if (result == DialogResult.OK)
                {
                    Calcular = true;

                    txtProducto_ID.Text = modal._Prod.Producto_ID.ToString();
                    txtCant.Text = "1";
                    txtCodigo.Text = modal._Prod.Codigo.ToString();
                    decimal multiplicador = cmbListaPrecios.SelectedValue != null ? Convert.ToDecimal(cmbListaPrecios.SelectedValue) : 1.00m;
                    txtProducto.Text = modal._Prod.Nombre;
                    txtDescripcion.Text = modal._Prod.Descripcion;
                    txtPrecioCosto.Text = (modal._Prod.PrecioCosto * multiplicador).ToString("N2");
                    txtPrecioVenta1.Text = (modal._Prod.PrecioCosto * multiplicador).ToString("N2");
                    txtUtilidad.Text = modal._Prod.Utilidad.ToString();
                    txtPorcenX10.Text = modal._Prod.PorcentajeX10.ToString();
                    txtPorcenX20.Text = modal._Prod.PorcentajeX20.ToString();
                    txtPorcenX25.Text = modal._Prod.PorcentajeX25.ToString();
                    txtPorcenX50.Text = modal._Prod.PorcentajeX50.ToString();
                    txtPorcenX100.Text = modal._Prod.PorcentajeX100.ToString();
                    txtPorcenXBulto.Text = modal._Prod.PorcentajeXBulto.ToString();
                    txtPrecioUni.Text = (modal._Prod.PrecioXUnidad * multiplicador).ToString("N2");
                    txtPrecioX10.Text = (modal._Prod.PrecioX10 * multiplicador).ToString("N2");
                    txtPrecioX20.Text = (modal._Prod.PrecioX20 * multiplicador).ToString("N2");
                    txtPrecioX25.Text = (modal._Prod.PrecioX25 * multiplicador).ToString("N2");
                    txtPrecioX50.Text = (modal._Prod.PrecioX50 * multiplicador).ToString("N2");
                    txtPrecioX100.Text = (modal._Prod.PrecioX100 * multiplicador).ToString("N2");
                    txtPrecioXBulto.Text = (modal._Prod.PrecioXBulto * multiplicador).ToString("N2");
                    txtIva.Text = modal._Prod.IdIva.ToString();
                    txtDeposito.Text = modal._Prod.Deposito.ToString();
                    txtStock.Text = modal._Prod.Stock.ToString();
                    productoActual = modal._Prod;
                    Calcular = false;
                    SeleccionarPresentacion();

                    txtPrecioVenta1.Focus();
                }
                else
                {
                    txtCodigo.Select();
                }
            }
        }

        private void AplicarListaDePrecios()
        {
            if (productoActual == null) return;
            if (cmbListaPrecios.SelectedValue == null) return;

            decimal multiplicador = Convert.ToDecimal(cmbListaPrecios.SelectedValue);

            txtPrecioCosto.Text = (productoActual.PrecioCosto * multiplicador).ToString("0.00");
            txtPrecioVenta1.Text = (productoActual.PrecioCosto * multiplicador).ToString("0.00");

            txtPrecioUni.Text = (productoActual.PrecioXUnidad * multiplicador).ToString("0.00");
            txtPrecioX10.Text = (productoActual.PrecioX10 * multiplicador).ToString("0.00");
            txtPrecioX20.Text = (productoActual.PrecioX20 * multiplicador).ToString("0.00");
            txtPrecioX25.Text = (productoActual.PrecioX25 * multiplicador).ToString("0.00");
            txtPrecioX50.Text = (productoActual.PrecioX50 * multiplicador).ToString("0.00");
            txtPrecioX100.Text = (productoActual.PrecioX100 * multiplicador).ToString("0.00");
            txtPrecioXBulto.Text = (productoActual.PrecioXBulto * multiplicador).ToString("0.00");
        }

        private void SoloNumerosYComa(object sender, KeyPressEventArgs e)
        {
            // Permitir: control (borrar, tab, etc.)
            if (char.IsControl(e.KeyChar))
            {
                return;
            }

            // Permitir: números
            if (char.IsDigit(e.KeyChar))
            {
                return;
            }

            // Permitir: coma solo una vez
            TextBox txt = sender as TextBox;
            if (e.KeyChar == ',' && !txt.Text.Contains(','))
            {
                return;
            }

            // Si llega acá, no es válido
            e.Handled = true;
        }

        private void BtnAgregarProducto_Click_1(object sender, EventArgs e)
        {
            decimal Precio = 0;
            bool Producto_existe = false;

            if (string.IsNullOrWhiteSpace(txtProducto_ID.Text))
            {
                return;
            }

            int cantidad = int.Parse(txtCant.Text);
            int stock = int.Parse(txtStock.Text);

            if (cantidad > stock)
            {
                DialogResult result = MessageBox.Show(
                    "La cantidad ingresada es mayor al stock disponible.\n" +
                    "¿Desea continuar igualmente?",
                    "Stock insuficiente",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.No)
                {
                    // El usuario eligió NO → cancelar la operación
                    return;
                }

                // Si elige SÍ → continuar con la venta/presupuesto igual
            }

            if (int.Parse(txtProducto_ID.Text) == 0)
            {
                MessageBox.Show("Por favor, tiene que seleccionar un producto.");
                return;
            }

            if (decimal.Parse(txtCant.Text) <= 0)
            {
                MessageBox.Show("Por favor debe indicar una cantidad válida del producto, no puede ser 0 ni negativa.");
                return;
            }

            decimal cantidadNueva = Convert.ToDecimal(txtCant.Text);

            // 🔹 Recorrer las filas para verificar si el producto ya existe
            foreach (DataGridViewRow fila in dataGridView1.Rows)
            {
                if (fila.Cells["Producto_ID"].Value != null &&
                    fila.Cells["Producto_ID"].Value.ToString() == txtProducto_ID.Text &&
                    txtCodigo.Text != "VARIOS IVA INC") // 🔸 Si el código NO es 2, se suma
                {
                    // Sumar correctamente las cantidades
                    decimal cantidadExistente = Convert.ToDecimal(fila.Cells["Cantidad"].Value);
                    decimal cantidadTotal = cantidadExistente + cantidadNueva;

                    fila.Cells["Cantidad"].Value = cantidadTotal;

                    // Recalcular subtotal
                    decimal precioUnit = Convert.ToDecimal(fila.Cells["Precio"].Value);
                    decimal subtotal = cantidadTotal * precioUnit;
                    fila.Cells["Subtotal"].Value = subtotal.ToString("0.00");

                    CalcularTotal();

                    Producto_existe = true;
                    break;
                }
            }

            // 🔹 Si el producto no existe o el código es 2 → agregalo como nuevo
            if (!Producto_existe)
            {
                Precio = Convert.ToDecimal(txtPrecioVenta1.Text);
                decimal subtotal = Convert.ToDecimal(txtPrecioVenta1.Text) * cantidad;
                int Deposito = Convert.ToInt32(txtDeposito.Text);

                int ivaId = int.Parse(txtIva.Text);
                decimal porcIva = 0;

                switch (ivaId)
                {
                    case 1: porcIva = 21; break;
                    case 2: porcIva = 11; break;
                    case 3: porcIva = 10.5m; break;
                    case 4: porcIva = 21; break;
                    case 5: porcIva = 10.5m; break;
                }

                dataGridView1.Rows.Add(new object[] {
                txtProducto_ID.Text,            // Producto_ID
                txtCodigo.Text,                 // Código
                txtProducto.Text,               // Producto
                txtDescripcion.Text,            // Descripción
                Precio.ToString("0.00"),        // Precio
                txtCant.Text,                   // Cantidad
                porcIva.ToString(),             // IVA
                subtotal.ToString("0.00"),      // Subtotal
                Deposito.ToString(),            // Depósito
                txtDescuento.Text               // Descuento
        });

                // Recalcular el total
                CalcularTotal();
                Limpiar();
                // 🔹 Asegurar que el grid permita edición
                dataGridView1.ReadOnly = false;
                dataGridView1.Columns["Cantidad"].ReadOnly = false;

            }
        }

        public void Limpiar()
        {
            txtCodigo.Clear();
            txtProducto.Clear();
            txtDescripcion.Clear();
            txtProducto_ID.Clear();
            txtPrecioVenta1.Clear();
            txtPrecioCosto.Clear();
            txtCant.Clear();

            txtPorcenX10.Clear();
            txtPorcenX20.Clear();
            txtPorcenX25.Clear();
            txtPorcenX50.Clear();
            txtPorcenX100.Clear();
            txtPorcenXBulto.Clear();
            txtUtilidad.Clear();
            txtPrecioVenta.Clear();

            cmbListaCantidad.SelectedIndex = -1;

            txtStock.Clear();

            txtCodigo.Focus();
        }

        string nroDocumento = "";


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void txtCant_TextChanged(object sender, EventArgs e)
        {
            if (cmbListaCantidad.SelectedItem != null)
            {
                string presentacion = cmbListaCantidad.SelectedItem.ToString();

                if (!string.IsNullOrWhiteSpace(txtCant.Text) && !string.IsNullOrWhiteSpace(txtIva.Text))
                {
                    decimal costo;
                    if (!decimal.TryParse(txtPrecioCosto.Text, out costo))
                    {
                        costo = 0; // si está vacío o no es número
                    }

                    if (txtPrecioVenta1.Text == txtPrecioCosto.Text)
                    {
                        if (ActiveControl == txtCant)
                        {

                            decimal costo1;
                            if (!decimal.TryParse(txtPrecioVenta1.Text, out costo1))
                            {
                                costo1 = 0; // si está vacío o no es número
                            }

                            // Copiar el mismo valor como precio venta base
                            txtPrecioVenta.Text = costo1.ToString("");
                            txtPrecioCosto.Text = costo1.ToString("");

                            // Aplicar descuento si hay (acepta 10.4 y 10,4)
                            decimal descuento = 0;
                            if (!string.IsNullOrWhiteSpace(txtDescuento.Text))
                                TryParseDecimalAR(txtDescuento.Text, out descuento);

                            if (descuento > 0)
                                costo1 -= (costo1 * (descuento / 100m));

                            // Calcular el total multiplicando por la cantidad
                            int cantida = 1;
                            int.TryParse(txtCant.Text, out cantida);
                            if (cantida <= 0) cantida = 1;

                            decimal total = costo1 * cantida;


                            return; // salimos para no recalcular utilidad ni IVA
                        }
                    }

                    int cantidad;
                    if (!int.TryParse(txtCant.Text, out cantidad))
                    {
                        cantidad = 1; // si no es número, por defecto 0
                    }

                    int ivaId;
                    if (!int.TryParse(txtIva.Text, out ivaId))
                    {
                        ivaId = 0; // si no hay IVA válido, 0
                    }

                    if (cantidad > 0)
                    {
                        decimal total = CalcularPrecioPorPresentacion(presentacion, cantidad, ivaId, costo);
                        total = Math.Round(total, 0, MidpointRounding.AwayFromZero);

                    }
                    else
                    {

                    }
                }
            }
        }

        private void txtCant_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        public void BuscarProducto(string codigoBarras)
        {
            var producto = productoBLL.GetProdCodigo(codigoBarras);

            if (producto == null)
            {
                producto = productoBLL.BuscarPorBarras(codigoBarras);
            }

            if (producto != null)
            {
                Calcular = true;

                txtProducto_ID.Text = producto.Producto_ID.ToString();

                txtProducto.Text = producto.Nombre;
                txtDescripcion.Text = producto.Descripcion;
                decimal multiplicador = cmbListaPrecios.SelectedValue != null ? Convert.ToDecimal(cmbListaPrecios.SelectedValue) : 1.00m;
                txtPrecioCosto.Text = (producto.PrecioCosto * multiplicador).ToString("N2");
                txtPrecioVenta1.Text = (producto.PrecioCosto * multiplicador).ToString("N2");
                txtPorcenX10.Text = producto.PorcentajeX10.ToString();
                txtPorcenX20.Text = producto.PorcentajeX20.ToString();
                txtPorcenX25.Text = producto.PorcentajeX25.ToString();
                txtPorcenX50.Text = producto.PorcentajeX50.ToString();
                txtPorcenX100.Text = producto.PorcentajeX100.ToString();
                txtPrecioUni.Text = (producto.PrecioXUnidad * multiplicador).ToString();
                txtPrecioX10.Text = (producto.PrecioX10 * multiplicador).ToString("N2");
                txtPrecioX20.Text = (producto.PrecioX20 * multiplicador).ToString("N2");
                txtPrecioX25.Text = (producto.PrecioX25 * multiplicador).ToString("N2");
                txtPrecioX50.Text = (producto.PrecioX50 * multiplicador).ToString("N2");
                txtPrecioX100.Text = (producto.PrecioX100 * multiplicador).ToString("N2");
                txtPrecioXBulto.Text = (producto.PrecioXBulto * multiplicador).ToString("N2");
                txtPorcenXBulto.Text = producto.PorcentajeXBulto.ToString();
                txtUtilidad.Text = producto.Utilidad.ToString();
                txtIva.Text = producto.IdIva.ToString();
                txtDeposito.Text = producto.Deposito.ToString();
                txtStock.Text = producto.Stock.ToString();
                txtCodigo.Text = producto.Codigo.ToString();

                productoActual = producto;
                Calcular = false;

                SeleccionarPresentacion();

                txtPrecioVenta1.Focus();
            }
            else
            {
                MessageBox.Show("Producto no encontrado, pruebe con la búsqueda manual.");
                btnBuscarProducto.PerformClick();
            }
        }

        private decimal CalcularPrecioPorPresentacion(string presentacion, int cantidad, int ivaId, decimal costo)
        {

            decimal total = 0;

            // Escalas con el rango máximo válido para cada presentación
            var escalas = new List<(string nombre, int maximo, decimal porcentaje)>
            {
                ("XUnidad", 9, decimal.Parse(txtUtilidad.Text)),
                ("X10", 19, decimal.Parse(txtPorcenX10.Text)),
                ("X20", 24, decimal.Parse(txtPorcenX20.Text)),
                ("X25", 49, decimal.Parse(txtPorcenX25.Text)),
                ("X50", 99, decimal.Parse(txtPorcenX50.Text)),
                ("X100", 999, decimal.Parse(txtPorcenX100.Text)), // hasta 999 por ejemplo
                ("XBulto", int.MaxValue, decimal.Parse(txtPorcenXBulto.Text))
            };

            // buscar escala actual
            var escala = escalas.FirstOrDefault(e => e.nombre == presentacion);

            if (escala.nombre == null) return 0; // no encontrado

            decimal precioUnit;

            // ahora ver si la cantidad aún está dentro del rango de esta escala
            if (cantidad <= escala.maximo)
            {
                // precio unitario con la escala
                precioUnit = costo + (costo * (escala.porcentaje / 100));
            }
            else
            {
                // si se pasa, buscar la siguiente escala y recalcular excedente
                int index = escalas.FindIndex(e => e.nombre == presentacion);
                int siguienteMaximo = escalas[index + 1].maximo;
                decimal sigPorcentaje = escalas[index + 1].porcentaje;

                // promedio ponderado (hasta la escala + excedente en siguiente escala)
                int cantidadEnEscala = escala.maximo;
                decimal precioUnitEscala = costo + (costo * (escala.porcentaje / 100));

                int excedente = cantidad - escala.maximo;
                decimal precioUnitExcedente = costo + (costo * (sigPorcentaje / 100));

                // precio unitario promedio
                precioUnit = ((cantidadEnEscala * precioUnitEscala) + (excedente * precioUnitExcedente)) / cantidad;
            }

            // 🔹 aplicar descuento (%) — acepta 10.4 y 10,4
            decimal descuento = 0;
            if (!string.IsNullOrWhiteSpace(txtDescuento.Text))
                TryParseDecimalAR(txtDescuento.Text, out descuento);

            if (descuento > 0)
                precioUnit -= (precioUnit * (descuento / 100m));

            // 🔹 aplicar IVA
            //if (ivaId == 1) precioUnit *= 1.21m;  // 21%
            //else if (ivaId == 2) precioUnit *= 1.11m;
            //else if (ivaId == 3) precioUnit *= 1.105m; // 10.5%

            precioUnit = Math.Round(precioUnit, 0, MidpointRounding.AwayFromZero);
            // 🔹 aplicar redondeo escalonado
            //precioUnit = RedondearEscalonado(precioUnit);

            // 🔹 calcular total
            total = cantidad * precioUnit;

            // mostrar precio de venta unitario en textbox
            //txtPrecioVenta1.Text = precioUnit.ToString("0.00");

            return total;
        }
        private void txtPrecioVenta_TextChanged(object sender, EventArgs e)
        {
            if (Calcular) return;

            decimal costo;
            if (!decimal.TryParse(txtPrecioCosto.Text, out costo))
            {
                costo = 0; // si está vacío o no es número
            }

            if (ActiveControl == txtPrecioVenta1)
            {
                decimal costo1;
                if (!decimal.TryParse(txtPrecioVenta1.Text, out costo1))
                {
                    costo1 = 0; // si está vacío o no es número
                }

                // Copiar el mismo valor como precio venta base
                txtPrecioVenta.Text = costo1.ToString();
                txtPrecioCosto.Text = costo1.ToString();

                // Aplicar descuento si hay (acepta 10.4 y 10,4)
                decimal descuento = 0;
                if (!string.IsNullOrWhiteSpace(txtDescuento.Text))
                    TryParseDecimalAR(txtDescuento.Text, out descuento);

                if (descuento > 0)
                    costo1 -= (costo1 * (descuento / 100m));

                // Calcular el total multiplicando por la cantidad
                int cantidad = 1;
                int.TryParse(txtCant.Text, out cantidad);
                if (cantidad <= 0) cantidad = 1;

                decimal total = costo1 * cantidad;


                return; // salimos para no recalcular utilidad ni IVA
            }

            if (cmbListaCantidad.SelectedItem != null)
            {
                string presentacion = cmbListaCantidad.SelectedItem.ToString();

                if (!string.IsNullOrWhiteSpace(txtCant.Text) && !string.IsNullOrWhiteSpace(txtIva.Text))
                {
                    int cantidad;
                    if (!int.TryParse(txtCant.Text, out cantidad)) cantidad = 1;

                    int ivaId;
                    if (!int.TryParse(txtIva.Text, out ivaId)) ivaId = 0;

                    if (cantidad > 0)
                    {
                        // 🔹 Calculo bruto
                        decimal total = CalcularPrecioPorPresentacion(presentacion, cantidad, ivaId, costo);

                        txtPrecioCosto.Text = txtPrecioVenta1.Text;

                        total = Math.Round(total, 0, MidpointRounding.AwayFromZero);


                    }
                    else
                    {

                    }
                }
            }
        }

        private string SeleccionarPresentacion()
        {
            using (var modal = new md_Presentaciones())
            {
                var result = modal.ShowDialog();

                if (result == DialogResult.OK)
                {
                    var presentacion = modal.PresentacionSeleccionada;
                    cmbListaCantidad.SelectedItem = modal.PresentacionSeleccionada;

                    decimal multplicador = Convert.ToDecimal(cmbListaPrecios.SelectedValue);

                    switch (presentacion)
                    {
                        case "X10":
                            txtCant.Text = "10";
                            txtPrecioCosto.Text = (Convert.ToDecimal(txtPrecioX10.Text) * multplicador).ToString("N2");
                            txtPrecioVenta1.Text = (Convert.ToDecimal(txtPrecioX10.Text) * multplicador).ToString("N2");
                            break;
                        case "X20":
                            txtCant.Text = "20";
                            txtPrecioCosto.Text = (Convert.ToDecimal(txtPrecioX20.Text) * multplicador).ToString("N2");
                            txtPrecioVenta1.Text = (Convert.ToDecimal(txtPrecioX20.Text) * multplicador).ToString("N2");
                            break;
                        case "X25":
                            txtCant.Text = "25";
                            txtPrecioCosto.Text = (Convert.ToDecimal(txtPrecioX25.Text) * multplicador).ToString("N2");
                            txtPrecioVenta1.Text = (Convert.ToDecimal(txtPrecioX25.Text) * multplicador).ToString("N2");
                            break;
                        case "X50":
                            txtCant.Text = "50";
                            txtPrecioCosto.Text = (Convert.ToDecimal(txtPrecioX50.Text) * multplicador).ToString("N2");
                            txtPrecioVenta1.Text = (Convert.ToDecimal(txtPrecioX50.Text) * multplicador).ToString("N2");
                            break;
                        case "X100":
                            txtCant.Text = "100";
                            txtPrecioCosto.Text = (Convert.ToDecimal(txtPrecioX100.Text) * multplicador).ToString("N2");
                            txtPrecioVenta1.Text = (Convert.ToDecimal(txtPrecioX100.Text) * multplicador).ToString("N2");
                            break;
                        case "XBulto":
                            txtCant.Text = "150";
                            txtPrecioCosto.Text = (Convert.ToDecimal(txtPrecioXBulto.Text) * multplicador).ToString("N2");
                            txtPrecioVenta1.Text = (Convert.ToDecimal(txtPrecioXBulto.Text) * multplicador).ToString("N2");
                            break;
                        default:
                            txtCant.Text = "1";
                            txtPrecioCosto.Text = (Convert.ToDecimal(txtPrecioUni.Text) * multplicador).ToString("N2");
                            txtPrecioVenta1.Text = (Convert.ToDecimal(txtPrecioUni.Text) * multplicador).ToString("N2");
                            break;
                    }
                    return modal.PresentacionSeleccionada;
                }
                else
                {
                    return null; // si canceló
                }
            }
        }

        private void cmbListaCantidad_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (cmbListaCantidad.SelectedItem != null)
            {
                string presentacion = cmbListaCantidad.SelectedItem.ToString();
                decimal multplicador = Convert.ToDecimal(cmbListaPrecios.SelectedValue);

                switch (presentacion)
                {
                    case "X10":
                        txtCant.Text = "10";
                        txtPrecioCosto.Text = (Convert.ToDecimal(txtPrecioX10.Text) * multplicador).ToString("N2");
                        txtPrecioVenta1.Text = (Convert.ToDecimal(txtPrecioX10.Text) * multplicador).ToString("N2");
                        break;
                    case "X20":
                        txtCant.Text = "20";
                        txtPrecioCosto.Text = (Convert.ToDecimal(txtPrecioX20.Text) * multplicador).ToString("N2");
                        txtPrecioVenta1.Text = (Convert.ToDecimal(txtPrecioX20.Text) * multplicador).ToString("N2");
                        break;
                    case "X25":
                        txtCant.Text = "25";
                        txtPrecioCosto.Text = (Convert.ToDecimal(txtPrecioX25.Text) * multplicador).ToString("N2");
                        txtPrecioVenta1.Text = (Convert.ToDecimal(txtPrecioX25.Text) * multplicador).ToString("N2");
                        break;
                    case "X50":
                        txtCant.Text = "50";
                        txtPrecioCosto.Text = (Convert.ToDecimal(txtPrecioX50.Text) * multplicador).ToString("N2");
                        txtPrecioVenta1.Text = (Convert.ToDecimal(txtPrecioX50.Text) * multplicador).ToString("N2");
                        break;
                    case "X100":
                        txtCant.Text = "100";
                        txtPrecioCosto.Text = (Convert.ToDecimal(txtPrecioX100.Text) * multplicador).ToString("N2");
                        txtPrecioVenta1.Text = (Convert.ToDecimal(txtPrecioX100.Text) * multplicador).ToString("N2");
                        break;
                    case "XBulto":
                        txtCant.Text = "150";
                        txtPrecioCosto.Text = (Convert.ToDecimal(txtPrecioXBulto.Text) * multplicador).ToString("N2");
                        txtPrecioVenta1.Text = (Convert.ToDecimal(txtPrecioXBulto.Text) * multplicador).ToString("N2");
                        break;
                    default:
                        txtCant.Text = "1";
                        txtPrecioCosto.Text = (Convert.ToDecimal(txtPrecioUni.Text) * multplicador).ToString("N2");
                        txtPrecioVenta1.Text = (Convert.ToDecimal(txtPrecioUni.Text) * multplicador).ToString("N2");
                        break;
                }

                if (!string.IsNullOrWhiteSpace(txtCant.Text) && !string.IsNullOrWhiteSpace(txtIva.Text))
                {
                    decimal costo;
                    if (!decimal.TryParse(txtPrecioVenta1.Text, out costo))
                    {
                        costo = 0; // si está vacío o no es número
                    }

                    int cantidad;
                    if (!int.TryParse(txtCant.Text, out cantidad))
                    {
                        cantidad = 1; // si no es número, por defecto 0
                    }

                    int ivaId;
                    if (!int.TryParse(txtIva.Text, out ivaId))
                    {
                        ivaId = 0; // si no hay IVA válido, 0
                    }

                    if (cantidad > 0)
                    {
                        decimal total = CalcularPrecioPorPresentacion(presentacion, cantidad, ivaId, costo);
                        total = Math.Round(total, 0, MidpointRounding.AwayFromZero);

                    }
                    else
                    {

                    }
                }
            }
        }
        private DateTime _ultimoEnter = DateTime.MinValue;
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

            // ⚡️ Teclas funcionales originales del presupuesto
            if (keyData == Keys.Enter)
            {

                // 🟩 Si el foco está en el txtCodigo y tiene texto, NO hacer nada aquí
                if (this.ActiveControl == txtCodigo && !string.IsNullOrEmpty(txtCodigo.Text))
                {
                    // Dejar que el KeyUp del txtCodigo maneje el Enter del lector
                    return false; // 🔸 devolvemos false para que pase al control
                }


                var ahora = DateTime.Now;

                if ((ahora - _ultimoEnter).TotalMilliseconds <= 600)
                {
                    // Doble Enter en menos de 600 ms → crear presupuesto
                    btnCrearPresupuesto.PerformClick();
                    _ultimoEnter = DateTime.MinValue;
                }
                else
                {
                    // Un solo Enter → agregar producto
                    BtnAgregarProducto.PerformClick();
                    _ultimoEnter = ahora;
                }
                return true;
            }


            if (keyData == Keys.Delete)
            {
                if (dataGridView1.CurrentRow != null)
                {
                    int index = dataGridView1.CurrentRow.Index;
                    if (index >= 0)
                    {
                        dataGridView1.Rows.RemoveAt(index);
                        CalcularTotal();
                    }
                }
                return true;
            }
            if (keyData == Keys.F2)
            {
                btnBuscarProducto.PerformClick();
                return true;
            }
            if (keyData == Keys.Escape)
            {
                var result = MessageBox.Show("¿Seguro que quiere cancelar el Ticket?",
                                             "Cancelar",
                                             MessageBoxButtons.YesNo,
                                             MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    Limpiar();
                    dataGridView1.Rows.Clear();
                    txtTotal.Text = "0";
                }
                return true;
            }
            if (keyData == Keys.End)
            {
                btnCrearPresupuesto.PerformClick();
                return true;
            }
            if (keyData == Keys.F6)
            {
                BuscarProducto("1");
                return true;
            }
            if (keyData == Keys.F7)
            {
                BuscarProducto("2");
                return true;
            }

            if (keyData == Keys.OemMinus || keyData == Keys.Subtract) // teclado normal o numpad
            {
                if (dataGridView1.Rows.Count > 0)
                {
                    dataGridView1.Focus();
                    dataGridView1.CurrentCell = dataGridView1.Rows[0].Cells["Cantidad"]; // enfoca la primera fila, columna "Cantidad"
                    dataGridView1.BeginEdit(true);
                }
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
            foreach (System.Windows.Forms.Control ctrl in parent.Controls)
            {
                if (ctrl is TextBox)
                {
                    ctrl.Enter += TextBox_Enter;
                    ctrl.Leave += TextBox_Leave;
                }

                if (ctrl.HasChildren)
                    AplicarEventosFoco(ctrl);
            }
        }

        private void TextBox_Enter(object sender, EventArgs e)
        {
            if (sender is TextBox txt)
            {
                txt.BackColor = System.Drawing.Color.White;
                txt.SelectAll(); // ✅ Selecciona todo el texto cuando recibe el foco
            }
        }

        private void TextBox_Leave(object sender, EventArgs e)
        {
            if (sender is TextBox txt)
                txt.BackColor = System.Drawing.Color.FromArgb(74, 144, 226);
        }

        private void frm_Presupuesto_Shown(object sender, EventArgs e)
        {
            this.KeyPreview = true;
            this.ActiveControl = null; // Ningún control con foco
            txtCodigo.Focus();
        }

        private void btnCrearPresupuesto_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.Rows == null || dataGridView1.Rows.Count == 0)
            {

                return;
            }

            DataTable DetalleVenta = new DataTable();

            DetalleVenta.Columns.Add("Producto_ID", typeof(int));
            DetalleVenta.Columns.Add("Cantidad", typeof(int));
            DetalleVenta.Columns.Add("Neto", typeof(decimal));
            DetalleVenta.Columns.Add("Total", typeof(decimal));
            DetalleVenta.Columns.Add("IvaPorcentaje", typeof(decimal));
            DetalleVenta.Columns.Add("Deposito_ID", typeof(int));
            DetalleVenta.Columns.Add("DescuentoLineaPorc", typeof(decimal));


            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["Producto_ID"].Value == null) continue;

                int cantidad = Convert.ToInt32(row.Cells["Cantidad"].Value);
                decimal subtotal = Convert.ToDecimal(row.Cells["SubTotal"].Value);
                int deposito = Convert.ToInt32(row.Cells["Deposito_ID"].Value);
                decimal iva = Convert.ToDecimal(row.Cells["Iva"].Value);
                decimal descuento = Convert.ToDecimal(row.Cells["Descuento"].Value);
                decimal neto = subtotal / (1 + (iva / 100m));

                DetalleVenta.Rows.Add(new object[]
                {
                    Convert.ToInt32(row.Cells["Producto_ID"].Value),
                    cantidad,
                    neto,
                    subtotal,
                    iva,// Usamos SubTotal como Total
                    deposito,
                    descuento
                });
            }

            int IdCorrelativo = pers.ObtenerCorrelativo();
            nroDocumento = string.Format("{0:00000}", IdCorrelativo);

            decimal baseImponible = 0;
            decimal montoIva = 0;
            decimal total = 0;

            foreach (DataRow row in DetalleVenta.Rows)
            {
                decimal subtotal = Convert.ToDecimal(row["Total"]);
                decimal iva = Convert.ToDecimal(row["IvaPorcentaje"]);

                decimal neto = Math.Round(subtotal / (1 + iva / 100), 2);
                decimal ivaCalc = Math.Round(subtotal - neto, 2);

                baseImponible += neto;
                montoIva += ivaCalc;
                total += subtotal;
            }
            // Crear objeto presupuesto
            Venta ps = new Venta
            {
                Cliente_ID = 1, //3
                FechaRegisto = DateTime.Now,
                Neto = baseImponible,
                NroComrpobantes = nroDocumento,
                Total = total,
                MontoIva = montoIva,
                DescGeneral = Convert.ToDecimal(txtDescGen.Text),
                Observacion = "VENTA",
                CodCliente = "01",
                TipoVenta = "Contado"
            };

            string tipo = "FCB";
            // Guardar presupuesto en la base de datos
            using (var modal = new md_formaPago(tipo, ps, DetalleVenta))
            {
                if (modal.ShowDialog() == DialogResult.OK)
                {

                    Limpiar();
                    dataGridView1.Rows.Clear();
                    txtTotal.Text = "0";
                    txtDeposito.Clear();
                    txtIva.Clear();
                }
            }
        }

        private void txtCodigo_KeyPress_1(object sender, KeyPressEventArgs e)
        {

        }

        private void dataGridView1_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            //if (e.RowIndex < 0) return;

            //if (e.ColumnIndex == 10)
            //{
            //    e.Paint(e.CellBounds, DataGridViewPaintParts.All);

            //    var w = Properties.Resources.eliminar.Width;
            //    var h = Properties.Resources.eliminar.Height;
            //    var x = e.CellBounds.Left + (e.CellBounds.Width - w) / 2;
            //    var y = e.CellBounds.Top + (e.CellBounds.Height - h) / 2;

            //    e.Graphics.DrawImage(Properties.Resources.eliminar, new System.Drawing.Rectangle(x, y, w, h));

            //    e.Handled = true;
            //}
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.Columns[e.ColumnIndex].Name == "BtnEliminar")
            {
                int index = e.RowIndex;
                if (index >= 0)
                {
                    dataGridView1.Rows.RemoveAt(index);
                    CalcularTotal();
                }
            }
        }

        private void txtDescuento_Leave(object sender, EventArgs e)
        {
            if (txtDescuento.Text == "")
            {
                txtDescuento.Text = "0,00";
            }
        }

        private void txtDescGen_TextChanged(object sender, EventArgs e)
        {
            CalcularTotal();
        }
        private bool descuentoYaAplicado = false;
        private void txtDescuento_TextChanged(object sender, EventArgs e)
        {
            descuentoYaAplicado = false;

            trmDecuento.Stop();
            trmDecuento.Start();

        }
        private decimal precioBaseOriginal = 0;
        private void AplicarDescuentoFinal()
        {
            decimal costo;
            if (!decimal.TryParse(txtPrecioCosto.Text, out costo))
            {
                costo = 0; // si está vacío o no es número
            }

            if (txtDescuento.Text == "")
            {
                txtDescuento.Text = "0";
            }

            // PRECIO BASE = SIEMPRE EL ORIGINAL SIN DESCUENTO
            decimal precioBase = precioBaseOriginal;
            TryParseDecimalAR(txtDescuento.Text, out decimal descuento);

            // Calcular precio final SIN modificar precioBase

            if (descuento < 0) descuento = 0;

            decimal precioFinal = precioBase - (precioBase * (descuento / 100m));


            if (precioFinal < 0)
                precioFinal = 0;

            // Cantidad
            int cantidad1 = 1;
            int.TryParse(txtCant.Text, out cantidad1);
            if (cantidad1 <= 0) cantidad1 = 1;

            // Total final
            decimal total1 = precioFinal * cantidad1;

            // MOSTRAR resultado final en el textbox
            txtPrecioVenta1.Text = total1.ToString("N2");

            if (cmbListaCantidad.SelectedItem != null)
            {
                string presentacion = cmbListaCantidad.SelectedItem.ToString();

                if (!string.IsNullOrWhiteSpace(txtCant.Text) && !string.IsNullOrWhiteSpace(txtIva.Text))
                {
                    int cantidad;
                    if (!int.TryParse(txtCant.Text, out cantidad)) cantidad = 1;

                    int ivaId;
                    if (!int.TryParse(txtIva.Text, out ivaId)) ivaId = 0;

                    if (cantidad > 0)
                    {
                        // 🔹 Calculo bruto
                        decimal total = CalcularPrecioPorPresentacion(presentacion, cantidad, ivaId, costo);
                        total = Math.Round(total, 0, MidpointRounding.AwayFromZero);

                    }
                    else
                    {

                    }
                }
            }
        }

        private void txtPrecioCosto_Leave_1(object sender, EventArgs e)
        {
            decimal val;
            if (decimal.TryParse(txtPrecioCosto.Text, out val))
            {
                precioBaseOriginal = val;
            }
        }

        private void txtNeto_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPrecioCosto_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtDescGen_Leave(object sender, EventArgs e)
        {
            if (txtDescGen.Text == "")
            {
                txtDescGen.Text = "0,00";
            }
        }

        private void txtPrecioVenta1_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void dataGridView1_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (dataGridView1.Columns[e.ColumnIndex].Name != "Cantidad" &&
              dataGridView1.Columns[e.ColumnIndex].Name != "Precio" &&
              dataGridView1.Columns[e.ColumnIndex].Name != "Descuento")
            {
                e.Cancel = true;
            }

        }

        private void dataGridView1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            string col = dataGridView1.Columns[e.ColumnIndex].Name;
            descuentoYaAplicado = false;
            try
            {
                TryParseDecimalAR(dataGridView1.Rows[e.RowIndex].Cells["Cantidad"].Value?.ToString() ?? "0", out decimal cantidad);
                TryParseDecimalAR(dataGridView1.Rows[e.RowIndex].Cells["Precio"].Value?.ToString() ?? "0", out decimal precio);
                TryParseDecimalAR(dataGridView1.Rows[e.RowIndex].Cells["Descuento"].Value?.ToString() ?? "0", out decimal descuento);

                // 🔹 Aplicar descuento a precio unitario

                if (!descuentoYaAplicado)
                {
                    if (descuento > 0)
                        precio -= (precio * (descuento / 100m));
                }

                // 🔹 Recalcular subtotal
                decimal subtotal = cantidad * precio;

                dataGridView1.Rows[e.RowIndex].Cells["SubTotal"].Value = subtotal.ToString("0.00");

                // 🔹 Recalcular totales generales
                CalcularTotal();
            }
            catch
            {
                MessageBox.Show("Valor inválido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            dataGridView1.ClearSelection();
            txtCodigo.Focus();
        }



        private void dataGridView1_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (e.Control is TextBox tb)
            {
                tb.PreviewKeyDown -= DataGridViewTextBox_PreviewKeyDown;
                tb.PreviewKeyDown += DataGridViewTextBox_PreviewKeyDown;
            }
        }

        private void DataGridViewTextBox_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            var grid = dataGridView1;

            if (e.KeyCode == Keys.Down)
            {
                e.IsInputKey = true;
                int row = grid.CurrentCell.RowIndex;
                int col = grid.CurrentCell.ColumnIndex;
                grid.EndEdit();

                if (row < grid.Rows.Count - 1)
                {
                    grid.CurrentCell = grid.Rows[row + 1].Cells[col];
                    grid.BeginEdit(true);
                }
                else
                {
                    grid.ClearSelection();
                    txtCodigo.Focus();
                }
            }
            else if (e.KeyCode == Keys.Up)
            {
                e.IsInputKey = true;
                int row = grid.CurrentCell.RowIndex;
                int col = grid.CurrentCell.ColumnIndex;
                grid.EndEdit();

                if (row > 0)
                {
                    grid.CurrentCell = grid.Rows[row - 1].Cells[col];
                    grid.BeginEdit(true);
                }
            }
            else if (e.KeyCode == Keys.Enter)
            {
                e.IsInputKey = true;
                int row = grid.CurrentCell.RowIndex;
                int col = grid.CurrentCell.ColumnIndex;
                grid.EndEdit();

                if (row < grid.Rows.Count - 1)
                {
                    grid.CurrentCell = grid.Rows[row + 1].Cells[col];
                    grid.BeginEdit(true);
                }
                else
                {
                    grid.ClearSelection();
                    txtCodigo.Focus();
                }
            }
        }

        private void txtCodigo_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string codigoBarras = txtCodigo.Text.Trim();

                if (!string.IsNullOrEmpty(codigoBarras))
                {
                    BuscarProducto(codigoBarras);
                    txtCodigo.Clear();       // limpia para el próximo escaneo
                }

                e.Handled = true;
                e.SuppressKeyPress = true;   // evita el beep
            }
        }

        private void txtCodigo_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbListaPrecios_SelectedIndexChanged(object sender, EventArgs e)
        {
            //AplicarListaDePrecios()
        }

        private void trmDecuento_Tick(object sender, EventArgs e)
        {
            trmDecuento.Stop();
            AplicarDescuentoFinal();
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
    }
}

