namespace Markbal
{
    partial class frm_DepositarCheque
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

            this.lblNumeroCheque = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblImporte = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblBanco = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblTitular = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblVencimiento = new Guna.UI2.WinForms.Guna2HtmlLabel();

            this.cmbBancoDestino = new Guna.UI2.WinForms.Guna2ComboBox();
            this.txtCuentaDestino = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtNumeroDeposito = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtObservaciones = new Guna.UI2.WinForms.Guna2TextBox();

            this.btnDepositar = new Guna.UI2.WinForms.Guna2Button();
            this.btnCancelar = new Guna.UI2.WinForms.Guna2Button();
            this.btnLimpiar = new Guna.UI2.WinForms.Guna2Button();

            this.guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(this.components);

            this.SuspendLayout();

            // FORM
            this.ClientSize = new System.Drawing.Size(650, 420);
            this.BackColor = System.Drawing.Color.FromArgb(248, 249, 250);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Depositar Cheque";
            this.Load += new System.EventHandler(this.frm_DepositarCheque_Load);

            // ===== DATOS CHEQUE =====

            this.lblNumeroCheque.Location = new System.Drawing.Point(30, 30);
            this.lblNumeroCheque.Text = "Cheque: -";

            this.lblImporte.Location = new System.Drawing.Point(30, 55);
            this.lblImporte.Text = "Importe: -";

            this.lblBanco.Location = new System.Drawing.Point(30, 80);
            this.lblBanco.Text = "Banco: -";

            this.lblTitular.Location = new System.Drawing.Point(30, 105);
            this.lblTitular.Text = "Titular: -";

            this.lblVencimiento.Location = new System.Drawing.Point(30, 130);
            this.lblVencimiento.Text = "Vencimiento: -";

            // ===== BANCO DESTINO =====

            this.cmbBancoDestino.Location = new System.Drawing.Point(30, 170);
            this.cmbBancoDestino.Size = new System.Drawing.Size(400, 36);
            this.cmbBancoDestino.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbBancoDestino.SelectedIndexChanged +=
                new System.EventHandler(this.cmbBancoDestino_SelectedIndexChanged);

            // ===== CUENTA DESTINO =====

            this.txtCuentaDestino.Location = new System.Drawing.Point(30, 215);
            this.txtCuentaDestino.Size = new System.Drawing.Size(400, 36);
            this.txtCuentaDestino.PlaceholderText = "Cuenta destino";

            // ===== NUMERO DEPOSITO =====

            this.txtNumeroDeposito.Location = new System.Drawing.Point(30, 260);
            this.txtNumeroDeposito.Size = new System.Drawing.Size(400, 36);
            this.txtNumeroDeposito.PlaceholderText = "Número de depósito";

            // ===== OBSERVACIONES =====

            this.txtObservaciones.Location = new System.Drawing.Point(30, 305);
            this.txtObservaciones.Size = new System.Drawing.Size(580, 36);
            this.txtObservaciones.PlaceholderText = "Observaciones";
            this.txtObservaciones.Multiline = true;

            // ===== BOTONES =====

            this.btnDepositar.Text = "Depositar";
            this.btnDepositar.Location = new System.Drawing.Point(300, 360);
            this.btnDepositar.Size = new System.Drawing.Size(100, 35);
            this.btnDepositar.Click +=
                new System.EventHandler(this.btnDepositar_Click);

            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.Location = new System.Drawing.Point(410, 360);
            this.btnCancelar.Size = new System.Drawing.Size(100, 35);
            this.btnCancelar.Click +=
                new System.EventHandler(this.btnCancelar_Click);

            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.Location = new System.Drawing.Point(520, 360);
            this.btnLimpiar.Size = new System.Drawing.Size(100, 35);
            this.btnLimpiar.Click +=
                new System.EventHandler(this.btnLimpiar_Click);

            // AGREGAR CONTROLES
            this.Controls.Add(this.lblNumeroCheque);
            this.Controls.Add(this.lblImporte);
            this.Controls.Add(this.lblBanco);
            this.Controls.Add(this.lblTitular);
            this.Controls.Add(this.lblVencimiento);

            this.Controls.Add(this.cmbBancoDestino);
            this.Controls.Add(this.txtCuentaDestino);
            this.Controls.Add(this.txtNumeroDeposito);
            this.Controls.Add(this.txtObservaciones);

            this.Controls.Add(this.btnDepositar);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnLimpiar);

            this.guna2Elipse1.TargetControl = this;

            this.ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2HtmlLabel lblNumeroCheque;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblImporte;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblBanco;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblTitular;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblVencimiento;

        private Guna.UI2.WinForms.Guna2ComboBox cmbBancoDestino;
        private Guna.UI2.WinForms.Guna2TextBox txtCuentaDestino;
        private Guna.UI2.WinForms.Guna2TextBox txtNumeroDeposito;
        private Guna.UI2.WinForms.Guna2TextBox txtObservaciones;

        private Guna.UI2.WinForms.Guna2Button btnDepositar;
        private Guna.UI2.WinForms.Guna2Button btnCancelar;
        private Guna.UI2.WinForms.Guna2Button btnLimpiar;

        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
    }
}