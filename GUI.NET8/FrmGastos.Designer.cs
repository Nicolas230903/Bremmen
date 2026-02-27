namespace VACC
{
    partial class FrmGastos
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            dgvGastos = new Guna.UI2.WinForms.Guna2DataGridView();
            panel1 = new Panel();
            formContainer = new TableLayoutPanel();
            leftColumn = new Panel();
            row5Left = new Panel();
            txtObservaciones = new TextBox();
            row6Left = new Panel();
            txtNombre = new TextBox();
            buttonsPanel = new Panel();
            txtGasto_ID = new TextBox();
            btnDeseleccionar = new Guna.UI2.WinForms.Guna2Button();
            txtClienteID = new Guna.UI2.WinForms.Guna2TextBox();
            btnEliminar = new Guna.UI2.WinForms.Guna2Button();
            btnModificar = new Guna.UI2.WinForms.Guna2Button();
            btnAgregar = new Guna.UI2.WinForms.Guna2Button();
            headerPanel = new Panel();
            txtBusqueda = new TextBox();
            label19 = new Label();
            Vendedores = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvGastos).BeginInit();
            panel1.SuspendLayout();
            formContainer.SuspendLayout();
            leftColumn.SuspendLayout();
            row5Left.SuspendLayout();
            row6Left.SuspendLayout();
            buttonsPanel.SuspendLayout();
            headerPanel.SuspendLayout();
            SuspendLayout();
            // 
            // dgvGastos
            // 
            dgvGastos.AllowUserToAddRows = false;
            dgvGastos.AllowUserToDeleteRows = false;
            dgvGastos.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(50, 50, 50);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(70, 180, 100);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dgvGastos.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvGastos.BackgroundColor = Color.FromArgb(30, 30, 30);
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(46, 139, 87);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(46, 139, 87);
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvGastos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvGastos.ColumnHeadersHeight = 35;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(35, 35, 35);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.Gainsboro;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(70, 180, 100);
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvGastos.DefaultCellStyle = dataGridViewCellStyle3;
            dgvGastos.Dock = DockStyle.Fill;
            dgvGastos.GridColor = Color.FromArgb(50, 50, 50);
            dgvGastos.Location = new Point(0, 321);
            dgvGastos.Margin = new Padding(4, 3, 4, 3);
            dgvGastos.Name = "dgvGastos";
            dgvGastos.ReadOnly = true;
            dgvGastos.RowHeadersVisible = false;
            dgvGastos.RowTemplate.Height = 30;
            dgvGastos.Size = new Size(1848, 459);
            dgvGastos.TabIndex = 8;
            dgvGastos.ThemeStyle.AlternatingRowsStyle.BackColor = Color.FromArgb(50, 50, 50);
            dgvGastos.ThemeStyle.AlternatingRowsStyle.Font = null;
            dgvGastos.ThemeStyle.AlternatingRowsStyle.ForeColor = Color.White;
            dgvGastos.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = Color.FromArgb(70, 180, 100);
            dgvGastos.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = Color.White;
            dgvGastos.ThemeStyle.BackColor = Color.FromArgb(30, 30, 30);
            dgvGastos.ThemeStyle.GridColor = Color.FromArgb(50, 50, 50);
            dgvGastos.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(46, 139, 87);
            dgvGastos.ThemeStyle.HeaderStyle.BorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvGastos.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dgvGastos.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            dgvGastos.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvGastos.ThemeStyle.HeaderStyle.Height = 35;
            dgvGastos.ThemeStyle.ReadOnly = true;
            dgvGastos.ThemeStyle.RowsStyle.BackColor = Color.White;
            dgvGastos.ThemeStyle.RowsStyle.BorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvGastos.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 9F);
            dgvGastos.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(71, 69, 94);
            dgvGastos.ThemeStyle.RowsStyle.Height = 30;
            dgvGastos.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dgvGastos.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(71, 69, 94);
            dgvGastos.SelectionChanged += dgvGastos_SelectionChanged;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(30, 30, 30);
            panel1.Controls.Add(formContainer);
            panel1.Controls.Add(buttonsPanel);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 52);
            panel1.Margin = new Padding(4, 3, 4, 3);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(15, 12, 15, 10);
            panel1.Size = new Size(1848, 269);
            panel1.TabIndex = 10;
            // 
            // formContainer
            // 
            formContainer.ColumnCount = 1;
            formContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25.19252F));
            formContainer.Controls.Add(leftColumn, 0, 0);
            formContainer.Dock = DockStyle.Fill;
            formContainer.Location = new Point(15, 12);
            formContainer.Margin = new Padding(4, 3, 4, 3);
            formContainer.Name = "formContainer";
            formContainer.RowCount = 1;
            formContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            formContainer.Size = new Size(1818, 201);
            formContainer.TabIndex = 0;
            // 
            // leftColumn
            // 
            leftColumn.Controls.Add(row5Left);
            leftColumn.Controls.Add(row6Left);
            leftColumn.Dock = DockStyle.Fill;
            leftColumn.Location = new Point(4, 3);
            leftColumn.Margin = new Padding(4, 3, 4, 3);
            leftColumn.Name = "leftColumn";
            leftColumn.Size = new Size(1810, 195);
            leftColumn.TabIndex = 0;
            // 
            // row5Left
            // 
            row5Left.Controls.Add(txtObservaciones);
            row5Left.Dock = DockStyle.Top;
            row5Left.Location = new Point(0, 31);
            row5Left.Margin = new Padding(4, 3, 4, 3);
            row5Left.Name = "row5Left";
            row5Left.Padding = new Padding(0, 5, 0, 0);
            row5Left.Size = new Size(1810, 71);
            row5Left.TabIndex = 1;
            // 
            // txtObservaciones
            // 
            txtObservaciones.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtObservaciones.BackColor = Color.White;
            txtObservaciones.BorderStyle = BorderStyle.FixedSingle;
            txtObservaciones.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtObservaciones.ForeColor = Color.Blue;
            txtObservaciones.Location = new Point(6, 4);
            txtObservaciones.Margin = new Padding(4, 3, 4, 3);
            txtObservaciones.Multiline = true;
            txtObservaciones.Name = "txtObservaciones";
            txtObservaciones.PlaceholderText = "OBSERVACIONES";
            txtObservaciones.Size = new Size(408, 53);
            txtObservaciones.TabIndex = 3;
            // 
            // row6Left
            // 
            row6Left.Controls.Add(txtNombre);
            row6Left.Dock = DockStyle.Top;
            row6Left.Location = new Point(0, 0);
            row6Left.Margin = new Padding(4, 3, 4, 3);
            row6Left.Name = "row6Left";
            row6Left.Padding = new Padding(0, 5, 0, 0);
            row6Left.Size = new Size(1810, 31);
            row6Left.TabIndex = 0;
            // 
            // txtNombre
            // 
            txtNombre.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtNombre.BackColor = Color.White;
            txtNombre.BorderStyle = BorderStyle.FixedSingle;
            txtNombre.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtNombre.ForeColor = Color.Blue;
            txtNombre.Location = new Point(6, 3);
            txtNombre.Margin = new Padding(4, 3, 4, 3);
            txtNombre.Name = "txtNombre";
            txtNombre.PlaceholderText = "NOMBRE";
            txtNombre.Size = new Size(408, 27);
            txtNombre.TabIndex = 2;
            // 
            // buttonsPanel
            // 
            buttonsPanel.Controls.Add(txtGasto_ID);
            buttonsPanel.Controls.Add(btnDeseleccionar);
            buttonsPanel.Controls.Add(txtClienteID);
            buttonsPanel.Controls.Add(btnEliminar);
            buttonsPanel.Controls.Add(btnModificar);
            buttonsPanel.Controls.Add(btnAgregar);
            buttonsPanel.Dock = DockStyle.Bottom;
            buttonsPanel.Location = new Point(15, 213);
            buttonsPanel.Margin = new Padding(4, 3, 4, 3);
            buttonsPanel.Name = "buttonsPanel";
            buttonsPanel.Size = new Size(1818, 46);
            buttonsPanel.TabIndex = 1;
            buttonsPanel.Paint += buttonsPanel_Paint;
            // 
            // txtGasto_ID
            // 
            txtGasto_ID.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtGasto_ID.BackColor = Color.White;
            txtGasto_ID.BorderStyle = BorderStyle.FixedSingle;
            txtGasto_ID.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtGasto_ID.ForeColor = Color.Blue;
            txtGasto_ID.Location = new Point(705, 10);
            txtGasto_ID.Margin = new Padding(4, 3, 4, 3);
            txtGasto_ID.Name = "txtGasto_ID";
            txtGasto_ID.PlaceholderText = "NOMBRE";
            txtGasto_ID.Size = new Size(114, 27);
            txtGasto_ID.TabIndex = 114;
            txtGasto_ID.Visible = false;
            // 
            // btnDeseleccionar
            // 
            btnDeseleccionar.BorderRadius = 8;
            btnDeseleccionar.CustomizableEdges = customizableEdges1;
            btnDeseleccionar.FillColor = Color.FromArgb(108, 117, 125);
            btnDeseleccionar.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeseleccionar.ForeColor = Color.White;
            btnDeseleccionar.Location = new Point(403, 4);
            btnDeseleccionar.Margin = new Padding(4, 3, 4, 3);
            btnDeseleccionar.Name = "btnDeseleccionar";
            btnDeseleccionar.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnDeseleccionar.Size = new Size(174, 38);
            btnDeseleccionar.TabIndex = 113;
            btnDeseleccionar.Text = "Nuevo";
            btnDeseleccionar.Click += btnDeseleccionar_Click;
            // 
            // txtClienteID
            // 
            txtClienteID.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtClienteID.Cursor = Cursors.IBeam;
            txtClienteID.CustomizableEdges = customizableEdges3;
            txtClienteID.DefaultText = "";
            txtClienteID.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtClienteID.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtClienteID.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtClienteID.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtClienteID.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txtClienteID.Font = new Font("Segoe UI", 9F);
            txtClienteID.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtClienteID.Location = new Point(4807, 4);
            txtClienteID.Margin = new Padding(4, 3, 4, 3);
            txtClienteID.Name = "txtClienteID";
            txtClienteID.PasswordChar = '\0';
            txtClienteID.PlaceholderText = "";
            txtClienteID.SelectedText = "";
            txtClienteID.ShadowDecoration.CustomizableEdges = customizableEdges4;
            txtClienteID.Size = new Size(233, 42);
            txtClienteID.TabIndex = 112;
            txtClienteID.Visible = false;
            // 
            // btnEliminar
            // 
            btnEliminar.BorderRadius = 8;
            btnEliminar.CustomizableEdges = customizableEdges5;
            btnEliminar.DisabledState.BorderColor = Color.DarkGray;
            btnEliminar.DisabledState.CustomBorderColor = Color.DarkGray;
            btnEliminar.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnEliminar.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnEliminar.FillColor = Color.FromArgb(220, 53, 69);
            btnEliminar.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(269, 4);
            btnEliminar.Margin = new Padding(4, 3, 4, 3);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.ShadowDecoration.CustomizableEdges = customizableEdges6;
            btnEliminar.Size = new Size(126, 38);
            btnEliminar.TabIndex = 2;
            btnEliminar.Text = "Eliminar";
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnModificar
            // 
            btnModificar.BorderRadius = 8;
            btnModificar.CustomizableEdges = customizableEdges7;
            btnModificar.DisabledState.BorderColor = Color.DarkGray;
            btnModificar.DisabledState.CustomBorderColor = Color.DarkGray;
            btnModificar.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnModificar.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnModificar.FillColor = Color.FromArgb(70, 180, 100);
            btnModificar.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnModificar.ForeColor = Color.White;
            btnModificar.Location = new Point(137, 4);
            btnModificar.Margin = new Padding(4, 3, 4, 3);
            btnModificar.Name = "btnModificar";
            btnModificar.ShadowDecoration.CustomizableEdges = customizableEdges8;
            btnModificar.Size = new Size(126, 38);
            btnModificar.TabIndex = 1;
            btnModificar.Text = "Modificar";
            btnModificar.Click += btnModificar_Click;
            // 
            // btnAgregar
            // 
            btnAgregar.BorderRadius = 8;
            btnAgregar.CustomizableEdges = customizableEdges9;
            btnAgregar.DisabledState.BorderColor = Color.DarkGray;
            btnAgregar.DisabledState.CustomBorderColor = Color.DarkGray;
            btnAgregar.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnAgregar.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnAgregar.FillColor = Color.FromArgb(40, 167, 69);
            btnAgregar.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAgregar.ForeColor = Color.White;
            btnAgregar.Location = new Point(5, 4);
            btnAgregar.Margin = new Padding(4, 3, 4, 3);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.ShadowDecoration.CustomizableEdges = customizableEdges10;
            btnAgregar.Size = new Size(126, 38);
            btnAgregar.TabIndex = 0;
            btnAgregar.Text = "Agregar";
            btnAgregar.Click += btnAgregar_Click;
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.FromArgb(46, 139, 87);
            headerPanel.Controls.Add(txtBusqueda);
            headerPanel.Controls.Add(label19);
            headerPanel.Controls.Add(Vendedores);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Margin = new Padding(4, 3, 4, 3);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(1848, 52);
            headerPanel.TabIndex = 9;
            // 
            // txtBusqueda
            // 
            txtBusqueda.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtBusqueda.Location = new Point(336, 13);
            txtBusqueda.Margin = new Padding(4, 3, 4, 3);
            txtBusqueda.Name = "txtBusqueda";
            txtBusqueda.PlaceholderText = "Buscar por código, nombre, razón social, CUIT o DNI...";
            txtBusqueda.Size = new Size(392, 27);
            txtBusqueda.TabIndex = 5;
            txtBusqueda.TextChanged += txtBusqueda_TextChanged;
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label19.ForeColor = Color.White;
            label19.Location = new Point(220, 15);
            label19.Margin = new Padding(4, 0, 4, 0);
            label19.Name = "label19";
            label19.Size = new Size(108, 21);
            label19.TabIndex = 3;
            label19.Text = "Buscar Filtro:";
            // 
            // Vendedores
            // 
            Vendedores.AutoSize = true;
            Vendedores.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            Vendedores.ForeColor = Color.White;
            Vendedores.Location = new Point(18, 9);
            Vendedores.Margin = new Padding(4, 0, 4, 0);
            Vendedores.Name = "Vendedores";
            Vendedores.Size = new Size(97, 30);
            Vendedores.TabIndex = 0;
            Vendedores.Text = "GASTOS";
            // 
            // FrmGastos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1848, 780);
            Controls.Add(dgvGastos);
            Controls.Add(panel1);
            Controls.Add(headerPanel);
            Name = "FrmGastos";
            Text = "FrmGastos";
            ((System.ComponentModel.ISupportInitialize)dgvGastos).EndInit();
            panel1.ResumeLayout(false);
            formContainer.ResumeLayout(false);
            leftColumn.ResumeLayout(false);
            row5Left.ResumeLayout(false);
            row5Left.PerformLayout();
            row6Left.ResumeLayout(false);
            row6Left.PerformLayout();
            buttonsPanel.ResumeLayout(false);
            buttonsPanel.PerformLayout();
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2DataGridView dgvGastos;
        private Panel panel1;
        private TableLayoutPanel formContainer;
        private Panel leftColumn;
        private Panel row5Left;
        private TextBox txtObservaciones;
        private Panel row6Left;
        private TextBox txtNombre;
        private Panel buttonsPanel;
        private Guna.UI2.WinForms.Guna2Button btnDeseleccionar;
        private Guna.UI2.WinForms.Guna2TextBox txtClienteID;
        private Guna.UI2.WinForms.Guna2Button btnEliminar;
        private Guna.UI2.WinForms.Guna2Button btnModificar;
        private Guna.UI2.WinForms.Guna2Button btnAgregar;
        private Panel headerPanel;
        private TextBox txtBusqueda;
        private Label label19;
        private Label Vendedores;
        private TextBox txtGasto_ID;
    }
}