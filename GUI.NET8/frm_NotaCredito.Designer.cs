namespace Markbal
{
    partial class frm_NotaCredito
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            mainPanel = new Panel();
            mainContainer = new TableLayoutPanel();
            headerPanel = new Panel();
            headerContainer = new TableLayoutPanel();
            searchPanel = new Panel();
            label2 = new Label();
            txtBusquedaCliente = new TextBox();
            clientInfoPanel = new Panel();
            clientInfoContainer = new TableLayoutPanel();
            cmbClientes = new Guna.UI2.WinForms.Guna2ComboBox();
            clientDetailsContainer = new TableLayoutPanel();
            codePanel = new Panel();
            label8 = new Label();
            txtCodigoCliente = new TextBox();
            dniPanel = new Panel();
            lblDni = new Label();
            txtDNI = new TextBox();
            razonPanel = new Panel();
            lblRazonSocial = new Label();
            txtRazonSocial = new TextBox();
            contentPanel = new Panel();
            contentContainer = new TableLayoutPanel();
            facturasPanel = new Panel();
            lblFacturas = new Label();
            dgvFacturas = new DataGridView();
            detallePanel = new Panel();
            detalleContainer = new TableLayoutPanel();
            tipoPanel = new Panel();
            lblTipo = new Label();
            rdbDevolucionProductos = new Guna.UI2.WinForms.Guna2RadioButton();
            rdbImporteLibre = new Guna.UI2.WinForms.Guna2RadioButton();
            gridDetallePanel = new Panel();
            lblDetalle = new Label();
            dgvDetalleNC = new DataGridView();
            actionsPanel = new Panel();
            actionsContainer = new TableLayoutPanel();
            totalPanel = new Panel();
            btnRevertirNC = new Guna.UI2.WinForms.Guna2Button();
            lblImporte = new Label();
            txtImporteNC = new TextBox();
            buttonsPanel = new Panel();
            buttonsContainer = new TableLayoutPanel();
            btnCancelar = new Guna.UI2.WinForms.Guna2Button();
            btnGenerarNC = new Guna.UI2.WinForms.Guna2Button();
            txtCliente_ID = new TextBox();
            txtidIva = new TextBox();
            txtDeposito = new TextBox();
            txtTipo = new TextBox();
            mainPanel.SuspendLayout();
            mainContainer.SuspendLayout();
            headerPanel.SuspendLayout();
            headerContainer.SuspendLayout();
            searchPanel.SuspendLayout();
            clientInfoPanel.SuspendLayout();
            clientInfoContainer.SuspendLayout();
            clientDetailsContainer.SuspendLayout();
            codePanel.SuspendLayout();
            dniPanel.SuspendLayout();
            razonPanel.SuspendLayout();
            contentPanel.SuspendLayout();
            contentContainer.SuspendLayout();
            facturasPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFacturas).BeginInit();
            detallePanel.SuspendLayout();
            detalleContainer.SuspendLayout();
            tipoPanel.SuspendLayout();
            gridDetallePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDetalleNC).BeginInit();
            actionsPanel.SuspendLayout();
            actionsContainer.SuspendLayout();
            totalPanel.SuspendLayout();
            buttonsPanel.SuspendLayout();
            buttonsContainer.SuspendLayout();
            SuspendLayout();
            // 
            // mainPanel
            // 
            mainPanel.BackColor = Color.White;
            mainPanel.Controls.Add(mainContainer);
            mainPanel.Controls.Add(txtCliente_ID);
            mainPanel.Controls.Add(txtidIva);
            mainPanel.Controls.Add(txtDeposito);
            mainPanel.Controls.Add(txtTipo);
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.Location = new Point(0, 0);
            mainPanel.Margin = new Padding(4, 3, 4, 3);
            mainPanel.Name = "mainPanel";
            mainPanel.Padding = new Padding(23);
            mainPanel.Size = new Size(1867, 1038);
            mainPanel.TabIndex = 0;
            // 
            // mainContainer
            // 
            mainContainer.ColumnCount = 1;
            mainContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            mainContainer.Controls.Add(headerPanel, 0, 0);
            mainContainer.Controls.Add(contentPanel, 0, 1);
            mainContainer.Controls.Add(actionsPanel, 0, 2);
            mainContainer.Dock = DockStyle.Fill;
            mainContainer.Location = new Point(23, 23);
            mainContainer.Margin = new Padding(4, 3, 4, 3);
            mainContainer.Name = "mainContainer";
            mainContainer.RowCount = 3;
            mainContainer.RowStyles.Add(new RowStyle(SizeType.Absolute, 231F));
            mainContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            mainContainer.RowStyles.Add(new RowStyle(SizeType.Absolute, 92F));
            mainContainer.Size = new Size(1821, 992);
            mainContainer.TabIndex = 0;
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.FromArgb(248, 249, 250);
            headerPanel.Controls.Add(headerContainer);
            headerPanel.Dock = DockStyle.Fill;
            headerPanel.Location = new Point(4, 3);
            headerPanel.Margin = new Padding(4, 3, 4, 3);
            headerPanel.Name = "headerPanel";
            headerPanel.Padding = new Padding(23);
            headerPanel.Size = new Size(1813, 225);
            headerPanel.TabIndex = 0;
            // 
            // headerContainer
            // 
            headerContainer.ColumnCount = 1;
            headerContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            headerContainer.Controls.Add(searchPanel, 0, 0);
            headerContainer.Controls.Add(clientInfoPanel, 0, 1);
            headerContainer.Dock = DockStyle.Fill;
            headerContainer.Location = new Point(23, 23);
            headerContainer.Margin = new Padding(4, 3, 4, 3);
            headerContainer.Name = "headerContainer";
            headerContainer.RowCount = 2;
            headerContainer.RowStyles.Add(new RowStyle(SizeType.Absolute, 92F));
            headerContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            headerContainer.Size = new Size(1767, 179);
            headerContainer.TabIndex = 0;
            // 
            // searchPanel
            // 
            searchPanel.Controls.Add(label2);
            searchPanel.Controls.Add(txtBusquedaCliente);
            searchPanel.Dock = DockStyle.Fill;
            searchPanel.Location = new Point(4, 3);
            searchPanel.Margin = new Padding(4, 3, 4, 3);
            searchPanel.Name = "searchPanel";
            searchPanel.Size = new Size(1759, 86);
            searchPanel.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(52, 58, 64);
            label2.Location = new Point(12, 12);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(166, 30);
            label2.TabIndex = 0;
            label2.Text = "Buscar Cliente:";
            // 
            // txtBusquedaCliente
            // 
            txtBusquedaCliente.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBusquedaCliente.Location = new Point(210, 12);
            txtBusquedaCliente.Margin = new Padding(4, 3, 4, 3);
            txtBusquedaCliente.Name = "txtBusquedaCliente";
            txtBusquedaCliente.Size = new Size(466, 36);
            txtBusquedaCliente.TabIndex = 1;
            txtBusquedaCliente.TextChanged += txtBusquedaCliente_TextChanged;
            // 
            // clientInfoPanel
            // 
            clientInfoPanel.Controls.Add(clientInfoContainer);
            clientInfoPanel.Dock = DockStyle.Fill;
            clientInfoPanel.Location = new Point(4, 95);
            clientInfoPanel.Margin = new Padding(4, 3, 4, 3);
            clientInfoPanel.Name = "clientInfoPanel";
            clientInfoPanel.Size = new Size(1759, 81);
            clientInfoPanel.TabIndex = 1;
            // 
            // clientInfoContainer
            // 
            clientInfoContainer.ColumnCount = 2;
            clientInfoContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            clientInfoContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            clientInfoContainer.Controls.Add(cmbClientes, 0, 0);
            clientInfoContainer.Controls.Add(clientDetailsContainer, 1, 0);
            clientInfoContainer.Dock = DockStyle.Fill;
            clientInfoContainer.Location = new Point(0, 0);
            clientInfoContainer.Margin = new Padding(4, 3, 4, 3);
            clientInfoContainer.Name = "clientInfoContainer";
            clientInfoContainer.RowCount = 1;
            clientInfoContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            clientInfoContainer.Size = new Size(1759, 81);
            clientInfoContainer.TabIndex = 0;
            // 
            // cmbClientes
            // 
            cmbClientes.BackColor = Color.Transparent;
            cmbClientes.BorderRadius = 8;
            cmbClientes.CustomizableEdges = customizableEdges1;
            cmbClientes.Dock = DockStyle.Fill;
            cmbClientes.DrawMode = DrawMode.OwnerDrawFixed;
            cmbClientes.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbClientes.FocusedColor = Color.FromArgb(74, 144, 226);
            cmbClientes.FocusedState.BorderColor = Color.FromArgb(74, 144, 226);
            cmbClientes.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbClientes.ForeColor = Color.FromArgb(52, 58, 64);
            cmbClientes.ItemHeight = 40;
            cmbClientes.Location = new Point(12, 12);
            cmbClientes.Margin = new Padding(12);
            cmbClientes.Name = "cmbClientes";
            cmbClientes.ShadowDecoration.CustomizableEdges = customizableEdges2;
            cmbClientes.Size = new Size(679, 46);
            cmbClientes.TabIndex = 0;
            cmbClientes.SelectedIndexChanged += cmbClientes_SelectedIndexChanged;
            // 
            // clientDetailsContainer
            // 
            clientDetailsContainer.ColumnCount = 3;
            clientDetailsContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            clientDetailsContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            clientDetailsContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            clientDetailsContainer.Controls.Add(codePanel, 0, 0);
            clientDetailsContainer.Controls.Add(dniPanel, 1, 0);
            clientDetailsContainer.Controls.Add(razonPanel, 2, 0);
            clientDetailsContainer.Dock = DockStyle.Fill;
            clientDetailsContainer.Location = new Point(707, 3);
            clientDetailsContainer.Margin = new Padding(4, 3, 4, 3);
            clientDetailsContainer.Name = "clientDetailsContainer";
            clientDetailsContainer.RowCount = 1;
            clientDetailsContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            clientDetailsContainer.Size = new Size(1048, 75);
            clientDetailsContainer.TabIndex = 1;
            // 
            // codePanel
            // 
            codePanel.Controls.Add(label8);
            codePanel.Controls.Add(txtCodigoCliente);
            codePanel.Dock = DockStyle.Fill;
            codePanel.Location = new Point(4, 3);
            codePanel.Margin = new Padding(4, 3, 4, 3);
            codePanel.Name = "codePanel";
            codePanel.Size = new Size(341, 69);
            codePanel.TabIndex = 0;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.FromArgb(52, 58, 64);
            label8.Location = new Point(6, 6);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(69, 21);
            label8.TabIndex = 0;
            label8.Text = "Código:";
            // 
            // txtCodigoCliente
            // 
            txtCodigoCliente.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCodigoCliente.Location = new Point(6, 29);
            txtCodigoCliente.Margin = new Padding(4, 3, 4, 3);
            txtCodigoCliente.Name = "txtCodigoCliente";
            txtCodigoCliente.ReadOnly = true;
            txtCodigoCliente.Size = new Size(326, 32);
            txtCodigoCliente.TabIndex = 1;
            // 
            // dniPanel
            // 
            dniPanel.Controls.Add(lblDni);
            dniPanel.Controls.Add(txtDNI);
            dniPanel.Dock = DockStyle.Fill;
            dniPanel.Location = new Point(353, 3);
            dniPanel.Margin = new Padding(4, 3, 4, 3);
            dniPanel.Name = "dniPanel";
            dniPanel.Size = new Size(341, 69);
            dniPanel.TabIndex = 1;
            // 
            // lblDni
            // 
            lblDni.AutoSize = true;
            lblDni.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDni.ForeColor = Color.FromArgb(52, 58, 64);
            lblDni.Location = new Point(6, 6);
            lblDni.Margin = new Padding(4, 0, 4, 0);
            lblDni.Name = "lblDni";
            lblDni.Size = new Size(87, 21);
            lblDni.TabIndex = 0;
            lblDni.Text = "DNI/CUIT:";
            // 
            // txtDNI
            // 
            txtDNI.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDNI.Location = new Point(6, 29);
            txtDNI.Margin = new Padding(4, 3, 4, 3);
            txtDNI.Name = "txtDNI";
            txtDNI.ReadOnly = true;
            txtDNI.Size = new Size(326, 32);
            txtDNI.TabIndex = 1;
            // 
            // razonPanel
            // 
            razonPanel.Controls.Add(lblRazonSocial);
            razonPanel.Controls.Add(txtRazonSocial);
            razonPanel.Dock = DockStyle.Fill;
            razonPanel.Location = new Point(702, 3);
            razonPanel.Margin = new Padding(4, 3, 4, 3);
            razonPanel.Name = "razonPanel";
            razonPanel.Size = new Size(342, 69);
            razonPanel.TabIndex = 2;
            // 
            // lblRazonSocial
            // 
            lblRazonSocial.AutoSize = true;
            lblRazonSocial.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRazonSocial.ForeColor = Color.FromArgb(52, 58, 64);
            lblRazonSocial.Location = new Point(6, 6);
            lblRazonSocial.Margin = new Padding(4, 0, 4, 0);
            lblRazonSocial.Name = "lblRazonSocial";
            lblRazonSocial.Size = new Size(111, 21);
            lblRazonSocial.TabIndex = 0;
            lblRazonSocial.Text = "Razón Social:";
            // 
            // txtRazonSocial
            // 
            txtRazonSocial.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtRazonSocial.Location = new Point(6, 29);
            txtRazonSocial.Margin = new Padding(4, 3, 4, 3);
            txtRazonSocial.Name = "txtRazonSocial";
            txtRazonSocial.ReadOnly = true;
            txtRazonSocial.Size = new Size(326, 32);
            txtRazonSocial.TabIndex = 1;
            // 
            // contentPanel
            // 
            contentPanel.BackColor = Color.White;
            contentPanel.Controls.Add(contentContainer);
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.Location = new Point(4, 234);
            contentPanel.Margin = new Padding(4, 3, 4, 3);
            contentPanel.Name = "contentPanel";
            contentPanel.Padding = new Padding(23);
            contentPanel.Size = new Size(1813, 663);
            contentPanel.TabIndex = 1;
            // 
            // contentContainer
            // 
            contentContainer.ColumnCount = 1;
            contentContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            contentContainer.Controls.Add(facturasPanel, 0, 0);
            contentContainer.Controls.Add(detallePanel, 0, 1);
            contentContainer.Dock = DockStyle.Fill;
            contentContainer.Location = new Point(23, 23);
            contentContainer.Margin = new Padding(4, 3, 4, 3);
            contentContainer.Name = "contentContainer";
            contentContainer.RowCount = 2;
            contentContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            contentContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            contentContainer.Size = new Size(1767, 617);
            contentContainer.TabIndex = 0;
            // 
            // facturasPanel
            // 
            facturasPanel.Controls.Add(lblFacturas);
            facturasPanel.Controls.Add(dgvFacturas);
            facturasPanel.Dock = DockStyle.Fill;
            facturasPanel.Location = new Point(4, 3);
            facturasPanel.Margin = new Padding(4, 3, 4, 3);
            facturasPanel.Name = "facturasPanel";
            facturasPanel.Size = new Size(1759, 302);
            facturasPanel.TabIndex = 0;
            // 
            // lblFacturas
            // 
            lblFacturas.AutoSize = true;
            lblFacturas.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFacturas.ForeColor = Color.FromArgb(52, 58, 64);
            lblFacturas.Location = new Point(12, 12);
            lblFacturas.Margin = new Padding(4, 0, 4, 0);
            lblFacturas.Name = "lblFacturas";
            lblFacturas.Size = new Size(90, 25);
            lblFacturas.TabIndex = 0;
            lblFacturas.Text = "Facturas:";
            // 
            // dgvFacturas
            // 
            dgvFacturas.AllowUserToAddRows = false;
            dgvFacturas.AllowUserToDeleteRows = false;
            dgvFacturas.BackgroundColor = Color.White;
            dgvFacturas.BorderStyle = BorderStyle.None;
            dgvFacturas.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvFacturas.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(74, 144, 226);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(74, 144, 226);
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvFacturas.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvFacturas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFacturas.EnableHeadersVisualStyles = false;
            dgvFacturas.GridColor = Color.FromArgb(231, 229, 255);
            dgvFacturas.Location = new Point(12, 52);
            dgvFacturas.Margin = new Padding(4, 3, 4, 3);
            dgvFacturas.MultiSelect = false;
            dgvFacturas.Name = "dgvFacturas";
            dgvFacturas.ReadOnly = true;
            dgvFacturas.RowHeadersVisible = false;
            dgvFacturas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFacturas.Size = new Size(1738, 231);
            dgvFacturas.TabIndex = 1;
            dgvFacturas.CellContentClick += dgvFacturas_CellContentClick;
            dgvFacturas.CellDoubleClick += dgvFacturas_CellDoubleClick;
            // 
            // detallePanel
            // 
            detallePanel.Controls.Add(detalleContainer);
            detallePanel.Dock = DockStyle.Fill;
            detallePanel.Location = new Point(4, 311);
            detallePanel.Margin = new Padding(4, 3, 4, 3);
            detallePanel.Name = "detallePanel";
            detallePanel.Size = new Size(1759, 303);
            detallePanel.TabIndex = 1;
            // 
            // detalleContainer
            // 
            detalleContainer.ColumnCount = 1;
            detalleContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            detalleContainer.Controls.Add(tipoPanel, 0, 0);
            detalleContainer.Controls.Add(gridDetallePanel, 0, 1);
            detalleContainer.Dock = DockStyle.Fill;
            detalleContainer.Location = new Point(0, 0);
            detalleContainer.Margin = new Padding(4, 3, 4, 3);
            detalleContainer.Name = "detalleContainer";
            detalleContainer.RowCount = 2;
            detalleContainer.RowStyles.Add(new RowStyle(SizeType.Absolute, 69F));
            detalleContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            detalleContainer.Size = new Size(1759, 303);
            detalleContainer.TabIndex = 0;
            // 
            // tipoPanel
            // 
            tipoPanel.Controls.Add(lblTipo);
            tipoPanel.Controls.Add(rdbDevolucionProductos);
            tipoPanel.Controls.Add(rdbImporteLibre);
            tipoPanel.Dock = DockStyle.Fill;
            tipoPanel.Location = new Point(4, 3);
            tipoPanel.Margin = new Padding(4, 3, 4, 3);
            tipoPanel.Name = "tipoPanel";
            tipoPanel.Size = new Size(1751, 63);
            tipoPanel.TabIndex = 0;
            // 
            // lblTipo
            // 
            lblTipo.AutoSize = true;
            lblTipo.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTipo.ForeColor = Color.FromArgb(52, 58, 64);
            lblTipo.Location = new Point(12, 17);
            lblTipo.Margin = new Padding(4, 0, 4, 0);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(231, 25);
            lblTipo.TabIndex = 0;
            lblTipo.Text = "Tipo de Nota de Crédito:";
            // 
            // rdbDevolucionProductos
            // 
            rdbDevolucionProductos.AutoSize = true;
            rdbDevolucionProductos.CheckedState.BorderColor = Color.FromArgb(74, 144, 226);
            rdbDevolucionProductos.CheckedState.BorderThickness = 0;
            rdbDevolucionProductos.CheckedState.FillColor = Color.FromArgb(74, 144, 226);
            rdbDevolucionProductos.CheckedState.InnerColor = Color.White;
            rdbDevolucionProductos.CheckedState.InnerOffset = -4;
            rdbDevolucionProductos.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rdbDevolucionProductos.ForeColor = Color.FromArgb(52, 58, 64);
            rdbDevolucionProductos.Location = new Point(292, 17);
            rdbDevolucionProductos.Margin = new Padding(4, 3, 4, 3);
            rdbDevolucionProductos.Name = "rdbDevolucionProductos";
            rdbDevolucionProductos.Size = new Size(201, 25);
            rdbDevolucionProductos.TabIndex = 1;
            rdbDevolucionProductos.Text = "Devolución de Productos";
            rdbDevolucionProductos.UncheckedState.BorderColor = Color.FromArgb(125, 137, 149);
            rdbDevolucionProductos.UncheckedState.BorderThickness = 2;
            rdbDevolucionProductos.UncheckedState.FillColor = Color.Transparent;
            rdbDevolucionProductos.UncheckedState.InnerColor = Color.Transparent;
            rdbDevolucionProductos.CheckedChanged += rdbDevolucionProductos_CheckedChanged;
            // 
            // rdbImporteLibre
            // 
            rdbImporteLibre.AutoSize = true;
            rdbImporteLibre.CheckedState.BorderColor = Color.FromArgb(74, 144, 226);
            rdbImporteLibre.CheckedState.BorderThickness = 0;
            rdbImporteLibre.CheckedState.FillColor = Color.FromArgb(74, 144, 226);
            rdbImporteLibre.CheckedState.InnerColor = Color.White;
            rdbImporteLibre.CheckedState.InnerOffset = -4;
            rdbImporteLibre.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rdbImporteLibre.ForeColor = Color.FromArgb(52, 58, 64);
            rdbImporteLibre.Location = new Point(560, 17);
            rdbImporteLibre.Margin = new Padding(4, 3, 4, 3);
            rdbImporteLibre.Name = "rdbImporteLibre";
            rdbImporteLibre.Size = new Size(151, 25);
            rdbImporteLibre.TabIndex = 2;
            rdbImporteLibre.Text = "Ajuste de Importe";
            rdbImporteLibre.UncheckedState.BorderColor = Color.FromArgb(125, 137, 149);
            rdbImporteLibre.UncheckedState.BorderThickness = 2;
            rdbImporteLibre.UncheckedState.FillColor = Color.Transparent;
            rdbImporteLibre.UncheckedState.InnerColor = Color.Transparent;
            rdbImporteLibre.CheckedChanged += rdbImporteLibre_CheckedChanged;
            // 
            // gridDetallePanel
            // 
            gridDetallePanel.Controls.Add(lblDetalle);
            gridDetallePanel.Controls.Add(dgvDetalleNC);
            gridDetallePanel.Dock = DockStyle.Fill;
            gridDetallePanel.Location = new Point(4, 72);
            gridDetallePanel.Margin = new Padding(4, 3, 4, 3);
            gridDetallePanel.Name = "gridDetallePanel";
            gridDetallePanel.Size = new Size(1751, 228);
            gridDetallePanel.TabIndex = 1;
            // 
            // lblDetalle
            // 
            lblDetalle.AutoSize = true;
            lblDetalle.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDetalle.ForeColor = Color.FromArgb(52, 58, 64);
            lblDetalle.Location = new Point(12, 12);
            lblDetalle.Margin = new Padding(4, 0, 4, 0);
            lblDetalle.Name = "lblDetalle";
            lblDetalle.Size = new Size(195, 25);
            lblDetalle.TabIndex = 0;
            lblDetalle.Text = "Detalle de la Factura:";
            // 
            // dgvDetalleNC
            // 
            dgvDetalleNC.AllowUserToAddRows = false;
            dgvDetalleNC.AllowUserToDeleteRows = false;
            dgvDetalleNC.BackgroundColor = Color.White;
            dgvDetalleNC.BorderStyle = BorderStyle.None;
            dgvDetalleNC.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvDetalleNC.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(74, 144, 226);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(74, 144, 226);
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvDetalleNC.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvDetalleNC.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetalleNC.EnableHeadersVisualStyles = false;
            dgvDetalleNC.GridColor = Color.FromArgb(231, 229, 255);
            dgvDetalleNC.Location = new Point(20, 44);
            dgvDetalleNC.Margin = new Padding(4, 3, 4, 3);
            dgvDetalleNC.Name = "dgvDetalleNC";
            dgvDetalleNC.RowHeadersVisible = false;
            dgvDetalleNC.Size = new Size(1717, 162);
            dgvDetalleNC.TabIndex = 1;
            dgvDetalleNC.CellContentClick += dgvDetalleNC_CellContentClick;
            dgvDetalleNC.CellEndEdit += dgvDetalleNC_CellEndEdit;
            // 
            // actionsPanel
            // 
            actionsPanel.BackColor = Color.FromArgb(248, 249, 250);
            actionsPanel.Controls.Add(actionsContainer);
            actionsPanel.Location = new Point(4, 903);
            actionsPanel.Margin = new Padding(4, 3, 4, 3);
            actionsPanel.Name = "actionsPanel";
            actionsPanel.Padding = new Padding(23);
            actionsPanel.Size = new Size(1813, 85);
            actionsPanel.TabIndex = 2;
            actionsPanel.Paint += actionsPanel_Paint;
            // 
            // actionsContainer
            // 
            actionsContainer.ColumnCount = 2;
            actionsContainer.ColumnStyles.Add(new ColumnStyle());
            actionsContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            actionsContainer.Controls.Add(totalPanel, 0, 0);
            actionsContainer.Controls.Add(buttonsPanel, 1, 0);
            actionsContainer.Dock = DockStyle.Fill;
            actionsContainer.Location = new Point(23, 23);
            actionsContainer.Margin = new Padding(4, 3, 4, 3);
            actionsContainer.Name = "actionsContainer";
            actionsContainer.RowCount = 1;
            actionsContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            actionsContainer.Size = new Size(1767, 39);
            actionsContainer.TabIndex = 0;
            // 
            // totalPanel
            // 
            totalPanel.Controls.Add(btnRevertirNC);
            totalPanel.Controls.Add(lblImporte);
            totalPanel.Controls.Add(txtImporteNC);
            totalPanel.Dock = DockStyle.Fill;
            totalPanel.Location = new Point(4, 3);
            totalPanel.Margin = new Padding(4, 3, 4, 3);
            totalPanel.Name = "totalPanel";
            totalPanel.Size = new Size(1228, 33);
            totalPanel.TabIndex = 0;
            // 
            // btnRevertirNC
            // 
            btnRevertirNC.CustomizableEdges = customizableEdges3;
            btnRevertirNC.DisabledState.BorderColor = Color.DarkGray;
            btnRevertirNC.DisabledState.CustomBorderColor = Color.DarkGray;
            btnRevertirNC.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnRevertirNC.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnRevertirNC.Font = new Font("Segoe UI", 9F);
            btnRevertirNC.ForeColor = Color.White;
            btnRevertirNC.Location = new Point(630, 0);
            btnRevertirNC.Margin = new Padding(4, 3, 4, 3);
            btnRevertirNC.Name = "btnRevertirNC";
            btnRevertirNC.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btnRevertirNC.Size = new Size(206, 36);
            btnRevertirNC.TabIndex = 2;
            btnRevertirNC.Text = "Anular NC Parcial";
            btnRevertirNC.Visible = false;
            btnRevertirNC.Click += btnRevertirNC_Click;
            // 
            // lblImporte
            // 
            lblImporte.AutoSize = true;
            lblImporte.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblImporte.ForeColor = Color.FromArgb(52, 58, 64);
            lblImporte.Location = new Point(867, 3);
            lblImporte.Margin = new Padding(4, 0, 4, 0);
            lblImporte.Name = "lblImporte";
            lblImporte.Size = new Size(210, 25);
            lblImporte.TabIndex = 0;
            lblImporte.Text = "Importe Nota Crédito:";
            // 
            // txtImporteNC
            // 
            txtImporteNC.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtImporteNC.ForeColor = Color.FromArgb(40, 167, 69);
            txtImporteNC.Location = new Point(1050, 2);
            txtImporteNC.Margin = new Padding(4, 3, 4, 3);
            txtImporteNC.Name = "txtImporteNC";
            txtImporteNC.Size = new Size(174, 32);
            txtImporteNC.TabIndex = 1;
            txtImporteNC.Text = "$0.00";
            txtImporteNC.TextAlign = HorizontalAlignment.Right;
            // 
            // buttonsPanel
            // 
            buttonsPanel.Controls.Add(buttonsContainer);
            buttonsPanel.Dock = DockStyle.Fill;
            buttonsPanel.Location = new Point(1240, 3);
            buttonsPanel.Margin = new Padding(4, 3, 4, 3);
            buttonsPanel.Name = "buttonsPanel";
            buttonsPanel.Size = new Size(523, 33);
            buttonsPanel.TabIndex = 1;
            // 
            // buttonsContainer
            // 
            buttonsContainer.ColumnCount = 2;
            buttonsContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 49.88864F));
            buttonsContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50.11136F));
            buttonsContainer.Controls.Add(btnCancelar, 0, 0);
            buttonsContainer.Controls.Add(btnGenerarNC, 1, 0);
            buttonsContainer.Dock = DockStyle.Fill;
            buttonsContainer.Location = new Point(0, 0);
            buttonsContainer.Margin = new Padding(4, 3, 4, 3);
            buttonsContainer.Name = "buttonsContainer";
            buttonsContainer.RowCount = 1;
            buttonsContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            buttonsContainer.Size = new Size(523, 33);
            buttonsContainer.TabIndex = 0;
            // 
            // btnCancelar
            // 
            btnCancelar.BorderRadius = 8;
            btnCancelar.CustomizableEdges = customizableEdges5;
            btnCancelar.DisabledState.BorderColor = Color.DarkGray;
            btnCancelar.DisabledState.CustomBorderColor = Color.DarkGray;
            btnCancelar.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnCancelar.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnCancelar.Dock = DockStyle.Fill;
            btnCancelar.FillColor = Color.FromArgb(108, 117, 125);
            btnCancelar.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Location = new Point(12, 3);
            btnCancelar.Margin = new Padding(12, 3, 12, 3);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.ShadowDecoration.CustomizableEdges = customizableEdges6;
            btnCancelar.Size = new Size(236, 27);
            btnCancelar.TabIndex = 0;
            btnCancelar.Text = "Cancelar";
            // 
            // btnGenerarNC
            // 
            btnGenerarNC.BorderRadius = 8;
            btnGenerarNC.CustomizableEdges = customizableEdges7;
            btnGenerarNC.DisabledState.BorderColor = Color.DarkGray;
            btnGenerarNC.DisabledState.CustomBorderColor = Color.DarkGray;
            btnGenerarNC.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnGenerarNC.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnGenerarNC.Dock = DockStyle.Fill;
            btnGenerarNC.FillColor = Color.FromArgb(74, 144, 226);
            btnGenerarNC.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnGenerarNC.ForeColor = Color.White;
            btnGenerarNC.Location = new Point(272, 3);
            btnGenerarNC.Margin = new Padding(12, 3, 12, 3);
            btnGenerarNC.Name = "btnGenerarNC";
            btnGenerarNC.ShadowDecoration.CustomizableEdges = customizableEdges8;
            btnGenerarNC.Size = new Size(239, 27);
            btnGenerarNC.TabIndex = 1;
            btnGenerarNC.Text = "Generar NC";
            btnGenerarNC.Click += btnGenerarNC_Click;
            // 
            // txtCliente_ID
            // 
            txtCliente_ID.Location = new Point(1633, 12);
            txtCliente_ID.Margin = new Padding(4, 3, 4, 3);
            txtCliente_ID.Name = "txtCliente_ID";
            txtCliente_ID.Size = new Size(56, 23);
            txtCliente_ID.TabIndex = 111;
            txtCliente_ID.Visible = false;
            // 
            // txtidIva
            // 
            txtidIva.Location = new Point(1633, 46);
            txtidIva.Margin = new Padding(4, 3, 4, 3);
            txtidIva.Name = "txtidIva";
            txtidIva.Size = new Size(56, 23);
            txtidIva.TabIndex = 112;
            txtidIva.Visible = false;
            // 
            // txtDeposito
            // 
            txtDeposito.Location = new Point(1633, 81);
            txtDeposito.Margin = new Padding(4, 3, 4, 3);
            txtDeposito.Name = "txtDeposito";
            txtDeposito.Size = new Size(56, 23);
            txtDeposito.TabIndex = 113;
            txtDeposito.Visible = false;
            // 
            // txtTipo
            // 
            txtTipo.Location = new Point(1633, 115);
            txtTipo.Margin = new Padding(4, 3, 4, 3);
            txtTipo.Name = "txtTipo";
            txtTipo.Size = new Size(56, 23);
            txtTipo.TabIndex = 117;
            txtTipo.Visible = false;
            // 
            // frm_NotaCredito
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1867, 1038);
            Controls.Add(mainPanel);
            Margin = new Padding(4, 3, 4, 3);
            Name = "frm_NotaCredito";
            Text = "Sistema de Notas de Crédito - Markbal";
            WindowState = FormWindowState.Maximized;
            Load += frm_NotaCredito_Load_1;
            mainPanel.ResumeLayout(false);
            mainPanel.PerformLayout();
            mainContainer.ResumeLayout(false);
            headerPanel.ResumeLayout(false);
            headerContainer.ResumeLayout(false);
            searchPanel.ResumeLayout(false);
            searchPanel.PerformLayout();
            clientInfoPanel.ResumeLayout(false);
            clientInfoContainer.ResumeLayout(false);
            clientDetailsContainer.ResumeLayout(false);
            codePanel.ResumeLayout(false);
            codePanel.PerformLayout();
            dniPanel.ResumeLayout(false);
            dniPanel.PerformLayout();
            razonPanel.ResumeLayout(false);
            razonPanel.PerformLayout();
            contentPanel.ResumeLayout(false);
            contentContainer.ResumeLayout(false);
            facturasPanel.ResumeLayout(false);
            facturasPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFacturas).EndInit();
            detallePanel.ResumeLayout(false);
            detalleContainer.ResumeLayout(false);
            tipoPanel.ResumeLayout(false);
            tipoPanel.PerformLayout();
            gridDetallePanel.ResumeLayout(false);
            gridDetallePanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDetalleNC).EndInit();
            actionsPanel.ResumeLayout(false);
            actionsContainer.ResumeLayout(false);
            totalPanel.ResumeLayout(false);
            totalPanel.PerformLayout();
            buttonsPanel.ResumeLayout(false);
            buttonsContainer.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel mainPanel;
        private System.Windows.Forms.TableLayoutPanel mainContainer;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.TableLayoutPanel headerContainer;
        private System.Windows.Forms.Panel searchPanel;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtBusquedaCliente;
        private System.Windows.Forms.Panel clientInfoPanel;
        private System.Windows.Forms.TableLayoutPanel clientInfoContainer;
        private Guna.UI2.WinForms.Guna2ComboBox cmbClientes;
        private System.Windows.Forms.TableLayoutPanel clientDetailsContainer;
        private System.Windows.Forms.Panel codePanel;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtCodigoCliente;
        private System.Windows.Forms.Panel dniPanel;
        private System.Windows.Forms.Label lblDni;
        private System.Windows.Forms.TextBox txtDNI;
        private System.Windows.Forms.Panel razonPanel;
        private System.Windows.Forms.Label lblRazonSocial;
        private System.Windows.Forms.TextBox txtRazonSocial;
        private System.Windows.Forms.Panel contentPanel;
        private System.Windows.Forms.TableLayoutPanel contentContainer;
        private System.Windows.Forms.Panel facturasPanel;
        private System.Windows.Forms.Label lblFacturas;
        private System.Windows.Forms.DataGridView dgvFacturas;
        private System.Windows.Forms.Panel detallePanel;
        private System.Windows.Forms.TableLayoutPanel detalleContainer;
        private System.Windows.Forms.Panel tipoPanel;
        private System.Windows.Forms.Label lblTipo;
        private Guna.UI2.WinForms.Guna2RadioButton rdbDevolucionProductos;
        private Guna.UI2.WinForms.Guna2RadioButton rdbImporteLibre;
        private System.Windows.Forms.Panel gridDetallePanel;
        private System.Windows.Forms.Label lblDetalle;
        private System.Windows.Forms.DataGridView dgvDetalleNC;
        private System.Windows.Forms.Panel actionsPanel;
        private System.Windows.Forms.TableLayoutPanel actionsContainer;
        private System.Windows.Forms.Panel totalPanel;
        private System.Windows.Forms.Label lblImporte;
        private System.Windows.Forms.TextBox txtImporteNC;
        private System.Windows.Forms.Panel buttonsPanel;
        private System.Windows.Forms.TableLayoutPanel buttonsContainer;
        private Guna.UI2.WinForms.Guna2Button btnCancelar;
        private Guna.UI2.WinForms.Guna2Button btnGenerarNC;
        private System.Windows.Forms.TextBox txtCliente_ID;
        private System.Windows.Forms.TextBox txtidIva;
        private System.Windows.Forms.TextBox txtDeposito;
        private System.Windows.Forms.TextBox txtTipo;
        private Guna.UI2.WinForms.Guna2Button btnRevertirNC;
    }
}

