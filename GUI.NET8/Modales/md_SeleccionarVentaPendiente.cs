using BLL.Negocio;
using BLL.NET8.Compras;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VACC.Modales
{
    public partial class md_SeleccionarVentaPendiente : Form
    {
        BLL_Recibo bllRecibo = new BLL_Recibo();

        public List<AplicacionPagoDTO> Seleccion { get; private set; }
        int _clienteID;
        decimal importePago;

        public md_SeleccionarVentaPendiente(int clienteID, decimal importe)
        {
            InitializeComponent();
            _clienteID = clienteID;
            this.importePago = importe;
            txtImportePago.Text = importe.ToString();
        }

        private void md_SeleccionarVentaPendiente_Load(object sender, EventArgs e)
        {
            GetVentas(_clienteID);


            dgvCC.CellContentClick += (s, e) =>
            {
                if (e.ColumnIndex == dgvCC.Columns["Seleccionar"].Index)
                {
                    dgvCC.CommitEdit(DataGridViewDataErrorContexts.Commit);
                }
            };
        }

        void GetVentas(int clienteid)
        {
            DataTable dtPendientes = bllRecibo.GetFacturasPendientes(clienteid);

            dgvCC.DataSource = null;
            dgvCC.DataSource = dtPendientes;

            // Ajustar columnas

            dgvCC.Columns["Operacion_ID"].Visible = false;
            dgvCC.Columns["Tipo"].HeaderText = "Tipo";
            dgvCC.Columns["NroComprobante"].HeaderText = "Nro";
            dgvCC.Columns["FechaRegistro"].HeaderText = "Fecha";
            dgvCC.Columns["Total"].HeaderText = "Monto";
            dgvCC.Columns["Pagado"].HeaderText = "Pagado";
            dgvCC.Columns["Pendiente"].HeaderText = "Pendiente";
            dgvCC.Columns["Estado"].HeaderText = "Estado";

            {
                DataGridViewCheckBoxColumn chk = new DataGridViewCheckBoxColumn();
                chk.Name = "Seleccionar";
                chk.HeaderText = "Pagar";
                chk.Width = 50;
                chk.ReadOnly = false; // 👈 IMPORTANTE
                chk.FalseValue = false;
                chk.TrueValue = true;
                dgvCC.Columns.Add(chk);
            }

            dgvCC.Columns["Seleccionar"].ReadOnly = false; // 👈 DOBLE SEGURO
        }

        private void btnRegistrarPago_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtImportePago.Text, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.CurrentCulture, out decimal montoPago) || montoPago <= 0)
            {
                MessageBox.Show("Ingrese un importe válido");
                return;
            }

            decimal saldoDisponible = montoPago;
            List<AplicacionPagoDTO> resultado = new List<AplicacionPagoDTO>();

            foreach (DataGridViewRow row in dgvCC.Rows)
            {
                if (row.IsNewRow) continue;

                bool seleccionado = row.Cells["Seleccionar"].Value != null &&
                                    (bool)row.Cells["Seleccionar"].Value;

                if (!seleccionado)
                    continue;

                // Pendiente: usar columna Pendiente; si viene 0 pero la factura tiene Total > Pagado, usar Total - Pagado como respaldo
                decimal pendiente = 0;
                object valPend = row.Cells["Pendiente"].Value;
                if (valPend != null && valPend != DBNull.Value && !string.IsNullOrWhiteSpace(valPend.ToString()))
                    decimal.TryParse(valPend.ToString(), System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.CurrentCulture, out pendiente);

                if (pendiente <= 0 && row.Cells["Total"].Value != null && row.Cells["Pagado"].Value != null)
                {
                    decimal total = 0, pagado = 0;
                    decimal.TryParse(row.Cells["Total"].Value.ToString(), System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.CurrentCulture, out total);
                    decimal.TryParse(row.Cells["Pagado"].Value.ToString(), System.Globalization.NumberStyles.Any,
                        System.Globalization.CultureInfo.CurrentCulture, out pagado);
                    pendiente = Math.Max(0, total - pagado);
                }

                if (pendiente <= 0)
                    continue;

                if (saldoDisponible <= 0)
                    break;

                decimal aplicado = Math.Min(pendiente, saldoDisponible);

                if (aplicado > 0)
                {
                    resultado.Add(new AplicacionPagoDTO
                    {
                        OperacionId = Convert.ToInt32(row.Cells["Operacion_ID"].Value),
                        ImporteAplicado = aplicado,
                        NroVenta = row.Cells["NroComprobante"].Value?.ToString() ?? ""
                    });
                    saldoDisponible -= aplicado;
                }
            }

            if (resultado.Count == 0)
            {
                MessageBox.Show("El importe no pudo aplicarse a ninguna venta. Verifique que haya facturas seleccionadas con Pendiente mayor a 0.");
                return;
            }

            Seleccion = resultado;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
