namespace Markbal
{
    partial class frm_NuevoChequePropio
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.txtNumeroCheque = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtBanco = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtSucursal = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtCuentaBancaria = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtTitular = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtCUIT = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtObservaciones = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtFirmante = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtCargoFirmante = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtAutorizadoPor = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtMotivoEmision = new Guna.UI2.WinForms.Guna2TextBox();

            this.cmbCuentaBancaria = new Guna.UI2.WinForms.Guna2ComboBox();

            this.txtImporte = new Guna.UI2.WinForms.Guna2NumericUpDown();
            this.txtFechaEmision = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.txtFechaVencimiento = new Guna.UI2.WinForms.Guna2DateTimePicker();

            this.btnGuardar = new Guna.UI2.WinForms.Guna2Button();
            this.btnCancelar = new Guna.UI2.WinForms.Guna2Button();
            this.btnLimpiar = new Guna.UI2.WinForms.Guna2Button();

            this.guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(this.components);

            this.SuspendLayout();

            this.ClientSize = new System.Drawing.Size(800, 600);
            this.Text = "Nuevo Cheque Propio";
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = System.Drawing.Color.FromArgb(248, 249, 250);
            this.Load += new System.EventHandler(this.frm_NuevoChequePropio_Load);

            int left = 30;
            int top = 30;
            int width = 300;
            int height = 36;
            int spacing = 45;

            // Número Cheque
            txtNumeroCheque.Location = new System.Drawing.Point(left, top);
            txtNumeroCheque.Size = new System.Drawing.Size(width, height);
            txtNumeroCheque.PlaceholderText = "Número Cheque";
            txtNumeroCheque.KeyPress += new KeyPressEventHandler(this.txtNumeroCheque_KeyPress);

            // Importe
            txtImporte.Location = new System.Drawing.Point(left + 350, top);
            txtImporte.Size = new System.Drawing.Size(width, height);
            txtImporte.Maximum = 999999999;

            top += spacing;

            // Fecha Emisión
            txtFechaEmision.Location = new System.Drawing.Point(left, top);
            txtFechaEmision.Size = new System.Drawing.Size(width, height);

            // Fecha Vencimiento
            txtFechaVencimiento.Location = new System.Drawing.Point(left + 350, top);
            txtFechaVencimiento.Size = new System.Drawing.Size(width, height);

            top += spacing;

            // Banco
            txtBanco.Location = new System.Drawing.Point(left, top);
            txtBanco.Size = new System.Drawing.Size(width, height);
            txtBanco.PlaceholderText = "Banco";

            // Sucursal
            txtSucursal.Location = new System.Drawing.Point(left + 350, top);
            txtSucursal.Size = new System.Drawing.Size(width, height);
            txtSucursal.PlaceholderText = "Sucursal";

            top += spacing;

            // Cuenta bancaria empresa
            cmbCuentaBancaria.Location = new System.Drawing.Point(left, top);
            cmbCuentaBancaria.Size = new System.Drawing.Size(width, height);
            cmbCuentaBancaria.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCuentaBancaria.SelectedIndexChanged +=
                new System.EventHandler(this.cmbCuentaBancaria_SelectedIndexChanged);

            // Cuenta bancaria cheque
            txtCuentaBancaria.Location = new System.Drawing.Point(left + 350, top);
            txtCuentaBancaria.Size = new System.Drawing.Size(width, height);
            txtCuentaBancaria.PlaceholderText = "Cuenta Bancaria";

            top += spacing;

            txtTitular.Location = new System.Drawing.Point(left, top);
            txtTitular.Size = new System.Drawing.Size(width, height);
            txtTitular.PlaceholderText = "Titular";

            txtCUIT.Location = new System.Drawing.Point(left + 350, top);
            txtCUIT.Size = new System.Drawing.Size(width, height);
            txtCUIT.PlaceholderText = "CUIT";
            txtCUIT.KeyPress += new KeyPressEventHandler(this.txtCUIT_KeyPress);

            top += spacing;

            txtFirmante.Location = new System.Drawing.Point(left, top);
            txtFirmante.Size = new System.Drawing.Size(width, height);
            txtFirmante.PlaceholderText = "Firmante";

            txtCargoFirmante.Location = new System.Drawing.Point(left + 350, top);
            txtCargoFirmante.Size = new System.Drawing.Size(width, height);
            txtCargoFirmante.PlaceholderText = "Cargo Firmante";

            top += spacing;

            txtAutorizadoPor.Location = new System.Drawing.Point(left, top);
            txtAutorizadoPor.Size = new System.Drawing.Size(width, height);
            txtAutorizadoPor.PlaceholderText = "Autorizado por";

            txtMotivoEmision.Location = new System.Drawing.Point(left + 350, top);
            txtMotivoEmision.Size = new System.Drawing.Size(width, height);
            txtMotivoEmision.PlaceholderText = "Motivo Emisión";

            top += spacing;

            txtObservaciones.Location = new System.Drawing.Point(left, top);
            txtObservaciones.Size = new System.Drawing.Size(670, 60);
            txtObservaciones.Multiline = true;
            txtObservaciones.PlaceholderText = "Observaciones";

            top += 80;

            btnGuardar.Text = "Guardar";
            btnGuardar.Location = new System.Drawing.Point(350, top);
            btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);

            btnCancelar.Text = "Cancelar";
            btnCancelar.Location = new System.Drawing.Point(470, top);
            btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);

            btnLimpiar.Text = "Limpiar";
            btnLimpiar.Location = new System.Drawing.Point(590, top);
            btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);

            this.Controls.AddRange(new Control[]
            {
                txtNumeroCheque, txtImporte,
                txtFechaEmision, txtFechaVencimiento,
                txtBanco, txtSucursal,
                cmbCuentaBancaria, txtCuentaBancaria,
                txtTitular, txtCUIT,
                txtFirmante, txtCargoFirmante,
                txtAutorizadoPor, txtMotivoEmision,
                txtObservaciones,
                btnGuardar, btnCancelar, btnLimpiar
            });

            this.guna2Elipse1.TargetControl = this;

            this.ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2TextBox txtNumeroCheque;
        private Guna.UI2.WinForms.Guna2NumericUpDown txtImporte;
        private Guna.UI2.WinForms.Guna2DateTimePicker txtFechaEmision;
        private Guna.UI2.WinForms.Guna2DateTimePicker txtFechaVencimiento;
        private Guna.UI2.WinForms.Guna2TextBox txtBanco;
        private Guna.UI2.WinForms.Guna2TextBox txtSucursal;
        private Guna.UI2.WinForms.Guna2ComboBox cmbCuentaBancaria;
        private Guna.UI2.WinForms.Guna2TextBox txtCuentaBancaria;
        private Guna.UI2.WinForms.Guna2TextBox txtTitular;
        private Guna.UI2.WinForms.Guna2TextBox txtCUIT;
        private Guna.UI2.WinForms.Guna2TextBox txtObservaciones;
        private Guna.UI2.WinForms.Guna2TextBox txtFirmante;
        private Guna.UI2.WinForms.Guna2TextBox txtCargoFirmante;
        private Guna.UI2.WinForms.Guna2TextBox txtAutorizadoPor;
        private Guna.UI2.WinForms.Guna2TextBox txtMotivoEmision;
        private Guna.UI2.WinForms.Guna2Button btnGuardar;
        private Guna.UI2.WinForms.Guna2Button btnCancelar;
        private Guna.UI2.WinForms.Guna2Button btnLimpiar;
        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
    }
}