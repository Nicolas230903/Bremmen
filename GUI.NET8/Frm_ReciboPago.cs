using BE.Compras;
using BE.Entidades;
using BLL.Compras;
using Markbal.Modales;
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
    public partial class Frm_ReciboPago : Form
    {
        BLL_Proveedores bllproveedor = new BLL_Proveedores();
        BLL_ReciboPago bllrecibopago = new BLL_ReciboPago();

        int proveedor_ID = 0;
        public Frm_ReciboPago()
        {
            InitializeComponent();
        }

        private void cmbClientes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbClientes.SelectedItem is DataRowView row)
            {
                txtCliente_ID.Text = row["Proveedor_ID"].ToString();
                txtDNI.Text = row["CUIT"].ToString();
                txtRazonSocial.Text = row["Nombre"].ToString();
                txtCodigoCliente.Text = row["Codigo"].ToString();

                proveedor_ID = Convert.ToInt32(row["Proveedor_ID"]);

                GetCompras(proveedor_ID);
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {

            // ⚡️ Teclas funcionales originales del presupuesto
            if (keyData == Keys.Enter)
            {

                btnAgregar.PerformClick();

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
                    GetCompras(proveedor_ID);
                    txtImporte.Clear();
                }
                return true;
            }


            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void CalcularImporteTotal()
        {
            decimal total = 0;

            foreach (DataGridViewRow row in dgvPresupuestos.Rows)
            {
                if (row.IsNewRow) continue;

                if (row.Cells["ImporteAplicado"].Value != null &&
                decimal.TryParse(row.Cells["ImporteAplicado"].Value.ToString(), out decimal importe) &&
                importe != 0)   // 👈 ahora suma o resta
                {
                    total += importe;
                }
            }

            txtImporte.Text = total.ToString("N2"); // actualiza el total automáticamente
        }

        void GetCompras(int proveedorid)
        {
            DataTable dtPendientes = bllrecibopago.GET_COMPRAS(proveedorid);

            dgvPresupuestos.DataSource = null;
            dgvPresupuestos.DataSource = dtPendientes;

            // Ajustar columnas

            dgvPresupuestos.Columns["Operacion_ID"].Visible = false;
            dgvPresupuestos.Columns["Tipo"].HeaderText = "Tipo";
            dgvPresupuestos.Columns["NroComprobante"].HeaderText = "Nro";
            dgvPresupuestos.Columns["Fecha"].HeaderText = "Fecha";
            dgvPresupuestos.Columns["Total"].HeaderText = "Monto";
            dgvPresupuestos.Columns["Pagado"].HeaderText = "Pagado";
            dgvPresupuestos.Columns["Pendiente"].HeaderText = "Pendiente";
            dgvPresupuestos.Columns["Estado"].HeaderText = "Estado";

            // 🔹 Agregar columna editable para importe aplicado
            if (!dgvPresupuestos.Columns.Contains("ImporteAplicado"))
            {
                DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
                col.Name = "ImporteAplicado";
                col.HeaderText = "Importe a pagar";
                col.ValueType = typeof(decimal);
                dgvPresupuestos.Columns.Add(col);
            }
        }

        private void Frm_ReciboPago_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true;
            this.ActiveControl = null;
            this.Shown += Frm_ReciboPago_Shown;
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

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (cmbClientes.SelectedItem == null) return;
            if (string.IsNullOrEmpty(txtImporte.Text)) return;

            ReciboPago rp = new ReciboPago
            {
                Proveedor_ID = Convert.ToInt32(txtCliente_ID.Text),
                Fecha = DateTime.Now,
                ImporteTotal = Convert.ToDecimal(txtImporte.Text),
                CodigoProveedor = "PR-" + txtCodigoCliente.Text.ToString(),
                Observaciones = "Recibo de pago desde el sistema"
            };

            // detalle → armo desde el grid
            DataTable dtDetalle = new DataTable();
            dtDetalle.Columns.Add("Operacion_ID", typeof(int));
            dtDetalle.Columns.Add("ImporteAplicado", typeof(decimal));

            foreach (DataGridViewRow row in dgvPresupuestos.Rows)
            {
                if (row.IsNewRow) continue;

                // leer el importe aplicado
                decimal importeAplicado = 0;
                if (row.Cells["ImporteAplicado"].Value != null &&
                 decimal.TryParse(row.Cells["ImporteAplicado"].Value.ToString(), out importeAplicado) &&
                 importeAplicado != 0)   // 👈 ahora aceptamos negativos
                {
                    decimal pendiente = Convert.ToDecimal(row.Cells["Pendiente"].Value);

                    // solo validás cuando es positivo que no supere el pendiente
                    if (importeAplicado > 0 && importeAplicado > pendiente)
                    {
                        MessageBox.Show($"El importe ingresado ({importeAplicado:N2}) supera el saldo pendiente ({pendiente:N2}) en el comprobante {row.Cells["NroComprobante"].Value}.",
                                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    dtDetalle.Rows.Add(
                        Convert.ToInt32(row.Cells["Operacion_ID"].Value),
                        importeAplicado
                    );
                }

            }

            if (dtDetalle.Rows.Count == 0)
            {
                MessageBox.Show("Debe ingresar al menos un importe válido en la columna 'Importe a pagar'.",
                                "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tipo = "RP";

            using (var modal = new md_formaPago(tipo, rp, dtDetalle))
            {
                if (modal.ShowDialog() == DialogResult.OK)
                {

                    MessageBox.Show($"Recibo guardado correctamente", "Éxito",
                                 MessageBoxButtons.OK, MessageBoxIcon.Information);

                    GetCompras(Convert.ToInt32(txtCliente_ID.Text));
                }
            }

        }

        private void dgvPresupuestos_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            CalcularImporteTotal();
        }

        private void Frm_ReciboPago_Shown(object sender, EventArgs e)
        {
            this.KeyPreview = true;
            this.ActiveControl = null;
            this.Shown += Frm_ReciboPago_Shown;
        }
    }
}
