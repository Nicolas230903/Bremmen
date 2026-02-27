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
    public partial class FrmNotaDebito : Form, IconfirmarSalida
    {
        BLL_Clientes ClienteBll = new BLL_Clientes();
        BLL_NotaDebito Ndbll = new BLL_NotaDebito();
        private string _tipo;
        DataTable dt;
        public bool hayCambios = false;
        public FrmNotaDebito(string tipo)
        {
            InitializeComponent();
            _tipo = tipo;
        }

        void GetClientes()
        {
            dt = ClienteBll.GetClientesActivos();
            cmbClientes.DataSource = dt;
            cmbClientes.DisplayMember = "Nombre";
            cmbClientes.ValueMember = "Cliente_ID";
        }
        private void FrmNotaDebito_Load(object sender, EventArgs e)
        {
            foreach (Control c in this.Controls)
            {
                if (c is TextBox txt)
                    txt.TextChanged += (s, ev) => hayCambios = true;
            }
            GetClientes();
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

        void GetFacturasPorCliente(int clienteid)
        {
            dgvFactura.AutoGenerateColumns = true;
            if (_tipo == "Contado")
            {
                dgvFactura.DataSource = Ndbll.GetFacturasClientes(clienteid, "Contado");
            }
            else
            {
                dgvFactura.DataSource = Ndbll.GetFacturasClientes(clienteid, "Credito");
            }


            // aseguramos edición
            dgvFactura.EditMode = DataGridViewEditMode.EditOnEnter;
            dgvFactura.ReadOnly = false;

            // ocultar ID
            if (dgvFactura.Columns.Contains("Venta_ID"))
                dgvFactura.Columns["Venta_ID"].Visible = false;

            // agregar checkbox SOLO si no existe
            if (!dgvFactura.Columns.Contains("Seleccionar"))
            {
                DataGridViewCheckBoxColumn colCheck = new DataGridViewCheckBoxColumn();
                colCheck.Name = "Seleccionar";
                colCheck.HeaderText = "✔";
                colCheck.Width = 40;
                colCheck.ReadOnly = false;
                dgvFactura.Columns.Insert(0, colCheck);
            }

            // bloquear todas las demás columnas salvo la de Seleccionar
            foreach (DataGridViewColumn col in dgvFactura.Columns)
            {
                if (col.Name != "Seleccionar")
                    col.ReadOnly = true;
            }

            // suscribirse al evento
            dgvFactura.CurrentCellDirtyStateChanged -= dgvFactura_CurrentCellDirtyStateChanged; // evitar_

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

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtImportePago.Text))
            {
                MessageBox.Show("Debe ingresar un importe");
                return;
            }

            decimal total = Convert.ToDecimal(txtImportePago.Text);

            // Base imponible (sin IVA)
            decimal baseimp = total / 1.21m;

            // IVA
            decimal iva = total - baseimp;


            NotaDebito nd = new NotaDebito
            {
                Cliente_ID = Convert.ToInt32(txtClienteID.Text),
                FechaND = DateTime.Now,
                Importe = Convert.ToDecimal(txtImportePago.Text),
                CodigoCliente = txtCodigoCliente.Text,
                Observaciones = txtObservaciones.Text,
                Caja_ID = SessionManager.CajaAcutalID,
                BaseImponible = baseimp,
                MontoIva = iva,
                PuntoVenta = 1,
                TipoComprobante = 7,
                TipoND = _tipo
            };

            decimal importeND;

            DataTable dtDetalle = new DataTable();
            dtDetalle.Columns.Add("Venta_ID", typeof(int));
            dtDetalle.Columns.Add("ImporteAplicado", typeof(decimal));
            dtDetalle.Columns.Add("FacturaTipo", typeof(int));
            dtDetalle.Columns.Add("FacturaPtoVta", typeof(int));
            dtDetalle.Columns.Add("FacturaNro", typeof(long));
            dtDetalle.Columns.Add("FacturaFecha", typeof(DateTime));
            dtDetalle.Columns.Add("IvaPorcentaje", typeof(decimal));


            if (!decimal.TryParse(txtImportePago.Text, out importeND) || importeND <= 0)
            {
                MessageBox.Show("Ingrese un importe válido para la NC libre");
                return;
            }

            foreach (DataGridViewRow row in dgvFactura.Rows)
            {
                // 👇 reviso solo los tildados
                bool seleccionado = row.Cells["Seleccionar"].Value != null && (bool)row.Cells["Seleccionar"].Value;

                if (seleccionado)
                {
                    int presupuestoId = Convert.ToInt32(row.Cells["Venta_ID"].Value);
                    int tipoComp = int.TryParse(row.Cells["TipoComprobante"].Value?.ToString(), out int tc) ? tc : 0;
                    int ptoVta = int.TryParse(row.Cells["PuntoVenta"].Value?.ToString(), out int pv) ? pv : 0;
                    long nro = long.TryParse(row.Cells["NroComprobante"].Value?.ToString(), out long nco) ? nco : 0;
                    DateTime fecha = DateTime.TryParse(row.Cells["FechaRegistro"].Value?.ToString(), out DateTime f) ? f : DateTime.Now;

                    dtDetalle.Rows.Add(
                        presupuestoId,
                        importeND,
                        tipoComp,
                        ptoVta,
                        nro,
                        fecha,
                        21.00
                    );
                }
            }

            if (dtDetalle.Rows.Count == 0)
            {
                MessageBox.Show("Debe seleccionar al menos una factura para asociar a la ND");
                return;
            }

            string tipo = "ND";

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
                // Guardar presupuesto en la base de datos
                using (var modal = new md_formaPago(tipo, nd, dtDetalle))
                {
                    if (modal.ShowDialog() == DialogResult.OK)
                    {

                        //Limpiar();


                    }
                }
            }
            else
            {

                BLL_AfipConfig bllafip = new BLL_AfipConfig();
                var configafip = bllafip.GetDatos();

                md_formaPago envio = new md_formaPago("ND", nd, dtDetalle);

                int NCid = Ndbll.InsertNotaDebito(nd, dtDetalle);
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

                            Ndbll.CofirmarND(nd, NCid, enviarPDF);

                            FacturaTicketBLL TicketBLL = new FacturaTicketBLL();

                            FacturaTicket factura = TicketBLL.ObtenerND(NCid);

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
                        Ndbll.CofirmarND(nd, NCid, enviarPDF);
                    }
                    else
                    {
                        MessageBox.Show("Error al crear la NC");
                    }
                }

            }

            GetFacturasPorCliente(Convert.ToInt32(txtClienteID.Text));
            txtImportePago.Text = "0.00";
            txtObservaciones.Clear();
        }

        private void dgvFactura_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvFactura.IsCurrentCellDirty)
            {
                dgvFactura.CommitEdit(DataGridViewDataErrorContexts.Commit);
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
