namespace Markbal
{
    partial class frm_Recibo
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_Recibo));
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
            lblCCVacio = new Label();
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
            gridPanel = new Panel();
            dgvPresupuestos = new DataGridView();
            actionsPanel = new Panel();
            actionsContainer = new TableLayoutPanel();
            totalPanel = new Panel();
            label6 = new Label();
            txtImporte = new TextBox();
            buttonsPanel = new Panel();
            buttonsContainer = new TableLayoutPanel();
            btnAgregar = new Guna.UI2.WinForms.Guna2Button();
            btnAnular = new Guna.UI2.WinForms.Guna2Button();
            btnExportarPdf = new Guna.UI2.WinForms.Guna2Button();
            txtCliente_ID = new TextBox();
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
            gridPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPresupuestos).BeginInit();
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
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.Location = new Point(0, 0);
            mainPanel.Margin = new Padding(4, 3, 4, 3);
            mainPanel.Name = "mainPanel";
            mainPanel.Padding = new Padding(23);
            mainPanel.Size = new Size(1867, 1038);
            mainPanel.TabIndex = 0;
            mainPanel.Paint += mainPanel_Paint;
            // 
            // mainContainer
            // 
            mainContainer.ColumnCount = 1;
            mainContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            mainContainer.Controls.Add(headerPanel, 0, 0);
            mainContainer.Controls.Add(contentPanel, 0, 1);
            mainContainer.Dock = DockStyle.Fill;
            mainContainer.Location = new Point(23, 23);
            mainContainer.Margin = new Padding(4, 3, 4, 3);
            mainContainer.Name = "mainContainer";
            mainContainer.RowCount = 2;
            mainContainer.RowStyles.Add(new RowStyle(SizeType.Absolute, 231F));
            mainContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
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
            searchPanel.Controls.Add(lblCCVacio);
            searchPanel.Controls.Add(label2);
            searchPanel.Controls.Add(txtBusquedaCliente);
            searchPanel.Dock = DockStyle.Fill;
            searchPanel.Location = new Point(4, 3);
            searchPanel.Margin = new Padding(4, 3, 4, 3);
            searchPanel.Name = "searchPanel";
            searchPanel.Size = new Size(1759, 86);
            searchPanel.TabIndex = 0;
            // 
            // lblCCVacio
            // 
            lblCCVacio.AutoSize = true;
            lblCCVacio.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCCVacio.ForeColor = Color.FromArgb(220, 53, 69);
            lblCCVacio.Location = new Point(700, 12);
            lblCCVacio.Margin = new Padding(4, 0, 4, 0);
            lblCCVacio.Name = "lblCCVacio";
            lblCCVacio.Size = new Size(0, 21);
            lblCCVacio.TabIndex = 2;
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
            clientInfoContainer.Paint += clientInfoContainer_Paint;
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
            txtRazonSocial.Size = new Size(332, 32);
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
            contentPanel.Padding = new Padding(12);
            contentPanel.Size = new Size(1813, 755);
            contentPanel.TabIndex = 1;
            // 
            // contentContainer
            // 
            contentContainer.ColumnCount = 2;
            contentContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 75F));
            contentContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            contentContainer.Controls.Add(gridPanel, 0, 0);
            contentContainer.Controls.Add(actionsPanel, 1, 0);
            contentContainer.Dock = DockStyle.Fill;
            contentContainer.Location = new Point(12, 12);
            contentContainer.Margin = new Padding(4, 3, 4, 3);
            contentContainer.Name = "contentContainer";
            contentContainer.RowCount = 1;
            contentContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            contentContainer.Size = new Size(1789, 731);
            contentContainer.TabIndex = 0;
            // 
            // gridPanel
            // 
            gridPanel.Controls.Add(dgvPresupuestos);
            gridPanel.Dock = DockStyle.Fill;
            gridPanel.Location = new Point(4, 3);
            gridPanel.Margin = new Padding(4, 3, 4, 3);
            gridPanel.Name = "gridPanel";
            gridPanel.Padding = new Padding(12);
            gridPanel.Size = new Size(1333, 725);
            gridPanel.TabIndex = 0;
            // 
            // dgvPresupuestos
            // 
            dgvPresupuestos.AllowUserToAddRows = false;
            dgvPresupuestos.AllowUserToDeleteRows = false;
            dgvPresupuestos.AllowUserToResizeColumns = false;
            dgvPresupuestos.AllowUserToResizeRows = false;
            dgvPresupuestos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPresupuestos.BackgroundColor = Color.White;
            dgvPresupuestos.BorderStyle = BorderStyle.None;
            dgvPresupuestos.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(74, 144, 226);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(54, 124, 206);
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvPresupuestos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvPresupuestos.ColumnHeadersHeight = 50;
            dgvPresupuestos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(52, 58, 64);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(230, 240, 255);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(52, 58, 64);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvPresupuestos.DefaultCellStyle = dataGridViewCellStyle2;
            dgvPresupuestos.Dock = DockStyle.Fill;
            dgvPresupuestos.EnableHeadersVisualStyles = false;
            dgvPresupuestos.GridColor = Color.FromArgb(222, 226, 230);
            dgvPresupuestos.Location = new Point(12, 12);
            dgvPresupuestos.Margin = new Padding(4, 3, 4, 3);
            dgvPresupuestos.Name = "dgvPresupuestos";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(52, 58, 64);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(230, 240, 255);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(52, 58, 64);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvPresupuestos.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvPresupuestos.RowHeadersVisible = false;
            dgvPresupuestos.RowTemplate.Height = 40;
            dgvPresupuestos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPresupuestos.Size = new Size(1309, 701);
            dgvPresupuestos.TabIndex = 0;
            dgvPresupuestos.CellBeginEdit += dgvPresupuestos_CellBeginEdit;
            dgvPresupuestos.CellEndEdit += dgvPresupuestos_CellEndEdit;
            dgvPresupuestos.CellLeave += dgvPresupuestos_CellLeave;
            // 
            // actionsPanel
            // 
            actionsPanel.BackColor = Color.FromArgb(248, 249, 250);
            actionsPanel.Controls.Add(actionsContainer);
            actionsPanel.Dock = DockStyle.Fill;
            actionsPanel.Location = new Point(1345, 3);
            actionsPanel.Margin = new Padding(4, 3, 4, 3);
            actionsPanel.Name = "actionsPanel";
            actionsPanel.Padding = new Padding(18, 17, 18, 17);
            actionsPanel.Size = new Size(440, 725);
            actionsPanel.TabIndex = 1;
            // 
            // actionsContainer
            // 
            actionsContainer.ColumnCount = 1;
            actionsContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            actionsContainer.Controls.Add(totalPanel, 0, 0);
            actionsContainer.Controls.Add(buttonsPanel, 0, 1);
            actionsContainer.Dock = DockStyle.Fill;
            actionsContainer.Location = new Point(18, 17);
            actionsContainer.Margin = new Padding(4, 3, 4, 3);
            actionsContainer.Name = "actionsContainer";
            actionsContainer.RowCount = 2;
            actionsContainer.RowStyles.Add(new RowStyle(SizeType.Absolute, 138F));
            actionsContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            actionsContainer.Size = new Size(404, 691);
            actionsContainer.TabIndex = 0;
            // 
            // totalPanel
            // 
            totalPanel.BackColor = Color.White;
            totalPanel.Controls.Add(label6);
            totalPanel.Controls.Add(txtImporte);
            totalPanel.Dock = DockStyle.Fill;
            totalPanel.Location = new Point(4, 3);
            totalPanel.Margin = new Padding(4, 3, 4, 3);
            totalPanel.Name = "totalPanel";
            totalPanel.Padding = new Padding(23);
            totalPanel.Size = new Size(396, 132);
            totalPanel.TabIndex = 0;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.FromArgb(52, 58, 64);
            label6.Location = new Point(23, 23);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(145, 30);
            label6.TabIndex = 0;
            label6.Text = "Total Recibo:";
            // 
            // txtImporte
            // 
            txtImporte.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtImporte.ForeColor = Color.FromArgb(40, 167, 69);
            txtImporte.Location = new Point(23, 63);
            txtImporte.Margin = new Padding(4, 3, 4, 3);
            txtImporte.Name = "txtImporte";
            txtImporte.Size = new Size(349, 39);
            txtImporte.TabIndex = 1;
            txtImporte.TextAlign = HorizontalAlignment.Right;
            // 
            // buttonsPanel
            // 
            buttonsPanel.Controls.Add(buttonsContainer);
            buttonsPanel.Dock = DockStyle.Fill;
            buttonsPanel.Location = new Point(4, 141);
            buttonsPanel.Margin = new Padding(4, 3, 4, 3);
            buttonsPanel.Name = "buttonsPanel";
            buttonsPanel.Size = new Size(396, 547);
            buttonsPanel.TabIndex = 1;
            // 
            // buttonsContainer
            // 
            buttonsContainer.ColumnCount = 1;
            buttonsContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            buttonsContainer.Controls.Add(btnAgregar, 0, 0);
            buttonsContainer.Controls.Add(btnAnular, 0, 1);
            buttonsContainer.Controls.Add(btnExportarPdf, 0, 2);
            buttonsContainer.Dock = DockStyle.Top;
            buttonsContainer.Location = new Point(0, 0);
            buttonsContainer.Margin = new Padding(4, 3, 4, 3);
            buttonsContainer.Name = "buttonsContainer";
            buttonsContainer.RowCount = 3;
            buttonsContainer.RowStyles.Add(new RowStyle(SizeType.Absolute, 69F));
            buttonsContainer.RowStyles.Add(new RowStyle(SizeType.Absolute, 69F));
            buttonsContainer.RowStyles.Add(new RowStyle(SizeType.Absolute, 69F));
            buttonsContainer.Size = new Size(396, 208);
            buttonsContainer.TabIndex = 0;
            buttonsContainer.Paint += buttonsContainer_Paint;
            // 
            // btnAgregar
            // 
            btnAgregar.CustomizableEdges = customizableEdges3;
            btnAgregar.DisabledState.BorderColor = Color.DarkGray;
            btnAgregar.DisabledState.CustomBorderColor = Color.DarkGray;
            btnAgregar.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnAgregar.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnAgregar.Dock = DockStyle.Fill;
            btnAgregar.FillColor = Color.FromArgb(40, 167, 69);
            btnAgregar.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAgregar.ForeColor = Color.White;
            btnAgregar.Image = (Image)resources.GetObject("btnAgregar.Image");
            btnAgregar.ImageSize = new Size(24, 24);
            btnAgregar.Location = new Point(12, 12);
            btnAgregar.Margin = new Padding(12);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btnAgregar.Size = new Size(372, 45);
            btnAgregar.TabIndex = 0;
            btnAgregar.Text = "Guardar";
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnAnular
            // 
            btnAnular.CustomizableEdges = customizableEdges5;
            btnAnular.DisabledState.BorderColor = Color.DarkGray;
            btnAnular.DisabledState.CustomBorderColor = Color.DarkGray;
            btnAnular.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnAnular.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnAnular.Dock = DockStyle.Fill;
            btnAnular.FillColor = Color.FromArgb(74, 144, 226);
            btnAnular.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAnular.ForeColor = Color.White;
            btnAnular.Image = (Image)resources.GetObject("btnAnular.Image");
            btnAnular.ImageSize = new Size(24, 24);
            btnAnular.Location = new Point(12, 81);
            btnAnular.Margin = new Padding(12);
            btnAnular.Name = "btnAnular";
            btnAnular.ShadowDecoration.CustomizableEdges = customizableEdges6;
            btnAnular.Size = new Size(372, 45);
            btnAnular.TabIndex = 1;
            btnAnular.Text = "Anular";
            btnAnular.Click += guna2Button2_Click;
            // 
            // btnExportarPdf
            // 
            btnExportarPdf.CustomizableEdges = customizableEdges7;
            btnExportarPdf.DisabledState.BorderColor = Color.DarkGray;
            btnExportarPdf.DisabledState.CustomBorderColor = Color.DarkGray;
            btnExportarPdf.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnExportarPdf.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnExportarPdf.Dock = DockStyle.Fill;
            btnExportarPdf.FillColor = Color.FromArgb(255, 146, 0);
            btnExportarPdf.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExportarPdf.ForeColor = Color.White;
            btnExportarPdf.Image = (Image)resources.GetObject("btnExportarPdf.Image");
            btnExportarPdf.ImageSize = new Size(24, 24);
            btnExportarPdf.Location = new Point(12, 150);
            btnExportarPdf.Margin = new Padding(12);
            btnExportarPdf.Name = "btnExportarPdf";
            btnExportarPdf.ShadowDecoration.CustomizableEdges = customizableEdges8;
            btnExportarPdf.Size = new Size(372, 46);
            btnExportarPdf.TabIndex = 2;
            btnExportarPdf.Text = "Exportar PDF";
            btnExportarPdf.Visible = false;
            // 
            // txtCliente_ID
            // 
            txtCliente_ID.Location = new Point(1750, 58);
            txtCliente_ID.Margin = new Padding(4, 3, 4, 3);
            txtCliente_ID.Name = "txtCliente_ID";
            txtCliente_ID.Size = new Size(56, 23);
            txtCliente_ID.TabIndex = 1;
            txtCliente_ID.Visible = false;
            // 
            // frm_Recibo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 249, 250);
            ClientSize = new Size(1867, 1038);
            Controls.Add(txtCliente_ID);
            Controls.Add(mainPanel);
            Margin = new Padding(4, 3, 4, 3);
            MinimumSize = new Size(1397, 917);
            Name = "frm_Recibo";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Recibo";
            WindowState = FormWindowState.Maximized;
            Load += frm_Recibo_Load_1;
            Shown += frm_Recibo_Shown;
            mainPanel.ResumeLayout(false);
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
            gridPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPresupuestos).EndInit();
            actionsPanel.ResumeLayout(false);
            actionsContainer.ResumeLayout(false);
            totalPanel.ResumeLayout(false);
            totalPanel.PerformLayout();
            buttonsPanel.ResumeLayout(false);
            buttonsContainer.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel mainPanel;
        private System.Windows.Forms.TableLayoutPanel mainContainer;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.TableLayoutPanel headerContainer;
        private System.Windows.Forms.Panel searchPanel;
        private System.Windows.Forms.Label lblCCVacio;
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
        private System.Windows.Forms.Panel gridPanel;
        private System.Windows.Forms.DataGridView dgvPresupuestos;
        private System.Windows.Forms.Panel actionsPanel;
        private System.Windows.Forms.TableLayoutPanel actionsContainer;
        private System.Windows.Forms.Panel totalPanel;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtImporte;
        private System.Windows.Forms.Panel buttonsPanel;
        private System.Windows.Forms.TableLayoutPanel buttonsContainer;
        private Guna.UI2.WinForms.Guna2Button btnAgregar;
        private Guna.UI2.WinForms.Guna2Button btnAnular;
        private Guna.UI2.WinForms.Guna2Button btnExportarPdf;
        private System.Windows.Forms.TextBox txtCliente_ID;
    }
}

