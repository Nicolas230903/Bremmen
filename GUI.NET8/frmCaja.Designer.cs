namespace Markbal
{
    partial class frmCaja
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges11 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges12 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            mainPanel = new Panel();
            contentContainer = new TableLayoutPanel();
            dgvMovimientos = new Guna.UI2.WinForms.Guna2DataGridView();
            rightPanel = new Panel();
            pnlIndicadores = new Guna.UI2.WinForms.Guna2Panel();
            totalesContainer = new TableLayoutPanel();
            lblTotalEfectivo = new Label();
            lblTotalTransferencia = new Label();
            lblTotalQR = new Label();
            lblTotalDebito = new Label();
            lblTotalCredito = new Label();
            lblRentabilidad = new Label();
            pnlAjuste = new Panel();
            guna2CheckBox1 = new Guna.UI2.WinForms.Guna2CheckBox();
            label1 = new Label();
            txtMontoAjuste = new Guna.UI2.WinForms.Guna2TextBox();
            buttonsPanel = new Panel();
            btnRegistrarMovimiento = new Guna.UI2.WinForms.Guna2Button();
            btnCerrarCaja = new Guna.UI2.WinForms.Guna2Button();
            headerPanel = new Panel();
            lblSaldoInicial = new Label();
            txtSaldoInicial = new Guna.UI2.WinForms.Guna2TextBox();
            btnAbrirCaja = new Guna.UI2.WinForms.Guna2Button();
            titleLabel = new Label();
            mainPanel.SuspendLayout();
            contentContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMovimientos).BeginInit();
            rightPanel.SuspendLayout();
            pnlIndicadores.SuspendLayout();
            totalesContainer.SuspendLayout();
            pnlAjuste.SuspendLayout();
            buttonsPanel.SuspendLayout();
            headerPanel.SuspendLayout();
            SuspendLayout();
            // 
            // mainPanel
            // 
            mainPanel.BackColor = Color.FromArgb(20, 20, 20);
            mainPanel.Controls.Add(contentContainer);
            mainPanel.Controls.Add(headerPanel);
            mainPanel.Controls.Add(titleLabel);
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.Location = new Point(0, 0);
            mainPanel.Name = "mainPanel";
            mainPanel.Padding = new Padding(20);
            mainPanel.Size = new Size(1167, 808);
            mainPanel.TabIndex = 0;
            // 
            // contentContainer
            // 
            contentContainer.ColumnCount = 2;
            contentContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            contentContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            contentContainer.Controls.Add(dgvMovimientos, 0, 0);
            contentContainer.Controls.Add(rightPanel, 1, 0);
            contentContainer.Dock = DockStyle.Fill;
            contentContainer.Location = new Point(20, 155);
            contentContainer.Name = "contentContainer";
            contentContainer.Padding = new Padding(0, 20, 0, 0);
            contentContainer.RowCount = 1;
            contentContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            contentContainer.Size = new Size(1127, 633);
            contentContainer.TabIndex = 2;
            // 
            // dgvMovimientos
            // 
            dgvMovimientos.AllowUserToAddRows = false;
            dgvMovimientos.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(44, 48, 52);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dgvMovimientos.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvMovimientos.BackgroundColor = Color.FromArgb(30, 30, 30);
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(15, 16, 18);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dgvMovimientos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvMovimientos.ColumnHeadersHeight = 45;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(33, 37, 41);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(114, 117, 119);
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvMovimientos.DefaultCellStyle = dataGridViewCellStyle3;
            dgvMovimientos.Dock = DockStyle.Fill;
            dgvMovimientos.GridColor = Color.FromArgb(50, 56, 62);
            dgvMovimientos.Location = new Point(3, 23);
            dgvMovimientos.Name = "dgvMovimientos";
            dgvMovimientos.ReadOnly = true;
            dgvMovimientos.RowHeadersVisible = false;
            dgvMovimientos.Size = new Size(782, 607);
            dgvMovimientos.TabIndex = 0;
            dgvMovimientos.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.Dark;
            dgvMovimientos.ThemeStyle.AlternatingRowsStyle.BackColor = Color.FromArgb(44, 48, 52);
            dgvMovimientos.ThemeStyle.AlternatingRowsStyle.Font = null;
            dgvMovimientos.ThemeStyle.AlternatingRowsStyle.ForeColor = Color.White;
            dgvMovimientos.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = Color.Empty;
            dgvMovimientos.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = Color.Empty;
            dgvMovimientos.ThemeStyle.BackColor = Color.FromArgb(30, 30, 30);
            dgvMovimientos.ThemeStyle.GridColor = Color.FromArgb(50, 56, 62);
            dgvMovimientos.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(15, 16, 18);
            dgvMovimientos.ThemeStyle.HeaderStyle.BorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvMovimientos.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dgvMovimientos.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            dgvMovimientos.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvMovimientos.ThemeStyle.HeaderStyle.Height = 45;
            dgvMovimientos.ThemeStyle.ReadOnly = true;
            dgvMovimientos.ThemeStyle.RowsStyle.BackColor = Color.FromArgb(33, 37, 41);
            dgvMovimientos.ThemeStyle.RowsStyle.BorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvMovimientos.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 10F);
            dgvMovimientos.ThemeStyle.RowsStyle.ForeColor = Color.White;
            dgvMovimientos.ThemeStyle.RowsStyle.Height = 25;
            dgvMovimientos.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(114, 117, 119);
            dgvMovimientos.ThemeStyle.RowsStyle.SelectionForeColor = Color.White;
            // 
            // rightPanel
            // 
            rightPanel.Controls.Add(pnlIndicadores);
            rightPanel.Controls.Add(pnlAjuste);
            rightPanel.Controls.Add(buttonsPanel);
            rightPanel.Dock = DockStyle.Fill;
            rightPanel.Location = new Point(791, 23);
            rightPanel.Name = "rightPanel";
            rightPanel.Padding = new Padding(15, 0, 0, 0);
            rightPanel.Size = new Size(333, 607);
            rightPanel.TabIndex = 1;
            // 
            // pnlIndicadores
            // 
            pnlIndicadores.BorderRadius = 15;
            pnlIndicadores.Controls.Add(totalesContainer);
            pnlIndicadores.CustomizableEdges = customizableEdges1;
            pnlIndicadores.Dock = DockStyle.Fill;
            pnlIndicadores.FillColor = Color.FromArgb(30, 30, 30);
            pnlIndicadores.Location = new Point(15, 0);
            pnlIndicadores.Name = "pnlIndicadores";
            pnlIndicadores.Padding = new Padding(10);
            pnlIndicadores.ShadowDecoration.CustomizableEdges = customizableEdges2;
            pnlIndicadores.Size = new Size(318, 332);
            pnlIndicadores.TabIndex = 0;
            // 
            // totalesContainer
            // 
            totalesContainer.ColumnCount = 1;
            totalesContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            totalesContainer.Controls.Add(lblTotalEfectivo, 0, 0);
            totalesContainer.Controls.Add(lblTotalTransferencia, 0, 1);
            totalesContainer.Controls.Add(lblTotalQR, 0, 2);
            totalesContainer.Controls.Add(lblTotalDebito, 0, 3);
            totalesContainer.Controls.Add(lblTotalCredito, 0, 4);
            totalesContainer.Controls.Add(lblRentabilidad, 0, 5);
            totalesContainer.Dock = DockStyle.Fill;
            totalesContainer.Location = new Point(10, 10);
            totalesContainer.Name = "totalesContainer";
            totalesContainer.RowCount = 6;
            totalesContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 16.66F));
            totalesContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 16.66F));
            totalesContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 16.66F));
            totalesContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 16.66F));
            totalesContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 16.66F));
            totalesContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 16.66F));
            totalesContainer.Size = new Size(298, 312);
            totalesContainer.TabIndex = 0;
            // 
            // lblTotalEfectivo
            // 
            lblTotalEfectivo.BackColor = Color.FromArgb(40, 167, 69);
            lblTotalEfectivo.Dock = DockStyle.Fill;
            lblTotalEfectivo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotalEfectivo.ForeColor = Color.White;
            lblTotalEfectivo.Location = new Point(3, 3);
            lblTotalEfectivo.Margin = new Padding(3);
            lblTotalEfectivo.Name = "lblTotalEfectivo";
            lblTotalEfectivo.Padding = new Padding(10, 0, 0, 0);
            lblTotalEfectivo.Size = new Size(292, 45);
            lblTotalEfectivo.TabIndex = 0;
            lblTotalEfectivo.Text = "Efectivo: $0.00";
            lblTotalEfectivo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTotalTransferencia
            // 
            lblTotalTransferencia.BackColor = Color.FromArgb(74, 144, 226);
            lblTotalTransferencia.Dock = DockStyle.Fill;
            lblTotalTransferencia.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotalTransferencia.ForeColor = Color.White;
            lblTotalTransferencia.Location = new Point(3, 54);
            lblTotalTransferencia.Margin = new Padding(3);
            lblTotalTransferencia.Name = "lblTotalTransferencia";
            lblTotalTransferencia.Padding = new Padding(10, 0, 0, 0);
            lblTotalTransferencia.Size = new Size(292, 45);
            lblTotalTransferencia.TabIndex = 1;
            lblTotalTransferencia.Text = "Transferencia: $0.00";
            lblTotalTransferencia.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTotalQR
            // 
            lblTotalQR.BackColor = Color.FromArgb(255, 193, 7);
            lblTotalQR.Dock = DockStyle.Fill;
            lblTotalQR.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotalQR.ForeColor = Color.Black;
            lblTotalQR.Location = new Point(3, 105);
            lblTotalQR.Margin = new Padding(3);
            lblTotalQR.Name = "lblTotalQR";
            lblTotalQR.Padding = new Padding(10, 0, 0, 0);
            lblTotalQR.Size = new Size(292, 45);
            lblTotalQR.TabIndex = 2;
            lblTotalQR.Text = "QR: $0.00";
            lblTotalQR.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTotalDebito
            // 
            lblTotalDebito.BackColor = Color.FromArgb(220, 53, 69);
            lblTotalDebito.Dock = DockStyle.Fill;
            lblTotalDebito.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotalDebito.ForeColor = Color.White;
            lblTotalDebito.Location = new Point(3, 156);
            lblTotalDebito.Margin = new Padding(3);
            lblTotalDebito.Name = "lblTotalDebito";
            lblTotalDebito.Padding = new Padding(10, 0, 0, 0);
            lblTotalDebito.Size = new Size(292, 45);
            lblTotalDebito.TabIndex = 3;
            lblTotalDebito.Text = "Débito: $0.00";
            lblTotalDebito.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTotalCredito
            // 
            lblTotalCredito.BackColor = Color.FromArgb(111, 66, 193);
            lblTotalCredito.Dock = DockStyle.Fill;
            lblTotalCredito.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotalCredito.ForeColor = Color.White;
            lblTotalCredito.Location = new Point(3, 207);
            lblTotalCredito.Margin = new Padding(3);
            lblTotalCredito.Name = "lblTotalCredito";
            lblTotalCredito.Padding = new Padding(10, 0, 0, 0);
            lblTotalCredito.Size = new Size(292, 45);
            lblTotalCredito.TabIndex = 4;
            lblTotalCredito.Text = "Crédito: $0.00";
            lblTotalCredito.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblRentabilidad
            // 
            lblRentabilidad.BackColor = Color.FromArgb(255, 146, 0);
            lblRentabilidad.Dock = DockStyle.Fill;
            lblRentabilidad.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblRentabilidad.ForeColor = Color.White;
            lblRentabilidad.Location = new Point(3, 258);
            lblRentabilidad.Margin = new Padding(3);
            lblRentabilidad.Name = "lblRentabilidad";
            lblRentabilidad.Padding = new Padding(10, 0, 0, 0);
            lblRentabilidad.Size = new Size(292, 51);
            lblRentabilidad.TabIndex = 5;
            lblRentabilidad.Text = "Rentabilidad: $0.00";
            lblRentabilidad.TextAlign = ContentAlignment.MiddleLeft;
            lblRentabilidad.Visible = false;
            // 
            // pnlAjuste
            // 
            pnlAjuste.Controls.Add(guna2CheckBox1);
            pnlAjuste.Controls.Add(label1);
            pnlAjuste.Controls.Add(txtMontoAjuste);
            pnlAjuste.Dock = DockStyle.Bottom;
            pnlAjuste.Location = new Point(15, 332);
            pnlAjuste.Name = "pnlAjuste";
            pnlAjuste.Size = new Size(318, 150);
            pnlAjuste.TabIndex = 1;
            // 
            // guna2CheckBox1
            // 
            guna2CheckBox1.AutoSize = true;
            guna2CheckBox1.CheckedState.BorderColor = Color.FromArgb(46, 139, 87);
            guna2CheckBox1.CheckedState.BorderRadius = 2;
            guna2CheckBox1.CheckedState.BorderThickness = 0;
            guna2CheckBox1.CheckedState.FillColor = Color.FromArgb(46, 139, 87);
            guna2CheckBox1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            guna2CheckBox1.ForeColor = Color.White;
            guna2CheckBox1.Location = new Point(10, 20);
            guna2CheckBox1.Name = "guna2CheckBox1";
            guna2CheckBox1.Size = new Size(127, 23);
            guna2CheckBox1.TabIndex = 0;
            guna2CheckBox1.Text = "Realizar Ajuste";
            guna2CheckBox1.UncheckedState.BorderColor = Color.FromArgb(125, 137, 149);
            guna2CheckBox1.UncheckedState.BorderRadius = 2;
            guna2CheckBox1.UncheckedState.BorderThickness = 0;
            guna2CheckBox1.UncheckedState.FillColor = Color.FromArgb(40, 40, 40);
            guna2CheckBox1.CheckedChanged += guna2CheckBox1_CheckedChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.DarkGray;
            label1.Location = new Point(10, 55);
            label1.Name = "label1";
            label1.Size = new Size(134, 15);
            label1.TabIndex = 1;
            label1.Text = "Ingrese Monto de ajuste";
            label1.Visible = false;
            // 
            // txtMontoAjuste
            // 
            txtMontoAjuste.BorderRadius = 8;
            txtMontoAjuste.CustomizableEdges = customizableEdges3;
            txtMontoAjuste.DefaultText = "";
            txtMontoAjuste.FillColor = Color.FromArgb(45, 45, 45);
            txtMontoAjuste.Font = new Font("Segoe UI", 9F);
            txtMontoAjuste.ForeColor = Color.White;
            txtMontoAjuste.Location = new Point(10, 75);
            txtMontoAjuste.Name = "txtMontoAjuste";
            txtMontoAjuste.PasswordChar = '\0';
            txtMontoAjuste.PlaceholderText = "";
            txtMontoAjuste.SelectedText = "";
            txtMontoAjuste.ShadowDecoration.CustomizableEdges = customizableEdges4;
            txtMontoAjuste.Size = new Size(200, 36);
            txtMontoAjuste.TabIndex = 2;
            txtMontoAjuste.Visible = false;
            // 
            // buttonsPanel
            // 
            buttonsPanel.Controls.Add(btnRegistrarMovimiento);
            buttonsPanel.Controls.Add(btnCerrarCaja);
            buttonsPanel.Dock = DockStyle.Bottom;
            buttonsPanel.Location = new Point(15, 482);
            buttonsPanel.Name = "buttonsPanel";
            buttonsPanel.Size = new Size(318, 125);
            buttonsPanel.TabIndex = 2;
            // 
            // btnRegistrarMovimiento
            // 
            btnRegistrarMovimiento.BorderRadius = 8;
            btnRegistrarMovimiento.CustomizableEdges = customizableEdges5;
            btnRegistrarMovimiento.FillColor = Color.FromArgb(13, 202, 240);
            btnRegistrarMovimiento.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnRegistrarMovimiento.ForeColor = Color.White;
            btnRegistrarMovimiento.Location = new Point(0, 10);
            btnRegistrarMovimiento.Name = "btnRegistrarMovimiento";
            btnRegistrarMovimiento.ShadowDecoration.CustomizableEdges = customizableEdges6;
            btnRegistrarMovimiento.Size = new Size(318, 45);
            btnRegistrarMovimiento.TabIndex = 0;
            btnRegistrarMovimiento.Text = "REGISTRAR MOVIMIENTO";
            btnRegistrarMovimiento.Visible = false;
            btnRegistrarMovimiento.Click += btnRegistrarMovimiento_Click;
            // 
            // btnCerrarCaja
            // 
            btnCerrarCaja.BorderRadius = 8;
            btnCerrarCaja.CustomizableEdges = customizableEdges7;
            btnCerrarCaja.FillColor = Color.FromArgb(220, 53, 69);
            btnCerrarCaja.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnCerrarCaja.ForeColor = Color.White;
            btnCerrarCaja.Location = new Point(0, 65);
            btnCerrarCaja.Name = "btnCerrarCaja";
            btnCerrarCaja.ShadowDecoration.CustomizableEdges = customizableEdges8;
            btnCerrarCaja.Size = new Size(318, 50);
            btnCerrarCaja.TabIndex = 1;
            btnCerrarCaja.Text = "CERRAR CAJA";
            btnCerrarCaja.Click += btnCerrarCaja_Click;
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.FromArgb(30, 30, 30);
            headerPanel.Controls.Add(lblSaldoInicial);
            headerPanel.Controls.Add(txtSaldoInicial);
            headerPanel.Controls.Add(btnAbrirCaja);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(20, 85);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(1127, 70);
            headerPanel.TabIndex = 1;
            // 
            // lblSaldoInicial
            // 
            lblSaldoInicial.AutoSize = true;
            lblSaldoInicial.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSaldoInicial.ForeColor = Color.White;
            lblSaldoInicial.Location = new Point(20, 25);
            lblSaldoInicial.Name = "lblSaldoInicial";
            lblSaldoInicial.Size = new Size(96, 20);
            lblSaldoInicial.TabIndex = 0;
            lblSaldoInicial.Text = "Saldo Inicial:";
            // 
            // txtSaldoInicial
            // 
            txtSaldoInicial.BorderRadius = 8;
            txtSaldoInicial.CustomizableEdges = customizableEdges9;
            txtSaldoInicial.DefaultText = "";
            txtSaldoInicial.FillColor = Color.FromArgb(45, 45, 45);
            txtSaldoInicial.Font = new Font("Segoe UI", 9F);
            txtSaldoInicial.ForeColor = Color.White;
            txtSaldoInicial.Location = new Point(125, 17);
            txtSaldoInicial.Name = "txtSaldoInicial";
            txtSaldoInicial.PasswordChar = '\0';
            txtSaldoInicial.PlaceholderText = "";
            txtSaldoInicial.SelectedText = "";
            txtSaldoInicial.ShadowDecoration.CustomizableEdges = customizableEdges10;
            txtSaldoInicial.Size = new Size(200, 36);
            txtSaldoInicial.TabIndex = 1;
            txtSaldoInicial.TextAlign = HorizontalAlignment.Right;
            // 
            // btnAbrirCaja
            // 
            btnAbrirCaja.BorderRadius = 8;
            btnAbrirCaja.CustomizableEdges = customizableEdges11;
            btnAbrirCaja.FillColor = Color.FromArgb(46, 139, 87);
            btnAbrirCaja.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnAbrirCaja.ForeColor = Color.White;
            btnAbrirCaja.Location = new Point(340, 17);
            btnAbrirCaja.Name = "btnAbrirCaja";
            btnAbrirCaja.ShadowDecoration.CustomizableEdges = customizableEdges12;
            btnAbrirCaja.Size = new Size(180, 36);
            btnAbrirCaja.TabIndex = 2;
            btnAbrirCaja.Text = "APRIR CAJA";
            btnAbrirCaja.Click += btnAbrirCaja_Click;
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Dock = DockStyle.Top;
            titleLabel.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(46, 139, 87);
            titleLabel.Location = new Point(20, 20);
            titleLabel.Name = "titleLabel";
            titleLabel.Padding = new Padding(0, 0, 0, 20);
            titleLabel.Size = new Size(252, 65);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "Gestión de Caja";
            // 
            // frmCaja
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(20, 20, 20);
            ClientSize = new Size(1167, 808);
            Controls.Add(mainPanel);
            Name = "frmCaja";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestión de Caja";
            WindowState = FormWindowState.Maximized;
            Load += frmCaja_Load_1;
            mainPanel.ResumeLayout(false);
            mainPanel.PerformLayout();
            contentContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMovimientos).EndInit();
            rightPanel.ResumeLayout(false);
            pnlIndicadores.ResumeLayout(false);
            totalesContainer.ResumeLayout(false);
            pnlAjuste.ResumeLayout(false);
            pnlAjuste.PerformLayout();
            buttonsPanel.ResumeLayout(false);
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel mainPanel;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblSaldoInicial;
        private Guna.UI2.WinForms.Guna2TextBox txtSaldoInicial;
        private Guna.UI2.WinForms.Guna2Button btnAbrirCaja;
        private System.Windows.Forms.TableLayoutPanel contentContainer;
        private Guna.UI2.WinForms.Guna2DataGridView dgvMovimientos;
        private System.Windows.Forms.Panel rightPanel;
        private Guna.UI2.WinForms.Guna2Panel pnlIndicadores;
        private System.Windows.Forms.TableLayoutPanel totalesContainer;
        private System.Windows.Forms.Label lblTotalEfectivo;
        private System.Windows.Forms.Label lblTotalTransferencia;
        private System.Windows.Forms.Label lblTotalQR;
        private System.Windows.Forms.Label lblTotalDebito;
        private System.Windows.Forms.Label lblTotalCredito;
        private System.Windows.Forms.Label lblRentabilidad;
        private System.Windows.Forms.Panel pnlAjuste;
        private Guna.UI2.WinForms.Guna2CheckBox guna2CheckBox1;
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2TextBox txtMontoAjuste;
        private System.Windows.Forms.Panel buttonsPanel;
        private Guna.UI2.WinForms.Guna2Button btnRegistrarMovimiento;
        private Guna.UI2.WinForms.Guna2Button btnCerrarCaja;
    }
}