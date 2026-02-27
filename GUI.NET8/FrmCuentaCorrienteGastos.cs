using BLL.NET8.Contabilidad;
using BLL.NET8.Negocio;
using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Windows.Forms;

namespace VACC
{
    public partial class FrmCuentaCorrienteGastos : Form
    {
        BLL_CuentaCorrienteGastos bllgastos = new BLL_CuentaCorrienteGastos();
        bool cargando = true;

        public FrmCuentaCorrienteGastos()
        {
            InitializeComponent();
            CargarGastos();
            CargarPeriodos();
        }
        #region Confifuracion
        private void FiltrarPorFechas()
        {
            lblCCVacio.Text = "";

            // 🔴 Si todavía no hay cliente, salir sin mostrar nada
            if (!int.TryParse(txtClienteID.Text, out int cliente_id))
                return;

            bool desdeUltimoSaldoCero = chkUltimo.Checked;
            DataTable dt = bllgastos.GetMovimientos(cliente_id, desdeUltimoSaldoCero);

            DateTime fechaInicio = dtpDesde.Value.Date;
            DateTime fechaFin = dtpHasta.Value.Date;

            DataTable dtFiltrado = dt.Clone();

            foreach (DataRow row in dt.Rows)
            {
                DateTime fechaRegistro = Convert.ToDateTime(row["FechaRegistro"]).Date;

                if (fechaRegistro >= fechaInicio && fechaRegistro <= fechaFin)
                    dtFiltrado.ImportRow(row);
            }

            dgvCC.DataSource = null;
            dgvCC.DataSource = dtFiltrado;

            Calcular(dtFiltrado);

            if (dtFiltrado.Rows.Count == 0)
            {
                lblCCVacio.Text = "El cliente no tiene movimientos en este período.";
                lblCCVacio.ForeColor = Color.Gray;
            }
        }
        void CargarPeriodos()
        {
            cmbFiltro.Items.Clear();
            cmbFiltro.Items.Add("Hoy");
            cmbFiltro.Items.Add("Esta semana");
            cmbFiltro.Items.Add("Este mes");
            cmbFiltro.Items.Add("Otro");

            cmbFiltro.SelectedIndex = 2;
        }
        #endregion

        DataTable dt = null;
        void CargarGastos()
        {
            dt = bllgastos.GetGastos();

            cmbRevendedores.DataSource = dt;
            cmbRevendedores.DisplayMember = "Nombre";
            cmbRevendedores.ValueMember = "Gasto_ID";

        }

        void CargarDatos(int gastoid, bool ultimocero)
        {
            dt = bllgastos.GetMovimientos(gastoid, ultimocero);

            dgvCC.DataSource = dt;
            dgvCC.Columns[0].Visible = false;
            Calcular(dt);
        }
        void Calcular(DataTable dt)
        {
            decimal totalDebe = 0;
            decimal totalHaber = 0;

            foreach (DataRow row in dt.Rows)
            {
                if (decimal.TryParse(row["Debe"]?.ToString(), out decimal rowDebe))
                {
                    totalDebe += rowDebe;
                }
                if (decimal.TryParse(row["Haber"]?.ToString(), out decimal rowHaber))
                {
                    totalHaber += rowHaber;
                }
            }

            decimal diferencia = totalDebe - totalHaber;
            txtSaldoActual.Text = diferencia.ToString("N2");
        }

        private void FrmCuentaCorrienteGastos_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true;
            this.ActiveControl = null; // Ningún control con foco
            dtpFechaRecibo.Value = DateTime.Now;
            dtpDesde.Value = DateTime.Today.AddMonths(-1);
            dtpHasta.Value = DateTime.Today.AddDays(1).AddSeconds(-1);
            cmbFiltro.SelectedIndex = 2;
            chkUltimo.Checked = false;
        }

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
            foreach (Control ctrl in parent.Controls)
            {
                // 🔹 Guna2TextBox (foco + formato decimal)
                if (ctrl is Guna2TextBox gunaTxt)
                {
                    gunaTxt.Enter += TextBox_Enter;
                    gunaTxt.Leave += TextBox_Leave;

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
        private void cmbRevendedores_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbRevendedores.SelectedItem is DataRowView row)
            {
                txtClienteID.Text = row["Gasto_ID"].ToString();


                // cargar la cuenta corriente
                lblCCVacio.Text = "";
                int cliente_id;
                if (int.TryParse(txtClienteID.Text, out cliente_id))
                {
                    bool desdeUltimoSaldoCero = chkUltimo.Checked;
                    CargarDatos(cliente_id, desdeUltimoSaldoCero);

                    if (dt != null && dt.Rows.Count > 0 && dt.Columns.Contains("DiasDesdeUltimaFacturaImpaga"))
                    {
                        object valor = dt.Rows[0]["DiasDesdeUltimaFacturaImpaga"];

                        if (valor != DBNull.Value)
                        {
                            int dias = Convert.ToInt32(valor);

                            if (dias == 0)
                            {
                                lblCCVacio.Text = "No hay facturas impagas";
                                lblCCVacio.ForeColor = Color.Green;
                            }
                            else
                            {
                                lblCCVacio.Text = $"Última factura impaga: hace {dias} días";

                                if (dias > 30)
                                    lblCCVacio.ForeColor = Color.Red;
                                else if (dias > 15)
                                    lblCCVacio.ForeColor = Color.Orange;
                                else
                                    lblCCVacio.ForeColor = Color.Green;
                            }
                        }
                    }
                    else
                    {
                        lblCCVacio.Text = "No hay movimientos para mostrar";
                        lblCCVacio.ForeColor = Color.Gray;
                    }
                }
            }

        }

        private void btnRegistrarPago_Click(object sender, EventArgs e)
        {
            if (cmbRevendedores.SelectedValue == null)
                return;

            if (dtpFechaRecibo.Value.Date > DateTime.Today)
            {
                MessageBox.Show("La fecha del recibo no puede ser futura");
                return;
            }

            string TipoMov = "";
            string extencion = "";

            if (cmbTipoMovimiento.SelectedIndex == 0)
            {
                TipoMov = "D";
            }
            else if (cmbTipoMovimiento.SelectedIndex == 1)
            {
                TipoMov = "H";
            }
            else
            {
                TipoMov = "H";
                extencion = "RC-";
            }


            if (!decimal.TryParse(txtImportePago.Text, out decimal importe) || importe <= 0)
            {
                MessageBox.Show("Importe inválido");
                return;
            }

            int vendedorId = Convert.ToInt32(cmbRevendedores.SelectedValue);

            DateTime FechaPago = dtpFechaRecibo.Value.Date;

            int reciboID = bllgastos.RegistrarMovimiento(
                vendedorId,
                TipoMov,
                importe,
                extencion + txtReferencia.Text,
                FechaPago
            );

            MessageBox.Show("Pago registrado correctamente");

            txtImportePago.Clear();
            txtReferencia.Clear();

            bool ultimo = chkUltimo.Checked;
            CargarDatos(vendedorId, ultimo);
        }
        private (int MovimientoId, string TipoMovimiento, decimal Importe)? ObtenerMovimiento()
        {
            if (dgvCC.SelectedRows.Count == 0)
                return null;

            DataGridViewRow row = dgvCC.SelectedRows[0];

            int movimientoId = Convert.ToInt32(row.Cells["Movimiento_ID"].Value);

            decimal debe = row.Cells["Debe"].Value != DBNull.Value
                ? Convert.ToDecimal(row.Cells["Debe"].Value)
                : 0m;

            decimal haber = row.Cells["Haber"].Value != DBNull.Value
                ? Convert.ToDecimal(row.Cells["Haber"].Value)
                : 0m;

            if (debe > 0 && haber > 0)
                throw new InvalidOperationException("Movimiento inválido: Debe y Haber tienen valores.");

            string tipoMovimiento;
            decimal importe;

            if (debe > 0)
            {
                tipoMovimiento = "D";
                importe = debe;
            }
            else
            {
                tipoMovimiento = "H";
                importe = haber;
            }

            return (movimientoId, tipoMovimiento, importe);
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            var mov = ObtenerMovimiento();

            if (mov == null)
            {
                MessageBox.Show("Seleccione un movimiento");
                return;
            }

            if (MessageBox.Show(
                "¿Confirma la Modificacion el movimiento?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            int vendedorId = Convert.ToInt32(cmbRevendedores.SelectedValue);

            int resultado = bllgastos.UpdateMov(vendedorId, Convert.ToDecimal(txtImportePago.Text), txtReferencia.Text, dtpFechaRecibo.Value, mov.Value.MovimientoId, mov.Value.TipoMovimiento);

            bool ultimo = chkUltimo.Checked;
            CargarDatos(vendedorId, ultimo);

            txtImportePago.Clear();
            txtReferencia.Clear();
        }

        private void cmbFiltro_SelectedIndexChanged(object sender, EventArgs e)
        {
            DateTime hoy = DateTime.Today;

            switch (cmbFiltro.SelectedItem.ToString())
            {
                case "Hoy":
                    dtpDesde.Value = hoy;
                    dtpHasta.Value = hoy;
                    dtpDesde.Enabled = false;
                    dtpHasta.Enabled = false;
                    break;

                case "Esta semana":
                    // Lunes como inicio de semana
                    int diff = (7 + (hoy.DayOfWeek - DayOfWeek.Monday)) % 7;
                    DateTime inicioSemana = hoy.AddDays(-diff);

                    dtpDesde.Value = inicioSemana;
                    dtpHasta.Value = hoy;
                    dtpDesde.Enabled = false;
                    dtpHasta.Enabled = false;
                    break;

                case "Este mes":
                    DateTime inicioMes = new DateTime(hoy.Year, hoy.Month, 1);

                    dtpDesde.Value = inicioMes;
                    dtpHasta.Value = hoy;
                    dtpDesde.Enabled = false;
                    dtpHasta.Enabled = false;
                    break;

                case "Otro":
                    dtpDesde.Enabled = true;
                    dtpHasta.Enabled = true;
                    break;
            }
        }

        private void dtpDesde_ValueChanged(object sender, EventArgs e)
        {
            if (cargando) return;
            FiltrarPorFechas();
        }

        private void dtpHasta_ValueChanged(object sender, EventArgs e)
        {
            if (cargando) return;
            FiltrarPorFechas();
        }

        private void chkUltimo_CheckedChanged(object sender, EventArgs e)
        {
            if (!int.TryParse(txtClienteID.Text, out int clienteId))
                return;

            bool desdeUltimoSaldoCero = chkUltimo.Checked;

            DataTable dt = bllgastos.GetMovimientos(clienteId, desdeUltimoSaldoCero);

            dgvCC.DataSource = null;
            dgvCC.DataSource = dt;

            Calcular(dt);

            lblCCVacio.Text = dt.Rows.Count == 0
                ? "No hay movimientos para mostrar."
                : "";

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            var mov = ObtenerMovimiento();

            if (mov == null)
            {
                MessageBox.Show("Seleccione un movimiento");
                return;
            }

            if (MessageBox.Show(
                "¿Confirma eliminar el movimiento?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            int gastoId = Convert.ToInt32(cmbRevendedores.SelectedValue);

            int resultado = bllgastos.DeleteMov(gastoId, mov.Value.MovimientoId);
            bool ultimo = chkUltimo.Checked;
            CargarDatos(gastoId, ultimo);
            txtImportePago.Clear();
            txtReferencia.Clear();
        }

        private void dgvCC_CellDoubleClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvCC.Rows[e.RowIndex];

            string descripcion = row.Cells["Referencia"].Value?.ToString() ?? "";

            if (descripcion.Contains("VT"))
            {
                MessageBox.Show("Solo pueden editarse movimientos");
                return;
            }

            int movimientoId = Convert.ToInt32(row.Cells["Movimiento_ID"].Value);

            decimal debe = row.Cells["Debe"].Value != DBNull.Value
                            ? Convert.ToDecimal(row.Cells["Debe"].Value)
                            : 0m;

            decimal haber = row.Cells["Haber"].Value != DBNull.Value
                            ? Convert.ToDecimal(row.Cells["Haber"].Value)
                            : 0m;

            decimal importe;
            int tipoMovimiento;

            if (debe > 0)
            {
                importe = debe;
                tipoMovimiento = 0;
            }
            else
            {
                importe = haber;
                tipoMovimiento = 1;
            }

            txtMovID.Text = movimientoId.ToString();
            txtImportePago.Text = importe.ToString("0.00");
            txtReferencia.Text = descripcion;
            dtpFechaRecibo.Value = Convert.ToDateTime(row.Cells["Fecha"].Value);

            // Si tenés combo o radio button
            cmbTipoMovimiento.SelectedIndex = tipoMovimiento;
        }

        private void FrmCuentaCorrienteGastos_Shown(object sender, EventArgs e)
        {
            this.KeyPreview = true;
            this.ActiveControl = null; // Ningún control con foco
            txtImportePago.Focus();
        }

        private void txtImportePago_Leave(object sender, EventArgs e)
        {
            string nroBien = txtImportePago.Text.Replace(".", ",");

            txtImportePago.Text = nroBien;
        }

        private void btnPdf_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            txtImportePago.Clear();
            txtReferencia.Clear();
        }
    }
}
