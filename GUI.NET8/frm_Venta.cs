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
using BLL.AFIP;
using BE.Afip;
using System.Drawing;
using System.Drawing.Printing;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using System.Collections.Generic;
using DocumentFormat.OpenXml.Spreadsheet;
using Service;
using Markbal.Utilidades;
using BE.Entidades;
using Image = iTextSharp.text.Image;
using DocumentFormat.OpenXml.Office2010.PowerPoint;
using DAL.WhatsApp;
using Newtonsoft.Json;
using QuestPDF.Fluent;
using Newtonsoft.Json.Linq;
//using BLL.PlantillaPDF;
using BE.NET8.PlantillasPDF;
using Document = iTextSharp.text.Document;
using System.Diagnostics;
using Servicio;

namespace Markbal
{
    public partial class frm_Venta : Form
    {
        BLL_Presupuesto pers = new BLL_Presupuesto();
        BLL_Clientes ClienteBll = new BLL_Clientes();
        BLL_Venta venta = new BLL_Venta();
        BLL_Productos productosbll = new BLL_Productos();
        BLL_ListasPrecioProveedores blllista = new BLL_ListasPrecioProveedores();
        BLL_AfipConfig bllafip = new BLL_AfipConfig();
        BLL_CuentaCorriente bllcc = new BLL_CuentaCorriente();

        public string _tipo;

        private string _presupuestoEditarID = null;
        private bool _modoEdicion = false;

       
        private PrintDocument printDocument;
        public frm_Venta(string tipo, string presupuestoEditarID = null)
        {
            InitializeComponent();
            this.KeyPreview = true;        // el form escucha primero
            this.ActiveControl = null;
            this.Shown += frm_Venta_Shown;
            _tipo = tipo;

            _presupuestoEditarID = presupuestoEditarID;

            if (!string.IsNullOrEmpty(_presupuestoEditarID))
                _modoEdicion = true;
        }

        DataTable dt;
        void GetClientes()
        {
            dt = ClienteBll.GetClientesActivos();
            cmbClientes.DataSource = dt;
            cmbClientes.DisplayMember = "Nombre";
            cmbClientes.ValueMember = "Cliente_ID";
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
                        decimal subtotal = Convert.ToDecimal(row.Cells["SubTotal"].Value);

                        // IVA %
                        decimal iva = 0;
                        if (row.Cells["Iva"].Value != null)
                            decimal.TryParse(row.Cells["Iva"].Value.ToString(), out iva);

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
            txtDescripcion.Clear();
            txtProducto_ID.Clear();
            txtPrecioVenta.Clear();
            txtCant.Clear();
       

            txtPrecioVenta.Clear();
            txtPrecioCosto.Clear();
            txtPrecioVenta1.Clear();
            txtPorcenX10.Clear();
            txtPorcenX20.Clear();
            txtPorcenX25.Clear();
            txtPorcenX50.Clear();
            txtPorcenX100.Clear();
            txtPorcenXBulto.Clear();
            txtDescuento.Clear();
            txtUtilidad.Clear();
            txtPrecioVenta1.Clear();
            txtDescuento.Text = "0.00";

            cmbListaCantidad.SelectedIndex = -1;

            txtStock.Clear();
            txtCodigo.Focus();
        }

        string nroDocumento = "";
        private void frm_Venta_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true;        // el form escucha primero
            this.ActiveControl = null;
            this.Shown += frm_Venta_Shown;

            txtCodigo.Focus();
            txtDescuento.Text = "0.00";
            txtDescGen.Text = "0.00";
            GetClientes();

            AplicarEventosFoco(this);
            dataGridView1.EditingControlShowing += dataGridView1_EditingControlShowing;

            if (_modoEdicion)
            {
                CargarPresupuestoExistente(_presupuestoEditarID);
                btnCrearPresupuesto.Visible = false;
                btnPresupuesto.Text = "💾 Guardar Cambios";
                this.Text = "Editar Presupuesto";
            }

        }

        private void CargarPresupuestoExistente(string idPresupuesto)
        {
            try
            {
                // 🔹 Cabecera
                DataTable dtCabecera = pers.GEtPresuXID(idPresupuesto); // o el método que traiga los datos del presupuesto
                DataRow[] filasCab = dtCabecera.Select($"Presupuesto_ID = '{idPresupuesto}'");

                if (filasCab.Length > 0)
                {
                    DataRow row = filasCab[0];
                    txtCliente_ID.Text = row["Cliente_ID"].ToString();
                    txtRazonSocial.Text = row["RazonSocial"].ToString();
                    txtDNI.Text = row["CUIT"].ToString();
                    txtCodigoCliente.Text = row["Codigo"].ToString();
                    txtTotal.Text = row["MontoTotal"].ToString();
                    txtDescGen.Text = row["DescuentoGeneralPorc"].ToString();
                }

                // 🔹 Detalle
                DataTable detalle = pers.GetDetPres(idPresupuesto);

                dataGridView1.Rows.Clear();

                foreach (DataRow r in detalle.Rows)
                {
                    dataGridView1.Rows.Add(
                        r["Producto_ID"].ToString(),
                        r["Codigo"].ToString(),
                        r["Nombre"].ToString(),
                        r["Descripcion"].ToString(),
                        Convert.ToDecimal(r["PrecioUnitario"]).ToString("0.00"),
                        r["Cantidad"].ToString(),
                        r["IvaPorcentaje"].ToString(),
                        r["Total"].ToString(),
                        r["Deposito_ID"].ToString(),
                        r["DescuentoLineaPorc"].ToString()
                    );
                }

                CalcularTotal();
                CalcularTotalesUnidades();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el presupuesto: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void txtBusquedaCliente_TextChanged(object sender, EventArgs e)
        {

            string filtro = txtBusquedaCliente.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(filtro))
                return;

            foreach (DataRowView item in cmbClientes.Items)
            {
                string razonsocial = item["RazonSocial"].ToString().ToLower();
                string id = item["Cliente_ID"].ToString().ToLower();
                string Cuit = item["CUIT"].ToString().ToLower();
                string DNI = item["DNI"].ToString().ToLower();
                string Codigo = item["Codigo"].ToString().ToLower();

                if (razonsocial.Contains(filtro) || Codigo.Contains(filtro) || Cuit.Contains(filtro) || DNI.Contains(filtro))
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
                txtCliente_ID.Text = row["Cliente_ID"].ToString();
                txtDNI.Text = (row["CUIT"] != DBNull.Value && !string.IsNullOrEmpty(row["CUIT"].ToString()))
                ? row["CUIT"].ToString()
                : row["DNI"].ToString();
                txtRazonSocial.Text = row["RazonSocial"].ToString();
                txtCodigoCliente.Text = row["Codigo"].ToString();
                txtTelefeno.Text = row["Telefono"].ToString();
            }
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

        private string SeleccionarPresentacion()
        {
            using (var modal = new md_Presentaciones())
            {
                var result = modal.ShowDialog();

                if (result == DialogResult.OK)
                {
                    var presentacion = modal.PresentacionSeleccionada;
                    cmbListaCantidad.SelectedItem = modal.PresentacionSeleccionada;

                    //decimal multplicador = Convert.ToDecimal(cmbListaPrecios.SelectedValue);

                    switch (presentacion)
                    {
                        case "Distribuidor":
                            txtCant.Text = "1";
                            txtPrecioCosto.Text = (Convert.ToDecimal(txtPrecioX10.Text)).ToString("N2");
                            txtPrecioVenta1.Text = (Convert.ToDecimal(txtPrecioX10.Text)).ToString("N2");
                            break;
                        case "Obrero":
                            txtCant.Text = "1";
                            txtPrecioCosto.Text = (Convert.ToDecimal(txtPrecioX20.Text)).ToString("N2");
                            txtPrecioVenta1.Text = (Convert.ToDecimal(txtPrecioX20.Text)).ToString("N2");
                            break;
                        case "Lista 1":
                            txtCant.Text = "1";
                            txtPrecioCosto.Text = (Convert.ToDecimal(txtPrecioX25.Text)).ToString("N2");
                            txtPrecioVenta1.Text = (Convert.ToDecimal(txtPrecioX25.Text)).ToString("N2");
                            break;
                        case "Lista 2":
                            txtCant.Text = "1";
                            txtPrecioCosto.Text = (Convert.ToDecimal(txtPrecioX50.Text)).ToString("N2");
                            txtPrecioVenta1.Text = (Convert.ToDecimal(txtPrecioX50.Text)).ToString("N2");
                            break;
                        case "Lista 3":
                            txtCant.Text = "1";
                            txtPrecioCosto.Text = (Convert.ToDecimal(txtPrecioX100.Text)).ToString("N2");
                            txtPrecioVenta1.Text = (Convert.ToDecimal(txtPrecioX100.Text)).ToString("N2");
                            break;
                        case "Lista 4":
                            txtCant.Text = "1";
                            txtPrecioCosto.Text = (Convert.ToDecimal(txtPrecioXBulto.Text)).ToString("N2");
                            txtPrecioVenta1.Text = (Convert.ToDecimal(txtPrecioXBulto.Text)).ToString("N2");
                            break;
                        default:
                            txtCant.Text = "1";
                            txtPrecioCosto.Text = (Convert.ToDecimal(txtPrecioUni.Text)).ToString("N2");
                            txtPrecioVenta1.Text = (Convert.ToDecimal(txtPrecioUni.Text)).ToString("N2");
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
                txtPrecioCosto.Text = (producto.PrecioCosto).ToString("N2");
                txtPrecioVenta1.Text = (producto.PrecioCosto).ToString("N2");
                txtPrecioVenta.Text = (producto.PrecioCosto).ToString("N2");
                txtPorcenX10.Text = producto.PorcentajeX10.ToString();
                txtPorcenX20.Text = producto.PorcentajeX20.ToString();
                txtPorcenX25.Text = producto.PorcentajeX25.ToString();
                txtPorcenX50.Text = producto.PorcentajeX50.ToString();
                txtPorcenX100.Text = producto.PorcentajeX100.ToString();
                txtPorcenXBulto.Text = producto.PorcentajeXBulto.ToString();
                txtPrecioUni.Text = (producto.PrecioXUnidad).ToString();
                txtPrecioX10.Text = (producto.PrecioX10).ToString("N2");
                txtPrecioX20.Text = (producto.PrecioX20).ToString("N2");
                txtPrecioX25.Text = (producto.PrecioX25).ToString("N2");
                txtPrecioX50.Text = (producto.PrecioX50).ToString("N2");
                txtPrecioX100.Text = (producto.PrecioX100).ToString("N2");
                txtPrecioXBulto.Text = (producto.PrecioXBulto).ToString("N2");
                txtUtilidad.Text = producto.Utilidad.ToString();
                txtIva.Text = producto.IdIva.ToString();
                txtDeposito.Text = producto.Deposito.ToString();
                txtStock.Text = producto.Stock.ToString();
                txtCodigo.Text = producto.Codigo.ToString();
                Calcular = false;
                //SeleccionarPresentacion();

                cmbListaCantidad.SelectedIndex = 0;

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
                ("Publico", int.MaxValue, decimal.Parse(txtUtilidad.Text)),
                ("Distribuidor", int.MaxValue, decimal.Parse(txtPorcenX10.Text)),
                ("Obrero", int.MaxValue, decimal.Parse(txtPorcenX20.Text)),
                ("Lista 1", int.MaxValue, decimal.Parse(txtPorcenX25.Text)),
                ("Lista 2", int.MaxValue, decimal.Parse(txtPorcenX50.Text)),
                ("Lista 3", int.MaxValue, decimal.Parse(txtPorcenX100.Text)), // hasta 999 por ejemplo
                ("Lista 4", int.MaxValue, decimal.Parse(txtPorcenXBulto.Text))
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

            // 🔹 aplicar descuento (%)
            decimal descuento = 0;
            if (!string.IsNullOrWhiteSpace(txtDescuento.Text))
                decimal.TryParse(txtDescuento.Text, out descuento);

            if (descuento > 0)
                precioUnit -= (precioUnit * (descuento / 100m));

            precioUnit = Math.Round(precioUnit, 0, MidpointRounding.AwayFromZero);

            // 🔹 calcular total
            total = cantidad * precioUnit;

            return total;
        }


        private async void btnCrearPresupuesto_Click_1(object sender, EventArgs e)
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
                int Deposito = Convert.ToInt32(row.Cells["Deposito_ID"].Value);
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
                    Deposito,
                    descuento
                });
            }

            int IdCorrelativo = venta.ObtenerCorrelativo();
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

            Venta vt = new Venta
            {
                Cliente_ID = Convert.ToInt32(txtCliente_ID.Text),
                FechaRegisto = DateTime.Now,
                Neto = baseImponible,
                BaseImponible = baseImponible,
                NroComrpobantes = nroDocumento,
                Total = total,
                MontoIva = montoIva,
                DescGeneral = Convert.ToDecimal(txtDescGen.Text),
                Observacion = txtObservacion.Text,
                CodCliente = txtCodigoCliente.Text,
                TipoVenta = ""
            };

            BLL_Empresa em = new BLL_Empresa();

            DataTable dt = em.GetEmpresa();

            string Cuitempresa = "";

            foreach (DataRow row in dt.Rows)
            {
                Cuitempresa = row["CUIT"].ToString().Replace("-", "");
            }

            if (Cuitempresa == txtDNI.Text)
            {
                MessageBox.Show("No se puede facturar a uno mismo");
                return;
            }


            if (_tipo == "Contado")
            {
                vt.TipoVenta = "Contado";

                // Crear objeto presupuesto
             
                string tipo = "FCA";


                using (var modal = new md_formaPago(tipo, vt, DetalleVenta))
                {
                    if (modal.ShowDialog() == DialogResult.OK)
                    {
                     

                       
                    }
                }
            }
            else
            {
                var configafip = bllafip.GetDatos();

               
              
                vt.TipoVenta = "Credito";

                md_formaPago envio = new md_formaPago("FCA", vt, DetalleVenta);

                int VentaID = venta.InsertarVenta(vt, DetalleVenta, SessionManager.CajaAcutalID);

                if (configafip != null && configafip.EnviaAfip)
                {
                    if (VentaID > 0)
                    {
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
                            venta.ConfirmarVenta(vt, VentaID, txtCodigoCliente.Text, enviarPDF);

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
                    else
                    {
                        // 🚨 Caso cuando solo se guardó en local
                        MessageBox.Show("✅ La venta fue guardada localmente. " +
                                        "Será sincronizada con AFIP cuando vuelva la conexión al servidor central.",
                                        "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    if (VentaID > 0)
                    {
                        // Preguntar si desea enviar el PDF automáticamente
                        DialogResult resultado = MessageBox.Show(
                            "¿Desea enviar el PDF por WhatsApp automáticamente?",
                            "Envío de PDF",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question
                        );

                        bool enviarPDF = resultado == DialogResult.Yes;
                        venta.ConfirmarVenta(vt, VentaID, txtCodigoCliente.Text, enviarPDF);
                    }
                    else
                    {
                        MessageBox.Show("Error al crear el presupuesto / Venta Interna");
                    }
                }
               
            }

            Limpiar();
            dataGridView1.Rows.Clear();
            txtTotal.Text = "0.00";
            txtMontoIva.Text = "0.00";
            txtNeto.Text = "0.00";
            txtDescGen.Text = "0.00";
            txtDeposito.Clear();
            txtIva.Clear();
        }

        private void frm_Venta_Shown(object sender, EventArgs e)
        {
            this.KeyPreview = true;
            this.ActiveControl = null; // Ningún control con foco
            txtCodigo.Focus();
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
                BuscarProducto("1");
                return true;
            }
            if (keyData == Keys.F7)
            {
                BuscarProducto("2");
                return true;
            }

            if (keyData == Keys.F5)
            {
                btnPresupuesto.PerformClick();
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

        int presupuestoid;
        public void GenerarPDFPresupuesto(Presupuesto ps, string filePath, string clienteNombre, string cuit, string codigo)
        {
            DataTable detalla = pers.GetProdPrint(Convert.ToInt32(presupuestoid));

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
            tit.AddElement(new Paragraph($"Nº {ps.NroComrpobantes:00000}", fBold10));
            head.AddCell(tit);

            // Fecha normal
            PdfPCell fechaCell = new PdfPCell();
            fechaCell.BorderWidth = 1.4f;
            fechaCell.AddElement(new Paragraph("FECHA", fBold10));
            fechaCell.AddElement(new Paragraph(ps.FechaRegisto.ToString("dd/MM/yyyy"), fText9));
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
            decimal descuentoGeneral = ps.DescGeneral; // valor absoluto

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

        public void GenerarPDFVenta(Venta vt, string filePath, string clienteNombre, string cuit, string codigo)
        {
            DataTable detalla = pers.GetProdPrint(Convert.ToInt32(presupuestoid));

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
            tit.AddElement(new Paragraph($"Nº {vt.NroComrpobantes:00000}", fBold10));
            head.AddCell(tit);

            // Fecha normal
            PdfPCell fechaCell = new PdfPCell();
            fechaCell.BorderWidth = 1.4f;
            fechaCell.AddElement(new Paragraph("FECHA", fBold10));
            fechaCell.AddElement(new Paragraph(vt.FechaRegisto.ToString("dd/MM/yyyy"), fText9));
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

            PdfPCell celTot = new PdfPCell(new Phrase($"TOTAL $ {totalFinal:N2}", fBold14));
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

            MessageBox.Show("PDF generado correctamente en " + filePath);
        }

        private async void btnPresupuesto_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows == null || dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("Por favor, debe seleccionar productos para generar el presupuesto");
                return;
            }

            // 🟢 Si estamos editando un presupuesto existente
            if (_modoEdicion && !string.IsNullOrEmpty(_presupuestoEditarID))
            {
                try
                {
                    DataTable detallePresupuesto1 = new DataTable();
                    detallePresupuesto1.Columns.Add("Producto_ID", typeof(int));
                    detallePresupuesto1.Columns.Add("PrecioCosto", typeof(decimal));
                    detallePresupuesto1.Columns.Add("Cantidad", typeof(int));
                    detallePresupuesto1.Columns.Add("Total", typeof(decimal));
                    detallePresupuesto1.Columns.Add("Neto", typeof(decimal));
                    detallePresupuesto1.Columns.Add("FechaRegistro", typeof(DateTime));
                    detallePresupuesto1.Columns.Add("IvaPorcentaje", typeof(decimal));
                    detallePresupuesto1.Columns.Add("Deposito_ID", typeof(int));
                    detallePresupuesto1.Columns.Add("DescuentoLineaPorc", typeof(decimal));


                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (row.Cells["Producto_ID"].Value == null) continue;

                        int cantidad = Convert.ToInt32(row.Cells["Cantidad"].Value);
                        decimal subtotal = Convert.ToDecimal(row.Cells["SubTotal"].Value);
                        decimal iva = Convert.ToDecimal(row.Cells["Iva"].Value);
                        int deposito = Convert.ToInt32(row.Cells["Deposito_ID"].Value);
                        decimal descuento = Convert.ToDecimal(row.Cells["Descuento"].Value);
                        decimal neto = Math.Round(subtotal / (1 + (iva / 100m)), 2);

                        detallePresupuesto1.Rows.Add(new object[]
                        {
                        Convert.ToInt32(row.Cells["Producto_ID"].Value),
                        Convert.ToDecimal(row.Cells["Precio"].Value),
                        cantidad,
                        subtotal,
                        neto,
                        DateTime.Now,
                        iva,
                        deposito,
                        descuento
                        });
                    }

                    // 🔹 Llamamos a la función del BLL que actualiza
                    pers.ActualizarPres(_presupuestoEditarID, detallePresupuesto1, Convert.ToInt32(txtCliente_ID.Text), nroDocumento, Convert.ToDecimal(txtTotal.Text));

                    MessageBox.Show("✅ Presupuesto actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al actualizar el presupuesto: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                return; // 🔚 salimos porque era edición
            }

            // 🟢 Si NO es edición → crear nuevo presupuesto
            DataTable detallePresupuesto = new DataTable();
            detallePresupuesto.Columns.Add("Producto_ID", typeof(int));
            detallePresupuesto.Columns.Add("PrecioCosto", typeof(decimal));
            detallePresupuesto.Columns.Add("Cantidad", typeof(int));
            detallePresupuesto.Columns.Add("Total", typeof(decimal));
            detallePresupuesto.Columns.Add("Neto", typeof(decimal));
            detallePresupuesto.Columns.Add("FechaRegistro", typeof(DateTime));
            detallePresupuesto.Columns.Add("IvaPorcentaje", typeof(decimal));
            detallePresupuesto.Columns.Add("Deposito_ID", typeof(int));
            detallePresupuesto.Columns.Add("DescuentoLineaPorc", typeof(decimal));

            // 🔹 Llenamos el detalle con lo que hay en el DataGridView
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["Producto_ID"].Value == null) continue;

                int cantidad = Convert.ToInt32(row.Cells["Cantidad"].Value);
                decimal subtotal = Convert.ToDecimal(row.Cells["SubTotal"].Value);
                decimal iva = Convert.ToDecimal(row.Cells["Iva"].Value);
                int deposito = Convert.ToInt32(row.Cells["Deposito_ID"].Value);
                decimal descuento = Convert.ToDecimal(row.Cells["Descuento"].Value);
                decimal neto = Math.Round(subtotal / (1 + (iva / 100m)), 2);

                detallePresupuesto.Rows.Add(new object[]
                {
                Convert.ToInt32(row.Cells["Producto_ID"].Value),
                Convert.ToDecimal(row.Cells["Precio"].Value),
                cantidad,
                subtotal,
                neto,
                DateTime.Now,
                iva,
                deposito,
                descuento
                });
            }

            int IdCorrelativo = pers.ObtenerCorrelativo();
            nroDocumento = string.Format("{0:00000}", IdCorrelativo);

            decimal baseImponible = 0;
            decimal montoIva = 0;
            decimal total = 0;

            // 🔹 Recorremos el DataTable para calcular totales
            foreach (DataRow row in detallePresupuesto.Rows)
            {
                decimal subtotal = Convert.ToDecimal(row["Total"]);
                decimal iva = Convert.ToDecimal(row["IvaPorcentaje"]);

                decimal neto = Math.Round(subtotal / (1 + iva / 100), 2);
                decimal ivaCalc = Math.Round(subtotal - neto, 2);

                baseImponible += neto;
                montoIva += ivaCalc;
            }

            total = Convert.ToDecimal(txtTotal.Text);
            // Crear objeto presupuesto
            Presupuesto ps = new Presupuesto
            {
                Cliente_ID = Convert.ToInt32(txtCliente_ID.Text),
                FechaRegisto = DateTime.Now,
                SubTotal = baseImponible,
                NroComrpobantes = nroDocumento,
                MontoTotal = total,
                DescGeneral = Convert.ToDecimal(txtDescGen.Text),
                MontoIva = montoIva,
                BaseImponible = baseImponible,
                TipoPresupuesto = "Credito",
            };

            int userid = SessionManager.CajaAcutalID;

            // Guardar presupuesto en la base de datos
            presupuestoid = pers.InsertPresupuesto(ps, detallePresupuesto, userid);

            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Guardar Presupuesto";
            saveFileDialog.Filter = "Archivos PDF (*.pdf)|*.pdf";
            saveFileDialog.FileName = $"Presupuesto_{nroDocumento}_cliente{txtRazonSocial.Text}.pdf";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                string rutaArchivo = saveFileDialog.FileName;

                // Generar PDF
                GenerarPDFPresupuesto(ps, rutaArchivo, txtRazonSocial.Text, txtDNI.Text, txtCodigoCliente.Text);

                // Enviar por WhatsApp
                try
                {
                    var api = new WhatsAppService();

                    // 1. Subir el PDF a WhatsApp
                    var uploadResult = await api.SubirArchivoWhatsApp(rutaArchivo);

                    dynamic json = JsonConvert.DeserializeObject(uploadResult);
                    string mediaId = json.id;

                    // 2. Enviar PDF al número del cliente
                    string telefonoCliente = "54" + txtTelefeno.Text;

                    var envio = await api.EnviarWhatsAppPDFTemplate(telefonoCliente, mediaId, txtRazonSocial.Text);

                    MessageBox.Show("📤 Presupuesto enviado por WhatsApp correctamente");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("❌ Error enviando PDF por WhatsApp: " + ex.Message);
                }
                MessageBox.Show("Presupuesto guardado correctamente en:\n" + rutaArchivo, "PDF generado", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Abrir el PDF automáticamente
                //System.Diagnostics.Process.Start(rutaArchivo);
            }

            // 🔹 Limpiar
            Limpiar();
            dataGridView1.Rows.Clear();
            txtTotal.Text = "0.00";
            txtMontoIva.Text = "0.00";
            txtNeto.Text = "0.00";
            txtDescGen.Text = "0.00";
            txtDeposito.Clear();
            txtIva.Clear();
        }

        private void txtCodigo_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void txtCant_TextChanged_1(object sender, EventArgs e)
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

                            txtPrecioVenta.Text = costo1.ToString("");
                            txtPrecioCosto.Text = costo1.ToString("");

                            // Aplicar descuento si hay
                            decimal descuento = 0;
                            if (!string.IsNullOrWhiteSpace(txtDescuento.Text))
                                decimal.TryParse(txtDescuento.Text, out descuento);

                            if (descuento > 0)
                                costo1 -= (costo1 * (descuento / 100m));

                            // Calcular el total multiplicando por la cantidad
                            int canti = 1;
                            int.TryParse(txtCant.Text, out canti);
                            if (canti <= 0) canti = 1;

                            decimal total = costo * canti;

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




                    }
                    else
                    {

                    }
                }
            }
        }

        private void cmbListaCantidad_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (cmbListaCantidad.SelectedItem != null)
            {
                string presentacion = cmbListaCantidad.SelectedItem.ToString();
                //decimal multplicador = Convert.ToDecimal(cmbListaPrecios.SelectedValue);

                switch (presentacion)
                {
                    case "Distribuidor":
                        txtCant.Text = "1";
                        txtPrecioCosto.Text = (Convert.ToDecimal(txtPrecioX10.Text)).ToString("N2");
                        txtPrecioVenta1.Text = (Convert.ToDecimal(txtPrecioX10.Text)).ToString("N2");
                        break;
                    case "Obrero":
                        txtCant.Text = "1";
                        txtPrecioCosto.Text = (Convert.ToDecimal(txtPrecioX20.Text)).ToString("N2");
                        txtPrecioVenta1.Text = (Convert.ToDecimal(txtPrecioX20.Text)).ToString("N2");
                        break;
                    case "Lista 1":
                        txtCant.Text = "1";
                        txtPrecioCosto.Text = (Convert.ToDecimal(txtPrecioX25.Text)).ToString("N2");
                        txtPrecioVenta1.Text = (Convert.ToDecimal(txtPrecioX25.Text)).ToString("N2");
                        break;
                    case "Lista 2":
                        txtCant.Text = "1";
                        txtPrecioCosto.Text = (Convert.ToDecimal(txtPrecioX50.Text)).ToString("N2");
                        txtPrecioVenta1.Text = (Convert.ToDecimal(txtPrecioX50.Text)).ToString("N2");
                        break;
                    case "Lista 3":
                        txtCant.Text = "1";
                        txtPrecioCosto.Text = (Convert.ToDecimal(txtPrecioX100.Text)).ToString("N2");
                        txtPrecioVenta1.Text = (Convert.ToDecimal(txtPrecioX100.Text)).ToString("N2");
                        break;
                    case "Lista 4":
                        txtCant.Text = "1";
                        txtPrecioCosto.Text = (Convert.ToDecimal(txtPrecioXBulto.Text)).ToString("N2");
                        txtPrecioVenta1.Text = (Convert.ToDecimal(txtPrecioXBulto.Text)).ToString("N2");
                        break;
                    default:
                        txtCant.Text = "1";
                        txtPrecioCosto.Text = (Convert.ToDecimal(txtPrecioUni.Text)).ToString("N2");
                        txtPrecioVenta1.Text = (Convert.ToDecimal(txtPrecioUni.Text)).ToString("N2");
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

                    }
                    else
                    {

                    }
                }
            }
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
                CalcularTotalesUnidades();
                Limpiar();

                // 🔹 Asegurar que el grid permita edición
                lblTotalLineas.Text = dataGridView1.Rows.Count.ToString();
                dataGridView1.ReadOnly = false;
                dataGridView1.Columns["Cantidad"].ReadOnly = false;
            }
        }
        private bool Calcular = false;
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
                    txtPrecioVenta.Text = modal._Prod.PrecioCosto.ToString();
                    txtProducto.Text = modal._Prod.Nombre;
                    txtDescripcion.Text = modal._Prod.Descripcion;
                    //decimal multiplicador = cmbListaPrecios.SelectedValue != null ? Convert.ToDecimal(cmbListaPrecios.SelectedValue) : 1.00m;
                    txtProducto.Text = modal._Prod.Nombre;
                    txtDescripcion.Text = modal._Prod.Descripcion;
                    txtPrecioCosto.Text = modal._Prod.PrecioCosto.ToString("N2");
                    txtPrecioVenta1.Text = modal._Prod.PrecioCosto.ToString("N2");
                    txtUtilidad.Text = modal._Prod.Utilidad.ToString();
                    txtPorcenX10.Text = modal._Prod.PorcentajeX10.ToString();
                    txtPorcenX20.Text = modal._Prod.PorcentajeX20.ToString();
                    txtPorcenX25.Text = modal._Prod.PorcentajeX25.ToString();
                    txtPorcenX50.Text = modal._Prod.PorcentajeX50.ToString();
                    txtPorcenX100.Text = modal._Prod.PorcentajeX100.ToString();
                    txtPorcenXBulto.Text = modal._Prod.PorcentajeXBulto.ToString();
                    txtPrecioUni.Text = modal._Prod.PrecioXUnidad.ToString("N2");
                    txtPrecioX10.Text = modal._Prod.PrecioX10.ToString("N2");
                    txtPrecioX20.Text = modal._Prod.PrecioX20.ToString("N2");
                    txtPrecioX25.Text = modal._Prod.PrecioX25.ToString("N2");
                    txtPrecioX50.Text = modal._Prod.PrecioX50.ToString("N2");
                    txtPrecioX100.Text = modal._Prod.PrecioX100.ToString("N2");
                    txtPrecioXBulto.Text = modal._Prod.PrecioXBulto.ToString("N2");
                    txtIva.Text = modal._Prod.IdIva.ToString();
                    txtDeposito.Text = modal._Prod.Deposito.ToString();
                    txtStock.Text = modal._Prod.Stock.ToString();

                    Calcular = false;

                    cmbListaCantidad.SelectedIndex = 0;

                    //SeleccionarPresentacion();

                    txtPrecioVenta1.Focus();
                }
                else
                {
                    txtCodigo.Select();
                }
            }
        }

        private void txtCant_KeyPress_1(object sender, KeyPressEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.Columns[e.ColumnIndex].Name == "BtnEliminar")
            {
                int index = e.RowIndex;
                if (index >= 0)
                {
                    dataGridView1.Rows.RemoveAt(index);
                    lblTotalLineas.Text = dataGridView1.Rows.Count.ToString();
                    CalcularTotal();
                    CalcularTotalesUnidades();
                    txtCodigo.Focus();
                }
            }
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



                    }
                    else
                    {

                    }
                }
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

        private bool descuentoYaAplicado = false;

        private void label17_Click_1(object sender, EventArgs e)
        {

        }
        decimal PrecioOriginal = 0;
        private void txtDescuento_TextChanged(object sender, EventArgs e)
        {
            descuentoYaAplicado = false;
            trmDescuento.Stop();
            trmDescuento.Start();

        }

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

                    }
                    else
                    {

                    }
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

        private void txtDescGen_Leave(object sender, EventArgs e)
        {
            if (txtDescGen.Text == "")
            {
                txtDescGen.Text = "0,00";
            }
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
                decimal cantidad = Convert.ToDecimal(dataGridView1.Rows[e.RowIndex].Cells["Cantidad"].Value);
                decimal precio = Convert.ToDecimal(dataGridView1.Rows[e.RowIndex].Cells["Precio"].Value);
                decimal descuento = Convert.ToDecimal(dataGridView1.Rows[e.RowIndex].Cells["Descuento"].Value);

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

        private void trmDescuento_Tick(object sender, EventArgs e)
        {
            trmDescuento.Stop();
            AplicarDescuentoFinal();
        }

        private void guna2HtmlLabel1_Click(object sender, EventArgs e)
        {

        }
    }
}
