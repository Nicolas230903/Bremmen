namespace Markbal
{
    partial class frm_Reportes
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.GroupBox groupBoxFiltros;
        private System.Windows.Forms.Label lblDesde;
        private System.Windows.Forms.Label lblHasta;
        private System.Windows.Forms.DateTimePicker dtpDesde;
        private System.Windows.Forms.DateTimePicker dtpHasta;
        private System.Windows.Forms.Label lblCliente;
        private System.Windows.Forms.ComboBox cmbPersonas;
        private System.Windows.Forms.Label lblProducto;
        private System.Windows.Forms.ComboBox cmbProductos;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.ComboBox cmbEstado;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Button btnExportar;
        private System.Windows.Forms.DataGridView dgvReporte;
        private Guna.UI2.WinForms.Guna2ComboBox cmbDeposito;
        private System.Windows.Forms.Label lblDeposito;
        private Guna.UI2.WinForms.Guna2TextBox txtStockMinimo;
        private System.Windows.Forms.Label lblStockMin;
        private System.Windows.Forms.ComboBox cmbFechas;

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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            groupBoxFiltros = new GroupBox();
            txtTotalVentas = new Guna.UI2.WinForms.Guna2TextBox();
            lblTotal = new Label();
            cmbDeposito = new Guna.UI2.WinForms.Guna2ComboBox();
            lblDeposito = new Label();
            txtStockMinimo = new Guna.UI2.WinForms.Guna2TextBox();
            lblStockMin = new Label();
            cmbFechas = new ComboBox();
            lblDesde = new Label();
            dtpDesde = new DateTimePicker();
            lblHasta = new Label();
            dtpHasta = new DateTimePicker();
            lblCliente = new Label();
            cmbPersonas = new ComboBox();
            lblProducto = new Label();
            cmbProductos = new ComboBox();
            lblEstado = new Label();
            cmbEstado = new ComboBox();
            btnBuscar = new Button();
            btnExportar = new Button();
            dgvReporte = new DataGridView();
            txtBusqueda = new Guna.UI2.WinForms.Guna2TextBox();
            lblBusqueda = new Label();
            groupBoxFiltros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReporte).BeginInit();
            SuspendLayout();
            // 
            // groupBoxFiltros
            // 
            groupBoxFiltros.BackColor = Color.FromArgb(25, 25, 25);
            groupBoxFiltros.Controls.Add(txtTotalVentas);
            groupBoxFiltros.Controls.Add(lblTotal);
            groupBoxFiltros.Controls.Add(cmbDeposito);
            groupBoxFiltros.Controls.Add(lblDeposito);
            groupBoxFiltros.Controls.Add(txtStockMinimo);
            groupBoxFiltros.Controls.Add(lblStockMin);
            groupBoxFiltros.Controls.Add(cmbFechas);
            groupBoxFiltros.Controls.Add(lblDesde);
            groupBoxFiltros.Controls.Add(dtpDesde);
            groupBoxFiltros.Controls.Add(lblHasta);
            groupBoxFiltros.Controls.Add(dtpHasta);
            groupBoxFiltros.Controls.Add(lblCliente);
            groupBoxFiltros.Controls.Add(cmbPersonas);
            groupBoxFiltros.Controls.Add(lblProducto);
            groupBoxFiltros.Controls.Add(cmbProductos);
            groupBoxFiltros.Controls.Add(lblEstado);
            groupBoxFiltros.Controls.Add(cmbEstado);
            groupBoxFiltros.Controls.Add(btnBuscar);
            groupBoxFiltros.Controls.Add(btnExportar);
            groupBoxFiltros.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBoxFiltros.ForeColor = Color.SeaGreen;
            groupBoxFiltros.Location = new Point(0, 37);
            groupBoxFiltros.Margin = new Padding(4, 3, 4, 3);
            groupBoxFiltros.Name = "groupBoxFiltros";
            groupBoxFiltros.Padding = new Padding(23, 17, 23, 23);
            groupBoxFiltros.Size = new Size(1400, 162);
            groupBoxFiltros.TabIndex = 1;
            groupBoxFiltros.TabStop = false;
            groupBoxFiltros.Text = "🔍 Filtros de Búsqueda";
            // 
            // txtTotalVentas
            // 
            txtTotalVentas.BorderRadius = 8;
            txtTotalVentas.Cursor = Cursors.IBeam;
            txtTotalVentas.CustomizableEdges = customizableEdges1;
            txtTotalVentas.DefaultText = "";
            txtTotalVentas.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtTotalVentas.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtTotalVentas.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtTotalVentas.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtTotalVentas.FocusedState.BorderColor = Color.FromArgb(74, 144, 226);
            txtTotalVentas.Font = new Font("Microsoft Sans Serif", 11F);
            txtTotalVentas.ForeColor = Color.LimeGreen;
            txtTotalVentas.HoverState.BorderColor = Color.FromArgb(74, 144, 226);
            txtTotalVentas.Location = new Point(978, 115);
            txtTotalVentas.Margin = new Padding(5, 4, 5, 4);
            txtTotalVentas.Name = "txtTotalVentas";
            txtTotalVentas.PasswordChar = '\0';
            txtTotalVentas.PlaceholderForeColor = Color.LimeGreen;
            txtTotalVentas.PlaceholderText = "0";
            txtTotalVentas.SelectedText = "";
            txtTotalVentas.ShadowDecoration.CustomizableEdges = customizableEdges2;
            txtTotalVentas.Size = new Size(180, 35);
            txtTotalVentas.TabIndex = 18;
            txtTotalVentas.TextAlign = HorizontalAlignment.Right;
            txtTotalVentas.Visible = false;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.ForeColor = Color.White;
            lblTotal.Location = new Point(968, 92);
            lblTotal.Margin = new Padding(4, 0, 4, 0);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(110, 19);
            lblTotal.TabIndex = 17;
            lblTotal.Text = "TOTAL VENTAS:";
            lblTotal.Visible = false;
            // 
            // cmbDeposito
            // 
            cmbDeposito.BackColor = Color.Transparent;
            cmbDeposito.BorderRadius = 8;
            cmbDeposito.CustomizableEdges = customizableEdges3;
            cmbDeposito.DrawMode = DrawMode.OwnerDrawFixed;
            cmbDeposito.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDeposito.FocusedColor = Color.FromArgb(74, 144, 226);
            cmbDeposito.FocusedState.BorderColor = Color.FromArgb(74, 144, 226);
            cmbDeposito.Font = new Font("Microsoft Sans Serif", 11F);
            cmbDeposito.ForeColor = Color.Black;
            cmbDeposito.ItemHeight = 20;
            cmbDeposito.Items.AddRange(new object[] { "Deposito", "Local", "Seleccione..." });
            cmbDeposito.Location = new Point(761, 116);
            cmbDeposito.Margin = new Padding(4, 3, 4, 3);
            cmbDeposito.Name = "cmbDeposito";
            cmbDeposito.ShadowDecoration.CustomizableEdges = customizableEdges4;
            cmbDeposito.Size = new Size(174, 26);
            cmbDeposito.TabIndex = 14;
            cmbDeposito.Visible = false;
            cmbDeposito.SelectedIndexChanged += cmbDeposito_SelectedIndexChanged;
            // 
            // lblDeposito
            // 
            lblDeposito.AutoSize = true;
            lblDeposito.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDeposito.ForeColor = Color.White;
            lblDeposito.Location = new Point(761, 92);
            lblDeposito.Margin = new Padding(4, 0, 4, 0);
            lblDeposito.Name = "lblDeposito";
            lblDeposito.Size = new Size(73, 19);
            lblDeposito.TabIndex = 13;
            lblDeposito.Text = "Depósito:";
            lblDeposito.Visible = false;
            // 
            // txtStockMinimo
            // 
            txtStockMinimo.BorderRadius = 8;
            txtStockMinimo.Cursor = Cursors.IBeam;
            txtStockMinimo.CustomizableEdges = customizableEdges5;
            txtStockMinimo.DefaultText = "";
            txtStockMinimo.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtStockMinimo.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtStockMinimo.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtStockMinimo.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtStockMinimo.FocusedState.BorderColor = Color.FromArgb(74, 144, 226);
            txtStockMinimo.Font = new Font("Microsoft Sans Serif", 11F);
            txtStockMinimo.ForeColor = Color.Black;
            txtStockMinimo.HoverState.BorderColor = Color.FromArgb(74, 144, 226);
            txtStockMinimo.Location = new Point(548, 115);
            txtStockMinimo.Margin = new Padding(5, 4, 5, 4);
            txtStockMinimo.Name = "txtStockMinimo";
            txtStockMinimo.PasswordChar = '\0';
            txtStockMinimo.PlaceholderForeColor = Color.Black;
            txtStockMinimo.PlaceholderText = "5";
            txtStockMinimo.SelectedText = "";
            txtStockMinimo.ShadowDecoration.CustomizableEdges = customizableEdges6;
            txtStockMinimo.Size = new Size(180, 35);
            txtStockMinimo.TabIndex = 12;
            txtStockMinimo.TextAlign = HorizontalAlignment.Right;
            txtStockMinimo.Visible = false;
            txtStockMinimo.TextChanged += txtStockMinimo_TextChanged;
            // 
            // lblStockMin
            // 
            lblStockMin.AutoSize = true;
            lblStockMin.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStockMin.ForeColor = Color.White;
            lblStockMin.Location = new Point(548, 92);
            lblStockMin.Margin = new Padding(4, 0, 4, 0);
            lblStockMin.Name = "lblStockMin";
            lblStockMin.Size = new Size(83, 19);
            lblStockMin.TabIndex = 11;
            lblStockMin.Text = "Stock Mín.:";
            lblStockMin.Visible = false;
            // 
            // cmbFechas
            // 
            cmbFechas.BackColor = Color.White;
            cmbFechas.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFechas.FlatStyle = FlatStyle.Popup;
            cmbFechas.Font = new Font("Microsoft Sans Serif", 11F);
            cmbFechas.FormattingEnabled = true;
            cmbFechas.Location = new Point(35, 52);
            cmbFechas.Margin = new Padding(4, 3, 4, 3);
            cmbFechas.Name = "cmbFechas";
            cmbFechas.Size = new Size(209, 26);
            cmbFechas.TabIndex = 0;
            cmbFechas.SelectedIndexChanged += cmbFechas_SelectedIndexChanged_1;
            // 
            // lblDesde
            // 
            lblDesde.AutoSize = true;
            lblDesde.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDesde.ForeColor = Color.White;
            lblDesde.Location = new Point(268, 29);
            lblDesde.Margin = new Padding(4, 0, 4, 0);
            lblDesde.Name = "lblDesde";
            lblDesde.Size = new Size(54, 19);
            lblDesde.TabIndex = 1;
            lblDesde.Text = "Desde:";
            // 
            // dtpDesde
            // 
            dtpDesde.Font = new Font("Microsoft Sans Serif", 11F);
            dtpDesde.Format = DateTimePickerFormat.Short;
            dtpDesde.Location = new Point(268, 52);
            dtpDesde.Margin = new Padding(4, 3, 4, 3);
            dtpDesde.Name = "dtpDesde";
            dtpDesde.Size = new Size(163, 24);
            dtpDesde.TabIndex = 2;
            dtpDesde.ValueChanged += dtpDesde_ValueChanged;
            // 
            // lblHasta
            // 
            lblHasta.AutoSize = true;
            lblHasta.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHasta.ForeColor = Color.White;
            lblHasta.Location = new Point(455, 29);
            lblHasta.Margin = new Padding(4, 0, 4, 0);
            lblHasta.Name = "lblHasta";
            lblHasta.Size = new Size(51, 19);
            lblHasta.TabIndex = 3;
            lblHasta.Text = "Hasta:";
            // 
            // dtpHasta
            // 
            dtpHasta.Font = new Font("Microsoft Sans Serif", 11F);
            dtpHasta.Format = DateTimePickerFormat.Short;
            dtpHasta.Location = new Point(455, 52);
            dtpHasta.Margin = new Padding(4, 3, 4, 3);
            dtpHasta.Name = "dtpHasta";
            dtpHasta.Size = new Size(163, 24);
            dtpHasta.TabIndex = 4;
            dtpHasta.ValueChanged += dtpHasta_ValueChanged;
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCliente.ForeColor = Color.White;
            lblCliente.Location = new Point(642, 29);
            lblCliente.Margin = new Padding(4, 0, 4, 0);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(59, 19);
            lblCliente.TabIndex = 5;
            lblCliente.Text = "Cliente:";
            // 
            // cmbPersonas
            // 
            cmbPersonas.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPersonas.FlatStyle = FlatStyle.Popup;
            cmbPersonas.Font = new Font("Microsoft Sans Serif", 11F);
            cmbPersonas.FormattingEnabled = true;
            cmbPersonas.ItemHeight = 18;
            cmbPersonas.Items.AddRange(new object[] { "Todos los clientes..." });
            cmbPersonas.Location = new Point(642, 52);
            cmbPersonas.Margin = new Padding(4, 3, 4, 3);
            cmbPersonas.Name = "cmbPersonas";
            cmbPersonas.Size = new Size(424, 26);
            cmbPersonas.TabIndex = 6;
            cmbPersonas.SelectedIndexChanged += cmbPersonas_SelectedIndexChanged;
            // 
            // lblProducto
            // 
            lblProducto.AutoSize = true;
            lblProducto.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProducto.ForeColor = Color.White;
            lblProducto.Location = new Point(35, 92);
            lblProducto.Margin = new Padding(4, 0, 4, 0);
            lblProducto.Name = "lblProducto";
            lblProducto.Size = new Size(75, 19);
            lblProducto.TabIndex = 7;
            lblProducto.Text = "Producto:";
            // 
            // cmbProductos
            // 
            cmbProductos.BackColor = Color.White;
            cmbProductos.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProductos.FlatStyle = FlatStyle.Popup;
            cmbProductos.Font = new Font("Microsoft Sans Serif", 11F);
            cmbProductos.IntegralHeight = false;
            cmbProductos.Items.AddRange(new object[] { "Todos los productos..." });
            cmbProductos.Location = new Point(35, 115);
            cmbProductos.Margin = new Padding(4, 3, 4, 3);
            cmbProductos.Name = "cmbProductos";
            cmbProductos.Size = new Size(291, 26);
            cmbProductos.TabIndex = 8;
            cmbProductos.SelectedIndexChanged += cmbProductos_SelectedIndexChanged;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEstado.ForeColor = Color.White;
            lblEstado.Location = new Point(350, 92);
            lblEstado.Margin = new Padding(4, 0, 4, 0);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(57, 19);
            lblEstado.TabIndex = 9;
            lblEstado.Text = "Estado:";
            // 
            // cmbEstado
            // 
            cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstado.Font = new Font("Microsoft Sans Serif", 11F);
            cmbEstado.FormattingEnabled = true;
            cmbEstado.Items.AddRange(new object[] { "Todos", "PENDIENTES", "TICKETEADOS", "EMITIDOS" });
            cmbEstado.Location = new Point(350, 115);
            cmbEstado.Margin = new Padding(4, 3, 4, 3);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(174, 26);
            cmbEstado.TabIndex = 10;
            cmbEstado.SelectedIndexChanged += cmbEstado_SelectedIndexChanged;
            // 
            // btnBuscar
            // 
            btnBuscar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBuscar.BackColor = Color.FromArgb(40, 167, 69);
            btnBuscar.FlatAppearance.BorderSize = 0;
            btnBuscar.FlatStyle = FlatStyle.Flat;
            btnBuscar.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBuscar.ForeColor = Color.White;
            btnBuscar.Location = new Point(1245, 92);
            btnBuscar.Margin = new Padding(4, 3, 4, 3);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(128, 40);
            btnBuscar.TabIndex = 15;
            btnBuscar.Text = "🔍 Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Visible = false;
            btnBuscar.Click += btnBuscar_Click_1;
            // 
            // btnExportar
            // 
            btnExportar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExportar.BackColor = Color.FromArgb(255, 193, 7);
            btnExportar.FlatAppearance.BorderSize = 0;
            btnExportar.FlatStyle = FlatStyle.Flat;
            btnExportar.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExportar.ForeColor = Color.FromArgb(33, 37, 41);
            btnExportar.Location = new Point(1245, 29);
            btnExportar.Margin = new Padding(4, 3, 4, 3);
            btnExportar.Name = "btnExportar";
            btnExportar.Size = new Size(128, 40);
            btnExportar.TabIndex = 16;
            btnExportar.Text = "📊 Exportar";
            btnExportar.UseVisualStyleBackColor = false;
            btnExportar.Click += btnExportar_Click_1;
            // 
            // dgvReporte
            // 
            dgvReporte.AllowUserToAddRows = false;
            dgvReporte.AllowUserToDeleteRows = false;
            dgvReporte.BackgroundColor = Color.FromArgb(30, 30, 30);
            dgvReporte.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.SeaGreen;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(74, 144, 226);
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvReporte.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvReporte.ColumnHeadersHeight = 45;
            dgvReporte.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(71, 85, 105);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(71, 85, 105);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvReporte.DefaultCellStyle = dataGridViewCellStyle2;
            dgvReporte.EnableHeadersVisualStyles = false;
            dgvReporte.GridColor = Color.FromArgb(50, 50, 50);
            dgvReporte.Location = new Point(0, 205);
            dgvReporte.Margin = new Padding(4, 3, 4, 3);
            dgvReporte.Name = "dgvReporte";
            dgvReporte.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvReporte.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvReporte.RowHeadersVisible = false;
            dgvReporte.RowTemplate.Height = 35;
            dgvReporte.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReporte.Size = new Size(1400, 603);
            dgvReporte.TabIndex = 17;
            // 
            // txtBusqueda
            // 
            txtBusqueda.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtBusqueda.BorderRadius = 8;
            txtBusqueda.CustomizableEdges = customizableEdges7;
            txtBusqueda.DefaultText = "";
            txtBusqueda.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtBusqueda.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtBusqueda.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtBusqueda.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtBusqueda.FillColor = Color.FromArgb(40, 40, 40);
            txtBusqueda.FocusedState.BorderColor = Color.FromArgb(70, 180, 100);
            txtBusqueda.Font = new Font("Segoe UI", 10F);
            txtBusqueda.ForeColor = Color.White;
            txtBusqueda.HoverState.BorderColor = Color.FromArgb(70, 180, 100);
            txtBusqueda.Location = new Point(372, 4);
            txtBusqueda.Margin = new Padding(4);
            txtBusqueda.Name = "txtBusqueda";
            txtBusqueda.PasswordChar = '\0';
            txtBusqueda.PlaceholderText = "Buscar por código, descripción, etc.";
            txtBusqueda.SelectedText = "";
            txtBusqueda.ShadowDecoration.CustomizableEdges = customizableEdges8;
            txtBusqueda.Size = new Size(575, 36);
            txtBusqueda.TabIndex = 18;
            txtBusqueda.TextChanged += txtBusqueda_TextChanged;
            // 
            // lblBusqueda
            // 
            lblBusqueda.AutoSize = true;
            lblBusqueda.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBusqueda.ForeColor = Color.FromArgb(160, 200, 160);
            lblBusqueda.Location = new Point(232, 9);
            lblBusqueda.Name = "lblBusqueda";
            lblBusqueda.Size = new Size(133, 20);
            lblBusqueda.TabIndex = 19;
            lblBusqueda.Text = "Filtro de Búsqueda";
            // 
            // frm_Reportes
            // 
            AutoScaleMode = AutoScaleMode.None;
            AutoSize = true;
            BackColor = Color.FromArgb(30, 30, 30);
            ClientSize = new Size(1626, 808);
            Controls.Add(txtBusqueda);
            Controls.Add(lblBusqueda);
            Controls.Add(dgvReporte);
            Controls.Add(groupBoxFiltros);
            Margin = new Padding(4, 3, 4, 3);
            MinimumSize = new Size(1192, 686);
            Name = "frm_Reportes";
            Text = "Reportes - Diseño Mejorado";
            WindowState = FormWindowState.Maximized;
            Load += frm_Reportes_Load;
            groupBoxFiltros.ResumeLayout(false);
            groupBoxFiltros.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReporte).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTotal;
        private Guna.UI2.WinForms.Guna2TextBox txtTotalVentas;
        private Guna.UI2.WinForms.Guna2TextBox txtBusqueda;
        private Label lblBusqueda;
    }
}

