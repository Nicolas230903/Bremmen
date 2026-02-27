using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BE.Cheques;
using BLL.Cheques;

namespace Markbal
{
    public partial class frm_MovimientosCheque : Form
    {
        private ChequeBLL _chequeBLL;
        private int _chequeId;
        private List<MovimientoCheque> _movimientos;

        public frm_MovimientosCheque(int chequeId)
        {
            InitializeComponent();
            _chequeBLL = new ChequeBLL();
            _chequeId = chequeId;
            _movimientos = new List<MovimientoCheque>();
        }

        private void frm_MovimientosCheque_Load(object sender, EventArgs e)
        {
            CargarDatosCheque();
            CargarMovimientos();
            ConfigurarGrilla();
        }

        private void CargarDatosCheque()
        {
            try
            {
                var cheque = _chequeBLL.ObtenerChequePorId(_chequeId);
                if (cheque != null)
                {
                    lblNumeroCheque.Text = cheque.NumeroCheque;
                    lblImporte.Text = cheque.Importe.ToString("C2");
                    lblBanco.Text = cheque.Banco;
                    lblTitular.Text = cheque.Titular;
                    lblEstado.Text = cheque.Estado;
                    lblTipoCheque.Text = cheque.TipoCheque;
                    lblFechaVencimiento.Text = cheque.FechaVencimiento.ToShortDateString();
                    
                    // Cambiar color según estado
                    switch (cheque.Estado)
                    {
                        case "EnCartera":
                            lblEstado.ForeColor = Color.Green;
                            break;
                        case "Depositado":
                            lblEstado.ForeColor = Color.Blue;
                            break;
                        case "Pagado":
                            lblEstado.ForeColor = Color.Purple;
                            break;
                        case "Rechazado":
                            lblEstado.ForeColor = Color.Red;
                            break;
                        case "Retirado":
                            lblEstado.ForeColor = Color.Orange;
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos del cheque: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarMovimientos()
        {
            try
            {
                _movimientos = _chequeBLL.ObtenerMovimientosPorCheque(_chequeId);
                RefrescarGrilla();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar movimientos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarGrilla()
        {
            dgvMovimientos.AutoGenerateColumns = false;
            dgvMovimientos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMovimientos.MultiSelect = false;
            dgvMovimientos.ReadOnly = true;
            dgvMovimientos.AllowUserToAddRows = false;
            dgvMovimientos.AllowUserToDeleteRows = false;
            dgvMovimientos.RowHeadersVisible = false;
            dgvMovimientos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
        }

        private void RefrescarGrilla()
        {
            dgvMovimientos.DataSource = null;
            dgvMovimientos.DataSource = _movimientos;
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarMovimientos();
        }

        private void btnExportarExcel_Click(object sender, EventArgs e)
        {
            try
            {
                // Implementar exportación a Excel
                MessageBox.Show("Funcionalidad de exportación a Excel en desarrollo", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al exportar a Excel: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            try
            {
                // Implementar impresión de movimientos
                MessageBox.Show("Funcionalidad de impresión en desarrollo", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al imprimir: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvMovimientos_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvMovimientos.Rows[e.RowIndex].DataBoundItem is MovimientoCheque movimiento)
            {
                // Formatear tipo de movimiento con colores
                if (e.ColumnIndex == dgvMovimientos.Columns["TipoMovimiento"].Index)
                {
                    switch (movimiento.TipoMovimiento)
                    {
                        case "Recepcion":
                            e.CellStyle.ForeColor = Color.Green;
                            break;
                        case "Deposito":
                            e.CellStyle.ForeColor = Color.Blue;
                            break;
                        case "Pago":
                            e.CellStyle.ForeColor = Color.Purple;
                            break;
                        case "Retiro":
                            e.CellStyle.ForeColor = Color.Orange;
                            break;
                        case "Rechazo":
                            e.CellStyle.ForeColor = Color.Red;
                            break;
                    }
                }

                // Formatear montos
                if (e.ColumnIndex == dgvMovimientos.Columns["MontoMovimiento"].Index ||
                    e.ColumnIndex == dgvMovimientos.Columns["SaldoAnterior"].Index ||
                    e.ColumnIndex == dgvMovimientos.Columns["SaldoPosterior"].Index)
                {
                    if (e.Value is decimal valor)
                    {
                        e.Value = valor.ToString("C2");
                        e.FormattingApplied = true;
                    }
                }

                // Formatear fecha
                if (e.ColumnIndex == dgvMovimientos.Columns["FechaMovimiento"].Index)
                {
                    if (e.Value is DateTime fecha)
                    {
                        e.Value = fecha.ToString("dd/MM/yyyy HH:mm");
                        e.FormattingApplied = true;
                    }
                }
            }
        }

        private void txtFiltro_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFiltro.Text))
            {
                dgvMovimientos.DataSource = _movimientos;
            }
            else
            {
                var filtrados = _movimientos.Where(m => 
                    m.TipoMovimiento.ToLower().Contains(txtFiltro.Text.ToLower()) ||
                    m.Origen.ToLower().Contains(txtFiltro.Text.ToLower()) ||
                    m.Destino.ToLower().Contains(txtFiltro.Text.ToLower()) ||
                    (m.UsuarioMovimiento?.ToLower().Contains(txtFiltro.Text.ToLower()) ?? false) ||
                    (m.Observaciones?.ToLower().Contains(txtFiltro.Text.ToLower()) ?? false)
                ).ToList();
                
                dgvMovimientos.DataSource = filtrados;
            }
        }

        private void btnVerDetalles_Click(object sender, EventArgs e)
        {
            if (dgvMovimientos.SelectedRows.Count > 0)
            {
                var movimiento = (MovimientoCheque)dgvMovimientos.SelectedRows[0].DataBoundItem;
                var frm = new frm_DetalleMovimientoCheque(movimiento);
                frm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Debe seleccionar un movimiento para ver sus detalles", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
