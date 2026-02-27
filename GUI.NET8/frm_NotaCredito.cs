using BE.Afip;
using BE;
using BE.Entidades;
using BLL.AFIP;
using BLL.Negocio;
using DocumentFormat.OpenXml.Spreadsheet;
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
using Microsoft.Extensions.Logging;

namespace Markbal
{
    public partial class frm_NotaCredito : Form
    {
        BLL_Clientes ClienteBll = new BLL_Clientes();
        BLL_NotasCredito NcBLL = new BLL_NotasCredito();

        private string _tipo;
        public frm_NotaCredito(string tipo)
        {
            InitializeComponent();
            rdbDevolucionProductos.Checked = true;
            _tipo = tipo;
        }
        DataTable dt;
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
                txtCliente_ID.Text = clienteId.ToString();
                txtRazonSocial.Text = row["RazonSocial"].ToString();
                txtDNI.Text = row["CUIT"].ToString();
                txtCodigoCliente.Text = row["Codigo"].ToString();

                GetFacturasPorCliente(clienteId);
            }
        }

        void GetFacturasPorCliente(int clienteid)
        {
            if(_tipo == "Contado")
            {
                dgvFacturas.DataSource = NcBLL.GetFacturasPorCliente(clienteid, "Contado");

                dgvFacturas.Columns[0].Visible = false;
            }
            else
            {
                dgvFacturas.DataSource = NcBLL.GetFacturasPorCliente(clienteid, "Credito");

                dgvFacturas.Columns[0].Visible = false;
            }
          

        }


        private void dgvFacturas_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string tipo = dgvFacturas.Rows[e.RowIndex].Cells["Tipo"].Value.ToString();

                if (tipo == "Factura")
                {
                    txtTipo.Text = tipo;
                    int ventaid = Convert.ToInt32(dgvFacturas.Rows[e.RowIndex].Cells["Operacion_ID"].Value);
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
                    txtImporteNC.Text = dgvFacturas.Rows[e.RowIndex].Cells["Pendiente"].Value.ToString();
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

                if (dgvFacturas.SelectedRows.Count == 0)
                    return;

                DataGridViewRow factura = dgvFacturas.SelectedRows[0];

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

                txtImporteNC.Text = total.ToString("N2");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al calcular NC: " + ex.Message);
            }
        }



        private void btnGenerarNC_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtImporteNC.Text)){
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

            decimal importeNC = 0;

            if(txtTipo.Text == "Factura")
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
                            decimal iva = Convert.ToDecimal(row.Cells["IvaProducto"].Value);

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
                                deposito
                            );
                        }
                    }

                }
                else if (rdbImporteLibre.Checked)
                {
                    if (!decimal.TryParse(txtImporteNC.Text, out importeNC) || importeNC <= 0)
                    {
                        MessageBox.Show("Ingrese un importe válido para la NC libre");
                        return;
                    }
                    foreach (DataGridViewRow row in dgvDetalleNC.Rows)
                    {
                        if (row.IsNewRow) continue;


                        int presupuestoId = Convert.ToInt32(row.Cells["Venta_ID"].Value);
                        int tipoComp = int.TryParse(row.Cells["TipoComprobante"].Value?.ToString(), out int tc) ? tc : 0;
                        int ptoVta = int.TryParse(row.Cells["PuntoVenta"].Value?.ToString(), out int pv) ? pv : 0;
                        long nro = long.TryParse(row.Cells["NroComprobante"].Value?.ToString(), out long nco) ? nco : 0;
                        DateTime fecha = DateTime.TryParse(row.Cells["FechaRegistro"].Value?.ToString(), out DateTime f) ? f : DateTime.Now;
                        decimal iva = Convert.ToDecimal(row.Cells["IvaProducto"].Value);
                        int deposito = Convert.ToInt32(row.Cells["Deposito_ID"].Value);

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
                            iva,
                            deposito
                        );

                    }
                }
            }
            else
            {
                if (!decimal.TryParse(txtImporteNC.Text, out importeNC) || importeNC <= 0)
                {
                    MessageBox.Show("Ingrese un importe válido para la NC libre");
                    return;
                }

                if (dgvFacturas.SelectedRows.Count > 0)
                {
                    DataGridViewRow row = dgvFacturas.SelectedRows[0]; // solo la primera seleccionada

                    int ndid = Convert.ToInt32(row.Cells["Operacion_ID"].Value);
                    int tipoComp = int.TryParse(row.Cells["TipoComprobante"].Value?.ToString(), out int tc) ? tc : 0;
                    int ptoVta = int.TryParse(row.Cells["PuntoVenta"].Value?.ToString(), out int pv) ? pv : 0;
                    long nro = long.TryParse(row.Cells["NroComprobante"].Value?.ToString(), out long nco) ? nco : 0;
                    DateTime fecha = DateTime.TryParse(row.Cells["FechaRegistro"].Value?.ToString(), out DateTime f) ? f : DateTime.Now;
                    decimal iva = Convert.ToDecimal(row.Cells["IvaProducto"].Value);
                    int deposito = Convert.ToInt32(row.Cells["Deposito_ID"].Value);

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
                        iva,
                        deposito
                    );
                }
                else
                {
                    MessageBox.Show("Debe seleccionar una factura para generar la ND");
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

            NotaCredito nc = new NotaCredito
            {
                Cliente_ID = Convert.ToInt32(txtCliente_ID.Text),
                FechaNC = DateTime.Now,
                Importe = total,
                CodigoCliente = txtCliente_ID.Text,
                Observaciones = "NC parcial/total",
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
                if(configafip != null && configafip.EnviaAfip)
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
                            NcBLL.ConfirmarNC(nc,NCid, nc.Deposito, enviarPDF);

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
                    if(NCid > 0)
                    {
                        // Preguntar si desea enviar el PDF automáticamente
                        DialogResult resultado = MessageBox.Show(
                            "¿Desea enviar el PDF por WhatsApp automáticamente?",
                            "Envío de PDF",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question
                        );

                        bool enviarPDF = resultado == DialogResult.Yes;
                        NcBLL.ConfirmarNC(nc,NCid, nc.Deposito,enviarPDF);
                    }
                    else
                    {
                        MessageBox.Show("Error al crear la NC");
                    }
                }
             
            }

            dgvDetalleNC.DataSource = null;
            dgvDetalleNC.Columns.Clear();
            dgvFacturas.DataSource = null;
            txtImporteNC.Text = "0.00";
            txtDeposito.Clear();
            txtidIva.Clear();


            GetFacturasPorCliente(Convert.ToInt32(txtCliente_ID.Text));

        }

        private void rdbImporteLibre_CheckedChanged(object sender, EventArgs e)
        {
            txtImporteNC.Enabled = true;
        }

        private void rdbDevolucionProductos_CheckedChanged(object sender, EventArgs e)
        {
            txtImporteNC.Enabled = false;
        }

        private void dgvFacturas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void frm_NotaCredito_Load_1(object sender, EventArgs e)
        {
            GetClientes();


        }

        private void actionsPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dgvDetalleNC_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnRevertirNC_Click(object sender, EventArgs e)
        {
            if (dgvFacturas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una Nota de Crédito para revertir.");
                return;
            }

            DataGridViewRow row = dgvFacturas.SelectedRows[0];

            string tipo = row.Cells["Tipo"].Value.ToString();

            if (tipo != "NC")
            {
                MessageBox.Show("Debe seleccionar una Nota de Crédito parcial.");
                return;
            }

            int ncId = Convert.ToInt32(row.Cells["Operacion_ID"].Value);

            RevertirNC(ncId);
        }

        private void RevertirNC(int ncId)
        {
            // 1) Traemos la NC
            NotaCredito nc = NcBLL.GETNCXID(ncId);

            if (nc == null)
            {
                MessageBox.Show("No se encontró la Nota de Crédito.");
                return;
            }

            // 2) Crear ND inversa
            NotaDebito nd = new NotaDebito
            {
                Cliente_ID = nc.Cliente_ID,
                FechaND = DateTime.Now,
                Importe = nc.Importe,
                BaseImponible = nc.BaseImpinble,
                MontoIva = nc.MontoIva,
                Observaciones = "Reversa automática de NC " + ncId,
                PuntoVenta = nc.PuntoVenta,
                TipoComprobante = nc.TipoComprobante,
                Caja_ID = SessionManager.CajaAcutalID
            };

            // 3) Detalle original
            DataTable detalleNC = NcBLL.GETDetalleNC(ncId);

            DataTable dtDetalle = new DataTable();
            dtDetalle.Columns.Add("Venta_ID", typeof(int));
            dtDetalle.Columns.Add("ImporteAplicado", typeof(decimal));
            dtDetalle.Columns.Add("FacturaTipo", typeof(int));
            dtDetalle.Columns.Add("FacturaPtoVta", typeof(int));
            dtDetalle.Columns.Add("FacturaNro", typeof(long));
            dtDetalle.Columns.Add("FacturaFecha", typeof(DateTime));
            dtDetalle.Columns.Add("IvaPorcentaje", typeof(decimal));

            int operacionID = nc.NotaCredito_ID;
            int tipocomp = nc.TipoComprobante;
            int ptovta = nc.PuntoVenta;
            long nro = long.TryParse(nc.NroNC, out long nco) ? nco : 0;
            DateTime fecha = nc.FechaNC;


            dtDetalle.Rows.Add(
                operacionID,
                nc.Importe,
                tipocomp,
                ptovta,
                nro,
                fecha,
                21.00
            );

            
            if (_tipo == "Contado")
            {
                using(var modal = new md_formaPago("ND", nd, dtDetalle))
                {
                    if(modal.ShowDialog() == DialogResult.OK)
                    {

                        GetFacturasPorCliente(Convert.ToInt32(txtCliente_ID.Text));
                        txtImporteNC.Text = "0.00";
                    }
                }
            }
            else
            {
                md_formaPago envio = new md_formaPago("ND", nd, dtDetalle);

                BLL_NotaDebito NdBll = new BLL_NotaDebito();

                int NDid = NdBll.InsertNotaDebito(nd, dtDetalle);

                if(NDid > 0)
                {
                    var result = envio.FacturaAfipA(NDid);

                    if(result == "Valido")
                    {
                        NdBll.CofirmarND(nd,NDid);

                        FacturaTicketBLL TicketBLL = new FacturaTicketBLL();

                        FacturaTicket factura = TicketBLL.ObtenerND(NDid);

                        FacturaTicketPrinter printer = new FacturaTicketPrinter(factura);

                        printer.Imprimir();

                        GetFacturasPorCliente(Convert.ToInt32(txtCliente_ID.Text));

                        txtImporteNC.Text = "0.00";
                    }
                }
                else
                {
                    MessageBox.Show("Error en AFIP, la venta quedó en estado PENDIENTE.",
                                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

            }

            MessageBox.Show("La Nota de Crédito fue revertida correctamente.\nYa puede generar la NC total.");
        }

    }
}
