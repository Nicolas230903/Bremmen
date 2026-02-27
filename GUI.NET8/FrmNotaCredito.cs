using BE.Afip;
using BE.Entidades;
using BLL.AFIP;
using BLL.Negocio;
using Markbal.Modales;
using Markbal.Utilidades;
using Service;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VACC
{
    public partial class FrmNotaCredito : Form, IconfirmarSalida
    {
        BLL_Clientes ClienteBll = new BLL_Clientes();
        BLL_NotasCredito NcBLL = new BLL_NotasCredito();

        public string _tipo;
        public FrmNotaCredito(string tipo)
        {
            InitializeComponent();
            rdbDevolucionProductos.Checked = true;
            _tipo = tipo;
        }

        DataTable dt;
        public bool hayCambios = false;

        private void FrmNotaCredito_Load(object sender, EventArgs e)
        {
            foreach (Control c in this.Controls)
            {
                if (c is TextBox txt)
                    txt.TextChanged += (s, ev) => hayCambios = true;
            }

            GetClientes();
        }

        private void panelHeader_Paint(object sender, PaintEventArgs e)
        {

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

        void GetClientes()
        {
            dt = ClienteBll.GetClientesActivos();
            cmbClientes.DataSource = dt;
            cmbClientes.DisplayMember = "Nombre";
            cmbClientes.ValueMember = "Cliente_ID";
        }

        private void cmbClientes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbClientes.SelectedItem is DataRowView row)
            {
                int clienteId = Convert.ToInt32(row["Cliente_ID"]);
                txtClienteID.Text = clienteId.ToString();
                txtRazonSocial.Text = row["RazonSocial"].ToString();
                txtDNI.Text = row["CUIT"].ToString();
                txtCodigoCliente.Text = row["Codigo"].ToString();

                GetFacturasPorCliente(clienteId);
            }
        }

        public void GetFacturasPorCliente(int clienteId)
        {
            if (_tipo == "Contado")
            {
                dgvFactura.DataSource = NcBLL.GetFacturasPorCliente(clienteId, "Contado");

                dgvFactura.Columns[0].Visible = true;
            }
            else
            {
                dgvFactura.DataSource = NcBLL.GetFacturasPorCliente(clienteId, "Credito");

                dgvFactura.Columns[0].Visible = false;
            }
        }

        private void dgvFactura_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string tipo = dgvFactura.Rows[e.RowIndex].Cells["Tipo"].Value.ToString();

                if (tipo == "Factura")
                {
                    txtTipo.Text = tipo;
                    int ventaid = Convert.ToInt32(dgvFactura.Rows[e.RowIndex].Cells["Operacion_ID"].Value);
                    DataTable detalleFactura = NcBLL.GetDetalleFactura(ventaid);


                    dgvDetalleNC.DataSource = null;
                    dgvDetalleNC.DataSource = detalleFactura;

                    dgvDetalleNC.Columns[0].Visible = false;
                    dgvDetalleNC.Columns[1].Visible = false;
                    dgvDetalleNC.Columns[6].Visible = false;
                    dgvDetalleNC.Columns[7].Visible = false;
                    dgvDetalleNC.Columns[8].Visible = false;
                    dgvDetalleNC.Columns[9].Visible = false;
                    //dgvDetalleNC.Columns[10].Visible = false;
                    //dgvDetalleNC.Columns[11].Visible = false;

                    // 👇 Tomo IVA y Depósito del primer registro
                    if (detalleFactura.Rows.Count > 0)
                    {
                        txtidIva.Text = detalleFactura.Rows[0]["IvaProducto"].ToString();
                        txtDeposito.Text = detalleFactura.Rows[0]["Deposito_ID"].ToString();
                    }

                    // 🔹 Si ya existe la columna manual → eliminarla
                    if (dgvDetalleNC.Columns.Contains("CantidadDevuelta"))
                    {
                        dgvDetalleNC.Columns.Remove("CantidadDevuelta");
                    }

                    // 🔹 Volver a crearla
                    DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
                    col.Name = "CantidadDevuelta";
                    col.HeaderText = "Cant. a devolver";
                    dgvDetalleNC.Columns.Add(col);
                }
                else
                {
                    txtTipo.Text = tipo;
                    rdbImporteLibre.Checked = true;
                    txtImportePago.Text = dgvFactura.Rows[e.RowIndex].Cells["Pendiente"].Value.ToString();
                }

            }
        }

        private void dgvDetalleNC_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvDetalleNC.Columns[e.ColumnIndex].Name == "CantidadDevuelta")
            {
                CalcularTotalNC();
            }
        }

        private void CalcularTotalNC()
        {
            try
            {
                decimal total = 0;

                if (dgvFactura.SelectedRows.Count == 0)
                    return;

                DataGridViewRow factura = dgvFactura.SelectedRows[0];

                decimal totalFactura = Convert.ToDecimal(factura.Cells["Total"].Value);
                decimal totalNcAplicado = Convert.ToDecimal(factura.Cells["TotalNcAplicadas"].Value);


                decimal maxPermitido = totalFactura - totalNcAplicado;



                foreach (DataGridViewRow row in dgvDetalleNC.Rows)
                {
                    if (row.IsNewRow) continue;

                    var celCant = row.Cells["CantidadDevuelta"]?.Value;
                    var celPrecio = row.Cells["PrecioUnitario"]?.Value;

                    if (celCant == null || celPrecio == null)
                        continue;

                    if (!decimal.TryParse(celCant.ToString(), out decimal cantDev) || cantDev <= 0)
                        continue;

                    if (!decimal.TryParse(celPrecio.ToString(), out decimal precio) || precio <= 0)
                        continue;

                    decimal importeFila = cantDev * precio;


                    if (importeFila > maxPermitido)
                    {
                        MessageBox.Show(
                            $"El importe ({importeFila:N2}) supera lo permitido ({maxPermitido:N2}).\n" +
                            $"Se ajustará la cantidad automáticamente.",
                            "Advertencia",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );


                        cantDev = maxPermitido / precio;
                        row.Cells["CantidadDevuelta"].Value = cantDev;


                        importeFila = cantDev * precio;
                    }

                    total += importeFila;


                    maxPermitido -= importeFila;

                    if (maxPermitido <= 0)
                        break;
                }

                txtImportePago.Text = total.ToString("N2");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al calcular NC: " + ex.Message);
            }
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtImportePago.Text))
            {
                MessageBox.Show("Porfavor indique importe de la NC");
                return;
            }

            decimal total = 0;
            decimal montoIva = 0;
            decimal baseImponible = 0;


            DataTable dtDetalle = new DataTable();
            dtDetalle.Columns.Add("Venta_ID", typeof(int));
            dtDetalle.Columns.Add("NotaDebito_ID", typeof(int));
            dtDetalle.Columns.Add("ImporteAplicado", typeof(decimal));
            dtDetalle.Columns.Add("FacturaTipo", typeof(int));
            dtDetalle.Columns.Add("FacturaPtoVta", typeof(int));
            dtDetalle.Columns.Add("FacturaNro", typeof(long));
            dtDetalle.Columns.Add("FacturaFecha", typeof(DateTime));
            dtDetalle.Columns.Add("Producto_ID", typeof(int));
            dtDetalle.Columns.Add("Cantidad", typeof(decimal));
            dtDetalle.Columns.Add("IvaPorcentaje", typeof(decimal));
            dtDetalle.Columns.Add("Deposito_ID", typeof(int));
            dtDetalle.Columns.Add("Descripcion", typeof(string));

            decimal importeNC = 0;

            if (txtTipo.Text == "Factura")
            {
                if (rdbDevolucionProductos.Checked)
                {
                    foreach (DataGridViewRow row in dgvDetalleNC.Rows)
                    {
                        if (row.IsNewRow) continue;

                        var celdaDev = row.Cells["CantidadDevuelta"]?.Value;
                        var celdaPrecio = row.Cells["PrecioUnitario"]?.Value;

                        if (celdaDev != null && decimal.TryParse(celdaDev.ToString(), out decimal cantDev) && cantDev > 0
                            && celdaPrecio != null && decimal.TryParse(celdaPrecio.ToString(), out decimal precio))
                        {
                            decimal subtotal = cantDev * precio;

                            int presupuestoId = Convert.ToInt32(row.Cells["Venta_ID"].Value);
                            int tipoComp = int.TryParse(row.Cells["TipoComprobante"].Value?.ToString(), out int tc) ? tc : 0;
                            int ptoVta = int.TryParse(row.Cells["PuntoVenta"].Value?.ToString(), out int pv) ? pv : 0;
                            long nro = long.TryParse(row.Cells["NroComprobante"].Value?.ToString(), out long nco) ? nco : 0;
                            DateTime fecha = DateTime.TryParse(row.Cells["FechaRegistro"].Value?.ToString(), out DateTime f) ? f : DateTime.Now;
                            int productoId = Convert.ToInt32(row.Cells["Producto_ID"].Value);
                            decimal iva = decimal.TryParse(row.Cells["IvaProducto"].Value?.ToString(), out decimal iv) ? iv : 0m;
                            string descripcion = row.Cells["ProductoNombre"].Value?.ToString();

                            int deposito = Convert.ToInt32(row.Cells["Deposito_ID"].Value);

                            dtDetalle.Rows.Add(
                                presupuestoId,
                                0,
                                subtotal,
                                tipoComp,
                                ptoVta,
                                nro,
                                fecha,
                                productoId,
                                cantDev,
                                iva,
                                deposito,
                                descripcion
                            );
                        }
                    }

                    foreach (DataRow row in dtDetalle.Rows)
                    {
                        decimal subtotal = Convert.ToDecimal(row["ImporteAplicado"]);
                        decimal iva = Convert.ToDecimal(row["IvaPorcentaje"]);

                        decimal neto = subtotal / (1 + iva / 100);
                        decimal ivaCalc = subtotal - neto;

                        baseImponible += neto;
                        montoIva += ivaCalc;
                        total += subtotal;

                        // Si querés guardar explícitamente en el DataTable:
                        row["ImporteAplicado"] = subtotal;
                        row["IvaPorcentaje"] = iva;
                    }

                }
                else if (rdbImporteLibre.Checked)
                {
                    if (!decimal.TryParse(txtImportePago.Text, out importeNC) || importeNC <= 0)
                    {
                        MessageBox.Show("Ingrese un importe válido para la NC libre");
                        return;
                    }


                    DataGridViewRow row = dgvFactura.SelectedRows[0];


                    int presupuestoId = Convert.ToInt32(row.Cells["Operacion_ID"].Value);
                    int tipoComp = int.TryParse(row.Cells["TipoComprobante"].Value?.ToString(), out int tc) ? tc : 0;
                    int ptoVta = int.TryParse(row.Cells["PuntoVenta"].Value?.ToString(), out int pv) ? pv : 0;
                    long nro = long.TryParse(row.Cells["NroComprobante"].Value?.ToString(), out long nco) ? nco : 0;
                    DateTime fecha = DateTime.TryParse(row.Cells["FechaRegistro"].Value?.ToString(), out DateTime f) ? f : DateTime.Now;


                    string descripcion = txtDescripcion.Text;

                    dtDetalle.Rows.Add(
                        presupuestoId,
                        0,
                        importeNC,
                        tipoComp,
                        ptoVta,
                        nro,
                        fecha,
                        20,
                        1.00,
                        0,
                        1,
                        descripcion
                    );

                    decimal subtotal = Convert.ToDecimal(txtImportePago.Text);
                    decimal ivas = 21;

                    decimal neto = subtotal / (1 + ivas / 100);
                    decimal ivaCalc = subtotal - neto;

                    baseImponible += neto;
                    montoIva += ivaCalc;
                    total += subtotal;
                }
            }
            else
            {
                if (!decimal.TryParse(txtImportePago.Text, out importeNC) || importeNC <= 0)
                {
                    MessageBox.Show("Ingrese un importe válido para la NC libre");
                    return;
                }

                DataGridViewRow row = dgvFactura.SelectedRows[0]; // solo la primera seleccionada

                int ndid = Convert.ToInt32(row.Cells["Operacion_ID"].Value);
                int tipoComp = int.TryParse(row.Cells["TipoComprobante"].Value?.ToString(), out int tc) ? tc : 0;
                int ptoVta = int.TryParse(row.Cells["PuntoVenta"].Value?.ToString(), out int pv) ? pv : 0;
                long nro = long.TryParse(row.Cells["NroComprobante"].Value?.ToString(), out long nco) ? nco : 0;
                DateTime fecha = DateTime.TryParse(row.Cells["FechaRegistro"].Value?.ToString(), out DateTime f) ? f : DateTime.Now;


                string desc = txtDescripcion.Text;

                dtDetalle.Rows.Add(
                    0,
                    ndid,
                    importeNC,
                    tipoComp,
                    ptoVta,
                    nro,
                    fecha,
                    20,
                    1.00,
                    0,
                    1,
                    desc
                );


                decimal subtotal = Convert.ToDecimal(txtImportePago.Text);
                decimal ivas = 21;

                decimal neto = subtotal / (1 + ivas / 100);
                decimal ivaCalc = subtotal - neto;

                baseImponible += neto;
                montoIva += ivaCalc;
                total += subtotal;

            }

            NotaCredito nc = new NotaCredito
            {
                Cliente_ID = Convert.ToInt32(txtClienteID.Text),
                FechaNC = DateTime.Now,
                Importe = total,
                CodigoCliente = txtClienteID.Text,
                Observaciones = txtObservaciones.Text,
                Caja_ID = SessionManager.CajaAcutalID,
                PuntoVenta = 1,
                TipoComprobante = 8,
                MontoIva = montoIva,
                BaseImpinble = baseImponible,
                TipoNC = _tipo
            };

            string tipo = "NC";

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

                using (var modal = new md_formaPago(tipo, nc, dtDetalle))
                {
                    if (modal.ShowDialog() == DialogResult.OK)
                    {

                    }
                }
            }
            else
            {
                BLL_AfipConfig bllafip = new BLL_AfipConfig();
                var configafip = bllafip.GetDatos();


                md_formaPago envio = new md_formaPago("NC", nc, dtDetalle);

                int NCid = NcBLL.InsertNotaCredito(nc, dtDetalle);
                if (configafip != null && configafip.EnviaAfip)
                {
                    if (NCid > 0)
                    {
                        var result = envio.FacturaAfipA(NCid);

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
                            NcBLL.ConfirmarNC(nc, NCid, nc.Deposito, enviarPDF);

                            FacturaTicketBLL TicketBLL = new FacturaTicketBLL();

                            FacturaTicket factura = TicketBLL.ObtenerNC(NCid);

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
                        MessageBox.Show("✅ La venta fue guardada localmente. " +
                                     "Será sincronizada con AFIP cuando vuelva la conexión al servidor central.",
                                     "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    if (NCid > 0)
                    {
                        // Preguntar si desea enviar el PDF automáticamente
                        DialogResult resultado = MessageBox.Show(
                            "¿Desea enviar el PDF por WhatsApp automáticamente?",
                            "Envío de PDF",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question
                        );

                        bool enviarPDF = resultado == DialogResult.Yes;
                        NcBLL.ConfirmarNC(nc, NCid, nc.Deposito, enviarPDF);
                    }
                    else
                    {
                        MessageBox.Show("Error al crear la NC");
                    }
                }

            }

            dgvDetalleNC.DataSource = null;
            dgvDetalleNC.Columns.Clear();
            dgvFactura.DataSource = null;
            txtImportePago.Text = "0.00";
            txtDeposito.Clear();
            txtidIva.Clear();
            txtDescripcion.Clear();
            txtObservaciones.Clear();

            GetFacturasPorCliente(Convert.ToInt32(txtClienteID.Text));

        }

        private void rdbImporteLibre_CheckedChanged(object sender, EventArgs e)
        {
            txtImportePago.ReadOnly = false;
            txtDescripcion.Visible = true;
        }

        private void rdbDevolucionProductos_CheckedChanged(object sender, EventArgs e)
        {
            txtImportePago.ReadOnly = true;
            txtDescripcion.Visible = false;
        }

        private void dgvDetalleNC_CellEndEdit_1(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvDetalleNC.Columns[e.ColumnIndex].Name == "CantidadDevuelta")
            {
                CalcularTotalNC();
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

        private void txtImportePago_Leave(object sender, EventArgs e)
        {

        }

        private void txtImportePago_TextChanged(object sender, EventArgs e)
        {
            int cursorPos = txtImportePago.SelectionStart;

            string texto = txtImportePago.Text.Replace(".", ",");

            if (txtImportePago.Text != texto)
            {
                txtImportePago.Text = texto;
                txtImportePago.SelectionStart = cursorPos;
            }

        }
    }
}
