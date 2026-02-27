namespace Markbal
{
    partial class frm_NuevoChequeTercero
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Designer

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            // ===== CONTROLES PRINCIPALES =====
            txtNumeroCheque = new Guna.UI2.WinForms.Guna2TextBox();
            txtImporte = new Guna.UI2.WinForms.Guna2NumericUpDown();
            txtFechaEmision = new Guna.UI2.WinForms.Guna2DateTimePicker();
            txtFechaVencimiento = new Guna.UI2.WinForms.Guna2DateTimePicker();

            txtBanco = new Guna.UI2.WinForms.Guna2TextBox();
            txtSucursal = new Guna.UI2.WinForms.Guna2TextBox();
            txtCuentaBancaria = new Guna.UI2.WinForms.Guna2TextBox();
            txtTitular = new Guna.UI2.WinForms.Guna2TextBox();
            txtCUIT = new Guna.UI2.WinForms.Guna2TextBox();
            txtObservaciones = new Guna.UI2.WinForms.Guna2TextBox();

            cmbClientes = new Guna.UI2.WinForms.Guna2ComboBox();

            txtClienteNombre = new Guna.UI2.WinForms.Guna2TextBox();
            txtClienteDNI = new Guna.UI2.WinForms.Guna2TextBox();
            txtClienteCUIT = new Guna.UI2.WinForms.Guna2TextBox();
            txtClienteDireccion = new Guna.UI2.WinForms.Guna2TextBox();
            txtClienteTelefono = new Guna.UI2.WinForms.Guna2TextBox();

            chkVerificado = new Guna.UI2.WinForms.Guna2CheckBox();
            txtFechaVerificacion = new Guna.UI2.WinForms.Guna2DateTimePicker();
            txtScoreRiesgo = new Guna.UI2.WinForms.Guna2NumericUpDown();

            txtRutaImagenFrente = new Guna.UI2.WinForms.Guna2TextBox();
            txtRutaImagenDorso = new Guna.UI2.WinForms.Guna2TextBox();

            btnBuscarImagenFrente = new Guna.UI2.WinForms.Guna2Button();
            btnBuscarImagenDorso = new Guna.UI2.WinForms.Guna2Button();
            btnVerImagenFrente = new Guna.UI2.WinForms.Guna2Button();
            btnVerImagenDorso = new Guna.UI2.WinForms.Guna2Button();

            btnGuardar = new Guna.UI2.WinForms.Guna2Button();
            btnCancelar = new Guna.UI2.WinForms.Guna2Button();
            btnLimpiar = new Guna.UI2.WinForms.Guna2Button();

            guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(this.components);

            this.SuspendLayout();

            this.ClientSize = new System.Drawing.Size(1000, 750);
            this.Text = "Nuevo Cheque de Tercero";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Load += new System.EventHandler(this.frm_NuevoChequeTercero_Load);

            int left = 30;
            int top = 30;
            int width = 300;
            int height = 36;
            int spacing = 45;

            // ===== CHEQUE =====
            txtNumeroCheque.Location = new System.Drawing.Point(left, top);
            txtNumeroCheque.Size = new System.Drawing.Size(width, height);
            txtNumeroCheque.PlaceholderText = "Número Cheque";
            txtNumeroCheque.KeyPress += new KeyPressEventHandler(this.txtNumeroCheque_KeyPress);

            txtImporte.Location = new System.Drawing.Point(left + 350, top);
            txtImporte.Maximum = 999999999;

            top += spacing;

            txtFechaEmision.Location = new System.Drawing.Point(left, top);
            txtFechaVencimiento.Location = new System.Drawing.Point(left + 350, top);

            top += spacing;

            txtBanco.Location = new System.Drawing.Point(left, top);
            txtBanco.PlaceholderText = "Banco";

            txtSucursal.Location = new System.Drawing.Point(left + 350, top);
            txtSucursal.PlaceholderText = "Sucursal";

            top += spacing;

            txtCuentaBancaria.Location = new System.Drawing.Point(left, top);
            txtCuentaBancaria.PlaceholderText = "Cuenta Bancaria";

            txtTitular.Location = new System.Drawing.Point(left + 350, top);
            txtTitular.PlaceholderText = "Titular";

            top += spacing;

            txtCUIT.Location = new System.Drawing.Point(left, top);
            txtCUIT.PlaceholderText = "CUIT";
            txtCUIT.KeyPress += new KeyPressEventHandler(this.txtCUIT_KeyPress);

            txtObservaciones.Location = new System.Drawing.Point(left + 350, top);
            txtObservaciones.Size = new System.Drawing.Size(width, 60);
            txtObservaciones.Multiline = true;

            top += 80;

            // ===== CLIENTE =====
            cmbClientes.Location = new System.Drawing.Point(left, top);
            cmbClientes.Size = new System.Drawing.Size(width, height);
            cmbClientes.SelectedIndexChanged +=
                new System.EventHandler(this.cmbClientes_SelectedIndexChanged);

            txtClienteNombre.Location = new System.Drawing.Point(left + 350, top);
            txtClienteNombre.PlaceholderText = "Nombre Cliente";

            top += spacing;

            txtClienteDNI.Location = new System.Drawing.Point(left, top);
            txtClienteDNI.PlaceholderText = "DNI Cliente";

            txtClienteCUIT.Location = new System.Drawing.Point(left + 350, top);
            txtClienteCUIT.PlaceholderText = "CUIT Cliente";

            top += spacing;

            txtClienteDireccion.Location = new System.Drawing.Point(left, top);
            txtClienteDireccion.PlaceholderText = "Dirección Cliente";

            txtClienteTelefono.Location = new System.Drawing.Point(left + 350, top);
            txtClienteTelefono.PlaceholderText = "Teléfono Cliente";

            top += spacing;

            chkVerificado.Location = new System.Drawing.Point(left, top);
            chkVerificado.Text = "Verificado";
            chkVerificado.CheckedChanged +=
                new System.EventHandler(this.chkVerificado_CheckedChanged);

            txtFechaVerificacion.Location = new System.Drawing.Point(left + 150, top);

            txtScoreRiesgo.Location = new System.Drawing.Point(left + 350, top);
            txtScoreRiesgo.Maximum = 10;

            top += spacing;

            // ===== IMÁGENES =====
            txtRutaImagenFrente.Location = new System.Drawing.Point(left, top);
            txtRutaImagenFrente.Size = new System.Drawing.Size(500, height);

            btnBuscarImagenFrente.Text = "Buscar Frente";
            btnBuscarImagenFrente.Location = new System.Drawing.Point(550, top);
            btnBuscarImagenFrente.Click +=
                new System.EventHandler(this.btnBuscarImagenFrente_Click);

            btnVerImagenFrente.Text = "Ver";
            btnVerImagenFrente.Location = new System.Drawing.Point(670, top);
            btnVerImagenFrente.Click +=
                new System.EventHandler(this.btnVerImagenFrente_Click);

            top += spacing;

            txtRutaImagenDorso.Location = new System.Drawing.Point(left, top);
            txtRutaImagenDorso.Size = new System.Drawing.Size(500, height);

            btnBuscarImagenDorso.Text = "Buscar Dorso";
            btnBuscarImagenDorso.Location = new System.Drawing.Point(550, top);
            btnBuscarImagenDorso.Click +=
                new System.EventHandler(this.btnBuscarImagenDorso_Click);

            btnVerImagenDorso.Text = "Ver";
            btnVerImagenDorso.Location = new System.Drawing.Point(670, top);
            btnVerImagenDorso.Click +=
                new System.EventHandler(this.btnVerImagenDorso_Click);

            top += 70;

            btnGuardar.Text = "Guardar";
            btnGuardar.Location = new System.Drawing.Point(600, top);
            btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);

            btnCancelar.Text = "Cancelar";
            btnCancelar.Location = new System.Drawing.Point(720, top);
            btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);

            btnLimpiar.Text = "Limpiar";
            btnLimpiar.Location = new System.Drawing.Point(840, top);
            btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);

            this.Controls.AddRange(new Control[]
            {
                txtNumeroCheque, txtImporte, txtFechaEmision, txtFechaVencimiento,
                txtBanco, txtSucursal, txtCuentaBancaria, txtTitular,
                txtCUIT, txtObservaciones,
                cmbClientes, txtClienteNombre, txtClienteDNI, txtClienteCUIT,
                txtClienteDireccion, txtClienteTelefono,
                chkVerificado, txtFechaVerificacion, txtScoreRiesgo,
                txtRutaImagenFrente, btnBuscarImagenFrente, btnVerImagenFrente,
                txtRutaImagenDorso, btnBuscarImagenDorso, btnVerImagenDorso,
                btnGuardar, btnCancelar, btnLimpiar
            });

            guna2Elipse1.TargetControl = this;

            this.ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2TextBox txtNumeroCheque;
        private Guna.UI2.WinForms.Guna2NumericUpDown txtImporte;
        private Guna.UI2.WinForms.Guna2DateTimePicker txtFechaEmision;
        private Guna.UI2.WinForms.Guna2DateTimePicker txtFechaVencimiento;
        private Guna.UI2.WinForms.Guna2TextBox txtBanco;
        private Guna.UI2.WinForms.Guna2TextBox txtSucursal;
        private Guna.UI2.WinForms.Guna2TextBox txtCuentaBancaria;
        private Guna.UI2.WinForms.Guna2TextBox txtTitular;
        private Guna.UI2.WinForms.Guna2TextBox txtCUIT;
        private Guna.UI2.WinForms.Guna2TextBox txtObservaciones;

        private Guna.UI2.WinForms.Guna2ComboBox cmbClientes;
        private Guna.UI2.WinForms.Guna2TextBox txtClienteNombre;
        private Guna.UI2.WinForms.Guna2TextBox txtClienteDNI;
        private Guna.UI2.WinForms.Guna2TextBox txtClienteCUIT;
        private Guna.UI2.WinForms.Guna2TextBox txtClienteDireccion;
        private Guna.UI2.WinForms.Guna2TextBox txtClienteTelefono;

        private Guna.UI2.WinForms.Guna2CheckBox chkVerificado;
        private Guna.UI2.WinForms.Guna2DateTimePicker txtFechaVerificacion;
        private Guna.UI2.WinForms.Guna2NumericUpDown txtScoreRiesgo;

        private Guna.UI2.WinForms.Guna2TextBox txtRutaImagenFrente;
        private Guna.UI2.WinForms.Guna2TextBox txtRutaImagenDorso;
        private Guna.UI2.WinForms.Guna2Button btnBuscarImagenFrente;
        private Guna.UI2.WinForms.Guna2Button btnBuscarImagenDorso;
        private Guna.UI2.WinForms.Guna2Button btnVerImagenFrente;
        private Guna.UI2.WinForms.Guna2Button btnVerImagenDorso;

        private Guna.UI2.WinForms.Guna2Button btnGuardar;
        private Guna.UI2.WinForms.Guna2Button btnCancelar;
        private Guna.UI2.WinForms.Guna2Button btnLimpiar;

        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
    }
}