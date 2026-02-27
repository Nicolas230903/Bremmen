namespace Markbal
{
    partial class Frm_DetalleCompras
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            mainPanel = new Panel();
            contentContainer = new TableLayoutPanel();
            dgvComprobantes = new DataGridView();
            detailsPanel = new Panel();
            txtCompraID = new TextBox();
            detailsContainer = new TableLayoutPanel();
            groupBox1 = new GroupBox();
            infoContainer1 = new TableLayoutPanel();
            label2 = new Label();
            txtComprobante = new TextBox();
            label4 = new Label();
            txtFechaRegistro = new TextBox();
            label6 = new Label();
            txtMontoTotal = new TextBox();
            label9 = new Label();
            txtPago = new TextBox();
            groupBox3 = new GroupBox();
            infoContainer2 = new TableLayoutPanel();
            label3 = new Label();
            txtCUIT = new TextBox();
            label7 = new Label();
            txtRazonSocial = new TextBox();
            additionalInfoPanel = new Panel();
            additionalContainer = new TableLayoutPanel();
            label11 = new Label();
            txtFormaPago = new TextBox();
            buttonsPanel = new Panel();
            btnGenerarPDF = new Guna.UI2.WinForms.Guna2Button();
            btnDeseleccionar = new Guna.UI2.WinForms.Guna2Button();
            headerPanel = new Panel();
            groupBox2 = new GroupBox();
            guna2HtmlLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            txtNroComp = new Guna.UI2.WinForms.Guna2TextBox();
            headerContainer = new TableLayoutPanel();
            label1 = new Label();
            searchContainer = new TableLayoutPanel();
            lblBusqueda = new Label();
            txtNroCom = new TextBox();
            mainPanel.SuspendLayout();
            contentContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvComprobantes).BeginInit();
            detailsPanel.SuspendLayout();
            detailsContainer.SuspendLayout();
            groupBox1.SuspendLayout();
            infoContainer1.SuspendLayout();
            groupBox3.SuspendLayout();
            infoContainer2.SuspendLayout();
            additionalInfoPanel.SuspendLayout();
            additionalContainer.SuspendLayout();
            buttonsPanel.SuspendLayout();
            headerPanel.SuspendLayout();
            groupBox2.SuspendLayout();
            headerContainer.SuspendLayout();
            searchContainer.SuspendLayout();
            SuspendLayout();
            // 
            // mainPanel
            // 
            mainPanel.BackColor = Color.White;
            mainPanel.Controls.Add(contentContainer);
            mainPanel.Controls.Add(detailsPanel);
            mainPanel.Controls.Add(headerPanel);
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.Location = new Point(0, 0);
            mainPanel.Margin = new Padding(4, 3, 4, 3);
            mainPanel.Name = "mainPanel";
            mainPanel.Padding = new Padding(18, 17, 18, 17);
            mainPanel.Size = new Size(1924, 938);
            mainPanel.TabIndex = 1;
            // 
            // contentContainer
            // 
            contentContainer.ColumnCount = 1;
            contentContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            contentContainer.Controls.Add(dgvComprobantes, 0, 0);
            contentContainer.Dock = DockStyle.Fill;
            contentContainer.Location = new Point(18, 155);
            contentContainer.Margin = new Padding(4, 3, 4, 3);
            contentContainer.Name = "contentContainer";
            contentContainer.RowCount = 1;
            contentContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            contentContainer.Size = new Size(1888, 542);
            contentContainer.TabIndex = 2;
            // 
            // dgvComprobantes
            // 
            dgvComprobantes.AllowUserToAddRows = false;
            dgvComprobantes.AllowUserToDeleteRows = false;
            dgvComprobantes.AllowUserToResizeColumns = false;
            dgvComprobantes.AllowUserToResizeRows = false;
            dgvComprobantes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvComprobantes.BackgroundColor = Color.White;
            dgvComprobantes.BorderStyle = BorderStyle.None;
            dgvComprobantes.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(74, 144, 226);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(54, 124, 206);
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvComprobantes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvComprobantes.ColumnHeadersHeight = 45;
            dgvComprobantes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(52, 58, 64);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(230, 240, 255);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(52, 58, 64);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvComprobantes.DefaultCellStyle = dataGridViewCellStyle2;
            dgvComprobantes.Dock = DockStyle.Fill;
            dgvComprobantes.EnableHeadersVisualStyles = false;
            dgvComprobantes.GridColor = Color.FromArgb(222, 226, 230);
            dgvComprobantes.Location = new Point(4, 3);
            dgvComprobantes.Margin = new Padding(4, 3, 4, 3);
            dgvComprobantes.Name = "dgvComprobantes";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(52, 58, 64);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(230, 240, 255);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(52, 58, 64);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvComprobantes.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvComprobantes.RowHeadersVisible = false;
            dgvComprobantes.RowHeadersWidth = 62;
            dgvComprobantes.RowTemplate.DefaultCellStyle.SelectionBackColor = Color.FromArgb(230, 240, 255);
            dgvComprobantes.RowTemplate.DefaultCellStyle.SelectionForeColor = Color.FromArgb(52, 58, 64);
            dgvComprobantes.RowTemplate.Height = 35;
            dgvComprobantes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvComprobantes.ShowEditingIcon = false;
            dgvComprobantes.Size = new Size(1880, 536);
            dgvComprobantes.TabIndex = 0;
            dgvComprobantes.SelectionChanged += dgvComprobantes_SelectionChanged_1;
            // 
            // detailsPanel
            // 
            detailsPanel.BackColor = Color.FromArgb(248, 249, 250);
            detailsPanel.Controls.Add(txtCompraID);
            detailsPanel.Controls.Add(detailsContainer);
            detailsPanel.Dock = DockStyle.Bottom;
            detailsPanel.Location = new Point(18, 697);
            detailsPanel.Margin = new Padding(4, 3, 4, 3);
            detailsPanel.Name = "detailsPanel";
            detailsPanel.Padding = new Padding(18, 17, 18, 17);
            detailsPanel.Size = new Size(1888, 224);
            detailsPanel.TabIndex = 1;
            // 
            // txtCompraID
            // 
            txtCompraID.Location = new Point(394, 9);
            txtCompraID.Margin = new Padding(4, 3, 4, 3);
            txtCompraID.Name = "txtCompraID";
            txtCompraID.Size = new Size(116, 23);
            txtCompraID.TabIndex = 1;
            txtCompraID.Visible = false;
            // 
            // detailsContainer
            // 
            detailsContainer.ColumnCount = 4;
            detailsContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            detailsContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            detailsContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            detailsContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            detailsContainer.Controls.Add(groupBox1, 0, 0);
            detailsContainer.Controls.Add(groupBox3, 1, 0);
            detailsContainer.Controls.Add(additionalInfoPanel, 2, 0);
            detailsContainer.Controls.Add(buttonsPanel, 3, 0);
            detailsContainer.Dock = DockStyle.Fill;
            detailsContainer.Location = new Point(18, 17);
            detailsContainer.Margin = new Padding(4, 3, 4, 3);
            detailsContainer.Name = "detailsContainer";
            detailsContainer.RowCount = 1;
            detailsContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            detailsContainer.Size = new Size(1852, 190);
            detailsContainer.TabIndex = 0;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(infoContainer1);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.ForeColor = Color.FromArgb(52, 58, 64);
            groupBox1.Location = new Point(4, 3);
            groupBox1.Margin = new Padding(4, 3, 12, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(12, 12, 12, 12);
            groupBox1.Size = new Size(539, 184);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Información del Comprobante";
            // 
            // infoContainer1
            // 
            infoContainer1.ColumnCount = 2;
            infoContainer1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            infoContainer1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            infoContainer1.Controls.Add(label2, 0, 0);
            infoContainer1.Controls.Add(txtComprobante, 1, 0);
            infoContainer1.Controls.Add(label4, 0, 1);
            infoContainer1.Controls.Add(txtFechaRegistro, 1, 1);
            infoContainer1.Controls.Add(label6, 0, 3);
            infoContainer1.Controls.Add(txtMontoTotal, 1, 3);
            infoContainer1.Controls.Add(label9, 0, 4);
            infoContainer1.Controls.Add(txtPago, 1, 4);
            infoContainer1.Dock = DockStyle.Fill;
            infoContainer1.Location = new Point(12, 32);
            infoContainer1.Margin = new Padding(4, 3, 4, 3);
            infoContainer1.Name = "infoContainer1";
            infoContainer1.RowCount = 5;
            infoContainer1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            infoContainer1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            infoContainer1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            infoContainer1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            infoContainer1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            infoContainer1.RowStyles.Add(new RowStyle(SizeType.Absolute, 23F));
            infoContainer1.Size = new Size(515, 140);
            infoContainer1.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Dock = DockStyle.Fill;
            label2.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(52, 58, 64);
            label2.Location = new Point(4, 0);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(198, 28);
            label2.TabIndex = 0;
            label2.Text = "Comprobante:";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtComprobante
            // 
            txtComprobante.Dock = DockStyle.Fill;
            txtComprobante.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtComprobante.Location = new Point(210, 3);
            txtComprobante.Margin = new Padding(4, 3, 4, 3);
            txtComprobante.Name = "txtComprobante";
            txtComprobante.Size = new Size(301, 25);
            txtComprobante.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Dock = DockStyle.Fill;
            label4.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(52, 58, 64);
            label4.Location = new Point(4, 28);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(198, 28);
            label4.TabIndex = 2;
            label4.Text = "Fecha:";
            label4.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtFechaRegistro
            // 
            txtFechaRegistro.Dock = DockStyle.Fill;
            txtFechaRegistro.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFechaRegistro.Location = new Point(210, 31);
            txtFechaRegistro.Margin = new Padding(4, 3, 4, 3);
            txtFechaRegistro.Name = "txtFechaRegistro";
            txtFechaRegistro.Size = new Size(301, 25);
            txtFechaRegistro.TabIndex = 3;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Dock = DockStyle.Fill;
            label6.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.FromArgb(52, 58, 64);
            label6.Location = new Point(4, 84);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(198, 28);
            label6.TabIndex = 6;
            label6.Text = "Monto Total:";
            label6.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtMontoTotal
            // 
            txtMontoTotal.Dock = DockStyle.Fill;
            txtMontoTotal.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtMontoTotal.ForeColor = Color.FromArgb(40, 167, 69);
            txtMontoTotal.Location = new Point(210, 87);
            txtMontoTotal.Margin = new Padding(4, 3, 4, 3);
            txtMontoTotal.Name = "txtMontoTotal";
            txtMontoTotal.Size = new Size(301, 25);
            txtMontoTotal.TabIndex = 7;
            txtMontoTotal.TextAlign = HorizontalAlignment.Right;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Dock = DockStyle.Fill;
            label9.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.FromArgb(52, 58, 64);
            label9.Location = new Point(4, 112);
            label9.Margin = new Padding(4, 0, 4, 0);
            label9.Name = "label9";
            label9.Size = new Size(198, 28);
            label9.TabIndex = 8;
            label9.Text = "Pago:";
            label9.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtPago
            // 
            txtPago.Dock = DockStyle.Fill;
            txtPago.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPago.Location = new Point(210, 115);
            txtPago.Margin = new Padding(4, 3, 4, 3);
            txtPago.Name = "txtPago";
            txtPago.Size = new Size(301, 25);
            txtPago.TabIndex = 9;
            txtPago.TextAlign = HorizontalAlignment.Right;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(infoContainer2);
            groupBox3.Dock = DockStyle.Fill;
            groupBox3.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox3.ForeColor = Color.FromArgb(52, 58, 64);
            groupBox3.Location = new Point(559, 3);
            groupBox3.Margin = new Padding(4, 3, 12, 3);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new Padding(12, 12, 12, 12);
            groupBox3.Size = new Size(539, 184);
            groupBox3.TabIndex = 1;
            groupBox3.TabStop = false;
            groupBox3.Text = "Información Cliente";
            // 
            // infoContainer2
            // 
            infoContainer2.ColumnCount = 2;
            infoContainer2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            infoContainer2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            infoContainer2.Controls.Add(label3, 0, 0);
            infoContainer2.Controls.Add(txtCUIT, 1, 0);
            infoContainer2.Controls.Add(label7, 0, 1);
            infoContainer2.Controls.Add(txtRazonSocial, 1, 1);
            infoContainer2.Dock = DockStyle.Fill;
            infoContainer2.Location = new Point(12, 32);
            infoContainer2.Margin = new Padding(4, 3, 4, 3);
            infoContainer2.Name = "infoContainer2";
            infoContainer2.RowCount = 5;
            infoContainer2.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            infoContainer2.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            infoContainer2.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            infoContainer2.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            infoContainer2.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            infoContainer2.Size = new Size(515, 140);
            infoContainer2.TabIndex = 0;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Dock = DockStyle.Fill;
            label3.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(52, 58, 64);
            label3.Location = new Point(4, 0);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(198, 28);
            label3.TabIndex = 0;
            label3.Text = "CUIT:";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtCUIT
            // 
            txtCUIT.Dock = DockStyle.Fill;
            txtCUIT.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCUIT.Location = new Point(210, 3);
            txtCUIT.Margin = new Padding(4, 3, 4, 3);
            txtCUIT.Name = "txtCUIT";
            txtCUIT.Size = new Size(301, 25);
            txtCUIT.TabIndex = 1;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Dock = DockStyle.Fill;
            label7.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.FromArgb(52, 58, 64);
            label7.Location = new Point(4, 28);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(198, 28);
            label7.TabIndex = 2;
            label7.Text = "Razón Social:";
            label7.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtRazonSocial
            // 
            txtRazonSocial.Dock = DockStyle.Fill;
            txtRazonSocial.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtRazonSocial.Location = new Point(210, 31);
            txtRazonSocial.Margin = new Padding(4, 3, 4, 3);
            txtRazonSocial.Name = "txtRazonSocial";
            txtRazonSocial.Size = new Size(301, 25);
            txtRazonSocial.TabIndex = 3;
            // 
            // additionalInfoPanel
            // 
            additionalInfoPanel.Controls.Add(additionalContainer);
            additionalInfoPanel.Dock = DockStyle.Fill;
            additionalInfoPanel.Location = new Point(1114, 3);
            additionalInfoPanel.Margin = new Padding(4, 3, 12, 3);
            additionalInfoPanel.Name = "additionalInfoPanel";
            additionalInfoPanel.Size = new Size(447, 184);
            additionalInfoPanel.TabIndex = 2;
            // 
            // additionalContainer
            // 
            additionalContainer.ColumnCount = 2;
            additionalContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            additionalContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            additionalContainer.Controls.Add(label11, 0, 1);
            additionalContainer.Controls.Add(txtFormaPago, 1, 1);
            additionalContainer.Dock = DockStyle.Fill;
            additionalContainer.Location = new Point(0, 0);
            additionalContainer.Margin = new Padding(4, 3, 4, 3);
            additionalContainer.Name = "additionalContainer";
            additionalContainer.RowCount = 5;
            additionalContainer.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            additionalContainer.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            additionalContainer.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            additionalContainer.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            additionalContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            additionalContainer.Size = new Size(447, 184);
            additionalContainer.TabIndex = 0;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Dock = DockStyle.Fill;
            label11.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.FromArgb(52, 58, 64);
            label11.Location = new Point(4, 40);
            label11.Margin = new Padding(4, 0, 4, 0);
            label11.Name = "label11";
            label11.Size = new Size(193, 40);
            label11.TabIndex = 2;
            label11.Text = "Forma de Pago:";
            label11.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtFormaPago
            // 
            txtFormaPago.Dock = DockStyle.Fill;
            txtFormaPago.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFormaPago.Location = new Point(205, 46);
            txtFormaPago.Margin = new Padding(4, 6, 4, 6);
            txtFormaPago.Name = "txtFormaPago";
            txtFormaPago.Size = new Size(238, 25);
            txtFormaPago.TabIndex = 3;
            // 
            // buttonsPanel
            // 
            buttonsPanel.Controls.Add(btnGenerarPDF);
            buttonsPanel.Controls.Add(btnDeseleccionar);
            buttonsPanel.Dock = DockStyle.Fill;
            buttonsPanel.Location = new Point(1577, 3);
            buttonsPanel.Margin = new Padding(4, 3, 4, 3);
            buttonsPanel.Name = "buttonsPanel";
            buttonsPanel.Padding = new Padding(12, 23, 0, 23);
            buttonsPanel.Size = new Size(271, 184);
            buttonsPanel.TabIndex = 3;
            // 
            // btnGenerarPDF
            // 
            btnGenerarPDF.CustomizableEdges = customizableEdges1;
            btnGenerarPDF.DisabledState.BorderColor = Color.DarkGray;
            btnGenerarPDF.DisabledState.CustomBorderColor = Color.DarkGray;
            btnGenerarPDF.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnGenerarPDF.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnGenerarPDF.Dock = DockStyle.Bottom;
            btnGenerarPDF.FillColor = Color.FromArgb(74, 144, 226);
            btnGenerarPDF.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGenerarPDF.ForeColor = Color.White;
            btnGenerarPDF.Location = new Point(12, 109);
            btnGenerarPDF.Margin = new Padding(2);
            btnGenerarPDF.Name = "btnGenerarPDF";
            btnGenerarPDF.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnGenerarPDF.Size = new Size(259, 52);
            btnGenerarPDF.TabIndex = 1;
            btnGenerarPDF.Text = "ReImprimir";
            btnGenerarPDF.Visible = false;
            // 
            // btnDeseleccionar
            // 
            btnDeseleccionar.CustomizableEdges = customizableEdges3;
            btnDeseleccionar.DisabledState.BorderColor = Color.DarkGray;
            btnDeseleccionar.DisabledState.CustomBorderColor = Color.DarkGray;
            btnDeseleccionar.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnDeseleccionar.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnDeseleccionar.Dock = DockStyle.Top;
            btnDeseleccionar.FillColor = Color.FromArgb(108, 117, 125);
            btnDeseleccionar.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeseleccionar.ForeColor = Color.White;
            btnDeseleccionar.Location = new Point(12, 23);
            btnDeseleccionar.Margin = new Padding(2);
            btnDeseleccionar.Name = "btnDeseleccionar";
            btnDeseleccionar.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btnDeseleccionar.Size = new Size(259, 52);
            btnDeseleccionar.TabIndex = 0;
            btnDeseleccionar.Text = "Deseleccionar";
            btnDeseleccionar.Click += btnDeseleccionar_Click;
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.White;
            headerPanel.Controls.Add(groupBox2);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(18, 17);
            headerPanel.Margin = new Padding(4, 3, 4, 3);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(1888, 138);
            headerPanel.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(guna2HtmlLabel1);
            groupBox2.Controls.Add(txtNroComp);
            groupBox2.Controls.Add(headerContainer);
            groupBox2.Dock = DockStyle.Fill;
            groupBox2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox2.ForeColor = Color.FromArgb(52, 58, 64);
            groupBox2.Location = new Point(0, 0);
            groupBox2.Margin = new Padding(4, 3, 4, 3);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(18, 17, 18, 17);
            groupBox2.Size = new Size(1888, 138);
            groupBox2.TabIndex = 0;
            groupBox2.TabStop = false;
            // 
            // guna2HtmlLabel1
            // 
            guna2HtmlLabel1.BackColor = Color.Transparent;
            guna2HtmlLabel1.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            guna2HtmlLabel1.Location = new Point(1135, 35);
            guna2HtmlLabel1.Margin = new Padding(4, 3, 4, 3);
            guna2HtmlLabel1.Name = "guna2HtmlLabel1";
            guna2HtmlLabel1.Size = new Size(85, 30);
            guna2HtmlLabel1.TabIndex = 2;
            guna2HtmlLabel1.Text = "BUSCAR:";
            // 
            // txtNroComp
            // 
            txtNroComp.Cursor = Cursors.IBeam;
            txtNroComp.CustomizableEdges = customizableEdges5;
            txtNroComp.DefaultText = "";
            txtNroComp.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtNroComp.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtNroComp.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtNroComp.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtNroComp.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txtNroComp.Font = new Font("Segoe UI", 9F);
            txtNroComp.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtNroComp.Location = new Point(1246, 32);
            txtNroComp.Margin = new Padding(4, 3, 4, 3);
            txtNroComp.Name = "txtNroComp";
            txtNroComp.PasswordChar = '\0';
            txtNroComp.PlaceholderText = "";
            txtNroComp.SelectedText = "";
            txtNroComp.ShadowDecoration.CustomizableEdges = customizableEdges6;
            txtNroComp.Size = new Size(457, 42);
            txtNroComp.TabIndex = 1;
            txtNroComp.TextChanged += txtNroComp_TextChanged_1;
            // 
            // headerContainer
            // 
            headerContainer.ColumnCount = 1;
            headerContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            headerContainer.Controls.Add(label1, 0, 0);
            headerContainer.Controls.Add(searchContainer, 0, 1);
            headerContainer.Dock = DockStyle.Fill;
            headerContainer.Location = new Point(18, 39);
            headerContainer.Margin = new Padding(4, 3, 4, 3);
            headerContainer.Name = "headerContainer";
            headerContainer.RowCount = 2;
            headerContainer.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            headerContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            headerContainer.Size = new Size(1852, 82);
            headerContainer.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Dock = DockStyle.Fill;
            label1.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(52, 58, 64);
            label1.Location = new Point(4, 0);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(1844, 46);
            label1.TabIndex = 0;
            label1.Text = "DETALLES DE COMPRAS";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // searchContainer
            // 
            searchContainer.ColumnCount = 3;
            searchContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            searchContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 175F));
            searchContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 467F));
            searchContainer.Controls.Add(lblBusqueda, 1, 0);
            searchContainer.Controls.Add(txtNroCom, 2, 0);
            searchContainer.Dock = DockStyle.Fill;
            searchContainer.Location = new Point(4, 49);
            searchContainer.Margin = new Padding(4, 3, 4, 3);
            searchContainer.Name = "searchContainer";
            searchContainer.RowCount = 1;
            searchContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            searchContainer.Size = new Size(1844, 30);
            searchContainer.TabIndex = 1;
            // 
            // lblBusqueda
            // 
            lblBusqueda.AutoSize = true;
            lblBusqueda.Dock = DockStyle.Fill;
            lblBusqueda.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBusqueda.ForeColor = Color.FromArgb(108, 117, 125);
            lblBusqueda.Location = new Point(1206, 0);
            lblBusqueda.Margin = new Padding(4, 0, 4, 0);
            lblBusqueda.Name = "lblBusqueda";
            lblBusqueda.Size = new Size(167, 30);
            lblBusqueda.TabIndex = 0;
            lblBusqueda.Text = "Buscar por:";
            lblBusqueda.TextAlign = ContentAlignment.MiddleRight;
            lblBusqueda.Visible = false;
            // 
            // txtNroCom
            // 
            txtNroCom.Dock = DockStyle.Fill;
            txtNroCom.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNroCom.Location = new Point(1381, 3);
            txtNroCom.Margin = new Padding(4, 3, 4, 3);
            txtNroCom.Name = "txtNroCom";
            txtNroCom.Size = new Size(459, 29);
            txtNroCom.TabIndex = 1;
            txtNroCom.Visible = false;
            // 
            // Frm_DetalleCompras
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            ClientSize = new Size(1924, 938);
            Controls.Add(mainPanel);
            Margin = new Padding(4, 3, 4, 3);
            Name = "Frm_DetalleCompras";
            Text = "Frm_DetalleCompras";
            Load += Frm_DetalleCompras_Load;
            mainPanel.ResumeLayout(false);
            contentContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvComprobantes).EndInit();
            detailsPanel.ResumeLayout(false);
            detailsPanel.PerformLayout();
            detailsContainer.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            infoContainer1.ResumeLayout(false);
            infoContainer1.PerformLayout();
            groupBox3.ResumeLayout(false);
            infoContainer2.ResumeLayout(false);
            infoContainer2.PerformLayout();
            additionalInfoPanel.ResumeLayout(false);
            additionalContainer.ResumeLayout(false);
            additionalContainer.PerformLayout();
            buttonsPanel.ResumeLayout(false);
            headerPanel.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            headerContainer.ResumeLayout(false);
            headerContainer.PerformLayout();
            searchContainer.ResumeLayout(false);
            searchContainer.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel mainPanel;
        private System.Windows.Forms.TableLayoutPanel contentContainer;
        private System.Windows.Forms.DataGridView dgvComprobantes;
        private System.Windows.Forms.Panel detailsPanel;
        private System.Windows.Forms.TableLayoutPanel detailsContainer;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TableLayoutPanel infoContainer1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtComprobante;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtFechaRegistro;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtMontoTotal;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtPago;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TableLayoutPanel infoContainer2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtCUIT;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtRazonSocial;
        private System.Windows.Forms.Panel additionalInfoPanel;
        private System.Windows.Forms.TableLayoutPanel additionalContainer;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtFormaPago;
        private System.Windows.Forms.Panel buttonsPanel;
        private Guna.UI2.WinForms.Guna2Button btnGenerarPDF;
        private Guna.UI2.WinForms.Guna2Button btnDeseleccionar;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.GroupBox groupBox2;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel1;
        private Guna.UI2.WinForms.Guna2TextBox txtNroComp;
        private System.Windows.Forms.TableLayoutPanel headerContainer;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TableLayoutPanel searchContainer;
        private System.Windows.Forms.Label lblBusqueda;
        private System.Windows.Forms.TextBox txtNroCom;
        private System.Windows.Forms.TextBox txtCompraID;
    }
}