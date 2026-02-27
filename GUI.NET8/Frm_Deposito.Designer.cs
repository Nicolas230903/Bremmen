namespace GUI.NET8
{
    partial class Frm_Deposito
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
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
            mainContainer = new TableLayoutPanel();
            leftPanel = new Guna.UI2.WinForms.Guna2Panel();
            guna2Button1 = new Guna.UI2.WinForms.Guna2Button();
            txtNombre = new Guna.UI2.WinForms.Guna2TextBox();
            titleLabel = new Label();
            label1 = new Label();
            txtId = new Guna.UI2.WinForms.Guna2TextBox();
            btnModificar = new Guna.UI2.WinForms.Guna2Button();
            rightPanel = new Panel();
            dgvDeposito = new Guna.UI2.WinForms.Guna2DataGridView();
            gridTitleLabel = new Label();
            label4 = new Label();
            mainContainer.SuspendLayout();
            leftPanel.SuspendLayout();
            rightPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDeposito).BeginInit();
            SuspendLayout();
            // 
            // mainContainer
            // 
            mainContainer.BackColor = Color.FromArgb(20, 20, 20);
            mainContainer.ColumnCount = 2;
            mainContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 525F));
            mainContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            mainContainer.Controls.Add(leftPanel, 0, 0);
            mainContainer.Controls.Add(rightPanel, 1, 0);
            mainContainer.Dock = DockStyle.Fill;
            mainContainer.Location = new Point(0, 0);
            mainContainer.Margin = new Padding(4, 3, 4, 3);
            mainContainer.Name = "mainContainer";
            mainContainer.Padding = new Padding(23);
            mainContainer.RowCount = 1;
            mainContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            mainContainer.Size = new Size(1314, 700);
            mainContainer.TabIndex = 1;
            // 
            // leftPanel
            // 
            leftPanel.BorderRadius = 15;
            leftPanel.Controls.Add(label4);
            leftPanel.Controls.Add(guna2Button1);
            leftPanel.Controls.Add(txtNombre);
            leftPanel.Controls.Add(titleLabel);
            leftPanel.Controls.Add(label1);
            leftPanel.Controls.Add(txtId);
            leftPanel.Controls.Add(btnModificar);
            leftPanel.CustomizableEdges = customizableEdges9;
            leftPanel.Dock = DockStyle.Fill;
            leftPanel.FillColor = Color.FromArgb(30, 30, 30);
            leftPanel.Location = new Point(27, 26);
            leftPanel.Margin = new Padding(4, 3, 4, 3);
            leftPanel.Name = "leftPanel";
            leftPanel.Padding = new Padding(29);
            leftPanel.ShadowDecoration.CustomizableEdges = customizableEdges10;
            leftPanel.Size = new Size(517, 648);
            leftPanel.TabIndex = 0;
            // 
            // guna2Button1
            // 
            guna2Button1.BorderRadius = 5;
            guna2Button1.CustomizableEdges = customizableEdges1;
            guna2Button1.FillColor = Color.Gray;
            guna2Button1.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            guna2Button1.ForeColor = Color.White;
            guna2Button1.Location = new Point(33, 386);
            guna2Button1.Margin = new Padding(4, 3, 4, 3);
            guna2Button1.Name = "guna2Button1";
            guna2Button1.ShadowDecoration.CustomizableEdges = customizableEdges2;
            guna2Button1.Size = new Size(446, 43);
            guna2Button1.TabIndex = 118;
            guna2Button1.Text = "Deseleccionar";
            guna2Button1.Click += guna2Button1_Click;
            // 
            // txtNombre
            // 
            txtNombre.BorderRadius = 8;
            txtNombre.CustomizableEdges = customizableEdges3;
            txtNombre.DefaultText = "";
            txtNombre.FillColor = Color.FromArgb(45, 45, 45);
            txtNombre.Font = new Font("Segoe UI", 9F);
            txtNombre.ForeColor = Color.White;
            txtNombre.Location = new Point(31, 216);
            txtNombre.Margin = new Padding(4, 3, 4, 3);
            txtNombre.Name = "txtNombre";
            txtNombre.PasswordChar = '\0';
            txtNombre.PlaceholderText = "Nombre de deposito";
            txtNombre.SelectedText = "";
            txtNombre.ShadowDecoration.CustomizableEdges = customizableEdges4;
            txtNombre.Size = new Size(448, 46);
            txtNombre.TabIndex = 8;
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(0, 158, 227);
            titleLabel.Location = new Point(53, 38);
            titleLabel.Margin = new Padding(4, 0, 4, 0);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(128, 32);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "Depositos";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label1.ForeColor = Color.DarkGray;
            label1.Location = new Point(31, 194);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(65, 19);
            label1.TabIndex = 1;
            label1.Text = "Nombre";
            // 
            // txtId
            // 
            txtId.BorderRadius = 8;
            txtId.CustomizableEdges = customizableEdges5;
            txtId.DefaultText = "";
            txtId.FillColor = Color.FromArgb(45, 45, 45);
            txtId.Font = new Font("Segoe UI", 9F);
            txtId.ForeColor = Color.White;
            txtId.Location = new Point(33, 115);
            txtId.Margin = new Padding(4, 3, 4, 3);
            txtId.Name = "txtId";
            txtId.PasswordChar = '\0';
            txtId.PlaceholderText = "Deposito ID";
            txtId.SelectedText = "";
            txtId.ShadowDecoration.CustomizableEdges = customizableEdges6;
            txtId.Size = new Size(448, 46);
            txtId.TabIndex = 6;
            // 
            // btnModificar
            // 
            btnModificar.BorderRadius = 10;
            btnModificar.CustomizableEdges = customizableEdges7;
            btnModificar.FillColor = Color.FromArgb(46, 139, 87);
            btnModificar.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnModificar.ForeColor = Color.White;
            btnModificar.Location = new Point(31, 298);
            btnModificar.Margin = new Padding(4, 3, 4, 3);
            btnModificar.Name = "btnModificar";
            btnModificar.ShadowDecoration.CustomizableEdges = customizableEdges8;
            btnModificar.Size = new Size(448, 58);
            btnModificar.TabIndex = 7;
            btnModificar.Text = "Guardar";
            btnModificar.Click += btnModificar_Click;
            // 
            // rightPanel
            // 
            rightPanel.Controls.Add(dgvDeposito);
            rightPanel.Controls.Add(gridTitleLabel);
            rightPanel.Dock = DockStyle.Fill;
            rightPanel.Location = new Point(552, 26);
            rightPanel.Margin = new Padding(4, 3, 4, 3);
            rightPanel.Name = "rightPanel";
            rightPanel.Padding = new Padding(18, 0, 0, 0);
            rightPanel.Size = new Size(735, 648);
            rightPanel.TabIndex = 1;
            // 
            // dgvDeposito
            // 
            dgvDeposito.AllowUserToAddRows = false;
            dgvDeposito.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(44, 48, 52);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dgvDeposito.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvDeposito.BackgroundColor = Color.FromArgb(30, 30, 30);
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(15, 16, 18);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dgvDeposito.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvDeposito.ColumnHeadersHeight = 45;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(33, 37, 41);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(114, 117, 119);
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvDeposito.DefaultCellStyle = dataGridViewCellStyle3;
            dgvDeposito.GridColor = Color.FromArgb(50, 56, 62);
            dgvDeposito.Location = new Point(22, 73);
            dgvDeposito.Margin = new Padding(4, 3, 4, 3);
            dgvDeposito.Name = "dgvDeposito";
            dgvDeposito.ReadOnly = true;
            dgvDeposito.RowHeadersVisible = false;
            dgvDeposito.Size = new Size(701, 558);
            dgvDeposito.TabIndex = 2;
            dgvDeposito.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.Dark;
            dgvDeposito.ThemeStyle.AlternatingRowsStyle.BackColor = Color.FromArgb(44, 48, 52);
            dgvDeposito.ThemeStyle.AlternatingRowsStyle.Font = null;
            dgvDeposito.ThemeStyle.AlternatingRowsStyle.ForeColor = Color.White;
            dgvDeposito.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = Color.Empty;
            dgvDeposito.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = Color.Empty;
            dgvDeposito.ThemeStyle.BackColor = Color.FromArgb(30, 30, 30);
            dgvDeposito.ThemeStyle.GridColor = Color.FromArgb(50, 56, 62);
            dgvDeposito.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(15, 16, 18);
            dgvDeposito.ThemeStyle.HeaderStyle.BorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvDeposito.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dgvDeposito.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            dgvDeposito.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvDeposito.ThemeStyle.HeaderStyle.Height = 45;
            dgvDeposito.ThemeStyle.ReadOnly = true;
            dgvDeposito.ThemeStyle.RowsStyle.BackColor = Color.FromArgb(33, 37, 41);
            dgvDeposito.ThemeStyle.RowsStyle.BorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvDeposito.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 10F);
            dgvDeposito.ThemeStyle.RowsStyle.ForeColor = Color.White;
            dgvDeposito.ThemeStyle.RowsStyle.Height = 25;
            dgvDeposito.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(114, 117, 119);
            dgvDeposito.ThemeStyle.RowsStyle.SelectionForeColor = Color.White;
            dgvDeposito.CellContentClick += dgvDeposito_CellContentClick;
            dgvDeposito.DataBindingComplete += dgvDeposito_DataBindingComplete;
            dgvDeposito.SelectionChanged += dgvDeposito_SelectionChanged;
            // 
            // gridTitleLabel
            // 
            gridTitleLabel.AutoSize = true;
            gridTitleLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            gridTitleLabel.ForeColor = Color.White;
            gridTitleLabel.Location = new Point(36, 29);
            gridTitleLabel.Margin = new Padding(4, 0, 4, 0);
            gridTitleLabel.Name = "gridTitleLabel";
            gridTitleLabel.Size = new Size(228, 30);
            gridTitleLabel.TabIndex = 1;
            gridTitleLabel.Text = "LISTA DE DEPOSITOS";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label4.ForeColor = Color.DarkGray;
            label4.Location = new Point(33, 93);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(23, 19);
            label4.TabIndex = 119;
            label4.Text = "ID";
            // 
            // Frm_Deposito
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1314, 700);
            Controls.Add(mainContainer);
            Name = "Frm_Deposito";
            Text = "Frm_Deposito";
            Load += Frm_Deposito_Load;
            mainContainer.ResumeLayout(false);
            leftPanel.ResumeLayout(false);
            leftPanel.PerformLayout();
            rightPanel.ResumeLayout(false);
            rightPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDeposito).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel mainContainer;
        private Guna.UI2.WinForms.Guna2Panel leftPanel;
        private Label titleLabel;
        private Label label1;
        private Guna.UI2.WinForms.Guna2TextBox txtAccesstoken;
        private Label label2;
        private Guna.UI2.WinForms.Guna2TextBox txtPublickey;
        private Label label3;
        private Guna.UI2.WinForms.Guna2TextBox txtId;
        private Guna.UI2.WinForms.Guna2Button btnModificar;
        private Panel rightPanel;
        private Guna.UI2.WinForms.Guna2DataGridView dgvDeposito;
        private Label gridTitleLabel;
        private Guna.UI2.WinForms.Guna2TextBox txtNombre;
        private Guna.UI2.WinForms.Guna2Button guna2Button1;
        private Label label4;
    }
}