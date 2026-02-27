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
using BLL.Negocio;

namespace Markbal
{
    public partial class frm_NuevoChequeTercero : Form
    {
        private ChequeBLL _chequeBLL;
        private BLL_Clientes _clienteBLL;
        private string _usuarioActual;
        private int _clienteIdSeleccionado;

        public frm_NuevoChequeTercero(string usuario)
        {
            InitializeComponent();
            _chequeBLL = new ChequeBLL();
            _clienteBLL = new BLL_Clientes();
            _usuarioActual = usuario;
        }

        private void frm_NuevoChequeTercero_Load(object sender, EventArgs e)
        {
            ConfigurarFormulario();
            CargarClientes();
        }

        private void ConfigurarFormulario()
        {
            txtFechaEmision.Value = DateTime.Today;
            txtFechaVencimiento.Value = DateTime.Today.AddDays(30);
            txtImporte.Value = 0;
            txtScoreRiesgo.Value = 5;
        }

        private void CargarClientes()
        {
            try
            {
                var clientes = _clienteBLL.TraerClientes();
                cmbClientes.DataSource = clientes;
                cmbClientes.DisplayMember = "RazonSocial";
                cmbClientes.ValueMember = "Cliente_ID";
                
                if (cmbClientes.Items.Count > 0)
                    cmbClientes.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar clientes: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidarFormulario())
                    return;

                if (cmbClientes.SelectedIndex == -1)
                {
                    MessageBox.Show("Debe seleccionar un cliente", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbClientes.Focus();
                    return;
                }

                var chequeTercero = new ChequeTercero
                {
                    NumeroCheque = txtNumeroCheque.Text.Trim(),
                    Importe = txtImporte.Value,
                    FechaEmision = txtFechaEmision.Value,
                    FechaVencimiento = txtFechaVencimiento.Value,
                    Banco = txtBanco.Text.Trim(),
                    Sucursal = txtSucursal.Text.Trim(),
                    CuentaBancaria = txtCuentaBancaria.Text.Trim(),
                    Titular = txtTitular.Text.Trim(),
                    CUITTitular = txtCUIT.Text.Trim(),
                    Observaciones = txtObservaciones.Text.Trim(),
                    ClienteNombre = txtClienteNombre.Text.Trim(),
                    ClienteDNI = txtClienteDNI.Text.Trim(),
                    ClienteCUIT = txtClienteCUIT.Text.Trim(),
                    ClienteDireccion = txtClienteDireccion.Text.Trim(),
                    ClienteTelefono = txtClienteTelefono.Text.Trim(),
                    Verificado = chkVerificado.Checked,
                    ScoreRiesgo = (int)txtScoreRiesgo.Value,
                    RutaImagenFrente = txtRutaImagenFrente.Text.Trim(),
                    RutaImagenDorso = txtRutaImagenDorso.Text.Trim()
                };

                int clienteId = Convert.ToInt32(cmbClientes.SelectedValue);
                int chequeId = _chequeBLL.RegistrarChequeTercero(chequeTercero, clienteId, _usuarioActual);
                
                MessageBox.Show($"Cheque de tercero registrado exitosamente con ID: {chequeId}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar cheque de tercero: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidarFormulario()
        {
            if (string.IsNullOrWhiteSpace(txtNumeroCheque.Text))
            {
                MessageBox.Show("Debe ingresar el número de cheque", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNumeroCheque.Focus();
                return false;
            }

            if (txtImporte.Value <= 0)
            {
                MessageBox.Show("El importe debe ser mayor a cero", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtImporte.Focus();
                return false;
            }

            if (txtFechaVencimiento.Value < DateTime.Today)
            {
                MessageBox.Show("La fecha de vencimiento no puede ser anterior a hoy", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFechaVencimiento.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtBanco.Text))
            {
                MessageBox.Show("Debe ingresar el banco", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBanco.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTitular.Text))
            {
                MessageBox.Show("Debe ingresar el titular", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitular.Focus();
                return false;
            }

            return true;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void cmbClientes_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmbClientes.SelectedIndex >= 0)
                {
                    _clienteIdSeleccionado = Convert.ToInt32(cmbClientes.SelectedValue);
                    // Cargar datos del cliente seleccionado
                    var cliente = (BE.Entidades.Clientes)cmbClientes.SelectedItem;
                    if (cliente != null)
                    {
                        txtClienteNombre.Text = cliente.RazonSocial;
                        txtClienteCUIT.Text = cliente.CUIT;
                        txtClienteDireccion.Text = cliente.Direccion;
                        txtClienteTelefono.Text = cliente.Telefono;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos del cliente: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBuscarImagenFrente_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Archivos de imagen|*.jpg;*.jpeg;*.png;*.bmp";
                openFileDialog.Title = "Seleccionar imagen del frente del cheque";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    txtRutaImagenFrente.Text = openFileDialog.FileName;
                }
            }
        }

        private void btnBuscarImagenDorso_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Archivos de imagen|*.jpg;*.jpeg;*.png;*.bmp";
                openFileDialog.Title = "Seleccionar imagen del dorso del cheque";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    txtRutaImagenDorso.Text = openFileDialog.FileName;
                }
            }
        }

        private void btnVerImagenFrente_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtRutaImagenFrente.Text) && System.IO.File.Exists(txtRutaImagenFrente.Text))
            {
                try
                {
                    var frm = new frm_VisorImagen(txtRutaImagenFrente.Text, "Frente del Cheque");
                    frm.ShowDialog();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al mostrar imagen: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnVerImagenDorso_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtRutaImagenDorso.Text) && System.IO.File.Exists(txtRutaImagenDorso.Text))
            {
                try
                {
                    var frm = new frm_VisorImagen(txtRutaImagenDorso.Text, "Dorso del Cheque");
                    frm.ShowDialog();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al mostrar imagen: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void txtNumeroCheque_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '-')
            {
                e.Handled = true;
            }
        }

        private void txtCUIT_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '-')
            {
                e.Handled = true;
            }
        }

        private void chkVerificado_CheckedChanged(object sender, EventArgs e)
        {
            if (chkVerificado.Checked)
            {
                txtFechaVerificacion.Value = DateTime.Now;
            }
            else
            {
                txtFechaVerificacion.Value = DateTime.MinValue;
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNumeroCheque.Clear();
            txtImporte.Value = 0;
            txtFechaEmision.Value = DateTime.Today;
            txtFechaVencimiento.Value = DateTime.Today.AddDays(30);
            txtBanco.Clear();
            txtSucursal.Clear();
            txtCuentaBancaria.Clear();
            txtTitular.Clear();
            txtCUIT.Clear();
            txtObservaciones.Clear();
            txtClienteNombre.Clear();
            txtClienteDNI.Clear();
            txtClienteCUIT.Clear();
            txtClienteDireccion.Clear();
            txtClienteTelefono.Clear();
            txtRutaImagenFrente.Clear();
            txtRutaImagenDorso.Clear();
            txtScoreRiesgo.Value = 5;
            chkVerificado.Checked = false;
            
            txtNumeroCheque.Focus();
        }
    }
}
