namespace VACC
{
    partial class FrmReportes
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            panelFiltros = new Panel();
            btnExportar = new Button();
            cmbDeposito = new Guna.UI2.WinForms.Guna2ComboBox();
            txtStockMinimo = new Guna.UI2.WinForms.Guna2TextBox();
            cmbProductos = new ComboBox();
            cmbEstado = new ComboBox();
            cmbPersonas = new ComboBox();
            dtpDesde = new DateTimePicker();
            dtpHasta = new DateTimePicker();
            lblDeposito = new Label();
            lblStockMin = new Label();
            lblCliente = new Label();
            lblProducto = new Label();
            lblEstado = new Label();
            lblHasta = new Label();
            lblDesde = new Label();
            cmbFechas = new Guna.UI2.WinForms.Guna2ComboBox();
            panelHeader = new Panel();
            txtBusquedaCliente = new Guna.UI2.WinForms.Guna2TextBox();
            label9 = new Label();
            labelHeader = new Label();
            dgvReporte = new Guna.UI2.WinForms.Guna2DataGridView();
            panelFooter = new Panel();
            txtImportePago = new Guna.UI2.WinForms.Guna2TextBox();
            lblTotal = new Label();
            panel1 = new Panel();
            panelFiltros.SuspendLayout();
            panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReporte).BeginInit();
            panelFooter.SuspendLayout();
            SuspendLayout();
            // 
            // panelFiltros
            // 
            panelFiltros.BackColor = Color.FromArgb(25, 25, 25);
            panelFiltros.Controls.Add(btnExportar);
            panelFiltros.Controls.Add(cmbDeposito);
            panelFiltros.Controls.Add(txtStockMinimo);
            panelFiltros.Controls.Add(cmbProductos);
            panelFiltros.Controls.Add(cmbEstado);
            panelFiltros.Controls.Add(cmbPersonas);
            panelFiltros.Controls.Add(dtpDesde);
            panelFiltros.Controls.Add(dtpHasta);
            panelFiltros.Controls.Add(lblDeposito);
            panelFiltros.Controls.Add(lblStockMin);
            panelFiltros.Controls.Add(lblCliente);
            panelFiltros.Controls.Add(lblProducto);
            panelFiltros.Controls.Add(lblEstado);
            panelFiltros.Controls.Add(lblHasta);
            panelFiltros.Controls.Add(lblDesde);
            panelFiltros.Controls.Add(cmbFechas);
            panelFiltros.Dock = DockStyle.Top;
            panelFiltros.Location = new Point(0, 45);
            panelFiltros.Name = "panelFiltros";
            panelFiltros.Size = new Size(1698, 164);
            panelFiltros.TabIndex = 30;
            // 
            // btnExportar
            // 
            btnExportar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExportar.BackColor = Color.FromArgb(255, 193, 7);
            btnExportar.FlatAppearance.BorderSize = 0;
            btnExportar.FlatStyle = FlatStyle.Flat;
            btnExportar.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExportar.ForeColor = Color.FromArgb(33, 37, 41);
            btnExportar.Location = new Point(859, 23);
            btnExportar.Margin = new Padding(4, 3, 4, 3);
            btnExportar.Name = "btnExportar";
            btnExportar.Size = new Size(128, 40);
            btnExportar.TabIndex = 39;
            btnExportar.Text = "📊 Exportar";
            btnExportar.UseVisualStyleBackColor = false;
            btnExportar.Click += btnExportar_Click;
            // 
            // cmbDeposito
            // 
            cmbDeposito.BackColor = Color.Transparent;
            cmbDeposito.BorderRadius = 8;
            cmbDeposito.CustomizableEdges = customizableEdges1;
            cmbDeposito.DrawMode = DrawMode.OwnerDrawFixed;
            cmbDeposito.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDeposito.FocusedColor = Color.FromArgb(74, 144, 226);
            cmbDeposito.FocusedState.BorderColor = Color.FromArgb(74, 144, 226);
            cmbDeposito.Font = new Font("Microsoft Sans Serif", 11F);
            cmbDeposito.ForeColor = Color.Black;
            cmbDeposito.ItemHeight = 20;
            cmbDeposito.Items.AddRange(new object[] { "Deposito", "Local", "Seleccione..." });
            cmbDeposito.Location = new Point(739, 112);
            cmbDeposito.Margin = new Padding(4, 3, 4, 3);
            cmbDeposito.Name = "cmbDeposito";
            cmbDeposito.ShadowDecoration.CustomizableEdges = customizableEdges2;
            cmbDeposito.Size = new Size(174, 26);
            cmbDeposito.TabIndex = 38;
            cmbDeposito.Visible = false;
            cmbDeposito.SelectedIndexChanged += cmbDeposito_SelectedIndexChanged;
            // 
            // txtStockMinimo
            // 
            txtStockMinimo.BorderRadius = 8;
            txtStockMinimo.Cursor = Cursors.IBeam;
            txtStockMinimo.CustomizableEdges = customizableEdges3;
            txtStockMinimo.DefaultText = "";
            txtStockMinimo.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtStockMinimo.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtStockMinimo.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtStockMinimo.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtStockMinimo.FocusedState.BorderColor = Color.FromArgb(74, 144, 226);
            txtStockMinimo.Font = new Font("Microsoft Sans Serif", 11F);
            txtStockMinimo.ForeColor = Color.Black;
            txtStockMinimo.HoverState.BorderColor = Color.FromArgb(74, 144, 226);
            txtStockMinimo.Location = new Point(526, 111);
            txtStockMinimo.Margin = new Padding(5, 4, 5, 4);
            txtStockMinimo.Name = "txtStockMinimo";
            txtStockMinimo.PasswordChar = '\0';
            txtStockMinimo.PlaceholderForeColor = Color.Black;
            txtStockMinimo.PlaceholderText = "5";
            txtStockMinimo.SelectedText = "";
            txtStockMinimo.ShadowDecoration.CustomizableEdges = customizableEdges4;
            txtStockMinimo.Size = new Size(180, 35);
            txtStockMinimo.TabIndex = 37;
            txtStockMinimo.TextAlign = HorizontalAlignment.Right;
            txtStockMinimo.Visible = false;
            txtStockMinimo.TextChanged += txtStockMinimo_TextChanged;
            // 
            // cmbProductos
            // 
            cmbProductos.BackColor = Color.White;
            cmbProductos.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProductos.FlatStyle = FlatStyle.Popup;
            cmbProductos.Font = new Font("Microsoft Sans Serif", 11F);
            cmbProductos.IntegralHeight = false;
            cmbProductos.Items.AddRange(new object[] { "Todos los productos..." });
            cmbProductos.Location = new Point(13, 111);
            cmbProductos.Margin = new Padding(4, 3, 4, 3);
            cmbProductos.Name = "cmbProductos";
            cmbProductos.Size = new Size(291, 26);
            cmbProductos.TabIndex = 35;
            cmbProductos.SelectedIndexChanged += cmbProductos_SelectedIndexChanged;
            // 
            // cmbEstado
            // 
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.Font = new Font("Microsoft Sans Serif", 11F);
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Items.AddRange(new object[] { "Todos", "PENDIENTES", "TICKETEADOS", "EMITIDOS" });
            cmbEstado.Location = new Point(328, 111);
            cmbEstado.Margin = new Padding(4, 3, 4, 3);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(174, 26);
            cmbEstado.TabIndex = 36;
            cmbEstado.SelectedIndexChanged += cmbEstado_SelectedIndexChanged;
            // 
            // cmbPersonas
            // 
            cmbPersonas.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPersonas.FlatStyle = FlatStyle.Popup;
            cmbPersonas.Font = new Font("Microsoft Sans Serif", 11F);
            cmbPersonas.FormattingEnabled = true;
            cmbPersonas.ItemHeight = 18;
            cmbPersonas.Items.AddRange(new object[] { "Todos los clientes..." });
            cmbPersonas.Location = new Point(625, 27);
            cmbPersonas.Margin = new Padding(4, 3, 4, 3);
            cmbPersonas.Name = "cmbPersonas";
            cmbPersonas.Size = new Size(214, 26);
            cmbPersonas.TabIndex = 34;
            cmbPersonas.SelectedIndexChanged += cmbPersonas_SelectedIndexChanged;
            // 
            // dtpDesde
            // 
            dtpDesde.Font = new Font("Microsoft Sans Serif", 11F);
            dtpDesde.Format = DateTimePickerFormat.Short;
            dtpDesde.Location = new Point(237, 29);
            dtpDesde.Margin = new Padding(4, 3, 4, 3);
            dtpDesde.Name = "dtpDesde";
            dtpDesde.Size = new Size(163, 24);
            dtpDesde.TabIndex = 32;
            dtpDesde.ValueChanged += dtpDesde_ValueChanged;
            // 
            // dtpHasta
            // 
            dtpHasta.Font = new Font("Microsoft Sans Serif", 11F);
            dtpHasta.Format = DateTimePickerFormat.Short;
            dtpHasta.Location = new Point(424, 29);
            dtpHasta.Margin = new Padding(4, 3, 4, 3);
            dtpHasta.Name = "dtpHasta";
            dtpHasta.Size = new Size(163, 24);
            dtpHasta.TabIndex = 33;
            dtpHasta.ValueChanged += dtpHasta_ValueChanged;
            // 
            // lblDeposito
            // 
            lblDeposito.AutoSize = true;
            lblDeposito.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDeposito.ForeColor = Color.White;
            lblDeposito.Location = new Point(739, 76);
            lblDeposito.Margin = new Padding(4, 0, 4, 0);
            lblDeposito.Name = "lblDeposito";
            lblDeposito.Size = new Size(73, 19);
            lblDeposito.TabIndex = 31;
            lblDeposito.Text = "Depósito:";
            lblDeposito.Visible = false;
            // 
            // lblStockMin
            // 
            lblStockMin.AutoSize = true;
            lblStockMin.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStockMin.ForeColor = Color.White;
            lblStockMin.Location = new Point(526, 76);
            lblStockMin.Margin = new Padding(4, 0, 4, 0);
            lblStockMin.Name = "lblStockMin";
            lblStockMin.Size = new Size(83, 19);
            lblStockMin.TabIndex = 30;
            lblStockMin.Text = "Stock Mín.:";
            lblStockMin.Visible = false;
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCliente.ForeColor = Color.White;
            lblCliente.Location = new Point(625, 5);
            lblCliente.Margin = new Padding(4, 0, 4, 0);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(59, 19);
            lblCliente.TabIndex = 27;
            lblCliente.Text = "Cliente:";
            // 
            // lblProducto
            // 
            lblProducto.AutoSize = true;
            lblProducto.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProducto.ForeColor = Color.White;
            lblProducto.Location = new Point(12, 76);
            lblProducto.Margin = new Padding(4, 0, 4, 0);
            lblProducto.Name = "lblProducto";
            lblProducto.Size = new Size(75, 19);
            lblProducto.TabIndex = 28;
            lblProducto.Text = "Producto:";
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEstado.ForeColor = Color.White;
            lblEstado.Location = new Point(328, 76);
            lblEstado.Margin = new Padding(4, 0, 4, 0);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(57, 19);
            lblEstado.TabIndex = 29;
            lblEstado.Text = "Estado:";
            // 
            // lblHasta
            // 
            lblHasta.AutoSize = true;
            lblHasta.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHasta.ForeColor = Color.White;
            lblHasta.Location = new Point(424, 7);
            lblHasta.Margin = new Padding(4, 0, 4, 0);
            lblHasta.Name = "lblHasta";
            lblHasta.Size = new Size(47, 19);
            lblHasta.TabIndex = 26;
            lblHasta.Text = "Hasta";
            // 
            // lblDesde
            // 
            lblDesde.AutoSize = true;
            lblDesde.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDesde.ForeColor = Color.White;
            lblDesde.Location = new Point(237, 7);
            lblDesde.Margin = new Padding(4, 0, 4, 0);
            lblDesde.Name = "lblDesde";
            lblDesde.Size = new Size(54, 19);
            lblDesde.TabIndex = 25;
            lblDesde.Text = "Desde:";
            // 
            // cmbFechas
            // 
            cmbFechas.BackColor = Color.Transparent;
            cmbFechas.BorderRadius = 5;
            cmbFechas.CustomizableEdges = customizableEdges5;
            cmbFechas.DrawMode = DrawMode.OwnerDrawFixed;
            cmbFechas.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFechas.FillColor = Color.FromArgb(40, 40, 40);
            cmbFechas.FocusedColor = Color.Empty;
            cmbFechas.Font = new Font("Segoe UI", 10F);
            cmbFechas.ForeColor = Color.White;
            cmbFechas.ItemHeight = 24;
            cmbFechas.Location = new Point(13, 29);
            cmbFechas.Name = "cmbFechas";
            cmbFechas.ShadowDecoration.CustomizableEdges = customizableEdges6;
            cmbFechas.Size = new Size(190, 30);
            cmbFechas.TabIndex = 0;
            cmbFechas.SelectedIndexChanged += cmbFechas_SelectedIndexChanged;
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(46, 139, 87);
            panelHeader.Controls.Add(txtBusquedaCliente);
            panelHeader.Controls.Add(label9);
            panelHeader.Controls.Add(labelHeader);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1698, 45);
            panelHeader.TabIndex = 29;
            // 
            // txtBusquedaCliente
            // 
            txtBusquedaCliente.BorderRadius = 5;
            txtBusquedaCliente.CustomizableEdges = customizableEdges7;
            txtBusquedaCliente.DefaultText = "";
            txtBusquedaCliente.FillColor = Color.FromArgb(45, 45, 45);
            txtBusquedaCliente.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            txtBusquedaCliente.ForeColor = Color.FromArgb(70, 180, 100);
            txtBusquedaCliente.Location = new Point(355, 9);
            txtBusquedaCliente.Name = "txtBusquedaCliente";
            txtBusquedaCliente.PasswordChar = '\0';
            txtBusquedaCliente.PlaceholderText = "Buscar por código, descripción, etc.";
            txtBusquedaCliente.SelectedText = "";
            txtBusquedaCliente.ShadowDecoration.CustomizableEdges = customizableEdges8;
            txtBusquedaCliente.Size = new Size(341, 30);
            txtBusquedaCliente.TabIndex = 23;
            txtBusquedaCliente.TextChanged += txtBusquedaCliente_TextChanged;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label9.ForeColor = Color.White;
            label9.Location = new Point(170, 9);
            label9.Name = "label9";
            label9.Size = new Size(179, 25);
            label9.TabIndex = 1;
            label9.Text = "Filtro de Busqueda";
            // 
            // labelHeader
            // 
            labelHeader.AutoSize = true;
            labelHeader.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            labelHeader.ForeColor = Color.White;
            labelHeader.Location = new Point(12, 9);
            labelHeader.Name = "labelHeader";
            labelHeader.Size = new Size(104, 25);
            labelHeader.TabIndex = 0;
            labelHeader.Text = "REPORTES";
            // 
            // dgvReporte
            // 
            dgvReporte.AllowUserToAddRows = false;
            dgvReporte.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(40, 40, 40);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dgvReporte.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvReporte.BackgroundColor = Color.FromArgb(30, 30, 30);
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(46, 139, 87);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvReporte.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvReporte.ColumnHeadersHeight = 35;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(30, 30, 30);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle3.ForeColor = Color.Gainsboro;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(70, 180, 100);
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvReporte.DefaultCellStyle = dataGridViewCellStyle3;
            dgvReporte.Dock = DockStyle.Fill;
            dgvReporte.GridColor = Color.FromArgb(50, 50, 50);
            dgvReporte.Location = new Point(0, 209);
            dgvReporte.Name = "dgvReporte";
            dgvReporte.ReadOnly = true;
            dgvReporte.RowHeadersVisible = false;
            dgvReporte.Size = new Size(1698, 397);
            dgvReporte.TabIndex = 28;
            dgvReporte.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            dgvReporte.ThemeStyle.AlternatingRowsStyle.Font = null;
            dgvReporte.ThemeStyle.AlternatingRowsStyle.ForeColor = Color.Empty;
            dgvReporte.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = Color.Empty;
            dgvReporte.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = Color.Empty;
            dgvReporte.ThemeStyle.BackColor = Color.FromArgb(30, 30, 30);
            dgvReporte.ThemeStyle.GridColor = Color.FromArgb(50, 50, 50);
            dgvReporte.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(100, 88, 255);
            dgvReporte.ThemeStyle.HeaderStyle.BorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvReporte.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 9F);
            dgvReporte.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            dgvReporte.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvReporte.ThemeStyle.HeaderStyle.Height = 35;
            dgvReporte.ThemeStyle.ReadOnly = true;
            dgvReporte.ThemeStyle.RowsStyle.BackColor = Color.White;
            dgvReporte.ThemeStyle.RowsStyle.BorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvReporte.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 9F);
            dgvReporte.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(71, 69, 94);
            dgvReporte.ThemeStyle.RowsStyle.Height = 25;
            dgvReporte.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dgvReporte.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(71, 69, 94);
            // 
            // panelFooter
            // 
            panelFooter.BackColor = Color.FromArgb(35, 35, 35);
            panelFooter.Controls.Add(txtImportePago);
            panelFooter.Controls.Add(lblTotal);
            panelFooter.Dock = DockStyle.Bottom;
            panelFooter.Location = new Point(0, 606);
            panelFooter.Name = "panelFooter";
            panelFooter.Size = new Size(1698, 89);
            panelFooter.TabIndex = 31;
            // 
            // txtImportePago
            // 
            txtImportePago.BorderRadius = 5;
            txtImportePago.CustomizableEdges = customizableEdges9;
            txtImportePago.DefaultText = "";
            txtImportePago.FillColor = Color.FromArgb(45, 45, 45);
            txtImportePago.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            txtImportePago.ForeColor = Color.FromArgb(70, 180, 100);
            txtImportePago.Location = new Point(13, 34);
            txtImportePago.Margin = new Padding(4, 5, 4, 5);
            txtImportePago.Name = "txtImportePago";
            txtImportePago.PasswordChar = '\0';
            txtImportePago.PlaceholderText = "$0.00";
            txtImportePago.ReadOnly = true;
            txtImportePago.SelectedText = "";
            txtImportePago.ShadowDecoration.CustomizableEdges = customizableEdges10;
            txtImportePago.Size = new Size(447, 46);
            txtImportePago.TabIndex = 6;
            txtImportePago.TextAlign = HorizontalAlignment.Right;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.ForeColor = Color.White;
            lblTotal.Location = new Point(12, 11);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(89, 15);
            lblTotal.TabIndex = 5;
            lblTotal.Text = "TOTAL VENTAS:";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(35, 35, 35);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 209);
            panel1.Name = "panel1";
            panel1.Size = new Size(1698, 397);
            panel1.TabIndex = 32;
            // 
            // FrmReportes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1698, 695);
            Controls.Add(dgvReporte);
            Controls.Add(panel1);
            Controls.Add(panelFiltros);
            Controls.Add(panelHeader);
            Controls.Add(panelFooter);
            Name = "FrmReportes";
            Text = "FrmReportes";
            Load += FrmReportes_Load;
            panelFiltros.ResumeLayout(false);
            panelFiltros.PerformLayout();
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReporte).EndInit();
            panelFooter.ResumeLayout(false);
            panelFooter.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelFiltros;
        private Panel panelHeader;
        private Guna.UI2.WinForms.Guna2TextBox txtBusquedaCliente;
        private Label label9;
        private Label labelHeader;
        private Guna.UI2.WinForms.Guna2ComboBox cmbFechas;
        private Guna.UI2.WinForms.Guna2DataGridView dgvReporte;
        private Panel panelFooter;
        private Guna.UI2.WinForms.Guna2TextBox txtImportePago;
        private Label lblTotal;
        private Label lblHasta;
        private Label lblDesde;
        private Label lblDeposito;
        private Label lblStockMin;
        private Label lblCliente;
        private Label lblProducto;
        private Label lblEstado;
        private DateTimePicker dtpDesde;
        private DateTimePicker dtpHasta;
        private ComboBox cmbPersonas;
        private Guna.UI2.WinForms.Guna2ComboBox cmbDeposito;
        private Guna.UI2.WinForms.Guna2TextBox txtStockMinimo;
        private ComboBox cmbProductos;
        private ComboBox cmbEstado;
        private Button btnExportar;
        private Panel panel1;
    }
}