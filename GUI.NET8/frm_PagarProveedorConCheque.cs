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
using BLL.Compras;
using BLL.Negocio;
using VACC;

namespace Markbal
{
    public partial class frm_PagarProveedorConCheque : Form
    {
        private ChequeBLL _chequeBLL;
        private BLL_Proveedores _proveedorBLL;
        private Cheque _cheque;
        private Label lblNumeroCheque;
        private Label lblImporte;
        private Label lblBanco;
        private Label lblTitular;
        private Label lblVencimiento;
        private ComboBox cmbProveedores;
        private Button btnPagar;
        private Button btnCancelar;
        private Button button2;
        private TextBox txtCUITProveedor;
        private TextBox txtObservaciones;
        private TextBox txtTelefonoProveedor;
        private TextBox txtDireccionProveedor;
        private string _usuarioActual;

        public frm_PagarProveedorConCheque(Cheque cheque, string usuario)
        {
            InitializeComponent();
            _chequeBLL = new ChequeBLL();
            _proveedorBLL = new BLL_Proveedores();
            _cheque = cheque;
            _usuarioActual = usuario;
        }

        private void frm_PagarProveedorConCheque_Load(object sender, EventArgs e)
        {
            CargarDatosCheque();
            CargarProveedores();
        }

        private void CargarDatosCheque()
        {
            lblNumeroCheque.Text = _cheque.NumeroCheque;
            lblImporte.Text = _cheque.Importe.ToString("C2");
            lblBanco.Text = _cheque.Banco;
            lblTitular.Text = _cheque.Titular;
            lblVencimiento.Text = _cheque.FechaVencimiento.ToShortDateString();
        }

        private void CargarProveedores()
        {
            try
            {
                var proveedores = _proveedorBLL.GetProveedores();
                cmbProveedores.DataSource = proveedores;
                cmbProveedores.DisplayMember = "RazonSocial";
                cmbProveedores.ValueMember = "Proveedor_ID";

                if (cmbProveedores.Items.Count > 0)
                    cmbProveedores.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar proveedores: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidarFormulario()
        {
            if (cmbProveedores.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar un proveedor", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbProveedores.Focus();
                return false;
            }

            return true;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
         
        }

        private void btnVerCuentaCorriente_Click(object sender, EventArgs e)
        {
       
        }

        private void InitializeComponent()
        {
            lblNumeroCheque = new Label();
            lblImporte = new Label();
            lblBanco = new Label();
            lblTitular = new Label();
            lblVencimiento = new Label();
            cmbProveedores = new ComboBox();
            btnPagar = new Button();
            btnCancelar = new Button();
            button2 = new Button();
            txtCUITProveedor = new TextBox();
            txtObservaciones = new TextBox();
            txtTelefonoProveedor = new TextBox();
            txtDireccionProveedor = new TextBox();
            SuspendLayout();
            // 
            // lblNumeroCheque
            // 
            lblNumeroCheque.AutoSize = true;
            lblNumeroCheque.Font = new Font("Segoe UI", 9F);
            lblNumeroCheque.Location = new Point(31, 112);
            lblNumeroCheque.Margin = new Padding(4, 0, 4, 0);
            lblNumeroCheque.Name = "lblNumeroCheque";
            lblNumeroCheque.Size = new Size(76, 15);
            lblNumeroCheque.TabIndex = 1;
            lblNumeroCheque.Text = "Nro CHEQUE";
            // 
            // lblImporte
            // 
            lblImporte.AutoSize = true;
            lblImporte.Font = new Font("Segoe UI", 9F);
            lblImporte.Location = new Point(186, 112);
            lblImporte.Margin = new Padding(4, 0, 4, 0);
            lblImporte.Name = "lblImporte";
            lblImporte.Size = new Size(56, 15);
            lblImporte.TabIndex = 2;
            lblImporte.Text = "IMPORTE";
            // 
            // lblBanco
            // 
            lblBanco.AutoSize = true;
            lblBanco.Font = new Font("Segoe UI", 9F);
            lblBanco.Location = new Point(344, 112);
            lblBanco.Margin = new Padding(4, 0, 4, 0);
            lblBanco.Name = "lblBanco";
            lblBanco.Size = new Size(48, 15);
            lblBanco.TabIndex = 3;
            lblBanco.Text = "BANCO";
            // 
            // lblTitular
            // 
            lblTitular.AutoSize = true;
            lblTitular.Font = new Font("Segoe UI", 9F);
            lblTitular.Location = new Point(541, 112);
            lblTitular.Margin = new Padding(4, 0, 4, 0);
            lblTitular.Name = "lblTitular";
            lblTitular.Size = new Size(50, 15);
            lblTitular.TabIndex = 4;
            lblTitular.Text = "TITULAr";
            // 
            // lblVencimiento
            // 
            lblVencimiento.AutoSize = true;
            lblVencimiento.Font = new Font("Segoe UI", 9F);
            lblVencimiento.Location = new Point(745, 112);
            lblVencimiento.Margin = new Padding(4, 0, 4, 0);
            lblVencimiento.Name = "lblVencimiento";
            lblVencimiento.Size = new Size(84, 15);
            lblVencimiento.TabIndex = 5;
            lblVencimiento.Text = "VENCIMIENTO";
            lblVencimiento.Click += label1_Click;
            // 
            // cmbProveedores
            // 
            cmbProveedores.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProveedores.Font = new Font("Segoe UI", 9F);
            cmbProveedores.FormattingEnabled = true;
            cmbProveedores.Location = new Point(31, 26);
            cmbProveedores.Margin = new Padding(4, 3, 4, 3);
            cmbProveedores.Name = "cmbProveedores";
            cmbProveedores.Size = new Size(311, 23);
            cmbProveedores.TabIndex = 6;
            cmbProveedores.SelectedIndexChanged += cmbProveedores_SelectedIndexChanged_1;
            // 
            // btnPagar
            // 
            btnPagar.BackColor = Color.FromArgb(0, 150, 136);
            btnPagar.FlatAppearance.BorderSize = 0;
            btnPagar.FlatStyle = FlatStyle.Flat;
            btnPagar.Font = new Font("Segoe UI", 9F);
            btnPagar.ForeColor = Color.White;
            btnPagar.Location = new Point(31, 161);
            btnPagar.Margin = new Padding(4, 3, 4, 3);
            btnPagar.Name = "btnPagar";
            btnPagar.Size = new Size(140, 35);
            btnPagar.TabIndex = 7;
            btnPagar.Text = "Cheque Propio";
            btnPagar.UseVisualStyleBackColor = false;
            btnPagar.Click += btnPagar_Click_1;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(0, 150, 136);
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Segoe UI", 9F);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Location = new Point(414, 161);
            btnCancelar.Margin = new Padding(4, 3, 4, 3);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(140, 35);
            btnCancelar.TabIndex = 8;
            btnCancelar.Text = "Cheque Propio";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click_1;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(0, 150, 136);
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 9F);
            button2.ForeColor = Color.White;
            button2.Location = new Point(222, 161);
            button2.Margin = new Padding(4, 3, 4, 3);
            button2.Name = "button2";
            button2.Size = new Size(140, 35);
            button2.TabIndex = 9;
            button2.Text = "Cheque Propio";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // txtCUITProveedor
            // 
            txtCUITProveedor.Font = new Font("Segoe UI", 9F);
            txtCUITProveedor.Location = new Point(31, 72);
            txtCUITProveedor.Margin = new Padding(4, 3, 4, 3);
            txtCUITProveedor.Name = "txtCUITProveedor";
            txtCUITProveedor.Size = new Size(233, 23);
            txtCUITProveedor.TabIndex = 10;
            // 
            // txtObservaciones
            // 
            txtObservaciones.Font = new Font("Segoe UI", 9F);
            txtObservaciones.Location = new Point(875, 72);
            txtObservaciones.Margin = new Padding(4, 3, 4, 3);
            txtObservaciones.Name = "txtObservaciones";
            txtObservaciones.Size = new Size(233, 23);
            txtObservaciones.TabIndex = 11;
            // 
            // txtTelefonoProveedor
            // 
            txtTelefonoProveedor.Font = new Font("Segoe UI", 9F);
            txtTelefonoProveedor.Location = new Point(596, 72);
            txtTelefonoProveedor.Margin = new Padding(4, 3, 4, 3);
            txtTelefonoProveedor.Name = "txtTelefonoProveedor";
            txtTelefonoProveedor.Size = new Size(233, 23);
            txtTelefonoProveedor.TabIndex = 12;
            // 
            // txtDireccionProveedor
            // 
            txtDireccionProveedor.Font = new Font("Segoe UI", 9F);
            txtDireccionProveedor.Location = new Point(321, 72);
            txtDireccionProveedor.Margin = new Padding(4, 3, 4, 3);
            txtDireccionProveedor.Name = "txtDireccionProveedor";
            txtDireccionProveedor.Size = new Size(233, 23);
            txtDireccionProveedor.TabIndex = 13;
            // 
            // frm_PagarProveedorConCheque
            // 
            ClientSize = new Size(1320, 576);
            Controls.Add(txtDireccionProveedor);
            Controls.Add(txtTelefonoProveedor);
            Controls.Add(txtObservaciones);
            Controls.Add(txtCUITProveedor);
            Controls.Add(button2);
            Controls.Add(btnCancelar);
            Controls.Add(btnPagar);
            Controls.Add(cmbProveedores);
            Controls.Add(lblVencimiento);
            Controls.Add(lblTitular);
            Controls.Add(lblBanco);
            Controls.Add(lblImporte);
            Controls.Add(lblNumeroCheque);
            Name = "frm_PagarProveedorConCheque";
            ResumeLayout(false);
            PerformLayout();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtObservaciones.Clear();
            txtObservaciones.Focus();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnPagar_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (!ValidarFormulario())
                    return;

                if (cmbProveedores.SelectedIndex == -1)
                {
                    MessageBox.Show("Debe seleccionar un proveedor", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbProveedores.Focus();
                    return;
                }

                int proveedorId = Convert.ToInt32(cmbProveedores.SelectedValue);
                bool resultado = _chequeBLL.PagarProveedorConCheque(_cheque.Cheque_ID, proveedorId, _usuarioActual);

                if (resultado)
                {
                    MessageBox.Show("Pago a proveedor realizado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("No se pudo realizar el pago al proveedor", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al pagar proveedor: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbProveedores_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            try
            {
                if (cmbProveedores.SelectedIndex >= 0)
                {
                    var proveedor = (BE.Compras.Proveedores)cmbProveedores.SelectedItem;
                    if (proveedor != null)
                    {
                        txtCUITProveedor.Text = proveedor.CUIT;
                        txtDireccionProveedor.Text = proveedor.Direccion;
                        txtTelefonoProveedor.Text = proveedor.Telefono;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos del proveedor: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (cmbProveedores.SelectedIndex >= 0)
            {
                try
                {
                    int proveedorId = Convert.ToInt32(cmbProveedores.SelectedValue);
                    var frm = new FrmCuentaCorrienteProveedor();
                    frm.ShowDialog();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al abrir cuenta corriente del proveedor: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCancelar_Click_1(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
