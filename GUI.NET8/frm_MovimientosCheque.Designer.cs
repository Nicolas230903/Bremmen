namespace Markbal
{
    partial class frm_MovimientosCheque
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

            this.lblTitulo = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblNumeroCheque = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.txtNumeroCheque = new Guna.UI2.WinForms.Guna2TextBox();

            this.lblImporte = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblBanco = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblTitular = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblEstado = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblTipoCheque = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblFechaVencimiento = new Guna.UI2.WinForms.Guna2HtmlLabel();

            this.txtFiltro = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnActualizar = new Guna.UI2.WinForms.Guna2Button();
            this.btnExportarExcel = new Guna.UI2.WinForms.Guna2Button();
            this.btnImprimir = new Guna.UI2.WinForms.Guna2Button();
            this.btnVerDetalles = new Guna.UI2.WinForms.Guna2Button();
            this.btnCerrar = new Guna.UI2.WinForms.Guna2Button();

            this.dgvMovimientos = new Guna.UI2.WinForms.Guna2DataGridView();
            this.guna2GroupBox1 = new Guna.UI2.WinForms.Guna2GroupBox();
            this.guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(this.components);

            ((System.ComponentModel.ISupportInitialize)(this.dgvMovimientos)).BeginInit();
            this.guna2GroupBox1.SuspendLayout();
            this.SuspendLayout();

            // FORM
            this.ClientSize = new System.Drawing.Size(1000, 650);
            this.BackColor = System.Drawing.Color.FromArgb(248, 249, 250);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Movimientos del Cheque";

            // TITULO
            this.lblTitulo.Text = "Movimientos del Cheque";
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(20, 15);

            // NUMERO CHEQUE LABEL
            this.lblNumeroCheque.Text = "N° Cheque:";
            this.lblNumeroCheque.Location = new System.Drawing.Point(20, 60);
            this.lblNumeroCheque.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

            // NUMERO CHEQUE TEXTBOX
            this.txtNumeroCheque.Location = new System.Drawing.Point(110, 55);
            this.txtNumeroCheque.Size = new System.Drawing.Size(250, 30);
            this.txtNumeroCheque.ReadOnly = true;

            // INFO CHEQUE
            this.lblImporte.Location = new System.Drawing.Point(400, 55);
            this.lblImporte.Text = "Importe: -";

            this.lblBanco.Location = new System.Drawing.Point(400, 75);
            this.lblBanco.Text = "Banco: -";

            this.lblTitular.Location = new System.Drawing.Point(600, 55);
            this.lblTitular.Text = "Titular: -";

            this.lblEstado.Location = new System.Drawing.Point(600, 75);
            this.lblEstado.Text = "Estado: -";

            this.lblTipoCheque.Location = new System.Drawing.Point(800, 55);
            this.lblTipoCheque.Text = "Tipo: -";

            this.lblFechaVencimiento.Location = new System.Drawing.Point(800, 75);
            this.lblFechaVencimiento.Text = "Vencimiento: -";

            // FILTRO
            this.txtFiltro.PlaceholderText = "Filtrar movimientos...";
            this.txtFiltro.Location = new System.Drawing.Point(20, 110);
            this.txtFiltro.Size = new System.Drawing.Size(300, 32);
            this.txtFiltro.TextChanged += new System.EventHandler(this.txtFiltro_TextChanged);

            // BOTONES SUPERIORES
            this.btnActualizar.Text = "Actualizar";
            this.btnActualizar.Location = new System.Drawing.Point(340, 110);
            this.btnActualizar.Size = new System.Drawing.Size(110, 32);
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);

            this.btnExportarExcel.Text = "Exportar Excel";
            this.btnExportarExcel.Location = new System.Drawing.Point(460, 110);
            this.btnExportarExcel.Size = new System.Drawing.Size(130, 32);
            this.btnExportarExcel.Click += new System.EventHandler(this.btnExportarExcel_Click);

            this.btnImprimir.Text = "Imprimir";
            this.btnImprimir.Location = new System.Drawing.Point(600, 110);
            this.btnImprimir.Size = new System.Drawing.Size(110, 32);
            this.btnImprimir.Click += new System.EventHandler(this.btnImprimir_Click);

            this.btnVerDetalles.Text = "Ver Detalles";
            this.btnVerDetalles.Location = new System.Drawing.Point(720, 110);
            this.btnVerDetalles.Size = new System.Drawing.Size(130, 32);
            this.btnVerDetalles.Click += new System.EventHandler(this.btnVerDetalles_Click);

            // GROUPBOX
            this.guna2GroupBox1.Text = "Historial de Movimientos";
            this.guna2GroupBox1.Location = new System.Drawing.Point(20, 160);
            this.guna2GroupBox1.Size = new System.Drawing.Size(960, 400);
            this.guna2GroupBox1.Controls.Add(this.dgvMovimientos);

            // GRID
            this.dgvMovimientos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMovimientos.ReadOnly = true;
            this.dgvMovimientos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMovimientos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMovimientos.RowHeadersVisible = false;
            this.dgvMovimientos.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvMovimientos_CellFormatting);

            // BOTON CERRAR
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.Location = new System.Drawing.Point(850, 580);
            this.btnCerrar.Size = new System.Drawing.Size(130, 40);
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);

            // CONTROLES AL FORM
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblNumeroCheque);
            this.Controls.Add(this.txtNumeroCheque);
            this.Controls.Add(this.lblImporte);
            this.Controls.Add(this.lblBanco);
            this.Controls.Add(this.lblTitular);
            this.Controls.Add(this.lblEstado);
            this.Controls.Add(this.lblTipoCheque);
            this.Controls.Add(this.lblFechaVencimiento);

            this.Controls.Add(this.txtFiltro);
            this.Controls.Add(this.btnActualizar);
            this.Controls.Add(this.btnExportarExcel);
            this.Controls.Add(this.btnImprimir);
            this.Controls.Add(this.btnVerDetalles);

            this.Controls.Add(this.guna2GroupBox1);
            this.Controls.Add(this.btnCerrar);

            this.guna2Elipse1.TargetControl = this;

            ((System.ComponentModel.ISupportInitialize)(this.dgvMovimientos)).EndInit();
            this.guna2GroupBox1.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2HtmlLabel lblTitulo;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblNumeroCheque;
        private Guna.UI2.WinForms.Guna2TextBox txtNumeroCheque;

        private Guna.UI2.WinForms.Guna2HtmlLabel lblImporte;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblBanco;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblTitular;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblEstado;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblTipoCheque;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblFechaVencimiento;

        private Guna.UI2.WinForms.Guna2TextBox txtFiltro;
        private Guna.UI2.WinForms.Guna2Button btnActualizar;
        private Guna.UI2.WinForms.Guna2Button btnExportarExcel;
        private Guna.UI2.WinForms.Guna2Button btnImprimir;
        private Guna.UI2.WinForms.Guna2Button btnVerDetalles;
        private Guna.UI2.WinForms.Guna2Button btnCerrar;

        private Guna.UI2.WinForms.Guna2DataGridView dgvMovimientos;
        private Guna.UI2.WinForms.Guna2GroupBox guna2GroupBox1;
        private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
    }
}