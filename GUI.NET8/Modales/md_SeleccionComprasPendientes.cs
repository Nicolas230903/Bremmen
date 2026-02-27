using BLL.Compras;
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
    public partial class md_SeleccionComprasPendientes : Form
    {
        BLL_Proveedores bllproveedor = new BLL_Proveedores();
        BLL_ReciboPago bllrecibopago = new BLL_ReciboPago();
        public List<AplicacionPagoDTO> Seleccion { get; private set; }
        int _proveedorid;
        decimal importePago;
        public md_SeleccionComprasPendientes(int Proveedor_ID, decimal importePago)
        {
            InitializeComponent();
            _proveedorid = Proveedor_ID;
            this.importePago = importePago;

            txtImportePago.Text = importePago.ToString();
        }


        void GetCompras(int proveedorid)
        {
            DataTable dtPendientes = bllrecibopago.GET_COMPRAS(proveedorid);

            dgvCC.DataSource = null;
            dgvCC.DataSource = dtPendientes;

            // Ajustar columnas

            dgvCC.Columns["Operacion_ID"].Visible = false;
            dgvCC.Columns["Tipo"].HeaderText = "Tipo";
            dgvCC.Columns["NroComprobante"].HeaderText = "Nro";
            dgvCC.Columns["Fecha"].HeaderText = "Fecha";
            dgvCC.Columns["Total"].HeaderText = "Monto";
            dgvCC.Columns["Pagado"].HeaderText = "Pagado";
            dgvCC.Columns["Pendiente"].HeaderText = "Pendiente";
            dgvCC.Columns["Estado"].HeaderText = "Estado";

            if (!dgvCC.Columns.Contains("Seleccionar"))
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
        private void md_SeleccionComprasPendientes_Load(object sender, EventArgs e)
        {
            GetCompras(_proveedorid);

            dgvCC.CellContentClick += (s, e) =>
            {
                if (e.ColumnIndex == dgvCC.Columns["Seleccionar"].Index)
                {
                    dgvCC.CommitEdit(DataGridViewDataErrorContexts.Commit);
                }
            };
        }

        private void btnRegistrarPago_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtImportePago.Text, out decimal montoPago) || montoPago <= 0)
            {
                MessageBox.Show("Ingrese un importe válido");
                return;
            }

            decimal saldoDisponible = montoPago;
            List<AplicacionPagoDTO> resultado = new List<AplicacionPagoDTO>();

            foreach (DataGridViewRow row in dgvCC.Rows)
            {
                bool seleccionado = row.Cells["Seleccionar"].Value != null &&
                                    (bool)row.Cells["Seleccionar"].Value;

                if (!seleccionado)
                    continue;

                decimal pendiente = Convert.ToDecimal(row.Cells["Pendiente"].Value);

                if (pendiente <= 0)
                    continue;

                decimal aplicado = Math.Min(pendiente, saldoDisponible);

                if (aplicado > 0)
                {
                    resultado.Add(new AplicacionPagoDTO
                    {
                        OperacionId = Convert.ToInt32(row.Cells["Operacion_ID"].Value),
                        ImporteAplicado = saldoDisponible
                    });

                }

        
            }

            if (resultado.Count == 0)
            {
                MessageBox.Show("El importe no pudo aplicarse a ninguna compra");
                return;
            }

     
            Seleccion = resultado;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
