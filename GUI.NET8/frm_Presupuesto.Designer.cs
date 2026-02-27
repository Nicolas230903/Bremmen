namespace Markbal
{
    partial class frm_Presupuesto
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
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            mainPanel = new Panel();
            dataGridView1 = new DataGridView();
            Producto_ID = new DataGridViewTextBoxColumn();
            Codigo = new DataGridViewTextBoxColumn();
            Producto = new DataGridViewTextBoxColumn();
            Descrip = new DataGridViewTextBoxColumn();
            Precio = new DataGridViewTextBoxColumn();
            Cantidad = new DataGridViewTextBoxColumn();
            Iva = new DataGridViewTextBoxColumn();
            SubTotal = new DataGridViewTextBoxColumn();
            Deposito_ID = new DataGridViewTextBoxColumn();
            Descuento = new DataGridViewTextBoxColumn();
            BtnEliminar = new DataGridViewButtonColumn();
            groupBox3 = new GroupBox();
            txtPrecioXBulto = new TextBox();
            txtPrecioX100 = new TextBox();
            txtPrecioX50 = new TextBox();
            productInfoContainer = new TableLayoutPanel();
            txtPrecioCosto = new TextBox();
            lblCodigo = new Label();
            txtCodigo = new TextBox();
            btnBuscarProducto = new FontAwesome.Sharp.IconButton();
            lblProducto = new Label();
            txtProducto = new TextBox();
            label4 = new Label();
            cmbListaCantidad = new Guna.UI2.WinForms.Guna2ComboBox();
            label11 = new Label();
            txtCant = new TextBox();
            label9 = new Label();
            txtPrecioVenta1 = new TextBox();
            BtnAgregarProducto = new FontAwesome.Sharp.IconButton();
            txtDescuento = new TextBox();
            guna2HtmlLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            cmbListaPrecios = new Guna.UI2.WinForms.Guna2ComboBox();
            txtDescripcion = new TextBox();
            txtPrecioX25 = new TextBox();
            txtPrecioUni = new TextBox();
            txtPrecioX10 = new TextBox();
            txtPrecioX20 = new TextBox();
            totalPanel = new Panel();
            guna2HtmlLabel4 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            txtNeto = new TextBox();
            guna2HtmlLabel3 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            txtMontoIva = new TextBox();
            guna2HtmlLabel2 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            txtDescGen = new TextBox();
            btnCrearPresupuesto = new FontAwesome.Sharp.IconButton();
            txtTotal = new TextBox();
            lblTotal = new Label();
            label1 = new Label();
            txtIva = new TextBox();
            txtProducto_ID = new TextBox();
            txtPrecioVenta = new TextBox();
            txtUtilidad = new TextBox();
            txtPorcenX10 = new TextBox();
            txtPorcenX25 = new TextBox();
            txtPorcenX20 = new TextBox();
            txtPorcenX100 = new TextBox();
            txtPorcenXBulto = new TextBox();
            txtPorcenX50 = new TextBox();
            txtDeposito = new TextBox();
            txtStock = new TextBox();
            trmDecuento = new System.Windows.Forms.Timer(components);
            mainPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox3.SuspendLayout();
            productInfoContainer.SuspendLayout();
            totalPanel.SuspendLayout();
            SuspendLayout();
            // 
            // mainPanel
            // 
            mainPanel.BackColor = Color.White;
            mainPanel.Controls.Add(dataGridView1);
            mainPanel.Controls.Add(groupBox3);
            mainPanel.Controls.Add(totalPanel);
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.Location = new Point(0, 0);
            mainPanel.Margin = new Padding(4, 3, 4, 3);
            mainPanel.Name = "mainPanel";
            mainPanel.Padding = new Padding(23);
            mainPanel.Size = new Size(1648, 923);
            mainPanel.TabIndex = 0;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(74, 144, 226);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(54, 124, 206);
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.ColumnHeadersHeight = 45;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Producto_ID, Codigo, Producto, Descrip, Precio, Cantidad, Iva, SubTotal, Deposito_ID, Descuento, BtnEliminar });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(52, 58, 64);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(230, 240, 255);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(52, 58, 64);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.EditMode = DataGridViewEditMode.EditOnEnter;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.GridColor = Color.FromArgb(222, 226, 230);
            dataGridView1.Location = new Point(23, 286);
            dataGridView1.Margin = new Padding(4, 3, 4, 3);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(52, 58, 64);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(230, 240, 255);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(52, 58, 64);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowTemplate.Height = 35;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(1602, 522);
            dataGridView1.TabIndex = 2;
            dataGridView1.CellBeginEdit += dataGridView1_CellBeginEdit;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            dataGridView1.CellEndEdit += dataGridView1_CellEndEdit;
            dataGridView1.CellPainting += dataGridView1_CellPainting;
            dataGridView1.EditingControlShowing += dataGridView1_EditingControlShowing;
            // 
            // Producto_ID
            // 
            Producto_ID.HeaderText = "ID";
            Producto_ID.Name = "Producto_ID";
            Producto_ID.Visible = false;
            // 
            // Codigo
            // 
            Codigo.HeaderText = "Código";
            Codigo.Name = "Codigo";
            // 
            // Producto
            // 
            Producto.HeaderText = "Producto";
            Producto.Name = "Producto";
            // 
            // Descrip
            // 
            Descrip.HeaderText = "Descripción";
            Descrip.Name = "Descrip";
            // 
            // Precio
            // 
            Precio.HeaderText = "Precio";
            Precio.Name = "Precio";
            // 
            // Cantidad
            // 
            Cantidad.HeaderText = "Cantidad";
            Cantidad.Name = "Cantidad";
            // 
            // Iva
            // 
            Iva.HeaderText = "Iva";
            Iva.Name = "Iva";
            // 
            // SubTotal
            // 
            SubTotal.HeaderText = "SubTotal";
            SubTotal.Name = "SubTotal";
            // 
            // Deposito_ID
            // 
            Deposito_ID.HeaderText = "Deposito_ID";
            Deposito_ID.Name = "Deposito_ID";
            Deposito_ID.Visible = false;
            // 
            // Descuento
            // 
            Descuento.HeaderText = "Descuento";
            Descuento.Name = "Descuento";
            // 
            // BtnEliminar
            // 
            BtnEliminar.HeaderText = "Eliminar";
            BtnEliminar.Name = "BtnEliminar";
            BtnEliminar.Text = "";
            BtnEliminar.UseColumnTextForButtonValue = true;
            // 
            // groupBox3
            // 
            groupBox3.BackColor = Color.White;
            groupBox3.Controls.Add(txtPrecioXBulto);
            groupBox3.Controls.Add(txtPrecioX100);
            groupBox3.Controls.Add(txtPrecioX50);
            groupBox3.Controls.Add(productInfoContainer);
            groupBox3.Controls.Add(txtDescripcion);
            groupBox3.Controls.Add(txtPrecioX25);
            groupBox3.Controls.Add(txtPrecioUni);
            groupBox3.Controls.Add(txtPrecioX10);
            groupBox3.Controls.Add(txtPrecioX20);
            groupBox3.Dock = DockStyle.Top;
            groupBox3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox3.ForeColor = Color.FromArgb(52, 58, 64);
            groupBox3.Location = new Point(23, 23);
            groupBox3.Margin = new Padding(4, 3, 4, 3);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new Padding(18, 17, 18, 17);
            groupBox3.Size = new Size(1602, 263);
            groupBox3.TabIndex = 1;
            groupBox3.TabStop = false;
            groupBox3.Text = "INFORMACIÓN DEL PRODUCTO";
            groupBox3.Enter += groupBox3_Enter;
            // 
            // txtPrecioXBulto
            // 
            txtPrecioXBulto.Location = new Point(-44, 226);
            txtPrecioXBulto.Margin = new Padding(4, 3, 4, 3);
            txtPrecioXBulto.Multiline = true;
            txtPrecioXBulto.Name = "txtPrecioXBulto";
            txtPrecioXBulto.Size = new Size(116, 22);
            txtPrecioXBulto.TabIndex = 36;
            txtPrecioXBulto.Visible = false;
            // 
            // txtPrecioX100
            // 
            txtPrecioX100.Location = new Point(-44, 196);
            txtPrecioX100.Margin = new Padding(4, 3, 4, 3);
            txtPrecioX100.Multiline = true;
            txtPrecioX100.Name = "txtPrecioX100";
            txtPrecioX100.Size = new Size(116, 22);
            txtPrecioX100.TabIndex = 35;
            txtPrecioX100.Visible = false;
            // 
            // txtPrecioX50
            // 
            txtPrecioX50.Location = new Point(-44, 166);
            txtPrecioX50.Margin = new Padding(4, 3, 4, 3);
            txtPrecioX50.Multiline = true;
            txtPrecioX50.Name = "txtPrecioX50";
            txtPrecioX50.Size = new Size(116, 22);
            txtPrecioX50.TabIndex = 34;
            txtPrecioX50.Visible = false;
            // 
            // productInfoContainer
            // 
            productInfoContainer.BackColor = Color.FromArgb(74, 144, 226);
            productInfoContainer.ColumnCount = 7;
            productInfoContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.28571F));
            productInfoContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.28571F));
            productInfoContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.28571F));
            productInfoContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.28571F));
            productInfoContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.28571F));
            productInfoContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.28571F));
            productInfoContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.28571F));
            productInfoContainer.Controls.Add(txtPrecioCosto, 0, 2);
            productInfoContainer.Controls.Add(lblCodigo, 0, 0);
            productInfoContainer.Controls.Add(txtCodigo, 0, 1);
            productInfoContainer.Controls.Add(btnBuscarProducto, 0, 2);
            productInfoContainer.Controls.Add(lblProducto, 1, 0);
            productInfoContainer.Controls.Add(txtProducto, 1, 1);
            productInfoContainer.Controls.Add(label4, 2, 0);
            productInfoContainer.Controls.Add(cmbListaCantidad, 2, 1);
            productInfoContainer.Controls.Add(label11, 3, 0);
            productInfoContainer.Controls.Add(txtCant, 3, 1);
            productInfoContainer.Controls.Add(label9, 4, 0);
            productInfoContainer.Controls.Add(txtPrecioVenta1, 4, 1);
            productInfoContainer.Controls.Add(BtnAgregarProducto, 6, 1);
            productInfoContainer.Controls.Add(txtDescuento, 5, 1);
            productInfoContainer.Controls.Add(guna2HtmlLabel1, 5, 0);
            productInfoContainer.Controls.Add(cmbListaPrecios, 2, 2);
            productInfoContainer.Dock = DockStyle.Fill;
            productInfoContainer.Location = new Point(18, 39);
            productInfoContainer.Margin = new Padding(4, 3, 4, 3);
            productInfoContainer.Name = "productInfoContainer";
            productInfoContainer.Padding = new Padding(12);
            productInfoContainer.RowCount = 3;
            productInfoContainer.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            productInfoContainer.RowStyles.Add(new RowStyle(SizeType.Absolute, 69F));
            productInfoContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            productInfoContainer.RowStyles.Add(new RowStyle(SizeType.Absolute, 23F));
            productInfoContainer.Size = new Size(1566, 207);
            productInfoContainer.TabIndex = 0;
            // 
            // txtPrecioCosto
            // 
            txtPrecioCosto.BackColor = Color.LawnGreen;
            txtPrecioCosto.Dock = DockStyle.Fill;
            txtPrecioCosto.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtPrecioCosto.Location = new Point(236, 130);
            txtPrecioCosto.Margin = new Padding(4, 3, 12, 3);
            txtPrecioCosto.Multiline = true;
            txtPrecioCosto.Name = "txtPrecioCosto";
            txtPrecioCosto.Size = new Size(204, 62);
            txtPrecioCosto.TabIndex = 19;
            txtPrecioCosto.TextAlign = HorizontalAlignment.Right;
            txtPrecioCosto.Visible = false;
            txtPrecioCosto.TextChanged += txtPrecioCosto_TextChanged;
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Dock = DockStyle.Fill;
            lblCodigo.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCodigo.ForeColor = Color.FromArgb(52, 58, 64);
            lblCodigo.Location = new Point(16, 12);
            lblCodigo.Margin = new Padding(4, 0, 4, 0);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(212, 46);
            lblCodigo.TabIndex = 0;
            lblCodigo.Text = "Código:";
            lblCodigo.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtCodigo
            // 
            txtCodigo.BackColor = Color.FromArgb(74, 144, 226);
            txtCodigo.Dock = DockStyle.Fill;
            txtCodigo.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCodigo.Location = new Point(16, 61);
            txtCodigo.Margin = new Padding(4, 3, 12, 3);
            txtCodigo.Multiline = true;
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(204, 63);
            txtCodigo.TabIndex = 1;
            txtCodigo.TextChanged += txtCodigo_TextChanged;
            txtCodigo.KeyPress += txtCodigo_KeyPress_1;
            txtCodigo.KeyUp += txtCodigo_KeyUp;
            // 
            // btnBuscarProducto
            // 
            btnBuscarProducto.BackColor = Color.Yellow;
            btnBuscarProducto.BackgroundImageLayout = ImageLayout.Center;
            btnBuscarProducto.Dock = DockStyle.Fill;
            btnBuscarProducto.FlatStyle = FlatStyle.Flat;
            btnBuscarProducto.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBuscarProducto.ForeColor = Color.Black;
            btnBuscarProducto.IconChar = FontAwesome.Sharp.IconChar.None;
            btnBuscarProducto.IconColor = Color.Black;
            btnBuscarProducto.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnBuscarProducto.IconSize = 30;
            btnBuscarProducto.Location = new Point(16, 130);
            btnBuscarProducto.Margin = new Padding(4, 3, 12, 3);
            btnBuscarProducto.Name = "btnBuscarProducto";
            btnBuscarProducto.Size = new Size(204, 62);
            btnBuscarProducto.TabIndex = 2;
            btnBuscarProducto.Text = "Buscar";
            btnBuscarProducto.UseVisualStyleBackColor = false;
            btnBuscarProducto.Click += btnBuscarProducto_Click;
            // 
            // lblProducto
            // 
            lblProducto.AutoSize = true;
            lblProducto.Dock = DockStyle.Fill;
            lblProducto.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProducto.ForeColor = Color.FromArgb(52, 58, 64);
            lblProducto.Location = new Point(236, 12);
            lblProducto.Margin = new Padding(4, 0, 4, 0);
            lblProducto.Name = "lblProducto";
            lblProducto.Size = new Size(212, 46);
            lblProducto.TabIndex = 3;
            lblProducto.Text = "Producto:";
            lblProducto.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtProducto
            // 
            txtProducto.BackColor = Color.FromArgb(74, 144, 226);
            txtProducto.Dock = DockStyle.Fill;
            txtProducto.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtProducto.Location = new Point(236, 61);
            txtProducto.Margin = new Padding(4, 3, 12, 3);
            txtProducto.Multiline = true;
            txtProducto.Name = "txtProducto";
            txtProducto.Size = new Size(204, 63);
            txtProducto.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Dock = DockStyle.Fill;
            label4.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(52, 58, 64);
            label4.Location = new Point(456, 12);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(212, 46);
            label4.TabIndex = 5;
            label4.Text = "Lista:";
            label4.TextAlign = ContentAlignment.BottomLeft;
            // 
            // cmbListaCantidad
            // 
            cmbListaCantidad.BackColor = Color.Black;
            cmbListaCantidad.BorderColor = Color.Black;
            cmbListaCantidad.BorderRadius = 8;
            cmbListaCantidad.CustomizableEdges = customizableEdges1;
            cmbListaCantidad.Dock = DockStyle.Fill;
            cmbListaCantidad.DrawMode = DrawMode.OwnerDrawFixed;
            cmbListaCantidad.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbListaCantidad.FillColor = Color.FromArgb(74, 144, 226);
            cmbListaCantidad.FocusedColor = Color.FromArgb(74, 144, 226);
            cmbListaCantidad.FocusedState.BorderColor = Color.FromArgb(74, 144, 226);
            cmbListaCantidad.Font = new Font("Segoe UI", 14F);
            cmbListaCantidad.ForeColor = Color.FromArgb(52, 58, 64);
            cmbListaCantidad.ItemHeight = 30;
            cmbListaCantidad.Items.AddRange(new object[] { "XUnidad", "X10", "X20", "X25", "X50", "X100", "XBulto" });
            cmbListaCantidad.Location = new Point(456, 61);
            cmbListaCantidad.Margin = new Padding(4, 3, 12, 3);
            cmbListaCantidad.Name = "cmbListaCantidad";
            cmbListaCantidad.ShadowDecoration.CustomizableEdges = customizableEdges2;
            cmbListaCantidad.Size = new Size(204, 36);
            cmbListaCantidad.TabIndex = 6;
            cmbListaCantidad.SelectedIndexChanged += cmbListaCantidad_SelectedIndexChanged_1;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Dock = DockStyle.Fill;
            label11.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.FromArgb(52, 58, 64);
            label11.Location = new Point(676, 12);
            label11.Margin = new Padding(4, 0, 4, 0);
            label11.Name = "label11";
            label11.Size = new Size(212, 46);
            label11.TabIndex = 7;
            label11.Text = "Cantidad:";
            label11.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtCant
            // 
            txtCant.BackColor = Color.FromArgb(74, 144, 226);
            txtCant.Dock = DockStyle.Fill;
            txtCant.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCant.Location = new Point(676, 61);
            txtCant.Margin = new Padding(4, 3, 12, 3);
            txtCant.Multiline = true;
            txtCant.Name = "txtCant";
            txtCant.Size = new Size(204, 63);
            txtCant.TabIndex = 8;
            txtCant.TextAlign = HorizontalAlignment.Right;
            txtCant.TextChanged += txtCant_TextChanged;
            txtCant.KeyPress += txtCant_KeyPress;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Dock = DockStyle.Fill;
            label9.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.FromArgb(52, 58, 64);
            label9.Location = new Point(896, 12);
            label9.Margin = new Padding(4, 0, 4, 0);
            label9.Name = "label9";
            label9.Size = new Size(212, 46);
            label9.TabIndex = 9;
            label9.Text = "Precio Venta:";
            label9.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtPrecioVenta1
            // 
            txtPrecioVenta1.BackColor = Color.PaleGreen;
            txtPrecioVenta1.Dock = DockStyle.Fill;
            txtPrecioVenta1.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPrecioVenta1.Location = new Point(896, 61);
            txtPrecioVenta1.Margin = new Padding(4, 3, 12, 3);
            txtPrecioVenta1.Multiline = true;
            txtPrecioVenta1.Name = "txtPrecioVenta1";
            txtPrecioVenta1.Size = new Size(204, 63);
            txtPrecioVenta1.TabIndex = 10;
            txtPrecioVenta1.TextAlign = HorizontalAlignment.Right;
            txtPrecioVenta1.TextChanged += txtPrecioVenta_TextChanged;
            txtPrecioVenta1.KeyPress += txtPrecioVenta1_KeyPress;
            txtPrecioVenta1.Leave += txtPrecioCosto_Leave_1;
            // 
            // BtnAgregarProducto
            // 
            BtnAgregarProducto.BackColor = Color.FromArgb(40, 167, 69);
            BtnAgregarProducto.Dock = DockStyle.Fill;
            BtnAgregarProducto.FlatStyle = FlatStyle.Flat;
            BtnAgregarProducto.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnAgregarProducto.ForeColor = Color.White;
            BtnAgregarProducto.IconChar = FontAwesome.Sharp.IconChar.Add;
            BtnAgregarProducto.IconColor = Color.White;
            BtnAgregarProducto.IconFont = FontAwesome.Sharp.IconFont.Auto;
            BtnAgregarProducto.IconSize = 30;
            BtnAgregarProducto.Location = new Point(1336, 61);
            BtnAgregarProducto.Margin = new Padding(4, 3, 12, 3);
            BtnAgregarProducto.Name = "BtnAgregarProducto";
            BtnAgregarProducto.Size = new Size(206, 63);
            BtnAgregarProducto.TabIndex = 13;
            BtnAgregarProducto.Text = "Agregar";
            BtnAgregarProducto.TextAlign = ContentAlignment.BottomCenter;
            BtnAgregarProducto.TextImageRelation = TextImageRelation.ImageAboveText;
            BtnAgregarProducto.UseVisualStyleBackColor = false;
            BtnAgregarProducto.Click += BtnAgregarProducto_Click_1;
            // 
            // txtDescuento
            // 
            txtDescuento.BackColor = Color.FromArgb(74, 144, 226);
            txtDescuento.BorderStyle = BorderStyle.FixedSingle;
            txtDescuento.Location = new Point(1116, 61);
            txtDescuento.Margin = new Padding(4, 3, 4, 3);
            txtDescuento.Multiline = true;
            txtDescuento.Name = "txtDescuento";
            txtDescuento.Size = new Size(208, 57);
            txtDescuento.TabIndex = 17;
            txtDescuento.TextChanged += txtDescuento_TextChanged;
            txtDescuento.Leave += txtDescuento_Leave;
            // 
            // guna2HtmlLabel1
            // 
            guna2HtmlLabel1.BackColor = Color.Transparent;
            guna2HtmlLabel1.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            guna2HtmlLabel1.Location = new Point(1116, 15);
            guna2HtmlLabel1.Margin = new Padding(4, 3, 4, 3);
            guna2HtmlLabel1.Name = "guna2HtmlLabel1";
            guna2HtmlLabel1.Size = new Size(103, 30);
            guna2HtmlLabel1.TabIndex = 16;
            guna2HtmlLabel1.Text = "Descuento";
            // 
            // cmbListaPrecios
            // 
            cmbListaPrecios.BackColor = Color.Transparent;
            cmbListaPrecios.CustomizableEdges = customizableEdges3;
            cmbListaPrecios.DrawMode = DrawMode.OwnerDrawFixed;
            cmbListaPrecios.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbListaPrecios.FocusedColor = Color.FromArgb(94, 148, 255);
            cmbListaPrecios.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            cmbListaPrecios.Font = new Font("Segoe UI", 10F);
            cmbListaPrecios.ForeColor = Color.FromArgb(68, 88, 112);
            cmbListaPrecios.ItemHeight = 30;
            cmbListaPrecios.Location = new Point(456, 130);
            cmbListaPrecios.Margin = new Padding(4, 3, 4, 3);
            cmbListaPrecios.Name = "cmbListaPrecios";
            cmbListaPrecios.ShadowDecoration.CustomizableEdges = customizableEdges4;
            cmbListaPrecios.Size = new Size(212, 36);
            cmbListaPrecios.TabIndex = 20;
            cmbListaPrecios.SelectedIndexChanged += cmbListaPrecios_SelectedIndexChanged;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(1349, 13);
            txtDescripcion.Margin = new Padding(4, 3, 4, 3);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(116, 29);
            txtDescripcion.TabIndex = 11;
            txtDescripcion.Visible = false;
            // 
            // txtPrecioX25
            // 
            txtPrecioX25.Location = new Point(-44, 136);
            txtPrecioX25.Margin = new Padding(4, 3, 4, 3);
            txtPrecioX25.Multiline = true;
            txtPrecioX25.Name = "txtPrecioX25";
            txtPrecioX25.Size = new Size(116, 22);
            txtPrecioX25.TabIndex = 33;
            txtPrecioX25.Visible = false;
            // 
            // txtPrecioUni
            // 
            txtPrecioUni.Location = new Point(-44, 46);
            txtPrecioUni.Margin = new Padding(4, 3, 4, 3);
            txtPrecioUni.Multiline = true;
            txtPrecioUni.Name = "txtPrecioUni";
            txtPrecioUni.Size = new Size(116, 22);
            txtPrecioUni.TabIndex = 30;
            txtPrecioUni.Visible = false;
            // 
            // txtPrecioX10
            // 
            txtPrecioX10.Location = new Point(-44, 76);
            txtPrecioX10.Margin = new Padding(4, 3, 4, 3);
            txtPrecioX10.Multiline = true;
            txtPrecioX10.Name = "txtPrecioX10";
            txtPrecioX10.Size = new Size(116, 22);
            txtPrecioX10.TabIndex = 31;
            txtPrecioX10.Visible = false;
            // 
            // txtPrecioX20
            // 
            txtPrecioX20.Location = new Point(-44, 106);
            txtPrecioX20.Margin = new Padding(4, 3, 4, 3);
            txtPrecioX20.Multiline = true;
            txtPrecioX20.Name = "txtPrecioX20";
            txtPrecioX20.Size = new Size(116, 22);
            txtPrecioX20.TabIndex = 32;
            txtPrecioX20.Visible = false;
            // 
            // totalPanel
            // 
            totalPanel.BackColor = Color.FromArgb(248, 249, 250);
            totalPanel.Controls.Add(guna2HtmlLabel4);
            totalPanel.Controls.Add(txtNeto);
            totalPanel.Controls.Add(guna2HtmlLabel3);
            totalPanel.Controls.Add(txtMontoIva);
            totalPanel.Controls.Add(guna2HtmlLabel2);
            totalPanel.Controls.Add(txtDescGen);
            totalPanel.Controls.Add(btnCrearPresupuesto);
            totalPanel.Controls.Add(txtTotal);
            totalPanel.Controls.Add(lblTotal);
            totalPanel.Dock = DockStyle.Bottom;
            totalPanel.Location = new Point(23, 808);
            totalPanel.Margin = new Padding(4, 3, 4, 3);
            totalPanel.Name = "totalPanel";
            totalPanel.Padding = new Padding(23);
            totalPanel.Size = new Size(1602, 92);
            totalPanel.TabIndex = 3;
            // 
            // guna2HtmlLabel4
            // 
            guna2HtmlLabel4.BackColor = Color.Transparent;
            guna2HtmlLabel4.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            guna2HtmlLabel4.Location = new Point(13, 0);
            guna2HtmlLabel4.Margin = new Padding(4, 3, 4, 3);
            guna2HtmlLabel4.Name = "guna2HtmlLabel4";
            guna2HtmlLabel4.Size = new Size(57, 30);
            guna2HtmlLabel4.TabIndex = 26;
            guna2HtmlLabel4.Text = "NETO";
            guna2HtmlLabel4.Visible = false;
            // 
            // txtNeto
            // 
            txtNeto.BorderStyle = BorderStyle.FixedSingle;
            txtNeto.Enabled = false;
            txtNeto.Font = new Font("Microsoft Sans Serif", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNeto.Location = new Point(66, -8);
            txtNeto.Margin = new Padding(4, 3, 4, 3);
            txtNeto.Multiline = true;
            txtNeto.Name = "txtNeto";
            txtNeto.Size = new Size(64, 42);
            txtNeto.TabIndex = 27;
            txtNeto.Visible = false;
            txtNeto.TextChanged += txtNeto_TextChanged;
            // 
            // guna2HtmlLabel3
            // 
            guna2HtmlLabel3.BackColor = Color.Transparent;
            guna2HtmlLabel3.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            guna2HtmlLabel3.Location = new Point(138, -16);
            guna2HtmlLabel3.Margin = new Padding(4, 3, 4, 3);
            guna2HtmlLabel3.Name = "guna2HtmlLabel3";
            guna2HtmlLabel3.Size = new Size(41, 30);
            guna2HtmlLabel3.TabIndex = 24;
            guna2HtmlLabel3.Text = "IVA:";
            guna2HtmlLabel3.Visible = false;
            // 
            // txtMontoIva
            // 
            txtMontoIva.BorderStyle = BorderStyle.FixedSingle;
            txtMontoIva.Enabled = false;
            txtMontoIva.Font = new Font("Microsoft Sans Serif", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMontoIva.Location = new Point(201, -8);
            txtMontoIva.Margin = new Padding(4, 3, 4, 3);
            txtMontoIva.Multiline = true;
            txtMontoIva.Name = "txtMontoIva";
            txtMontoIva.Size = new Size(44, 42);
            txtMontoIva.TabIndex = 25;
            txtMontoIva.Visible = false;
            // 
            // guna2HtmlLabel2
            // 
            guna2HtmlLabel2.BackColor = Color.Transparent;
            guna2HtmlLabel2.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            guna2HtmlLabel2.Location = new Point(9, 42);
            guna2HtmlLabel2.Margin = new Padding(4, 3, 4, 3);
            guna2HtmlLabel2.Name = "guna2HtmlLabel2";
            guna2HtmlLabel2.Size = new Size(48, 30);
            guna2HtmlLabel2.TabIndex = 22;
            guna2HtmlLabel2.Text = "Desc";
            // 
            // txtDescGen
            // 
            txtDescGen.BorderStyle = BorderStyle.FixedSingle;
            txtDescGen.Font = new Font("Microsoft Sans Serif", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDescGen.Location = new Point(72, 42);
            txtDescGen.Margin = new Padding(4, 3, 4, 3);
            txtDescGen.Multiline = true;
            txtDescGen.Name = "txtDescGen";
            txtDescGen.Size = new Size(113, 42);
            txtDescGen.TabIndex = 23;
            txtDescGen.TextChanged += txtDescGen_TextChanged;
            txtDescGen.Leave += txtDescGen_Leave;
            // 
            // btnCrearPresupuesto
            // 
            btnCrearPresupuesto.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCrearPresupuesto.BackColor = Color.FromArgb(74, 144, 226);
            btnCrearPresupuesto.FlatStyle = FlatStyle.Flat;
            btnCrearPresupuesto.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCrearPresupuesto.ForeColor = Color.White;
            btnCrearPresupuesto.IconChar = FontAwesome.Sharp.IconChar.FileInvoice;
            btnCrearPresupuesto.IconColor = Color.White;
            btnCrearPresupuesto.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnCrearPresupuesto.IconSize = 30;
            btnCrearPresupuesto.Location = new Point(1322, 17);
            btnCrearPresupuesto.Margin = new Padding(4, 3, 4, 3);
            btnCrearPresupuesto.Name = "btnCrearPresupuesto";
            btnCrearPresupuesto.Size = new Size(257, 58);
            btnCrearPresupuesto.TabIndex = 2;
            btnCrearPresupuesto.Text = "FINALIZAR";
            btnCrearPresupuesto.TextAlign = ContentAlignment.MiddleRight;
            btnCrearPresupuesto.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnCrearPresupuesto.UseVisualStyleBackColor = false;
            btnCrearPresupuesto.Click += btnCrearPresupuesto_Click_1;
            // 
            // txtTotal
            // 
            txtTotal.BackColor = Color.Black;
            txtTotal.BorderStyle = BorderStyle.None;
            txtTotal.Font = new Font("Segoe UI Variable Display", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtTotal.ForeColor = Color.Red;
            txtTotal.Location = new Point(490, 1);
            txtTotal.Margin = new Padding(4, 3, 4, 3);
            txtTotal.Multiline = true;
            txtTotal.Name = "txtTotal";
            txtTotal.ReadOnly = true;
            txtTotal.Size = new Size(632, 95);
            txtTotal.TabIndex = 1;
            txtTotal.TextAlign = HorizontalAlignment.Center;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.ForeColor = Color.FromArgb(52, 58, 64);
            lblTotal.Location = new Point(336, 25);
            lblTotal.Margin = new Padding(4, 0, 4, 0);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(126, 45);
            lblTotal.TabIndex = 0;
            lblTotal.Text = "TOTAL:";
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label1.BackColor = Color.White;
            label1.Location = new Point(14, 3);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(2018, 749);
            label1.TabIndex = 0;
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Visible = false;
            label1.Click += label1_Click;
            // 
            // txtIva
            // 
            txtIva.Location = new Point(1612, 45);
            txtIva.Margin = new Padding(4, 3, 4, 3);
            txtIva.Multiline = true;
            txtIva.Name = "txtIva";
            txtIva.Size = new Size(116, 22);
            txtIva.TabIndex = 19;
            txtIva.Visible = false;
            // 
            // txtProducto_ID
            // 
            txtProducto_ID.Location = new Point(89, 18);
            txtProducto_ID.Margin = new Padding(4, 3, 4, 3);
            txtProducto_ID.Name = "txtProducto_ID";
            txtProducto_ID.Size = new Size(44, 23);
            txtProducto_ID.TabIndex = 10;
            txtProducto_ID.Visible = false;
            // 
            // txtPrecioVenta
            // 
            txtPrecioVenta.Location = new Point(1612, 75);
            txtPrecioVenta.Margin = new Padding(4, 3, 4, 3);
            txtPrecioVenta.Multiline = true;
            txtPrecioVenta.Name = "txtPrecioVenta";
            txtPrecioVenta.Size = new Size(116, 22);
            txtPrecioVenta.TabIndex = 20;
            txtPrecioVenta.Visible = false;
            // 
            // txtUtilidad
            // 
            txtUtilidad.Location = new Point(1612, 105);
            txtUtilidad.Margin = new Padding(4, 3, 4, 3);
            txtUtilidad.Multiline = true;
            txtUtilidad.Name = "txtUtilidad";
            txtUtilidad.Size = new Size(116, 22);
            txtUtilidad.TabIndex = 21;
            txtUtilidad.Visible = false;
            // 
            // txtPorcenX10
            // 
            txtPorcenX10.Location = new Point(1612, 135);
            txtPorcenX10.Margin = new Padding(4, 3, 4, 3);
            txtPorcenX10.Multiline = true;
            txtPorcenX10.Name = "txtPorcenX10";
            txtPorcenX10.Size = new Size(116, 22);
            txtPorcenX10.TabIndex = 22;
            txtPorcenX10.Visible = false;
            // 
            // txtPorcenX25
            // 
            txtPorcenX25.Location = new Point(1612, 165);
            txtPorcenX25.Margin = new Padding(4, 3, 4, 3);
            txtPorcenX25.Multiline = true;
            txtPorcenX25.Name = "txtPorcenX25";
            txtPorcenX25.Size = new Size(116, 22);
            txtPorcenX25.TabIndex = 23;
            txtPorcenX25.Visible = false;
            // 
            // txtPorcenX20
            // 
            txtPorcenX20.Location = new Point(1612, 195);
            txtPorcenX20.Margin = new Padding(4, 3, 4, 3);
            txtPorcenX20.Multiline = true;
            txtPorcenX20.Name = "txtPorcenX20";
            txtPorcenX20.Size = new Size(116, 22);
            txtPorcenX20.TabIndex = 24;
            txtPorcenX20.Visible = false;
            // 
            // txtPorcenX100
            // 
            txtPorcenX100.Location = new Point(1612, 225);
            txtPorcenX100.Margin = new Padding(4, 3, 4, 3);
            txtPorcenX100.Multiline = true;
            txtPorcenX100.Name = "txtPorcenX100";
            txtPorcenX100.Size = new Size(116, 22);
            txtPorcenX100.TabIndex = 25;
            txtPorcenX100.Visible = false;
            // 
            // txtPorcenXBulto
            // 
            txtPorcenXBulto.Location = new Point(1612, 255);
            txtPorcenXBulto.Margin = new Padding(4, 3, 4, 3);
            txtPorcenXBulto.Multiline = true;
            txtPorcenXBulto.Name = "txtPorcenXBulto";
            txtPorcenXBulto.Size = new Size(116, 22);
            txtPorcenXBulto.TabIndex = 26;
            txtPorcenXBulto.Visible = false;
            // 
            // txtPorcenX50
            // 
            txtPorcenX50.Location = new Point(1612, 285);
            txtPorcenX50.Margin = new Padding(4, 3, 4, 3);
            txtPorcenX50.Multiline = true;
            txtPorcenX50.Name = "txtPorcenX50";
            txtPorcenX50.Size = new Size(116, 22);
            txtPorcenX50.TabIndex = 27;
            txtPorcenX50.Visible = false;
            // 
            // txtDeposito
            // 
            txtDeposito.Location = new Point(1612, 315);
            txtDeposito.Margin = new Padding(4, 3, 4, 3);
            txtDeposito.Multiline = true;
            txtDeposito.Name = "txtDeposito";
            txtDeposito.Size = new Size(116, 22);
            txtDeposito.TabIndex = 28;
            txtDeposito.Visible = false;
            // 
            // txtStock
            // 
            txtStock.Location = new Point(1612, 345);
            txtStock.Margin = new Padding(4, 3, 4, 3);
            txtStock.Multiline = true;
            txtStock.Name = "txtStock";
            txtStock.Size = new Size(116, 22);
            txtStock.TabIndex = 29;
            txtStock.Visible = false;
            // 
            // trmDecuento
            // 
            trmDecuento.Interval = 500;
            trmDecuento.Tick += trmDecuento_Tick;
            // 
            // frm_Presupuesto
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 249, 250);
            ClientSize = new Size(1648, 923);
            Controls.Add(txtStock);
            Controls.Add(txtDeposito);
            Controls.Add(txtPorcenX50);
            Controls.Add(txtPorcenXBulto);
            Controls.Add(txtPorcenX100);
            Controls.Add(txtPorcenX20);
            Controls.Add(txtPorcenX25);
            Controls.Add(txtPorcenX10);
            Controls.Add(txtUtilidad);
            Controls.Add(txtPrecioVenta);
            Controls.Add(txtIva);
            Controls.Add(txtProducto_ID);
            Controls.Add(mainPanel);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            Name = "frm_Presupuesto";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Presupuesto";
            WindowState = FormWindowState.Maximized;
            Load += frm_Presupuesto_Load_1;
            mainPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            productInfoContainer.ResumeLayout(false);
            productInfoContainer.PerformLayout();
            totalPanel.ResumeLayout(false);
            totalPanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel mainPanel;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Panel totalPanel;
        private FontAwesome.Sharp.IconButton btnCrearPresupuesto;
        private System.Windows.Forms.TextBox txtTotal;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtIva;
        private System.Windows.Forms.TextBox txtProducto_ID;
        private System.Windows.Forms.TextBox txtPrecioVenta;
        private System.Windows.Forms.TextBox txtUtilidad;
        private System.Windows.Forms.TextBox txtPorcenX10;
        private System.Windows.Forms.TextBox txtPorcenX25;
        private System.Windows.Forms.TextBox txtPorcenX20;
        private System.Windows.Forms.TextBox txtPorcenX100;
        private System.Windows.Forms.TextBox txtPorcenXBulto;
        private System.Windows.Forms.TextBox txtPorcenX50;
        private System.Windows.Forms.TextBox txtDeposito;
        private System.Windows.Forms.TextBox txtStock;
        private System.Windows.Forms.DataGridViewTextBoxColumn Producto_ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Codigo;
        private System.Windows.Forms.DataGridViewTextBoxColumn Producto;
        private System.Windows.Forms.DataGridViewTextBoxColumn Descrip;
        private System.Windows.Forms.DataGridViewTextBoxColumn Precio;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cantidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn Iva;
        private System.Windows.Forms.DataGridViewTextBoxColumn SubTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn Deposito_ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Descuento;
        private System.Windows.Forms.DataGridViewButtonColumn BtnEliminar;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel4;
        private System.Windows.Forms.TextBox txtNeto;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel3;
        private System.Windows.Forms.TextBox txtMontoIva;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel2;
        private System.Windows.Forms.TextBox txtDescGen;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox txtPrecioXBulto;
        private System.Windows.Forms.TextBox txtPrecioX100;
        private System.Windows.Forms.TextBox txtPrecioX50;
        private System.Windows.Forms.TableLayoutPanel productInfoContainer;
        private System.Windows.Forms.TextBox txtPrecioCosto;
        private System.Windows.Forms.Label lblCodigo;
        private System.Windows.Forms.TextBox txtDescuento;
        private System.Windows.Forms.TextBox txtCodigo;
        private FontAwesome.Sharp.IconButton btnBuscarProducto;
        private System.Windows.Forms.Label lblProducto;
        private System.Windows.Forms.TextBox txtProducto;
        private System.Windows.Forms.Label label4;
        private Guna.UI2.WinForms.Guna2ComboBox cmbListaCantidad;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtCant;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtPrecioVenta1;
        private FontAwesome.Sharp.IconButton BtnAgregarProducto;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel1;
        private System.Windows.Forms.TextBox txtDescripcion;
        private System.Windows.Forms.TextBox txtPrecioX25;
        private System.Windows.Forms.TextBox txtPrecioUni;
        private System.Windows.Forms.TextBox txtPrecioX10;
        private System.Windows.Forms.TextBox txtPrecioX20;
        private Guna.UI2.WinForms.Guna2ComboBox cmbListaPrecios;
        private System.Windows.Forms.Timer trmDecuento;
    }
}

