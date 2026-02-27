namespace Markbal
{
    partial class frm_Compras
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            label17 = new Label();
            txtCant = new TextBox();
            txtBusquedaCliente = new TextBox();
            dataGridView1 = new DataGridView();
            Producto_ID = new DataGridViewTextBoxColumn();
            Codigo = new DataGridViewTextBoxColumn();
            Producto = new DataGridViewTextBoxColumn();
            Descrip = new DataGridViewTextBoxColumn();
            Precio = new DataGridViewTextBoxColumn();
            Cantidad = new DataGridViewTextBoxColumn();
            SubTotal = new DataGridViewTextBoxColumn();
            iva = new DataGridViewTextBoxColumn();
            Deposito_ID = new DataGridViewTextBoxColumn();
            BtnEliminar = new DataGridViewButtonColumn();
            groupBox3 = new GroupBox();
            txtProducto_ID = new TextBox();
            tableLayoutPanel2 = new TableLayoutPanel();
            cmbIva = new Guna.UI2.WinForms.Guna2ComboBox();
            label7 = new Label();
            txtEstimado = new TextBox();
            label5 = new Label();
            BtnAgregarProducto = new FontAwesome.Sharp.IconButton();
            label1 = new Label();
            txtDescripcion = new TextBox();
            label14 = new Label();
            txtCodigo = new TextBox();
            btnBuscarProducto = new FontAwesome.Sharp.IconButton();
            label15 = new Label();
            txtProducto = new TextBox();
            label18 = new Label();
            txtPrecioCosto = new TextBox();
            totalPanel = new Panel();
            btnCrearPresupuesto = new FontAwesome.Sharp.IconButton();
            txtTotal = new TextBox();
            lblTotal = new Label();
            guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            label4 = new Label();
            txtCodProv = new TextBox();
            label3 = new Label();
            txtPtoVenta = new TextBox();
            lblfe = new Label();
            dtpFecha = new Guna.UI2.WinForms.Guna2DateTimePicker();
            txtStock = new TextBox();
            txtDeposito = new TextBox();
            lblDni = new Label();
            txtPorcenX50 = new TextBox();
            txtDNI = new TextBox();
            txtPorcenXBulto = new TextBox();
            label6 = new Label();
            txtPorcenX100 = new TextBox();
            cmbClientes = new Guna.UI2.WinForms.Guna2ComboBox();
            txtPorcenX20 = new TextBox();
            txtPorcenX25 = new TextBox();
            txtCliente_ID = new TextBox();
            txtPorcenX10 = new TextBox();
            lblRazonSocial = new Label();
            txtUtilidad = new TextBox();
            textBox1 = new TextBox();
            txtRazonSocial = new TextBox();
            txtIva = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox3.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            totalPanel.SuspendLayout();
            guna2Panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Dock = DockStyle.Fill;
            label17.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label17.ForeColor = Color.FromArgb(52, 58, 64);
            label17.Location = new Point(854, 12);
            label17.Margin = new Padding(4, 0, 4, 0);
            label17.Name = "label17";
            label17.Size = new Size(137, 46);
            label17.TabIndex = 7;
            label17.Text = "Cantidad:";
            label17.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtCant
            // 
            txtCant.Dock = DockStyle.Fill;
            txtCant.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCant.Location = new Point(854, 61);
            txtCant.Margin = new Padding(4, 3, 12, 3);
            txtCant.Multiline = true;
            txtCant.Name = "txtCant";
            txtCant.Size = new Size(129, 62);
            txtCant.TabIndex = 8;
            txtCant.TextAlign = HorizontalAlignment.Right;
            txtCant.TextChanged += txtCant_TextChanged;
            // 
            // txtBusquedaCliente
            // 
            txtBusquedaCliente.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBusquedaCliente.Location = new Point(90, 14);
            txtBusquedaCliente.Margin = new Padding(4, 3, 4, 3);
            txtBusquedaCliente.Multiline = true;
            txtBusquedaCliente.Name = "txtBusquedaCliente";
            txtBusquedaCliente.Size = new Size(205, 47);
            txtBusquedaCliente.TabIndex = 56;
            txtBusquedaCliente.TextChanged += txtBusquedaCliente_TextChanged_1;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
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
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Producto_ID, Codigo, Producto, Descrip, Precio, Cantidad, SubTotal, iva, Deposito_ID, BtnEliminar });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(52, 58, 64);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(230, 240, 255);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(52, 58, 64);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.GridColor = Color.FromArgb(222, 226, 230);
            dataGridView1.Location = new Point(0, 339);
            dataGridView1.Margin = new Padding(4, 3, 4, 3);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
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
            dataGridView1.Size = new Size(1924, 424);
            dataGridView1.TabIndex = 79;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            dataGridView1.CellPainting += dataGridView1_CellPainting;
            // 
            // Producto_ID
            // 
            Producto_ID.HeaderText = "ID";
            Producto_ID.Name = "Producto_ID";
            Producto_ID.ReadOnly = true;
            Producto_ID.Visible = false;
            // 
            // Codigo
            // 
            Codigo.HeaderText = "Código";
            Codigo.Name = "Codigo";
            Codigo.ReadOnly = true;
            // 
            // Producto
            // 
            Producto.HeaderText = "Producto";
            Producto.Name = "Producto";
            Producto.ReadOnly = true;
            // 
            // Descrip
            // 
            Descrip.HeaderText = "Descripción";
            Descrip.Name = "Descrip";
            Descrip.ReadOnly = true;
            // 
            // Precio
            // 
            Precio.HeaderText = "Precio";
            Precio.Name = "Precio";
            Precio.ReadOnly = true;
            // 
            // Cantidad
            // 
            Cantidad.HeaderText = "Cantidad";
            Cantidad.Name = "Cantidad";
            Cantidad.ReadOnly = true;
            // 
            // SubTotal
            // 
            SubTotal.HeaderText = "SubTotal";
            SubTotal.Name = "SubTotal";
            SubTotal.ReadOnly = true;
            // 
            // iva
            // 
            iva.HeaderText = "iva";
            iva.Name = "iva";
            iva.ReadOnly = true;
            // 
            // Deposito_ID
            // 
            Deposito_ID.HeaderText = "Deposito_ID";
            Deposito_ID.Name = "Deposito_ID";
            Deposito_ID.ReadOnly = true;
            // 
            // BtnEliminar
            // 
            BtnEliminar.HeaderText = "Eliminar";
            BtnEliminar.Name = "BtnEliminar";
            BtnEliminar.ReadOnly = true;
            BtnEliminar.Text = "Eliminar";
            BtnEliminar.UseColumnTextForButtonValue = true;
            // 
            // groupBox3
            // 
            groupBox3.BackColor = Color.White;
            groupBox3.Controls.Add(txtProducto_ID);
            groupBox3.Controls.Add(tableLayoutPanel2);
            groupBox3.Dock = DockStyle.Top;
            groupBox3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox3.ForeColor = Color.FromArgb(52, 58, 64);
            groupBox3.Location = new Point(0, 76);
            groupBox3.Margin = new Padding(4, 3, 4, 3);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new Padding(18, 17, 18, 17);
            groupBox3.Size = new Size(1924, 263);
            groupBox3.TabIndex = 78;
            groupBox3.TabStop = false;
            groupBox3.Text = "INFORMACIÓN DEL PRODUCTO";
            // 
            // txtProducto_ID
            // 
            txtProducto_ID.Location = new Point(225, 22);
            txtProducto_ID.Margin = new Padding(4, 3, 4, 3);
            txtProducto_ID.Name = "txtProducto_ID";
            txtProducto_ID.Size = new Size(44, 29);
            txtProducto_ID.TabIndex = 59;
            txtProducto_ID.Visible = false;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 8;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 13.2359F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 13.2359F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18.60221F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 7.810874F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 13.2359F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 8.430394F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 13.81032F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 11.59179F));
            tableLayoutPanel2.Controls.Add(cmbIva, 5, 1);
            tableLayoutPanel2.Controls.Add(label7, 5, 0);
            tableLayoutPanel2.Controls.Add(txtEstimado, 6, 1);
            tableLayoutPanel2.Controls.Add(label5, 6, 0);
            tableLayoutPanel2.Controls.Add(BtnAgregarProducto, 7, 1);
            tableLayoutPanel2.Controls.Add(label1, 2, 0);
            tableLayoutPanel2.Controls.Add(txtDescripcion, 2, 1);
            tableLayoutPanel2.Controls.Add(label14, 0, 0);
            tableLayoutPanel2.Controls.Add(txtCodigo, 0, 1);
            tableLayoutPanel2.Controls.Add(btnBuscarProducto, 0, 2);
            tableLayoutPanel2.Controls.Add(label15, 1, 0);
            tableLayoutPanel2.Controls.Add(txtProducto, 1, 1);
            tableLayoutPanel2.Controls.Add(label17, 3, 0);
            tableLayoutPanel2.Controls.Add(txtCant, 3, 1);
            tableLayoutPanel2.Controls.Add(label18, 4, 0);
            tableLayoutPanel2.Controls.Add(txtPrecioCosto, 4, 1);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(18, 39);
            tableLayoutPanel2.Margin = new Padding(4, 3, 4, 3);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.Padding = new Padding(12);
            tableLayoutPanel2.RowCount = 3;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 68F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Size = new Size(1888, 207);
            tableLayoutPanel2.TabIndex = 0;
            tableLayoutPanel2.Paint += tableLayoutPanel2_Paint;
            // 
            // cmbIva
            // 
            cmbIva.BackColor = Color.White;
            cmbIva.BorderColor = Color.FromArgb(222, 226, 230);
            cmbIva.BorderRadius = 8;
            cmbIva.CustomizableEdges = customizableEdges1;
            cmbIva.Dock = DockStyle.Fill;
            cmbIva.DrawMode = DrawMode.OwnerDrawFixed;
            cmbIva.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbIva.FocusedColor = Color.FromArgb(74, 144, 226);
            cmbIva.FocusedState.BorderColor = Color.FromArgb(74, 144, 226);
            cmbIva.Font = new Font("Segoe UI", 14F);
            cmbIva.ForeColor = Color.FromArgb(52, 58, 64);
            cmbIva.ItemHeight = 30;
            cmbIva.Items.AddRange(new object[] { "Seleccione..", "21", "11", "0" });
            cmbIva.Location = new Point(1245, 61);
            cmbIva.Margin = new Padding(4, 3, 12, 3);
            cmbIva.Name = "cmbIva";
            cmbIva.ShadowDecoration.CustomizableEdges = customizableEdges2;
            cmbIva.Size = new Size(141, 36);
            cmbIva.TabIndex = 86;
            cmbIva.SelectedIndexChanged += cmbIva_SelectedIndexChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Dock = DockStyle.Fill;
            label7.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.FromArgb(52, 58, 64);
            label7.Location = new Point(1245, 12);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(149, 46);
            label7.TabIndex = 84;
            label7.Text = "IVA";
            label7.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtEstimado
            // 
            txtEstimado.Dock = DockStyle.Fill;
            txtEstimado.Enabled = false;
            txtEstimado.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtEstimado.ForeColor = Color.FromArgb(40, 167, 69);
            txtEstimado.Location = new Point(1402, 61);
            txtEstimado.Margin = new Padding(4, 3, 12, 3);
            txtEstimado.Multiline = true;
            txtEstimado.Name = "txtEstimado";
            txtEstimado.Size = new Size(241, 62);
            txtEstimado.TabIndex = 83;
            txtEstimado.TextAlign = HorizontalAlignment.Right;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Dock = DockStyle.Fill;
            label5.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.FromArgb(52, 58, 64);
            label5.Location = new Point(1402, 12);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(249, 46);
            label5.TabIndex = 81;
            label5.Text = "Total Con Iva:";
            label5.TextAlign = ContentAlignment.BottomLeft;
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
            BtnAgregarProducto.Location = new Point(1659, 61);
            BtnAgregarProducto.Margin = new Padding(4, 3, 12, 3);
            BtnAgregarProducto.Name = "BtnAgregarProducto";
            BtnAgregarProducto.Size = new Size(205, 62);
            BtnAgregarProducto.TabIndex = 80;
            BtnAgregarProducto.Text = "Agregar";
            BtnAgregarProducto.TextAlign = ContentAlignment.BottomCenter;
            BtnAgregarProducto.TextImageRelation = TextImageRelation.ImageAboveText;
            BtnAgregarProducto.UseVisualStyleBackColor = false;
            BtnAgregarProducto.Click += BtnAgregarProducto_Click_1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Dock = DockStyle.Fill;
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(52, 58, 64);
            label1.Location = new Point(508, 12);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(338, 46);
            label1.TabIndex = 77;
            label1.Text = "Descripcion:";
            label1.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(508, 61);
            txtDescripcion.Margin = new Padding(4, 3, 4, 3);
            txtDescripcion.Multiline = true;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(338, 61);
            txtDescripcion.TabIndex = 76;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Dock = DockStyle.Fill;
            label14.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label14.ForeColor = Color.FromArgb(52, 58, 64);
            label14.Location = new Point(16, 12);
            label14.Margin = new Padding(4, 0, 4, 0);
            label14.Name = "label14";
            label14.Size = new Size(238, 46);
            label14.TabIndex = 0;
            label14.Text = "Código:";
            label14.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtCodigo
            // 
            txtCodigo.Dock = DockStyle.Fill;
            txtCodigo.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCodigo.Location = new Point(16, 61);
            txtCodigo.Margin = new Padding(4, 3, 12, 3);
            txtCodigo.Multiline = true;
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(230, 62);
            txtCodigo.TabIndex = 1;
            txtCodigo.KeyPress += txtCodigo_KeyPress;
            txtCodigo.KeyUp += txtCodigo_KeyUp;
            // 
            // btnBuscarProducto
            // 
            btnBuscarProducto.BackColor = Color.FromArgb(74, 144, 226);
            btnBuscarProducto.BackgroundImageLayout = ImageLayout.Center;
            btnBuscarProducto.Dock = DockStyle.Fill;
            btnBuscarProducto.FlatStyle = FlatStyle.Flat;
            btnBuscarProducto.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBuscarProducto.ForeColor = Color.White;
            btnBuscarProducto.IconChar = FontAwesome.Sharp.IconChar.None;
            btnBuscarProducto.IconColor = Color.Black;
            btnBuscarProducto.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnBuscarProducto.IconSize = 30;
            btnBuscarProducto.Location = new Point(16, 129);
            btnBuscarProducto.Margin = new Padding(4, 3, 12, 3);
            btnBuscarProducto.Name = "btnBuscarProducto";
            btnBuscarProducto.Size = new Size(230, 63);
            btnBuscarProducto.TabIndex = 2;
            btnBuscarProducto.Text = "Buscar";
            btnBuscarProducto.UseVisualStyleBackColor = false;
            btnBuscarProducto.Click += btnBuscarProducto_Click;
            btnBuscarProducto.KeyUp += btnBuscarProducto_KeyUp;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Dock = DockStyle.Fill;
            label15.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label15.ForeColor = Color.FromArgb(52, 58, 64);
            label15.Location = new Point(262, 12);
            label15.Margin = new Padding(4, 0, 4, 0);
            label15.Name = "label15";
            label15.Size = new Size(238, 46);
            label15.TabIndex = 3;
            label15.Text = "Producto:";
            label15.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtProducto
            // 
            txtProducto.Dock = DockStyle.Fill;
            txtProducto.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtProducto.Location = new Point(262, 61);
            txtProducto.Margin = new Padding(4, 3, 12, 3);
            txtProducto.Multiline = true;
            txtProducto.Name = "txtProducto";
            txtProducto.Size = new Size(230, 62);
            txtProducto.TabIndex = 4;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Dock = DockStyle.Fill;
            label18.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label18.ForeColor = Color.FromArgb(52, 58, 64);
            label18.Location = new Point(999, 12);
            label18.Margin = new Padding(4, 0, 4, 0);
            label18.Name = "label18";
            label18.Size = new Size(238, 46);
            label18.TabIndex = 9;
            label18.Text = "Precio Compra:";
            label18.TextAlign = ContentAlignment.BottomLeft;
            // 
            // txtPrecioCosto
            // 
            txtPrecioCosto.Dock = DockStyle.Fill;
            txtPrecioCosto.Enabled = false;
            txtPrecioCosto.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPrecioCosto.Location = new Point(999, 61);
            txtPrecioCosto.Margin = new Padding(4, 3, 12, 3);
            txtPrecioCosto.Multiline = true;
            txtPrecioCosto.Name = "txtPrecioCosto";
            txtPrecioCosto.Size = new Size(230, 62);
            txtPrecioCosto.TabIndex = 10;
            txtPrecioCosto.TextAlign = HorizontalAlignment.Right;
            // 
            // totalPanel
            // 
            totalPanel.BackColor = Color.FromArgb(248, 249, 250);
            totalPanel.Controls.Add(btnCrearPresupuesto);
            totalPanel.Controls.Add(txtTotal);
            totalPanel.Controls.Add(lblTotal);
            totalPanel.Dock = DockStyle.Bottom;
            totalPanel.Location = new Point(0, 763);
            totalPanel.Margin = new Padding(4, 3, 4, 3);
            totalPanel.Name = "totalPanel";
            totalPanel.Padding = new Padding(23);
            totalPanel.Size = new Size(1924, 93);
            totalPanel.TabIndex = 77;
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
            btnCrearPresupuesto.Location = new Point(1559, 18);
            btnCrearPresupuesto.Margin = new Padding(4, 3, 4, 3);
            btnCrearPresupuesto.Name = "btnCrearPresupuesto";
            btnCrearPresupuesto.Size = new Size(298, 58);
            btnCrearPresupuesto.TabIndex = 2;
            btnCrearPresupuesto.Text = "GENERAR COMPRA";
            btnCrearPresupuesto.TextAlign = ContentAlignment.MiddleRight;
            btnCrearPresupuesto.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnCrearPresupuesto.UseVisualStyleBackColor = false;
            btnCrearPresupuesto.Click += btnCrearPresupuesto_Click;
            // 
            // txtTotal
            // 
            txtTotal.BackColor = Color.Black;
            txtTotal.Enabled = false;
            txtTotal.Font = new Font("Segoe UI", 28F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtTotal.ForeColor = Color.Red;
            txtTotal.Location = new Point(125, 0);
            txtTotal.Margin = new Padding(4, 3, 4, 3);
            txtTotal.Multiline = true;
            txtTotal.Name = "txtTotal";
            txtTotal.ReadOnly = true;
            txtTotal.Size = new Size(703, 93);
            txtTotal.TabIndex = 1;
            txtTotal.TextAlign = HorizontalAlignment.Right;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.ForeColor = Color.FromArgb(52, 58, 64);
            lblTotal.Location = new Point(23, 29);
            lblTotal.Margin = new Padding(4, 0, 4, 0);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(92, 32);
            lblTotal.TabIndex = 0;
            lblTotal.Text = "TOTAL:";
            // 
            // guna2Panel1
            // 
            guna2Panel1.BackColor = Color.White;
            guna2Panel1.Controls.Add(label4);
            guna2Panel1.Controls.Add(txtCodProv);
            guna2Panel1.Controls.Add(label3);
            guna2Panel1.Controls.Add(txtPtoVenta);
            guna2Panel1.Controls.Add(lblfe);
            guna2Panel1.Controls.Add(dtpFecha);
            guna2Panel1.Controls.Add(txtStock);
            guna2Panel1.Controls.Add(txtBusquedaCliente);
            guna2Panel1.Controls.Add(txtDeposito);
            guna2Panel1.Controls.Add(lblDni);
            guna2Panel1.Controls.Add(txtPorcenX50);
            guna2Panel1.Controls.Add(txtDNI);
            guna2Panel1.Controls.Add(txtPorcenXBulto);
            guna2Panel1.Controls.Add(label6);
            guna2Panel1.Controls.Add(txtPorcenX100);
            guna2Panel1.Controls.Add(cmbClientes);
            guna2Panel1.Controls.Add(txtPorcenX20);
            guna2Panel1.Controls.Add(txtPorcenX25);
            guna2Panel1.Controls.Add(txtCliente_ID);
            guna2Panel1.Controls.Add(txtPorcenX10);
            guna2Panel1.Controls.Add(lblRazonSocial);
            guna2Panel1.Controls.Add(txtUtilidad);
            guna2Panel1.Controls.Add(textBox1);
            guna2Panel1.Controls.Add(txtRazonSocial);
            guna2Panel1.Controls.Add(txtIva);
            guna2Panel1.CustomizableEdges = customizableEdges7;
            guna2Panel1.Dock = DockStyle.Top;
            guna2Panel1.Location = new Point(0, 0);
            guna2Panel1.Margin = new Padding(4, 3, 4, 3);
            guna2Panel1.Name = "guna2Panel1";
            guna2Panel1.ShadowDecoration.CustomizableEdges = customizableEdges8;
            guna2Panel1.Size = new Size(1924, 76);
            guna2Panel1.TabIndex = 76;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(555, 5);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(75, 25);
            label4.TabIndex = 97;
            label4.Text = "Codigo";
            // 
            // txtCodProv
            // 
            txtCodProv.Font = new Font("Microsoft Sans Serif", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCodProv.Location = new Point(561, 37);
            txtCodProv.Margin = new Padding(4, 3, 4, 3);
            txtCodProv.Multiline = true;
            txtCodProv.Name = "txtCodProv";
            txtCodProv.Size = new Size(173, 33);
            txtCodProv.TabIndex = 98;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(1538, 5);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(81, 25);
            label3.TabIndex = 95;
            label3.Text = "Pto. Vta";
            // 
            // txtPtoVenta
            // 
            txtPtoVenta.Font = new Font("Microsoft Sans Serif", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPtoVenta.Location = new Point(1544, 37);
            txtPtoVenta.Margin = new Padding(4, 3, 4, 3);
            txtPtoVenta.Multiline = true;
            txtPtoVenta.Name = "txtPtoVenta";
            txtPtoVenta.Size = new Size(88, 28);
            txtPtoVenta.TabIndex = 96;
            txtPtoVenta.TextChanged += txtPtoVenta_TextChanged;
            // 
            // lblfe
            // 
            lblfe.AutoSize = true;
            lblfe.Font = new Font("Microsoft Sans Serif", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblfe.Location = new Point(1267, 5);
            lblfe.Margin = new Padding(4, 0, 4, 0);
            lblfe.Name = "lblfe";
            lblfe.Size = new Size(142, 25);
            lblfe.TabIndex = 92;
            lblfe.Text = "Fecha Compra";
            // 
            // dtpFecha
            // 
            dtpFecha.Checked = true;
            dtpFecha.CustomizableEdges = customizableEdges3;
            dtpFecha.FillColor = Color.DeepSkyBlue;
            dtpFecha.Font = new Font("Segoe UI", 9F);
            dtpFecha.Format = DateTimePickerFormat.Long;
            dtpFecha.Location = new Point(1273, 37);
            dtpFecha.Margin = new Padding(4, 3, 4, 3);
            dtpFecha.MaxDate = new DateTime(9998, 12, 31, 0, 0, 0, 0);
            dtpFecha.MinDate = new DateTime(1753, 1, 1, 0, 0, 0, 0);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.ShadowDecoration.CustomizableEdges = customizableEdges4;
            dtpFecha.Size = new Size(172, 35);
            dtpFecha.TabIndex = 91;
            dtpFecha.Value = new DateTime(2025, 9, 11, 15, 7, 43, 17);
            // 
            // txtStock
            // 
            txtStock.Location = new Point(2063, 397);
            txtStock.Margin = new Padding(4, 3, 4, 3);
            txtStock.Multiline = true;
            txtStock.Name = "txtStock";
            txtStock.Size = new Size(116, 22);
            txtStock.TabIndex = 90;
            txtStock.Visible = false;
            // 
            // txtDeposito
            // 
            txtDeposito.Location = new Point(2063, 367);
            txtDeposito.Margin = new Padding(4, 3, 4, 3);
            txtDeposito.Multiline = true;
            txtDeposito.Name = "txtDeposito";
            txtDeposito.Size = new Size(116, 22);
            txtDeposito.TabIndex = 89;
            txtDeposito.Visible = false;
            // 
            // lblDni
            // 
            lblDni.AutoSize = true;
            lblDni.Font = new Font("Microsoft Sans Serif", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDni.Location = new Point(763, 5);
            lblDni.Margin = new Padding(4, 0, 4, 0);
            lblDni.Name = "lblDni";
            lblDni.Size = new Size(98, 25);
            lblDni.TabIndex = 49;
            lblDni.Text = "DNI/CUIT";
            lblDni.Click += lblDni_Click;
            // 
            // txtPorcenX50
            // 
            txtPorcenX50.Location = new Point(2063, 337);
            txtPorcenX50.Margin = new Padding(4, 3, 4, 3);
            txtPorcenX50.Multiline = true;
            txtPorcenX50.Name = "txtPorcenX50";
            txtPorcenX50.Size = new Size(116, 22);
            txtPorcenX50.TabIndex = 88;
            txtPorcenX50.Visible = false;
            // 
            // txtDNI
            // 
            txtDNI.Font = new Font("Microsoft Sans Serif", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDNI.Location = new Point(769, 36);
            txtDNI.Margin = new Padding(4, 3, 4, 3);
            txtDNI.Multiline = true;
            txtDNI.Name = "txtDNI";
            txtDNI.Size = new Size(195, 34);
            txtDNI.TabIndex = 51;
            // 
            // txtPorcenXBulto
            // 
            txtPorcenXBulto.Location = new Point(2063, 307);
            txtPorcenXBulto.Margin = new Padding(4, 3, 4, 3);
            txtPorcenXBulto.Multiline = true;
            txtPorcenXBulto.Name = "txtPorcenXBulto";
            txtPorcenXBulto.Size = new Size(116, 22);
            txtPorcenXBulto.TabIndex = 87;
            txtPorcenXBulto.Visible = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.FromArgb(108, 117, 125);
            label6.Location = new Point(4, 20);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(68, 28);
            label6.TabIndex = 55;
            label6.Text = "Buscar";
            // 
            // txtPorcenX100
            // 
            txtPorcenX100.Location = new Point(2063, 277);
            txtPorcenX100.Margin = new Padding(4, 3, 4, 3);
            txtPorcenX100.Multiline = true;
            txtPorcenX100.Name = "txtPorcenX100";
            txtPorcenX100.Size = new Size(116, 22);
            txtPorcenX100.TabIndex = 86;
            txtPorcenX100.Visible = false;
            // 
            // cmbClientes
            // 
            cmbClientes.BackColor = Color.Transparent;
            cmbClientes.CustomizableEdges = customizableEdges5;
            cmbClientes.DrawMode = DrawMode.OwnerDrawFixed;
            cmbClientes.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbClientes.FocusedColor = Color.FromArgb(94, 148, 255);
            cmbClientes.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            cmbClientes.Font = new Font("Segoe UI", 15F);
            cmbClientes.ForeColor = Color.FromArgb(68, 88, 112);
            cmbClientes.ItemHeight = 30;
            cmbClientes.Location = new Point(306, 14);
            cmbClientes.Margin = new Padding(4, 3, 4, 3);
            cmbClientes.Name = "cmbClientes";
            cmbClientes.ShadowDecoration.CustomizableEdges = customizableEdges6;
            cmbClientes.Size = new Size(242, 36);
            cmbClientes.TabIndex = 54;
            cmbClientes.SelectedIndexChanged += cmbClientes_SelectedIndexChanged;
            // 
            // txtPorcenX20
            // 
            txtPorcenX20.Location = new Point(2063, 247);
            txtPorcenX20.Margin = new Padding(4, 3, 4, 3);
            txtPorcenX20.Multiline = true;
            txtPorcenX20.Name = "txtPorcenX20";
            txtPorcenX20.Size = new Size(116, 22);
            txtPorcenX20.TabIndex = 85;
            txtPorcenX20.Visible = false;
            // 
            // txtPorcenX25
            // 
            txtPorcenX25.Location = new Point(2063, 217);
            txtPorcenX25.Margin = new Padding(4, 3, 4, 3);
            txtPorcenX25.Multiline = true;
            txtPorcenX25.Name = "txtPorcenX25";
            txtPorcenX25.Size = new Size(116, 22);
            txtPorcenX25.TabIndex = 84;
            txtPorcenX25.Visible = false;
            // 
            // txtCliente_ID
            // 
            txtCliente_ID.Location = new Point(38, 0);
            txtCliente_ID.Margin = new Padding(4, 3, 4, 3);
            txtCliente_ID.Name = "txtCliente_ID";
            txtCliente_ID.Size = new Size(56, 23);
            txtCliente_ID.TabIndex = 53;
            txtCliente_ID.Visible = false;
            // 
            // txtPorcenX10
            // 
            txtPorcenX10.Location = new Point(2063, 187);
            txtPorcenX10.Margin = new Padding(4, 3, 4, 3);
            txtPorcenX10.Multiline = true;
            txtPorcenX10.Name = "txtPorcenX10";
            txtPorcenX10.Size = new Size(116, 22);
            txtPorcenX10.TabIndex = 83;
            txtPorcenX10.Visible = false;
            // 
            // lblRazonSocial
            // 
            lblRazonSocial.AutoSize = true;
            lblRazonSocial.Font = new Font("Microsoft Sans Serif", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRazonSocial.Location = new Point(1015, 5);
            lblRazonSocial.Margin = new Padding(4, 0, 4, 0);
            lblRazonSocial.Name = "lblRazonSocial";
            lblRazonSocial.Size = new Size(127, 25);
            lblRazonSocial.TabIndex = 50;
            lblRazonSocial.Text = "Razon Social";
            // 
            // txtUtilidad
            // 
            txtUtilidad.Location = new Point(2063, 157);
            txtUtilidad.Margin = new Padding(4, 3, 4, 3);
            txtUtilidad.Multiline = true;
            txtUtilidad.Name = "txtUtilidad";
            txtUtilidad.Size = new Size(116, 22);
            txtUtilidad.TabIndex = 82;
            txtUtilidad.Visible = false;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(2063, 127);
            textBox1.Margin = new Padding(4, 3, 4, 3);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(116, 22);
            textBox1.TabIndex = 81;
            textBox1.Visible = false;
            // 
            // txtRazonSocial
            // 
            txtRazonSocial.Font = new Font("Microsoft Sans Serif", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtRazonSocial.Location = new Point(1021, 36);
            txtRazonSocial.Margin = new Padding(4, 3, 4, 3);
            txtRazonSocial.Multiline = true;
            txtRazonSocial.Name = "txtRazonSocial";
            txtRazonSocial.Size = new Size(208, 34);
            txtRazonSocial.TabIndex = 52;
            txtRazonSocial.TextChanged += txtRazonSocial_TextChanged;
            // 
            // txtIva
            // 
            txtIva.Location = new Point(2042, 0);
            txtIva.Margin = new Padding(4, 3, 4, 3);
            txtIva.Multiline = true;
            txtIva.Name = "txtIva";
            txtIva.Size = new Size(116, 22);
            txtIva.TabIndex = 80;
            txtIva.Visible = false;
            // 
            // frm_Compras
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            AutoSize = true;
            ClientSize = new Size(1924, 856);
            Controls.Add(dataGridView1);
            Controls.Add(groupBox3);
            Controls.Add(totalPanel);
            Controls.Add(guna2Panel1);
            Margin = new Padding(4, 3, 4, 3);
            Name = "frm_Compras";
            Text = "frm_Compras";
            Load += frm_Compras_Load;
            Shown += frm_Compras_Shown;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            totalPanel.ResumeLayout(false);
            totalPanel.PerformLayout();
            guna2Panel1.ResumeLayout(false);
            guna2Panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox txtCant;
        private System.Windows.Forms.TextBox txtBusquedaCliente;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox txtDescripcion;
        private System.Windows.Forms.TextBox txtProducto_ID;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtCodigo;
        private FontAwesome.Sharp.IconButton btnBuscarProducto;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txtProducto;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.TextBox txtPrecioCosto;
        private System.Windows.Forms.Panel totalPanel;
        private FontAwesome.Sharp.IconButton btnCrearPresupuesto;
        private System.Windows.Forms.TextBox txtTotal;
        private System.Windows.Forms.Label lblTotal;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private System.Windows.Forms.Label lblDni;
        private System.Windows.Forms.TextBox txtDNI;
        private System.Windows.Forms.Label label6;
        private Guna.UI2.WinForms.Guna2ComboBox cmbClientes;
        private System.Windows.Forms.TextBox txtCliente_ID;
        private System.Windows.Forms.Label lblRazonSocial;
        private System.Windows.Forms.TextBox txtRazonSocial;
        private System.Windows.Forms.TextBox txtStock;
        private System.Windows.Forms.TextBox txtDeposito;
        private System.Windows.Forms.TextBox txtPorcenX50;
        private System.Windows.Forms.TextBox txtPorcenXBulto;
        private System.Windows.Forms.TextBox txtPorcenX100;
        private System.Windows.Forms.TextBox txtPorcenX20;
        private System.Windows.Forms.TextBox txtPorcenX25;
        private System.Windows.Forms.TextBox txtPorcenX10;
        private System.Windows.Forms.TextBox txtUtilidad;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox txtIva;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblfe;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpFecha;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtPtoVenta;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtCodProv;
        private FontAwesome.Sharp.IconButton BtnAgregarProducto;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtEstimado;
        private System.Windows.Forms.Label label5;
        private Guna.UI2.WinForms.Guna2ComboBox cmbIva;
        private System.Windows.Forms.DataGridViewTextBoxColumn Producto_ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Codigo;
        private System.Windows.Forms.DataGridViewTextBoxColumn Producto;
        private System.Windows.Forms.DataGridViewTextBoxColumn Descrip;
        private System.Windows.Forms.DataGridViewTextBoxColumn Precio;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cantidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn SubTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn iva;
        private System.Windows.Forms.DataGridViewTextBoxColumn Deposito_ID;
        private System.Windows.Forms.DataGridViewButtonColumn BtnEliminar;
    }
}