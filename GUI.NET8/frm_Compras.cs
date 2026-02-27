using BE;
using BE.Afip;
using BE.Compras;
using BLL;
using BLL.AFIP;
using BLL.Compras;
using BLL.Negocio;
using Markbal.Modales;
using Markbal.Utilidades;
using Service;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Markbal
{
    public partial class frm_Compras : Form
    {
        BLL_Compras comprasbll = new BLL_Compras();
        BLL_Proveedores bllproveedor = new BLL_Proveedores();
        BLL_Productos productosbll = new BLL_Productos();

        public string _tipo;
        public frm_Compras(string tipo)
        {
            InitializeComponent();
            _tipo = tipo;
        }

    
        private void frm_Compras_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true;        // el form escucha primero
            this.ActiveControl = null;
            this.Shown += frm_Compras_Shown;
            txtCodigo.Focus();

            cmbIva.SelectedIndex = 3;
            GetProveedores();
        }
        private DateTime _ultimoEnter = DateTime.MinValue;
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            // 🔹 Navegación con flechas del teclado
            if (keyData == Keys.Right)
            {
                // Ir al siguiente control (como Tab)
                SelectNextControl(ActiveControl, true, true, true, true);
                return true;
            }
            else if (keyData == Keys.Left)
            {
                // Ir al control anterior (como Shift+Tab)
                SelectNextControl(ActiveControl, false, true, true, true);
                return true;
            }

            // ⚡️ Teclas funcionales originales del presupuesto
            if (keyData == Keys.Enter)
            {
                // 🟩 Si el foco está en el txtCodigo, NO hacer nada aquí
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

            else if (keyData == Keys.Delete)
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

            else if (keyData == Keys.F2)
            {
                btnBuscarProducto.PerformClick(); // Buscar producto / comprobante
                return true;
            }

            else if (keyData == Keys.Escape)
            {
                var result = MessageBox.Show("¿Seguro que quiere cancelar?",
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

            else if (keyData == Keys.End)
            {
                btnCrearPresupuesto.PerformClick(); // Finalizar y guardar presupuesto
                return true;
            }

            else if (keyData == Keys.F6)
            {
                BuscarProducto("1");
            }
            else if (keyData == Keys.F7)
            {
                BuscarProducto("2");
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        DataTable dt;
        void GetProveedores()
        {
            dt = bllproveedor.GetProveedores();
            cmbClientes.DataSource = dt;
            cmbClientes.DisplayMember = "Nombre";
            cmbClientes.ValueMember = "Proveedor_ID";
        }

        private void CalcularTotal()
        {
            decimal Total = 0;
            if (dataGridView1.Rows.Count > 0)
            {
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.Cells["SubTotal"].Value != null && !string.IsNullOrEmpty(row.Cells["SubTotal"].Value.ToString()))
                    {
                        Total += Convert.ToDecimal(row.Cells["SubTotal"].Value);
                    }
                }
                txtTotal.Text = Total.ToString("0.00");
            }
            else
            {
                txtTotal.Text = "0.00";
            }
        }

        public void Limpiar()
        {
            cmbIva.SelectedIndex = -1;
            txtEstimado.Clear();

            txtCodigo.Clear();
            txtProducto.Clear();
            txtDescripcion.Clear();
            txtProducto_ID.Clear();
            txtPrecioCosto.Clear();
            txtCant.Clear();
        }



        private void txtBusquedaCliente_TextChanged_1(object sender, EventArgs e)
        {
            string filtro = txtBusquedaCliente.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(filtro))
                return;

            foreach (DataRowView item in cmbClientes.Items)
            {
                string razonsocial = item["Nombre"].ToString().ToLower();
                string id = item["Proveedor_ID"].ToString().ToLower();
                string Codigo = item["Codigo"].ToString().ToLower();
                string Cuit = item["CUIT"].ToString().ToLower();

                if (razonsocial.Contains(filtro) || Cuit.Contains(filtro) || Codigo.Contains(filtro))
                {
                    cmbClientes.SelectedItem = item;
                    break;
                }
            }
        }

        private void cmbClientes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbClientes.SelectedItem is DataRowView row)
            {
                txtCliente_ID.Text = row["Proveedor_ID"].ToString();
                txtCodProv.Text = row["Codigo"].ToString();
                txtDNI.Text = row["CUIT"].ToString();
                txtRazonSocial.Text = row["Nombre"].ToString();     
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
                    txtDescripcion.Text = modal._Prod.Descripcion;
                    txtPrecioCosto.Text = modal._Prod.PrecioCosto.ToString();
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

                }
                else
                {
                    // ❌ No seleccionó nada en el modal
                    DialogResult dr = MessageBox.Show(
                        "El producto no existe. ¿Desea crearlo?",
                        "Producto no encontrado",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    );

                    if (dr == DialogResult.Yes)
                    {
                        using (var nuevo = new md_ProductoRapido(""))
                        {
                            if (nuevo.ShowDialog() == DialogResult.OK)
                            {
                                // 👉 Recuperás el producto creado
                                var prod = nuevo.ProductoCreado;

                                txtProducto_ID.Text = prod.Producto_ID.ToString();
                                txtCant.Text = "1";
                                txtCodigo.Text = prod.Codigo;
                                txtProducto.Text = prod.Nombre;
                                txtDescripcion.Text = prod.Descripcion;
                                txtPrecioCosto.Text = prod.PrecioCosto.ToString();
                                txtUtilidad.Text = prod.Utilidad.ToString();
                                txtPorcenX10.Text = prod.PorcentajeX10.ToString();
                                txtPorcenX20.Text = prod.PorcentajeX20.ToString();
                                txtPorcenX25.Text = prod.PorcentajeX25.ToString();
                                txtPorcenX50.Text = prod.PorcentajeX50.ToString();
                                txtPorcenX100.Text = prod.PorcentajeX100.ToString();
                                txtPorcenXBulto.Text = prod.PorcentajeXBulto.ToString();
                                txtIva.Text = prod.IdIva.ToString();
                                txtDeposito.Text = prod.Deposito.ToString();
                                txtStock.Text = prod.Stock.ToString();   
                            }
                        }
                    }
                    else
                    {
                        txtCodigo.Select();
                    }
                }
            }
        }

        private void txtCant_TextChanged(object sender, EventArgs e)
        {

            if (!string.IsNullOrWhiteSpace(txtCant.Text) && cmbIva.SelectedItem != null)
            {
                if (!decimal.TryParse(txtPrecioCosto.Text, out decimal costo))
                    costo = 0;

                if (!int.TryParse(txtCant.Text, out int cantidad))
                    cantidad = 1;

                // 👇 Obtener IVA del ComboBox
                if (!decimal.TryParse(cmbIva.SelectedItem.ToString(), out decimal ivaPorcentaje))
                    ivaPorcentaje = 0;

                if (cantidad > 0)
                {
                    decimal subtotal = cantidad * costo;
                    decimal total = subtotal * (1 + (ivaPorcentaje / 100));

                    txtEstimado.Text = total.ToString("0.00");
                }
                else
                {
                    txtEstimado.Text = "0.00";
                }
            }

        }

        private void txtCodigo_KeyPress(object sender, KeyPressEventArgs e)
        {
           
        }

        public void BuscarProducto(string codigoBarras)
        {
            var producto = productosbll.BuscarPorBarras(codigoBarras);

            if (producto != null)
            {
                txtProducto_ID.Text = producto.Producto_ID.ToString();
                txtCodigo.Text = producto.Codigo;
                txtProducto.Text = producto.Nombre;
                txtDescripcion.Text = producto.Descripcion;
                txtPrecioCosto.Text = producto.PrecioCosto.ToString();
                txtPorcenX10.Text = producto.PorcentajeX10.ToString();
                txtPorcenX20.Text = producto.PorcentajeX20.ToString();
                txtPorcenX25.Text = producto.PorcentajeX25.ToString();
                txtPorcenX50.Text = producto.PorcentajeX50.ToString();
                txtPorcenX100.Text = producto.PorcentajeX100.ToString();
                txtPorcenXBulto.Text = producto.PorcentajeXBulto.ToString();
                txtUtilidad.Text = producto.Utilidad.ToString();
                txtIva.Text = producto.IdIva.ToString();
                txtDeposito.Text = producto.Deposito.ToString();
                txtStock.Text = producto.Stock.ToString();

                txtCant.Text = "1";
            }
            else
            {
               // ❌ No seleccionó nada en el modal
                DialogResult dr = MessageBox.Show(
                    "El producto no existe. ¿Desea crearlo?",
                    "Producto no encontrado",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (dr == DialogResult.Yes)
                {
                    using (var nuevo = new md_ProductoRapido(codigoBarras))
                    {
                        if (nuevo.ShowDialog() == DialogResult.OK)
                        {
                            // 👉 Recuperás el producto creado
                            var prod = nuevo.ProductoCreado;

                            txtProducto_ID.Text = prod.Producto_ID.ToString();
                            txtCant.Text = "1";
                            txtCodigo.Text = prod.Codigo;
                            txtProducto.Text = prod.Nombre;
                            txtDescripcion.Text = prod.Descripcion;
                            txtPrecioCosto.Text = prod.PrecioCosto.ToString();
                            txtUtilidad.Text = prod.Utilidad.ToString();
                            txtPorcenX10.Text = prod.PorcentajeX10.ToString();
                            txtPorcenX20.Text = prod.PorcentajeX20.ToString();
                            txtPorcenX25.Text = prod.PorcentajeX25.ToString();
                            txtPorcenX50.Text = prod.PorcentajeX50.ToString();
                            txtPorcenX100.Text = prod.PorcentajeX100.ToString();
                            txtPorcenXBulto.Text = prod.PorcentajeXBulto.ToString();
                            txtIva.Text = prod.IdIva.ToString();
                            txtDeposito.Text = prod.Deposito.ToString();
                            txtStock.Text = prod.Stock.ToString();
                        }
                    }
                }
                else
                {
                    txtCodigo.Select();
                }
            }
        }

        private void frm_Compras_Shown(object sender, EventArgs e)
        {

            this.KeyPreview = true;
            this.ActiveControl = null; // Ningún control con foco
            txtCodigo.Focus();
        }


        private void dataGridView1_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            //if (e.RowIndex < 0) return;

            //if (e.ColumnIndex == 9)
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

        private void btnCrearPresupuesto_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows == null || dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("Por favor, debe seleccionar productos para generar el presupuesto");
                return;
            }

            if(string.IsNullOrWhiteSpace(txtPtoVenta.Text))
            {
                MessageBox.Show("Ingrese unn punto de venta");
                return;
            }
            
            Compra compra = new Compra
            {
                Proveedor_ID = Convert.ToInt32(cmbClientes.SelectedValue),
                Fecha = dtpFecha.Value,
                TipoPago = _tipo,
                Usuario_ID = SessionManager._usu.UserID,
                PtoVta = txtPtoVenta.Text,
                codigo = txtCodProv.Text,
                Total = 0
            };
            decimal totalNeto = 0;
            decimal totalIva = 0;

            decimal montoIva = 0;
            decimal subtotal = 0;

            foreach( DataGridViewRow row in dataGridView1.Rows )
            {
                if (row.IsNewRow) continue;

                int productoId = Convert.ToInt32(row.Cells["Producto_ID"].Value);
                int cantidad = Convert.ToInt32(row.Cells["Cantidad"].Value);
                decimal precioUnitario = Convert.ToDecimal(row.Cells["Precio"].Value);

                int deposito = Convert.ToInt32(row.Cells["Deposito_ID"].Value);
                // IVA del producto (en la columna o si querés podés traerlo de la BD)
                decimal ivaProd = Convert.ToDecimal(row.Cells["Iva"].Value); // 👈 necesitas tener esta columna en la grilla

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

            compra.Total = totalNeto + totalIva;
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
                dt.Rows.Add(item.Producto_ID, item.Cantidad, item.PrecioUnitario,item.IvaPorcentaje,item.Deposito_ID);
            }

            return dt;
        }


        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void cmbIva_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtCant_TextChanged(sender, e);
        }

        private void BtnAgregarProducto_Click_1(object sender, EventArgs e)
        {
            decimal Precio = 0;
            bool Producto_existe = false;

            if (string.IsNullOrWhiteSpace(txtProducto_ID.Text))
            {
                MessageBox.Show("Para agregar seleccione un articulo");
                return;
            }
            if(cmbIva.SelectedItem.ToString() == "Seleccione..")
            {
                MessageBox.Show("Seleccione un iva valido");
                return;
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

            // Recorrer las filas para verificar si el producto ya existe
            foreach (DataGridViewRow fila in dataGridView1.Rows)
            {
                if (fila.Cells["Producto_ID"].Value != null && fila.Cells["Producto_ID"].Value.ToString() == txtProducto_ID.Text)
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

            // Si el producto no existe, agrégalo
            if (!Producto_existe)
            {
                Precio = Convert.ToDecimal(txtPrecioCosto.Text);
                decimal subtotal = Convert.ToDecimal(txtEstimado.Text);
                int deposito = Convert.ToInt32(txtDeposito.Text);

                dataGridView1.Rows.Add(new object[] {
                    txtProducto_ID.Text,            // Columna: Producto_ID
                    txtCodigo.Text,                 // Columna: Código
                    txtProducto.Text,               // Columna: Producto
                    txtDescripcion.Text,            // Columna: Descripción
                    Precio.ToString("0.00"),        // Columna: Precio
                    txtCant.Text,    // Columna: Cantidad
                    subtotal.ToString("0.00"), // Columna: Subtotal
                    cmbIva.SelectedItem.ToString(),
                    deposito.ToString(),
                });

                // Recalcular el total
                CalcularTotal();
                Limpiar();
            }
        }

        private void lblDni_Click(object sender, EventArgs e)
        {

        }

        private void txtRazonSocial_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPtoVenta_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnBuscarProducto_KeyUp(object sender, KeyEventArgs e)
        {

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
    }
}
