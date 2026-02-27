using BE.Compras;
using BLL.Compras;
using BLL.Negocio;
using Guna.UI2.WinForms;
using Markbal.Modales;
using Service;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VACC
{
    public partial class FrmCompras : Form, IconfirmarSalida
    {
        BLL_Compras comprasbll = new BLL_Compras();
        BLL_Proveedores bllproveedor = new BLL_Proveedores();
        BLL_Productos productosbll = new BLL_Productos();

        public string _tipo;
        public FrmCompras(string tipo)
        {
            InitializeComponent();
            _tipo = tipo;
        }

        public bool hayCambios = false;
        private void FrmCompras_Load(object sender, EventArgs e)
        {
            dtpFecha.Value = DateTime.Now;
            foreach (Control c in this.Controls)
            {
                if (c is TextBox txt)
                    txt.TextChanged += (s, ev) => hayCambios = true;
            }

            this.KeyPreview = true;        // el form escucha primero
            this.ActiveControl = null;
            this.Shown += FrmCompras_Shown;
            txtCodigo.Focus();
            txtDescuento.Text = "0.00";
            txtDescGen.Text = "0.00";
            //txtCarga.Text = "0.00";
            GetProveedores();
        }

        DataTable dt;
        void GetProveedores()
        {
            dt = bllproveedor.GetProveedores();
            cmbClientes.DataSource = dt;
            cmbClientes.DisplayMember = "Nombre";
            cmbClientes.ValueMember = "Proveedor_ID";
        }
        private bool TryParseDecimalAR(string texto, out decimal valor)
        {
            texto = texto.Replace(".", "").Replace(",", ".");

            return decimal.TryParse(
                texto,
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out valor
            );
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
                        // Calcular neto e IVA de la línea
                        decimal netoLinea = subtotal / (1 + (iva / 100m));
                        decimal ivaLinea = subtotal - netoLinea;

                        total += subtotal;
                        neto += netoLinea;
                        totalIva += ivaLinea;
                    }
                }

                // 🔹 aplicar descuento general si existe
                decimal descuentoGeneral = 0;
                if (!string.IsNullOrWhiteSpace(txtDescGen.Text))
                    decimal.TryParse(txtDescGen.Text, out descuentoGeneral);

                if (descuentoGeneral > 0)
                {
                    decimal montoDescuento = total * (descuentoGeneral / 100m);
                    total -= montoDescuento;

                    // recalcular neto e IVA en base al nuevo total con descuento
                    decimal factor = 1 - (descuentoGeneral / 100m);
                    neto *= factor;
                    totalIva *= factor;
                }

                //decimal cargaFinanciera = 0;
                //if (!string.IsNullOrWhiteSpace(txtCarga.Text))
                //    decimal.TryParse(txtCarga.Text, out cargaFinanciera);

                //if (cargaFinanciera > 0)
                //{
                //    decimal factorCarga = 1 + (cargaFinanciera / 100m);

                //    total *= factorCarga;
                //    neto *= factorCarga;
                //    totalIva *= factorCarga;
                //}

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

        public void Limpiar()
        {
            txtCodigo.Clear();
            txtProducto.Clear();
            txtProducto_ID.Clear();
            txtObservacion.Clear();
            txtPrecioCosto.Clear();
            txtCant.Clear();
        }

        //MOVIMIENTO
        private DateTime _ultimoEnter = DateTime.MinValue;
        //ATAJOS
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
                    btnAgregar.PerformClick();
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
                        CalcularTotalesUnidades();
                        txtCodigo.Focus();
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
                var result = MessageBox.Show("¿Seguro que quieres limpiar?",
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
                BuscarProducto("VARIOS IVA INCLUIDO");
                return true;
            }
            if (keyData == Keys.F7)
            {
                BuscarProducto("VARIOS");
                return true;
            }

            if (keyData == Keys.F8) // teclado normal o numpad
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

        private void AplicarEventosFoco(System.Windows.Forms.Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                // 🔹 Guna2TextBox (foco + formato decimal)
                if (ctrl is Guna2TextBox gunaTxt)
                {
                    gunaTxt.Enter += TextBox_Enter;
                    gunaTxt.Leave += TextBox_Leave;
                    gunaTxt.Leave += TextBoxDecimal_Leave;
                }
                // 🔹 TextBox común (solo formato decimal)
                else if (ctrl is TextBox txt)
                {
                    txt.Leave += TextBoxDecimal_Leave;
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
        private bool Calcular = false;
        int presupuestoid;

        private void cmbClientes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbClientes.SelectedItem is DataRowView row)
            {
                txtCliente_ID.Text = row["Proveedor_ID"].ToString();
                txtCodigoCliente.Text = row["Codigo"].ToString();
                txtDNI.Text = row["CUIT"].ToString();
                txtRazonSocial.Text = row["Nombre"].ToString();

                if (txtRazonSocial.Text == "Duravit")
                {
                    txtDescGen.Text = "14,5";
                    CalcularTotal();
                }
                else if (txtRazonSocial.Text == "Implas")
                {
                    txtDescGen.Text = "5";
                    CalcularTotal();
                }
                else if (txtRazonSocial.Text == "SEBIGUS")
                {
                    txtDescGen.Text = "47";
                    CalcularTotal();
                }
                else if (txtRazonSocial.Text == "TARGET")
                {
                    txtDescGen.Text = "17";
                    CalcularTotal();
                }
                else if (txtRazonSocial.Text == "WOODY TOYS")
                {
                    txtDescGen.Text = "23";
                    CalcularTotal();
                }
            }
        }

        private void btnBuscarProducto_Click(object sender, EventArgs e)
        {

            using (var modal = new md_Productos())
            {
                var result = modal.ShowDialog();

                if (result == DialogResult.OK)
                {
                    // ✅ Producto encontrado
                    txtProducto_ID.Text = modal._Prod.Producto_ID.ToString();
                    txtCant.Text = "1";
                    txtCodigo.Text = modal._Prod.Codigo.ToString();
                    txtProducto.Text = modal._Prod.Nombre;
                    txtPrecioCosto.Text = modal._Prod.PrecioLista.ToString();
                    txtPrecioVenta1.Text = modal._Prod.PrecioLista.ToString();
                    txtUtilidad.Text = modal._Prod.Utilidad.ToString();
                    txtPorcenX10.Text = modal._Prod.PorcentajeX10.ToString();
                    txtPorcenX20.Text = modal._Prod.PorcentajeX20.ToString();
                    txtPorcenX25.Text = modal._Prod.PorcentajeX25.ToString();
                    txtPorcenX50.Text = modal._Prod.PorcentajeX50.ToString();
                    txtPorcenX100.Text = modal._Prod.PorcentajeX100.ToString();
                    txtPorcenXBulto.Text = modal._Prod.PorcentajeXBulto.ToString();
                    txtIva.Text = modal._Prod.IdIva.ToString();
                    txtDeposito.Text = modal._Prod.Deposito.ToString();
                    txtStock.Text = modal._Prod.Stock.ToString();


                    txtCant.Focus();
                }
                else
                {
                    // ❌ No seleccionó nada en el modal
                    //DialogResult dr = MessageBox.Show(
                    //    "El producto no existe. ¿Desea crearlo?",
                    //    "Producto no encontrado",
                    //    MessageBoxButtons.YesNo,
                    //    MessageBoxIcon.Question
                    //);

                    //if (dr == DialogResult.Yes)
                    //{
                    //    using (var nuevo = new md_ProductoRapido(""))
                    //    {
                    //        if (nuevo.ShowDialog() == DialogResult.OK)
                    //        {
                    //            // 👉 Recuperás el producto creado
                    //            var prod = nuevo.ProductoCreado;

                    //            txtProducto_ID.Text = prod.Producto_ID.ToString();
                    //            txtCant.Text = "1";
                    //            txtCodigo.Text = prod.Codigo;
                    //            txtProducto.Text = prod.Nombre;
                    //            txtPrecioCosto.Text = prod.PrecioCosto.ToString();
                    //            txtUtilidad.Text = prod.Utilidad.ToString();
                    //            txtPorcenX10.Text = prod.PorcentajeX10.ToString();
                    //            txtPorcenX20.Text = prod.PorcentajeX20.ToString();
                    //            txtPorcenX25.Text = prod.PorcentajeX25.ToString();
                    //            txtPorcenX50.Text = prod.PorcentajeX50.ToString();
                    //            txtPorcenX100.Text = prod.PorcentajeX100.ToString();
                    //            txtPorcenXBulto.Text = prod.PorcentajeXBulto.ToString();
                    //            txtIva.Text = prod.IdIva.ToString();
                    //            txtDeposito.Text = prod.Deposito.ToString();
                    //            txtStock.Text = prod.Stock.ToString();
                    //        }
                    //    }
                    //}
                    //else
                    //{
                    txtCodigo.Select();
                    //}
                }
            }
        }

        private void txtCant_TextChanged(object sender, EventArgs e)
        {

            if (!string.IsNullOrWhiteSpace(txtCant.Text))
            {
                if (!decimal.TryParse(txtPrecioCosto.Text, out decimal costo))
                    costo = 0;

                if (!int.TryParse(txtCant.Text, out int cantidad))
                    cantidad = 1;

                int ivaPorcentaje = 0;

                if (cantidad > 0)
                {
                    decimal subtotal = cantidad * costo;
                    decimal total = subtotal * (1 + (ivaPorcentaje / 100));
                }
                else
                {
                }
            }
        }

        private void TextBoxDecimal_Leave(object sender, EventArgs e)
        {
            if (sender is TextBox txt && !string.IsNullOrWhiteSpace(txt.Text))
            {
                // 🔹 Normalizar:
                // 1) eliminar separadores de miles
                // 2) unificar decimal a punto para parseo invariante
                string texto = txt.Text
                    .Replace(".", "")
                    .Replace(",", ".");

                if (decimal.TryParse(
                    texto,
                    NumberStyles.Any,
                    CultureInfo.InvariantCulture,
                    out decimal resultado))
                {
                    // 🔹 Mostrar SIEMPRE en formato argentino
                    txt.Text = resultado.ToString("N2", new CultureInfo("es-AR"));
                }
                else
                {
                    MessageBox.Show("Número inválido");
                    txt.Text = "0,00";
                }
            }
        }

        public void BuscarProducto(string codigoBarras)
        {
            var producto = productosbll.GetProdCodigo(codigoBarras);

            if (producto == null)
            {
                producto = productosbll.BuscarPorBarras(codigoBarras);
            }

            if (producto != null)
            {
                Calcular = true;

                txtProducto_ID.Text = producto.Producto_ID.ToString();
                txtProducto.Text = producto.Nombre;
                txtDescripcion.Text = producto.Descripcion;

                //decimal multiplicador = cmbListaPrecios.SelectedValue != null ? Convert.ToDecimal(cmbListaPrecios.SelectedValue) : 1.00m;
                txtPrecioCosto.Text = (producto.PrecioLista).ToString();
                txtPrecioVenta1.Text = (producto.PrecioLista).ToString();
                txtPrecioVenta.Text = (producto.PrecioLista).ToString();
                txtPorcenX10.Text = producto.PorcentajeX10.ToString();
                txtPorcenX20.Text = producto.PorcentajeX20.ToString();
                txtPorcenX25.Text = producto.PorcentajeX25.ToString();
                txtPorcenX50.Text = producto.PorcentajeX50.ToString();
                txtPorcenX100.Text = producto.PorcentajeX100.ToString();
                txtPorcenXBulto.Text = producto.PorcentajeXBulto.ToString();
                txtPrecioUni.Text = (producto.PrecioXUnidad).ToString();
                txtPrecioX10.Text = (producto.PrecioX10).ToString();
                txtPrecioX20.Text = (producto.PrecioX20).ToString();
                txtPrecioX25.Text = (producto.PrecioX25).ToString();
                txtPrecioX50.Text = (producto.PrecioX50).ToString();
                txtPrecioX100.Text = (producto.PrecioX100).ToString();
                txtPrecioXBulto.Text = (producto.PrecioXBulto).ToString();
                txtUtilidad.Text = producto.Utilidad.ToString();
                txtIva.Text = producto.IdIva.ToString();
                txtDeposito.Text = producto.Deposito.ToString();
                txtStock.Text = producto.Stock.ToString();
                txtStockMin.Text = producto.StockMinimo.ToString();
                txtCodigo.Text = producto.Codigo.ToString();
                Calcular = false;
                //SeleccionarPresentacion();

                txtCant.Text = "1";

                txtCant.Focus();

            }
            else
            {
                MessageBox.Show("Producto no encontrado, pruebe con la búsqueda manual.");
                btnBuscarProducto.PerformClick();
            }
        }

        private void FrmCompras_Shown(object sender, EventArgs e)
        {
            this.KeyPreview = true;
            this.ActiveControl = null; // Ningún control con foco
            txtCodigo.Focus();
        }

        private void CalcularTotalesUnidades()
        {
            decimal totalUnidades = 0;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["Cantidad"].Value != null)
                {
                    totalUnidades += Convert.ToDecimal(row.Cells["Cantidad"].Value);
                }
            }

            lblTotalUnidades.Text = totalUnidades.ToString("0.##");
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            decimal Precio = 0;
            bool Producto_existe = false;

            if (string.IsNullOrWhiteSpace(txtCant.Text))
            {
                MessageBox.Show("La cantidad no puede estar vacia");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtProducto_ID.Text))
            {
                return;
            }

            int cantidad = int.Parse(txtCant.Text);
            int stock = int.Parse(txtStock.Text);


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
                    txtCodigo.Text != "VARIOS IVA INC")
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
                    CalcularTotalesUnidades();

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
                int stockAnterior = Convert.ToInt32(txtStock.Text);
                int stockActual = stockAnterior + cantidad;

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
                stockAnterior,
                txtCant.Text,                   // Cantidad
                stockActual,
                porcIva.ToString(),             // IVA
                subtotal.ToString("0.00"),      // Subtotal
                Deposito.ToString(),            // Depósito
                txtDescuento.Text               // Descuento
                });

                // Recalcular el total
                CalcularTotal();
                CalcularTotalesUnidades();
                Limpiar();

                // 🔹 Asegurar que el grid permita edición
                lblTotalLineas.Text = dataGridView1.Rows.Count.ToString();
                dataGridView1.ReadOnly = false;
                dataGridView1.Columns["Cantidad"].ReadOnly = false;
                txtCant.Text = "0";
            }
            txtCodigo.Focus();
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
                    CalcularTotalesUnidades();
                    lblTotalLineas.Text = dataGridView1.Rows.Count.ToString();
                    txtCodigo.Focus();
                }
            }
        }

        private void txtPrecioVenta1_TextChanged(object sender, EventArgs e)
        {
            decimal costo;
            if (!decimal.TryParse(txtPrecioVenta1.Text, out costo))
            {
                costo = 0; // si está vacío o no es número
            }

            if (ActiveControl == txtPrecioVenta1)
            {
                // Copiar el mismo valor como precio venta base
                txtPrecioCosto.Text = costo.ToString();

                // Aplicar descuento si hay
                decimal descuento = 0;
                if (!string.IsNullOrWhiteSpace(txtDescuento.Text))
                    decimal.TryParse(txtDescuento.Text, out descuento);

                if (descuento > 0)
                    costo -= (costo * (descuento / 100m));

                // Calcular el total multiplicando por la cantidad
                int cantidad = 1;
                int.TryParse(txtCant.Text, out cantidad);
                if (cantidad <= 0) cantidad = 1;

                decimal total = costo * cantidad;


                return; // salimos para no recalcular utilidad ni IVA
            }
        }

        private bool descuentoYaAplicado = false;
        decimal PrecioOriginal = 0;

        private void AplicarDescuentoFinal()
        {
            decimal costo;
            if (!decimal.TryParse(txtPrecioCosto.Text, out costo))
            {
                costo = 0; // si está vacío o no es número
            }

            decimal costo1;
            if (!decimal.TryParse(txtPrecioVenta1.Text, out costo1))
            {
                costo1 = 0; // si está vacío o no es número
            }

            if (txtDescuento.Text == "")
            {
                txtDescuento.Text = "0";
            }

            decimal precioBase = PrecioOriginal;

            // Obtener descuento
            decimal descuento = 0;
            decimal.TryParse(txtDescuento.Text, out descuento);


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
            txtPrecioVenta1.Text = total1.ToString();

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

        private void txtDescGen_Leave(object sender, EventArgs e)
        {
            if (txtDescGen.Text == "")
            {
                txtDescGen.Text = "0,00";
            }

            string descbien = txtDescGen.Text.Replace('.', ',');
            txtDescGen.Text = descbien;
        }

        private void dataGridView1_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (dataGridView1.Columns[e.ColumnIndex].Name != "Cantidad" &&
            dataGridView1.Columns[e.ColumnIndex].Name != "Precio" &&
            dataGridView1.Columns[e.ColumnIndex].Name != "Descuento" &&
            dataGridView1.Columns[e.ColumnIndex].Name != "Producto")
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
                decimal cantidad = Convert.ToDecimal(dataGridView1.Rows[e.RowIndex].Cells["Cantidad"].Value);
                decimal stockAnterior = Convert.ToDecimal(dataGridView1.Rows[e.RowIndex].Cells["Stock"].Value);
                string precioBien = dataGridView1.Rows[e.RowIndex].Cells["Precio"].Value.ToString().Replace(".", ",");
                decimal precio = Convert.ToDecimal(precioBien);
                decimal descuento = Convert.ToDecimal(dataGridView1.Rows[e.RowIndex].Cells["Descuento"].Value);
                string Producto = dataGridView1.Rows[e.RowIndex].Cells["Producto"].Value.ToString();

                // 🔹 Aplicar descuento a precio unitario
                if (!descuentoYaAplicado)
                {
                    if (descuento > 0)
                        precio -= (precio * (descuento / 100m));
                }

                // 🔹 Recalcular subtotal
                decimal subtotal = cantidad * precio;
                decimal stockAcmulado = stockAnterior + cantidad;


                dataGridView1.Rows[e.RowIndex].Cells["stockAcumulado"].Value = stockAcmulado;
                dataGridView1.Rows[e.RowIndex].Cells["SubTotal"].Value = subtotal.ToString("0.00");

                // 🔹 Recalcular totales generales
                CalcularTotal();
                CalcularTotalesUnidades();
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

        private void trmDescuento_Tick(object sender, EventArgs e)
        {
            trmDescuento.Stop();
            AplicarDescuentoFinal();
        }

        private void txtCodigo_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string codigoBarras = txtCodigo.Text.Trim();

                if (!string.IsNullOrEmpty(codigoBarras))
                {
                    BuscarProducto(codigoBarras);
                }

                e.Handled = true;
                e.SuppressKeyPress = true;   // evita el beep
            }
        }

        private void txtDescuento_TextChanged(object sender, EventArgs e)
        {
            descuentoYaAplicado = false;
            trmDescuento.Stop();
            trmDescuento.Start();
        }

        private void btnCrearPresupuesto_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows == null || dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("Por favor, debe seleccionar productos para generar el presupuesto");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPtoVenta.Text))
            {
                MessageBox.Show("Ingrese el nro de compra");
                return;
            }

            // 🔹 CONFIRMACIÓN ANTES DE PROCESAR
            DialogResult confirmResult = MessageBox.Show(
                  "CHEQUEAR DESCUENTO PROVEEDOR, ¿Desea confinrmar?",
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

            Compra compra = new Compra
            {
                Proveedor_ID = Convert.ToInt32(cmbClientes.SelectedValue),
                Fecha = dtpFecha.Value,
                TipoPago = _tipo,
                Usuario_ID = SessionManager._usu.UserID,
                PtoVta = txtPtoVenta.Text,
                codigo = txtCodigoCliente.Text,
                Total = Convert.ToDecimal(txtTotal.Text)
            };
            decimal totalNeto = 0;
            decimal totalIva = 0;

            decimal montoIva = 0;
            decimal subtotal = 0;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;

                int productoId = Convert.ToInt32(row.Cells["Producto_ID"].Value);
                int cantidad = Convert.ToInt32(row.Cells["Cantidad"].Value);
                decimal precioUnitario = Convert.ToDecimal(row.Cells["Precio"].Value);

                int deposito = Convert.ToInt32(row.Cells["Deposito_ID"].Value);
                // IVA del producto (en la columna o si querés podés traerlo de la BD)
                decimal ivaProd = 0;

                subtotal = cantidad * precioUnitario;
                montoIva = subtotal * (ivaProd / 100m);

                totalNeto += subtotal;
                totalIva += montoIva;


                var detalle = new CompraDetalle
                {
                    Producto_ID = productoId,
                    Cantidad = cantidad,
                    PrecioUnitario = precioUnitario,
                    IvaPorcentaje = ivaProd,
                    Deposito_ID = deposito,
                };

                compra.Detalles.Add(detalle); ;

            }

            decimal total = totalNeto + totalIva;

            decimal descuentoGeneral = 0;
            if (!string.IsNullOrWhiteSpace(txtDescGen.Text))
                decimal.TryParse(txtDescGen.Text, out descuentoGeneral);

            if (descuentoGeneral > 0)
            {
                decimal montoDescuento = total * (descuentoGeneral / 100m);
                total -= montoDescuento;

                // recalcular neto e IVA en base al nuevo total con descuento
                decimal factor = 1 - (descuentoGeneral / 100m);
                totalNeto *= factor;
                totalIva *= factor;
            }


            compra.Total = total;
            compra.Neto = totalNeto;
            compra.MontoIva = montoIva;

            DataTable dtDetalles = ConvertirADatatable(compra.Detalles);

            if (_tipo == "Contado")
            {
                string tipo = "COM";

                using (var modal = new md_formaPago(tipo, compra, dtDetalles))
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
            else
            {

                md_formaPago envio = new md_formaPago("COM", compra, dtDetalles);

                int compraID = comprasbll.InsertCompra(compra, dtDetalles);

                if (compraID > 0)
                {
                    if (compraID != -1)
                    {
                        comprasbll.ConfirmarCompra(compraID, compra.codigo);

                        Limpiar();
                        dataGridView1.Rows.Clear();
                        txtTotal.Text = "0";
                        txtDeposito.Clear();
                        txtIva.Clear();
                    }
                    else
                    {
                        MessageBox.Show("Error en AFIP, la venta quedó en estado PENDIENTE.",
                                      "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    MessageBox.Show("✅ La venta fue guardada localmente. " +
                                 "Será sincronizada con AFIP cuando vuelva la conexión al servidor central.",
                                 "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
        private DataTable ConvertirADatatable(List<CompraDetalle> lista)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Producto_ID", typeof(int));
            dt.Columns.Add("Cantidad", typeof(int));
            dt.Columns.Add("PrecioUnitario", typeof(decimal));
            dt.Columns.Add("IvaPorcentaje", typeof(decimal));
            dt.Columns.Add("Deposito_ID", typeof(int));


            foreach (var item in lista)
            {
                dt.Rows.Add(item.Producto_ID, item.Cantidad, item.PrecioUnitario, item.IvaPorcentaje, item.Deposito_ID);
            }

            return dt;
        }

        private void panelFiltros_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtCarga_TextChanged(object sender, EventArgs e)
        {
            CalcularTotal();
        }

        private void txtPrecioCosto_TextChanged(object sender, EventArgs e)
        {
            decimal costo;
            if (!decimal.TryParse(txtPrecioVenta1.Text, out costo))
            {
                costo = 0; // si está vacío o no es número
            }

            if (ActiveControl == txtPrecioVenta1)
            {
                // Copiar el mismo valor como precio venta base
                txtPrecioCosto.Text = costo.ToString();

                // Aplicar descuento si hay
                decimal descuento = 0;
                if (!string.IsNullOrWhiteSpace(txtDescuento.Text))
                    decimal.TryParse(txtDescuento.Text, out descuento);

                if (descuento > 0)
                    costo -= (costo * (descuento / 100m));

                // Calcular el total multiplicando por la cantidad
                int cantidad = 1;
                int.TryParse(txtCant.Text, out cantidad);
                if (cantidad <= 0) cantidad = 1;

                decimal total = costo * cantidad;


                return; // salimos para no recalcular utilidad ni IVA
            }


        }

        private void txtPrecioCosto_Leave(object sender, EventArgs e)
        {
            decimal val;
            if (decimal.TryParse(txtPrecioVenta1.Text, out val))
            {
                PrecioOriginal = val;
            }
        }

        private bool TryParseDecimalFlexible(string texto, out decimal valor)
        {
            // Primero intentamos formato argentino
            if (decimal.TryParse(
                texto,
                NumberStyles.Number,
                new CultureInfo("es-AR"),
                out valor))
                return true;

            // Luego formato internacional (100.50)
            if (decimal.TryParse(
                texto,
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out valor))
                return true;

            return false;
        }


        private void txtPrecioVenta1_Leave(object sender, EventArgs e)
        {
            string preciobien = txtPrecioVenta1.Text.Replace('.', ',');

            txtPrecioVenta1.Text = preciobien;
        }
    }


}
