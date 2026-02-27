namespace Markbal
{
    partial class Frm_NotaDebito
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            mainPanel = new Panel();
            mainContainer = new TableLayoutPanel();
            headerPanel = new Panel();
            headerContainer = new TableLayoutPanel();
            titlePanel = new Panel();
            titleLabel = new Label();
            searchPanel = new Panel();
            label3 = new Label();
            txtBusquedaCliente = new TextBox();
            clientInfoPanel = new Panel();
            clientInfoContainer = new TableLayoutPanel();
            cmbClientes = new Guna.UI2.WinForms.Guna2ComboBox();
            clientDetailsContainer = new TableLayoutPanel();
            codePanel = new Panel();
            label4 = new Label();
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
            footerPanel = new Panel();
            footerContainer = new TableLayoutPanel();
            totalPanel = new Panel();
            txtImporteND = new TextBox();
            lblImporte = new Label();
            buttonsPanel = new Panel();
            btnGenerarND = new Guna.UI2.WinForms.Guna2Button();
            txtCliente_ID = new TextBox();
            textBox1 = new TextBox();
            mainPanel.SuspendLayout();
            mainContainer.SuspendLayout();
            headerPanel.SuspendLayout();
            headerContainer.SuspendLayout();
            titlePanel.SuspendLayout();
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
            footerPanel.SuspendLayout();
            footerContainer.SuspendLayout();
            totalPanel.SuspendLayout();
            buttonsPanel.SuspendLayout();
            SuspendLayout();
            // 
            // mainPanel
            // 
            mainPanel.BackColor = Color.White;
            mainPanel.Controls.Add(mainContainer);
            mainPanel.Controls.Add(txtCliente_ID);
            mainPanel.Controls.Add(textBox1);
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
            mainContainer.Controls.Add(footerPanel, 0, 2);
            mainContainer.Dock = DockStyle.Fill;
            mainContainer.Location = new Point(23, 23);
            mainContainer.Margin = new Padding(4, 3, 4, 3);
            mainContainer.Name = "mainContainer";
            mainContainer.RowCount = 3;
            mainContainer.RowStyles.Add(new RowStyle(SizeType.Absolute, 231F));
            mainContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            mainContainer.RowStyles.Add(new RowStyle(SizeType.Absolute, 115F));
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
            headerContainer.Controls.Add(titlePanel, 0, 0);
            headerContainer.Controls.Add(searchPanel, 0, 1);
            headerContainer.Controls.Add(clientInfoPanel, 0, 2);
            headerContainer.Dock = DockStyle.Fill;
            headerContainer.Location = new Point(23, 23);
            headerContainer.Margin = new Padding(4, 3, 4, 3);
            headerContainer.Name = "headerContainer";
            headerContainer.RowCount = 3;
            headerContainer.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            headerContainer.RowStyles.Add(new RowStyle(SizeType.Absolute, 69F));
            headerContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            headerContainer.Size = new Size(1767, 179);
            headerContainer.TabIndex = 0;
            // 
            // titlePanel
            // 
            titlePanel.Controls.Add(titleLabel);
            titlePanel.Dock = DockStyle.Fill;
            titlePanel.Location = new Point(4, 3);
            titlePanel.Margin = new Padding(4, 3, 4, 3);
            titlePanel.Name = "titlePanel";
            titlePanel.Size = new Size(1759, 52);
            titlePanel.TabIndex = 0;
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            titleLabel.ForeColor = Color.FromArgb(52, 58, 64);
            titleLabel.Location = new Point(12, 12);
            titleLabel.Margin = new Padding(4, 0, 4, 0);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(189, 32);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "Nota de Débito";
            // 
            // searchPanel
            // 
            searchPanel.Controls.Add(label3);
            searchPanel.Controls.Add(txtBusquedaCliente);
            searchPanel.Dock = DockStyle.Fill;
            searchPanel.Location = new Point(4, 61);
            searchPanel.Margin = new Padding(4, 3, 4, 3);
            searchPanel.Name = "searchPanel";
            searchPanel.Size = new Size(1759, 63);
            searchPanel.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(52, 58, 64);
            label3.Location = new Point(12, 17);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(142, 25);
            label3.TabIndex = 0;
            label3.Text = "Buscar Cliente:";
            // 
            // txtBusquedaCliente
            // 
            txtBusquedaCliente.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBusquedaCliente.Location = new Point(187, 14);
            txtBusquedaCliente.Margin = new Padding(4, 3, 4, 3);
            txtBusquedaCliente.Name = "txtBusquedaCliente";
            txtBusquedaCliente.Size = new Size(524, 32);
            txtBusquedaCliente.TabIndex = 1;
            txtBusquedaCliente.TextChanged += txtBusquedaCliente_TextChanged;
            // 
            // clientInfoPanel
            // 
            clientInfoPanel.Controls.Add(clientInfoContainer);
            clientInfoPanel.Dock = DockStyle.Fill;
            clientInfoPanel.Location = new Point(4, 130);
            clientInfoPanel.Margin = new Padding(4, 3, 4, 3);
            clientInfoPanel.Name = "clientInfoPanel";
            clientInfoPanel.Size = new Size(1759, 46);
            clientInfoPanel.TabIndex = 2;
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
            clientInfoContainer.Size = new Size(1759, 46);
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
            cmbClientes.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbClientes.ForeColor = Color.FromArgb(52, 58, 64);
            cmbClientes.ItemHeight = 40;
            cmbClientes.Location = new Point(12, 3);
            cmbClientes.Margin = new Padding(12, 3, 12, 3);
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
            clientDetailsContainer.Size = new Size(1048, 40);
            clientDetailsContainer.TabIndex = 1;
            // 
            // codePanel
            // 
            codePanel.Controls.Add(label4);
            codePanel.Controls.Add(txtCodigoCliente);
            codePanel.Dock = DockStyle.Fill;
            codePanel.Location = new Point(4, 3);
            codePanel.Margin = new Padding(4, 3, 4, 3);
            codePanel.Name = "codePanel";
            codePanel.Size = new Size(341, 34);
            codePanel.TabIndex = 0;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(52, 58, 64);
            label4.Location = new Point(6, 2);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(58, 19);
            label4.TabIndex = 0;
            label4.Text = "Código";
            // 
            // txtCodigoCliente
            // 
            txtCodigoCliente.Dock = DockStyle.Bottom;
            txtCodigoCliente.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCodigoCliente.Location = new Point(0, 9);
            txtCodigoCliente.Margin = new Padding(4, 3, 4, 3);
            txtCodigoCliente.Name = "txtCodigoCliente";
            txtCodigoCliente.ReadOnly = true;
            txtCodigoCliente.Size = new Size(341, 25);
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
            dniPanel.Size = new Size(341, 34);
            dniPanel.TabIndex = 1;
            // 
            // lblDni
            // 
            lblDni.AutoSize = true;
            lblDni.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDni.ForeColor = Color.FromArgb(52, 58, 64);
            lblDni.Location = new Point(6, 2);
            lblDni.Margin = new Padding(4, 0, 4, 0);
            lblDni.Name = "lblDni";
            lblDni.Size = new Size(71, 19);
            lblDni.TabIndex = 0;
            lblDni.Text = "DNI/CUIT";
            // 
            // txtDNI
            // 
            txtDNI.Dock = DockStyle.Bottom;
            txtDNI.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDNI.Location = new Point(0, 9);
            txtDNI.Margin = new Padding(4, 3, 4, 3);
            txtDNI.Name = "txtDNI";
            txtDNI.ReadOnly = true;
            txtDNI.Size = new Size(341, 25);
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
            razonPanel.Size = new Size(342, 34);
            razonPanel.TabIndex = 2;
            // 
            // lblRazonSocial
            // 
            lblRazonSocial.AutoSize = true;
            lblRazonSocial.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRazonSocial.ForeColor = Color.FromArgb(52, 58, 64);
            lblRazonSocial.Location = new Point(6, 2);
            lblRazonSocial.Margin = new Padding(4, 0, 4, 0);
            lblRazonSocial.Name = "lblRazonSocial";
            lblRazonSocial.Size = new Size(94, 19);
            lblRazonSocial.TabIndex = 0;
            lblRazonSocial.Text = "Razón Social";
            // 
            // txtRazonSocial
            // 
            txtRazonSocial.Dock = DockStyle.Bottom;
            txtRazonSocial.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtRazonSocial.Location = new Point(0, 9);
            txtRazonSocial.Margin = new Padding(4, 3, 4, 3);
            txtRazonSocial.Name = "txtRazonSocial";
            txtRazonSocial.ReadOnly = true;
            txtRazonSocial.Size = new Size(342, 25);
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
            contentPanel.Size = new Size(1813, 640);
            contentPanel.TabIndex = 1;
            // 
            // contentContainer
            // 
            contentContainer.ColumnCount = 1;
            contentContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            contentContainer.Controls.Add(facturasPanel, 0, 0);
            contentContainer.Dock = DockStyle.Fill;
            contentContainer.Location = new Point(23, 23);
            contentContainer.Margin = new Padding(4, 3, 4, 3);
            contentContainer.Name = "contentContainer";
            contentContainer.RowCount = 1;
            contentContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            contentContainer.Size = new Size(1767, 594);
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
            facturasPanel.Size = new Size(1759, 588);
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
            dgvFacturas.RowTemplate.Height = 35;
            dgvFacturas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFacturas.Size = new Size(1741, 477);
            dgvFacturas.TabIndex = 1;
            dgvFacturas.CurrentCellDirtyStateChanged += dgvFacturas_CurrentCellDirtyStateChanged;
            // 
            // footerPanel
            // 
            footerPanel.BackColor = Color.FromArgb(248, 249, 250);
            footerPanel.Controls.Add(footerContainer);
            footerPanel.Dock = DockStyle.Fill;
            footerPanel.Location = new Point(4, 880);
            footerPanel.Margin = new Padding(4, 3, 4, 3);
            footerPanel.Name = "footerPanel";
            footerPanel.Padding = new Padding(23);
            footerPanel.Size = new Size(1813, 109);
            footerPanel.TabIndex = 2;
            // 
            // footerContainer
            // 
            footerContainer.ColumnCount = 2;
            footerContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            footerContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            footerContainer.Controls.Add(totalPanel, 0, 0);
            footerContainer.Controls.Add(buttonsPanel, 1, 0);
            footerContainer.Dock = DockStyle.Fill;
            footerContainer.Location = new Point(23, 23);
            footerContainer.Margin = new Padding(4, 3, 4, 3);
            footerContainer.Name = "footerContainer";
            footerContainer.RowCount = 1;
            footerContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            footerContainer.Size = new Size(1767, 63);
            footerContainer.TabIndex = 0;
            // 
            // totalPanel
            // 
            totalPanel.Controls.Add(txtImporteND);
            totalPanel.Controls.Add(lblImporte);
            totalPanel.Dock = DockStyle.Fill;
            totalPanel.Location = new Point(4, 3);
            totalPanel.Margin = new Padding(4, 3, 4, 3);
            totalPanel.Name = "totalPanel";
            totalPanel.Size = new Size(1228, 57);
            totalPanel.TabIndex = 0;
            // 
            // txtImporteND
            // 
            txtImporteND.Location = new Point(1018, 6);
            txtImporteND.Multiline = true;
            txtImporteND.Name = "txtImporteND";
            txtImporteND.Size = new Size(196, 36);
            txtImporteND.TabIndex = 1;
            // 
            // lblImporte
            // 
            lblImporte.AutoSize = true;
            lblImporte.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblImporte.ForeColor = Color.FromArgb(52, 58, 64);
            lblImporte.Location = new Point(817, 14);
            lblImporte.Margin = new Padding(4, 0, 4, 0);
            lblImporte.Name = "lblImporte";
            lblImporte.Size = new Size(204, 25);
            lblImporte.TabIndex = 0;
            lblImporte.Text = "Importe Nota Débito:";
            // 
            // buttonsPanel
            // 
            buttonsPanel.Controls.Add(btnGenerarND);
            buttonsPanel.Dock = DockStyle.Fill;
            buttonsPanel.Location = new Point(1240, 3);
            buttonsPanel.Margin = new Padding(4, 3, 4, 3);
            buttonsPanel.Name = "buttonsPanel";
            buttonsPanel.Size = new Size(523, 57);
            buttonsPanel.TabIndex = 1;
            // 
            // btnGenerarND
            // 
            btnGenerarND.BorderRadius = 8;
            btnGenerarND.CustomizableEdges = customizableEdges3;
            btnGenerarND.DisabledState.BorderColor = Color.DarkGray;
            btnGenerarND.DisabledState.CustomBorderColor = Color.DarkGray;
            btnGenerarND.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnGenerarND.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnGenerarND.FillColor = Color.FromArgb(220, 53, 69);
            btnGenerarND.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGenerarND.ForeColor = Color.White;
            btnGenerarND.Location = new Point(233, 6);
            btnGenerarND.Margin = new Padding(4, 3, 4, 3);
            btnGenerarND.Name = "btnGenerarND";
            btnGenerarND.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btnGenerarND.Size = new Size(210, 46);
            btnGenerarND.TabIndex = 0;
            btnGenerarND.Text = "Generar ND";
            btnGenerarND.Click += btnGenerarND_Click;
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
            // textBox1
            // 
            textBox1.Location = new Point(1633, 46);
            textBox1.Margin = new Padding(4, 3, 4, 3);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(56, 23);
            textBox1.TabIndex = 112;
            textBox1.Visible = false;
            // 
            // Frm_NotaDebito
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1867, 1038);
            Controls.Add(mainPanel);
            Margin = new Padding(4, 3, 4, 3);
            Name = "Frm_NotaDebito";
            Text = "Nota de Débito - Markbal";
            WindowState = FormWindowState.Maximized;
            Load += Frm_NotaDebito_Load_1;
            mainPanel.ResumeLayout(false);
            mainPanel.PerformLayout();
            mainContainer.ResumeLayout(false);
            headerPanel.ResumeLayout(false);
            headerContainer.ResumeLayout(false);
            titlePanel.ResumeLayout(false);
            titlePanel.PerformLayout();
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
            footerPanel.ResumeLayout(false);
            footerContainer.ResumeLayout(false);
            totalPanel.ResumeLayout(false);
            totalPanel.PerformLayout();
            buttonsPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel mainPanel;
        private System.Windows.Forms.TableLayoutPanel mainContainer;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.TableLayoutPanel headerContainer;
        private System.Windows.Forms.Panel titlePanel;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Panel searchPanel;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtBusquedaCliente;
        private System.Windows.Forms.Panel clientInfoPanel;
        private System.Windows.Forms.TableLayoutPanel clientInfoContainer;
        private Guna.UI2.WinForms.Guna2ComboBox cmbClientes;
        private System.Windows.Forms.TableLayoutPanel clientDetailsContainer;
        private System.Windows.Forms.Panel codePanel;
        private System.Windows.Forms.Label label4;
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
        private System.Windows.Forms.Panel footerPanel;
        private System.Windows.Forms.TableLayoutPanel footerContainer;
        private System.Windows.Forms.Panel totalPanel;
        private System.Windows.Forms.Label lblImporte;
        private System.Windows.Forms.Panel buttonsPanel;
        private Guna.UI2.WinForms.Guna2Button btnGenerarND;
        private System.Windows.Forms.TextBox txtCliente_ID;
        private System.Windows.Forms.TextBox textBox1;
        private TextBox txtImporteND;
    }
}

