namespace Markbal
{
    partial class frm_RetirarEfectivoCheque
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

            lblNumeroCheque = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblImporteTotal = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblBanco = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblTitular = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblVencimiento = new Guna.UI2.WinForms.Guna2HtmlLabel();

            txtMontoRetiro = new Guna.UI2.WinForms.Guna2NumericUpDown();
            lblSaldoRestante = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblTipoRetiro = new Guna.UI2.WinForms.Guna2HtmlLabel();

            txtObservaciones = new Guna.UI2.WinForms.Guna2TextBox();

            btnRetirar = new Guna.UI2.WinForms.Guna2Button();
            btnCancelar = new Guna.UI2.WinForms.Guna2Button();
            btnRetiroTotal = new Guna.UI2.WinForms.Guna2Button();
            btnMitad = new Guna.UI2.WinForms.Guna2Button();
            btnLimpiar = new Guna.UI2.WinForms.Guna2Button();

            guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(this.components);

            this.SuspendLayout();

            this.ClientSize = new System.Drawing.Size(700, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Retirar Efectivo de Cheque";
            this.Load += new System.EventHandler(this.frm_RetirarEfectivoCheque_Load);

            int left = 40;
            int top = 30;
            int spacing = 35;

            // ===== DATOS CHEQUE =====
            lblNumeroCheque.Location = new System.Drawing.Point(left, top);
            lblNumeroCheque.Text = "Cheque: -";

            top += spacing;
            lblImporteTotal.Location = new System.Drawing.Point(left, top);
            lblImporteTotal.Text = "Importe Total: -";

            top += spacing;
            lblBanco.Location = new System.Drawing.Point(left, top);
            lblBanco.Text = "Banco: -";

            top += spacing;
            lblTitular.Location = new System.Drawing.Point(left, top);
            lblTitular.Text = "Titular: -";

            top += spacing;
            lblVencimiento.Location = new System.Drawing.Point(left, top);
            lblVencimiento.Text = "Vencimiento: -";

            top += spacing + 20;

            // ===== MONTO RETIRO =====
            txtMontoRetiro.Location = new System.Drawing.Point(left, top);
            txtMontoRetiro.Size = new System.Drawing.Size(200, 36);
            txtMontoRetiro.DecimalPlaces = 2;
            txtMontoRetiro.Maximum = 999999999;
            txtMontoRetiro.ValueChanged +=
                new System.EventHandler(this.txtMontoRetiro_ValueChanged);

            btnRetiroTotal.Text = "Retiro Total";
            btnRetiroTotal.Location = new System.Drawing.Point(left + 220, top);
            btnRetiroTotal.Click +=
                new System.EventHandler(this.btnRetiroTotal_Click);

            btnMitad.Text = "Mitad";
            btnMitad.Location = new System.Drawing.Point(left + 350, top);
            btnMitad.Click +=
                new System.EventHandler(this.btnMitad_Click);

            top += spacing + 10;

            lblSaldoRestante.Location = new System.Drawing.Point(left, top);
            lblSaldoRestante.Text = "Saldo Restante: -";

            top += spacing;
            lblTipoRetiro.Location = new System.Drawing.Point(left, top);
            lblTipoRetiro.Text = "Tipo de Retiro: -";

            top += spacing + 20;

            // ===== OBSERVACIONES =====
            txtObservaciones.Location = new System.Drawing.Point(left, top);
            txtObservaciones.Size = new System.Drawing.Size(600, 80);
            txtObservaciones.Multiline = true;
            txtObservaciones.PlaceholderText = "Observaciones del retiro...";

            btnLimpiar.Text = "Limpiar Observaciones";
            btnLimpiar.Location = new System.Drawing.Point(left + 450, top + 90);
            btnLimpiar.Click +=
                new System.EventHandler(this.btnLimpiar_Click);

            top += 140;

            // ===== BOTONES =====
            btnRetirar.Text = "Confirmar Retiro";
            btnRetirar.Location = new System.Drawing.Point(350, top);
            btnRetirar.Click +=
                new System.EventHandler(this.btnRetirar_Click);

            btnCancelar.Text = "Cancelar";
            btnCancelar.Location = new System.Drawing.Point(500, top);
            btnCancelar.Click +=
                new System.EventHandler(this.btnCancelar_Click);

            this.Controls.AddRange(new Control[]
            {
                lblNumeroCheque,
                lblImporteTotal,
                lblBanco,
                lblTitular,
                lblVencimiento,
                txtMontoRetiro,
                btnRetiroTotal,
                btnMitad,
                lblSaldoRestante,
                lblTipoRetiro,
                txtObservaciones,
                btnLimpiar,
                btnRetirar,
                btnCancelar
            });

            guna2Elipse1.TargetControl = this;

            this.ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2HtmlLabel lblNumeroCheque;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblImporteTotal;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblBanco;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblTitular;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblVencimiento;

        private Guna.UI2.WinForms.Guna2NumericUpDown txtMontoRetiro;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblSaldoRestante;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblTipoRetiro;

        private Guna.UI2.WinForms.Guna2TextBox txtObservaciones;

        private Guna.UI2.WinForms.Guna2Button btnRetirar;
        private Guna.UI2.WinForms.Guna2Button btnCancelar;
        private Guna.UI2.WinForms.Guna2Button btnRetiroTotal;
        private Guna.UI2.WinForms.Guna2Button btnMitad;
        private Guna.UI2.WinForms.Guna2Button btnLimpiar;

        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
    }
}