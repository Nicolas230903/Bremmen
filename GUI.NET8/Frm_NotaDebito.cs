using BE;
using BE.Afip;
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

namespace Markbal
{
    public partial class Frm_NotaDebito : Form
    {
        BLL_Clientes ClienteBll = new BLL_Clientes();
        BLL_NotaDebito Ndbll = new BLL_NotaDebito();
        private string _tipo;
        DataTable dt;
        public Frm_NotaDebito(string tipo)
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
            dgvFacturas.AutoGenerateColumns = true;
            if(_tipo == "Contado")
            {
                dgvFacturas.DataSource = Ndbll.GetFacturasClientes(clienteid,"Contado");
            }
            else
            {
                dgvFacturas.DataSource = Ndbll.GetFacturasClientes(clienteid, "Credito");
            }
         

            // aseguramos edición
            dgvFacturas.EditMode = DataGridViewEditMode.EditOnEnter;
            dgvFacturas.ReadOnly = false;

            // ocultar ID
            if (dgvFacturas.Columns.Contains("Venta_ID"))
                dgvFacturas.Columns["Venta_ID"].Visible = false;

            // agregar checkbox SOLO si no existe
            if (!dgvFacturas.Columns.Contains("Seleccionar"))
            {
                DataGridViewCheckBoxColumn colCheck = new DataGridViewCheckBoxColumn();
                colCheck.Name = "Seleccionar";
                colCheck.HeaderText = "✔";
                colCheck.Width = 40;
                colCheck.ReadOnly = false;
                dgvFacturas.Columns.Insert(0, colCheck);
            }

            // bloquear todas las demás columnas salvo la de Seleccionar
            foreach (DataGridViewColumn col in dgvFacturas.Columns)
            {
                if (col.Name != "Seleccionar")
                    col.ReadOnly = true;
            }

            // suscribirse al evento
            dgvFacturas.CurrentCellDirtyStateChanged -= dgvFacturas_CurrentCellDirtyStateChanged; // evitar_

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

        private void btnGenerarND_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtImporteND.Text))
            {
                MessageBox.Show("Debe ingresar un importe");
                return;
            }

            decimal total = Convert.ToDecimal(txtImporteND.Text);

            // Base imponible (sin IVA)
            decimal baseimp = total / 1.21m;

            // IVA
            decimal iva = total - baseimp;


            NotaDebito nd = new NotaDebito
            {
                Cliente_ID = Convert.ToInt32(txtCliente_ID.Text),
                FechaND = DateTime.Now,
                Importe = Convert.ToDecimal(txtImporteND.Text),
                CodigoCliente = txtCodigoCliente.Text,
                Observaciones = "ND Ajuste/Recargo",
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


            if (!decimal.TryParse(txtImporteND.Text, out importeND) || importeND <= 0)
            {
                MessageBox.Show("Ingrese un importe válido para la NC libre");
                return;
            }

            foreach (DataGridViewRow row in dgvFacturas.Rows)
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

                            Ndbll.CofirmarND(nd,NCid,enviarPDF);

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
                        Ndbll.CofirmarND(nd,NCid,enviarPDF);
                    }
                    else
                    {
                        MessageBox.Show("Error al crear la NC");
                    }
                }
              
            }

            GetFacturasPorCliente(Convert.ToInt32(txtCliente_ID.Text));
            txtImporteND.Text = "0.00";
        }

        private void dgvFacturas_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvFacturas.IsCurrentCellDirty)
            {
                dgvFacturas.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void Frm_NotaDebito_Load_1(object sender, EventArgs e)
        {
            GetClientes();
        }
    }
}
