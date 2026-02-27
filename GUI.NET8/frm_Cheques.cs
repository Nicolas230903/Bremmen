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
using BLL.Negocio;

namespace Markbal
{
    public partial class frm_Cheques : Form
    {
        private BLL_Cheques _chequeBLL;
        private DataTable _cheques;
        private string _usuarioActual;

        public frm_Cheques(string usuario)
        {
            InitializeComponent();
            _chequeBLL = new BLL_Cheques();
            _usuarioActual = usuario;
            _cheques = new DataTable();
        }

        private void frm_Cheques_Load(object sender, EventArgs e)
        {
            CargarEstados();
            CargarTiposCheque();
            CargarCheques();
            ConfigurarGrilla();
        }

        private void CargarEstados()
        {
            cmbEstado.Items.Clear();
            cmbEstado.Items.Add("Todos");
            cmbEstado.Items.Add("EnCartera");
            cmbEstado.Items.Add("Depositado");
            cmbEstado.Items.Add("Pagado");
            cmbEstado.Items.Add("Rechazado");
            cmbEstado.Items.Add("Retirado");
            cmbEstado.SelectedIndex = 0;
        }

        private void CargarTiposCheque()
        {
            cmbTipoCheque.Items.Clear();
            cmbTipoCheque.Items.Add("Todos");
            cmbTipoCheque.Items.Add("Propio");
            cmbTipoCheque.Items.Add("Tercero");
            cmbTipoCheque.SelectedIndex = 0;
        }

        private void CargarCheques()
        {
            try
            {
                string estado = cmbEstado.SelectedItem.ToString();
                string tipo = cmbTipoCheque.SelectedItem.ToString();

                if (estado == "Todos")
                {
                    _cheques = _chequeBLL.BuscarCheques(txtBuscar.Text);
                }
                else
                {
                    _cheques = _chequeBLL.ObtenerChequesPorEstado(estado);
                }

                if (tipo != "Todos")
                {
                    var filteredRows = _cheques.AsEnumerable()
                        .Where(row => row["TipoCheque"].ToString() == tipo)
                        .ToArray();
                    
                    if (filteredRows.Length > 0)
                    {
                        DataTable result = _cheques.Clone();
                        foreach (DataRow row in filteredRows)
                        {
                            result.ImportRow(row);
                        }
                        _cheques = result;
                    }
                    else
                    {
                        _cheques = _cheques.Clone();
                    }
                }

                RefrescarGrilla();
                MostrarResumen();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar cheques: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarGrilla()
        {
            dgvCheques.AutoGenerateColumns = false;
            dgvCheques.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCheques.MultiSelect = false;
            dgvCheques.ReadOnly = true;
            dgvCheques.AllowUserToAddRows = false;
            dgvCheques.AllowUserToDeleteRows = false;
            dgvCheques.RowHeadersVisible = false;
            dgvCheques.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;

            // Configurar columnas
            dgvCheques.Columns.Clear();
            
            dgvCheques.Columns.Add("NumeroCheque", "N° Cheque");
            dgvCheques.Columns.Add("Banco", "Banco");
            dgvCheques.Columns.Add("Titular", "Titular");
            dgvCheques.Columns.Add("Importe", "Importe");
            dgvCheques.Columns.Add("FechaVencimiento", "Vencimiento");
            dgvCheques.Columns.Add("Estado", "Estado");
            dgvCheques.Columns.Add("TipoCheque", "Tipo");

            // Formatear columnas
            dgvCheques.Columns["Importe"].DefaultCellStyle.Format = "C2";
            dgvCheques.Columns["Importe"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvCheques.Columns["FechaVencimiento"].DefaultCellStyle.Format = "dd/MM/yyyy";
        }

        private void RefrescarGrilla()
        {
            dgvCheques.DataSource = null;
            dgvCheques.DataSource = _cheques;
        }

        private void MostrarResumen()
        {
            try
            {
                DataTable dtResumen = _chequeBLL.ObtenerResumenCartera();
                
                int totalCheques = 0;
                decimal totalImporte = 0;
                int chequesPropios = 0;
                int chequesTerceros = 0;

                foreach (DataRow row in dtResumen.Rows)
                {
                    if (row["Estado"].ToString() == "EnCartera")
                    {
                        totalCheques += Convert.ToInt32(row["Cantidad"]);
                        totalImporte += Convert.ToDecimal(row["TotalImporte"]);
                        
                        if (row["TipoCheque"].ToString() == "Propio")
                            chequesPropios += Convert.ToInt32(row["Cantidad"]);
                        else
                            chequesTerceros += Convert.ToInt32(row["Cantidad"]);
                    }
                }
                
                lblTotalCheques.Text = $"Total Cheques: {totalCheques}";
                lblTotalImporte.Text = $"Total Importe: ${totalImporte:N2}";
                lblChequesPropios.Text = $"Cheques Propios: {chequesPropios}";
                lblChequesTerceros.Text = $"Cheques Terceros: {chequesTerceros}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al obtener resumen: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNuevoChequePropio_Click(object sender, EventArgs e)
        {
            try
            {
                var frm = new frm_NuevoChequePropio(_usuarioActual);
                frm.ShowDialog();
                CargarCheques();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al abrir formulario de cheque propio: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNuevoChequeTercero_Click(object sender, EventArgs e)
        {
            try
            {
                var frm = new frm_NuevoChequeTercero(_usuarioActual);
                frm.ShowDialog();
                CargarCheques();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al abrir formulario de cheque de tercero: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDepositar_Click(object sender, EventArgs e)
        {
            if (dgvCheques.SelectedRows.Count == 0)
            {
                MessageBox.Show("Debe seleccionar un cheque para depositar", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                int chequeId = Convert.ToInt32(dgvCheques.SelectedRows[0].Cells["Cheque_ID"].Value);
                var cheque = _chequeBLL.ObtenerChequePorId(chequeId);
                
                if (cheque == null)
                {
                    MessageBox.Show("Cheque no encontrado", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (cheque.Estado != "EnCartera")
                {
                    MessageBox.Show("Solo se pueden depositar cheques en cartera", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var frm = new frm_DepositarCheque(cheque, _usuarioActual);
                frm.ShowDialog();
                CargarCheques();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al depositar cheque: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPagarProveedor_Click(object sender, EventArgs e)
        {
            if (dgvCheques.SelectedRows.Count == 0)
            {
                MessageBox.Show("Debe seleccionar un cheque para pagar a proveedor", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                int chequeId = Convert.ToInt32(dgvCheques.SelectedRows[0].Cells["Cheque_ID"].Value);
                var cheque = _chequeBLL.ObtenerChequePorId(chequeId);
                
                if (cheque == null)
                {
                    MessageBox.Show("Cheque no encontrado", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (cheque.Estado != "EnCartera")
                {
                    MessageBox.Show("Solo se pueden pagar con cheques en cartera", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var frm = new frm_PagarProveedorConCheque(cheque, _usuarioActual);
                frm.ShowDialog();
                CargarCheques();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al pagar proveedor con cheque: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRetirarEfectivo_Click(object sender, EventArgs e)
        {
            if (dgvCheques.SelectedRows.Count == 0)
            {
                MessageBox.Show("Debe seleccionar un cheque para retirar efectivo", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                int chequeId = Convert.ToInt32(dgvCheques.SelectedRows[0].Cells["Cheque_ID"].Value);
                var cheque = _chequeBLL.ObtenerChequePorId(chequeId);
                
                if (cheque == null)
                {
                    MessageBox.Show("Cheque no encontrado", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (cheque.Estado != "EnCartera")
                {
                    MessageBox.Show("Solo se pueden retirar cheques en cartera", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var frm = new frm_RetirarEfectivoCheque(cheque, _usuarioActual);
                frm.ShowDialog();
                CargarCheques();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al retirar efectivo de cheque: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnVerMovimientos_Click(object sender, EventArgs e)
        {
            if (dgvCheques.SelectedRows.Count == 0)
            {
                MessageBox.Show("Debe seleccionar un cheque para ver sus movimientos", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                int chequeId = Convert.ToInt32(dgvCheques.SelectedRows[0].Cells["Cheque_ID"].Value);
                var frm = new frm_MovimientosCheque(chequeId);
                frm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al ver movimientos del cheque: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnChequesPorVencer_Click(object sender, EventArgs e)
        {
            try
            {
                var frm = new frm_ChequesPorVencer();
                frm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al mostrar cheques por vencer: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarCheques();
        }

        private void cmbEstado_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarCheques();
        }

        private void cmbTipoCheque_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarCheques();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            if (txtBuscar.Text.Length >= 3 || txtBuscar.Text.Length == 0)
            {
                CargarCheques();
            }
        }

        private void dgvCheques_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    int chequeId = Convert.ToInt32(dgvCheques.Rows[e.RowIndex].Cells["Cheque_ID"].Value);
                    var cheque = _chequeBLL.ObtenerChequePorId(chequeId);
                    
                    if (cheque.TipoCheque == "Propio")
                    {
                        var frm = new frm_DetalleChequePropio(chequeId);
                        frm.ShowDialog();
                    }
                    else
                    {
                        var frm = new frm_DetalleChequeTercero(chequeId);
                        frm.ShowDialog();
                    }
                    
                    CargarCheques();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al abrir detalles del cheque: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnRechazar_Click(object sender, EventArgs e)
        {
            if (dgvCheques.SelectedRows.Count == 0)
            {
                MessageBox.Show("Debe seleccionar un cheque para rechazar", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                int chequeId = Convert.ToInt32(dgvCheques.SelectedRows[0].Cells["Cheque_ID"].Value);
                var cheque = _chequeBLL.ObtenerChequePorId(chequeId);
                
                if (cheque.TipoCheque != "Tercero")
                {
                    MessageBox.Show("Solo se pueden rechazar cheques de terceros", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (cheque.Estado != "EnCartera")
                {
                    MessageBox.Show("Solo se pueden rechazar cheques en cartera", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var motivo = Microsoft.VisualBasic.Interaction.InputBox("Ingrese el motivo del rechazo:", "Rechazar Cheque", "");
                
                if (!string.IsNullOrWhiteSpace(motivo))
                {
                    _chequeBLL.RechazarCheque(chequeId, motivo, _usuarioActual);
                    MessageBox.Show("Cheque rechazado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarCheques();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al rechazar cheque: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
    }
}
