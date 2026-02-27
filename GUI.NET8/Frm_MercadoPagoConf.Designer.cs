namespace Markbal
{
    partial class Frm_MercadoPagoConf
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges11 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges12 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            mainContainer = new TableLayoutPanel();
            leftPanel = new Guna.UI2.WinForms.Guna2Panel();
            titleLabel = new Label();
            label1 = new Label();
            txtAccesstoken = new Guna.UI2.WinForms.Guna2TextBox();
            label2 = new Label();
            txtPublickey = new Guna.UI2.WinForms.Guna2TextBox();
            label3 = new Label();
            txtDeviceId = new Guna.UI2.WinForms.Guna2TextBox();
            btnModificar = new Guna.UI2.WinForms.Guna2Button();
            rightPanel = new Panel();
            dgvMP = new Guna.UI2.WinForms.Guna2DataGridView();
            gridTitleLabel = new Label();
            txtID = new Guna.UI2.WinForms.Guna2TextBox();
            mainContainer.SuspendLayout();
            leftPanel.SuspendLayout();
            rightPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMP).BeginInit();
            SuspendLayout();
            // 
            // mainContainer
            // 
            mainContainer.ColumnCount = 2;
            mainContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 525F));
            mainContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            mainContainer.Controls.Add(leftPanel, 0, 0);
            mainContainer.Controls.Add(rightPanel, 1, 0);
            mainContainer.Dock = DockStyle.Fill;
            mainContainer.Location = new Point(0, 0);
            mainContainer.Margin = new Padding(4, 3, 4, 3);
            mainContainer.Name = "mainContainer";
            mainContainer.Padding = new Padding(23, 23, 23, 23);
            mainContainer.RowCount = 1;
            mainContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            mainContainer.Size = new Size(1440, 925);
            mainContainer.TabIndex = 0;
            // 
            // leftPanel
            // 
            leftPanel.BorderRadius = 15;
            leftPanel.Controls.Add(titleLabel);
            leftPanel.Controls.Add(label1);
            leftPanel.Controls.Add(txtAccesstoken);
            leftPanel.Controls.Add(label2);
            leftPanel.Controls.Add(txtPublickey);
            leftPanel.Controls.Add(label3);
            leftPanel.Controls.Add(txtDeviceId);
            leftPanel.Controls.Add(btnModificar);
            leftPanel.CustomizableEdges = customizableEdges9;
            leftPanel.Dock = DockStyle.Fill;
            leftPanel.FillColor = Color.FromArgb(30, 30, 30);
            leftPanel.Location = new Point(27, 26);
            leftPanel.Margin = new Padding(4, 3, 4, 3);
            leftPanel.Name = "leftPanel";
            leftPanel.Padding = new Padding(29, 29, 29, 29);
            leftPanel.ShadowDecoration.CustomizableEdges = customizableEdges10;
            leftPanel.Size = new Size(517, 873);
            leftPanel.TabIndex = 0;
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(0, 158, 227);
            titleLabel.Location = new Point(29, 29);
            titleLabel.Margin = new Padding(4, 0, 4, 0);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(190, 32);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "API Integration";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label1.ForeColor = Color.DarkGray;
            label1.Location = new Point(35, 98);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(109, 19);
            label1.TabIndex = 1;
            label1.Text = "ACCESS TOKEN";
            // 
            // txtAccesstoken
            // 
            txtAccesstoken.BorderRadius = 8;
            txtAccesstoken.CustomizableEdges = customizableEdges1;
            txtAccesstoken.DefaultText = "";
            txtAccesstoken.FillColor = Color.FromArgb(45, 45, 45);
            txtAccesstoken.Font = new Font("Segoe UI", 9F);
            txtAccesstoken.ForeColor = Color.White;
            txtAccesstoken.Location = new Point(35, 127);
            txtAccesstoken.Margin = new Padding(4, 3, 4, 3);
            txtAccesstoken.Name = "txtAccesstoken";
            txtAccesstoken.PasswordChar = '●';
            txtAccesstoken.PlaceholderText = "";
            txtAccesstoken.SelectedText = "";
            txtAccesstoken.ShadowDecoration.CustomizableEdges = customizableEdges2;
            txtAccesstoken.Size = new Size(448, 46);
            txtAccesstoken.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label2.ForeColor = Color.DarkGray;
            label2.Location = new Point(35, 202);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(86, 19);
            label2.TabIndex = 3;
            label2.Text = "PUBLIC KEY";
            // 
            // txtPublickey
            // 
            txtPublickey.BorderRadius = 8;
            txtPublickey.CustomizableEdges = customizableEdges3;
            txtPublickey.DefaultText = "";
            txtPublickey.FillColor = Color.FromArgb(45, 45, 45);
            txtPublickey.Font = new Font("Segoe UI", 9F);
            txtPublickey.ForeColor = Color.White;
            txtPublickey.Location = new Point(35, 231);
            txtPublickey.Margin = new Padding(4, 3, 4, 3);
            txtPublickey.Name = "txtPublickey";
            txtPublickey.PasswordChar = '\0';
            txtPublickey.PlaceholderText = "";
            txtPublickey.SelectedText = "";
            txtPublickey.ShadowDecoration.CustomizableEdges = customizableEdges4;
            txtPublickey.Size = new Size(448, 46);
            txtPublickey.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label3.ForeColor = Color.DarkGray;
            label3.Location = new Point(35, 306);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(73, 19);
            label3.TabIndex = 5;
            label3.Text = "DEVICE ID";
            // 
            // txtDeviceId
            // 
            txtDeviceId.BorderRadius = 8;
            txtDeviceId.CustomizableEdges = customizableEdges5;
            txtDeviceId.DefaultText = "";
            txtDeviceId.FillColor = Color.FromArgb(45, 45, 45);
            txtDeviceId.Font = new Font("Segoe UI", 9F);
            txtDeviceId.ForeColor = Color.White;
            txtDeviceId.Location = new Point(35, 335);
            txtDeviceId.Margin = new Padding(4, 3, 4, 3);
            txtDeviceId.Name = "txtDeviceId";
            txtDeviceId.PasswordChar = '\0';
            txtDeviceId.PlaceholderText = "";
            txtDeviceId.SelectedText = "";
            txtDeviceId.ShadowDecoration.CustomizableEdges = customizableEdges6;
            txtDeviceId.Size = new Size(448, 46);
            txtDeviceId.TabIndex = 6;
            // 
            // btnModificar
            // 
            btnModificar.BorderRadius = 10;
            btnModificar.CustomizableEdges = customizableEdges7;
            btnModificar.FillColor = Color.FromArgb(46, 139, 87);
            btnModificar.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnModificar.ForeColor = Color.White;
            btnModificar.Location = new Point(35, 415);
            btnModificar.Margin = new Padding(4, 3, 4, 3);
            btnModificar.Name = "btnModificar";
            btnModificar.ShadowDecoration.CustomizableEdges = customizableEdges8;
            btnModificar.Size = new Size(448, 58);
            btnModificar.TabIndex = 7;
            btnModificar.Text = "ACTUALIZAR CREDENCIALES";
            btnModificar.Click += btnModificar_Click;
            // 
            // rightPanel
            // 
            rightPanel.Controls.Add(dgvMP);
            rightPanel.Controls.Add(gridTitleLabel);
            rightPanel.Dock = DockStyle.Fill;
            rightPanel.Location = new Point(552, 26);
            rightPanel.Margin = new Padding(4, 3, 4, 3);
            rightPanel.Name = "rightPanel";
            rightPanel.Padding = new Padding(18, 0, 0, 0);
            rightPanel.Size = new Size(861, 873);
            rightPanel.TabIndex = 1;
            // 
            // dgvMP
            // 
            dgvMP.AllowUserToAddRows = false;
            dgvMP.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(44, 48, 52);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dgvMP.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvMP.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvMP.BackgroundColor = Color.FromArgb(30, 30, 30);
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(15, 16, 18);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dgvMP.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvMP.ColumnHeadersHeight = 45;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(33, 37, 41);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(114, 117, 119);
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvMP.DefaultCellStyle = dataGridViewCellStyle3;
            dgvMP.GridColor = Color.FromArgb(50, 56, 62);
            dgvMP.Location = new Point(18, 87);
            dgvMP.Margin = new Padding(4, 3, 4, 3);
            dgvMP.Name = "dgvMP";
            dgvMP.ReadOnly = true;
            dgvMP.RowHeadersVisible = false;
            dgvMP.Size = new Size(826, 769);
            dgvMP.TabIndex = 2;
            dgvMP.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.Dark;
            dgvMP.ThemeStyle.AlternatingRowsStyle.BackColor = Color.FromArgb(44, 48, 52);
            dgvMP.ThemeStyle.AlternatingRowsStyle.Font = null;
            dgvMP.ThemeStyle.AlternatingRowsStyle.ForeColor = Color.White;
            dgvMP.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = Color.Empty;
            dgvMP.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = Color.Empty;
            dgvMP.ThemeStyle.BackColor = Color.FromArgb(30, 30, 30);
            dgvMP.ThemeStyle.GridColor = Color.FromArgb(50, 56, 62);
            dgvMP.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(15, 16, 18);
            dgvMP.ThemeStyle.HeaderStyle.BorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvMP.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dgvMP.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            dgvMP.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvMP.ThemeStyle.HeaderStyle.Height = 45;
            dgvMP.ThemeStyle.ReadOnly = true;
            dgvMP.ThemeStyle.RowsStyle.BackColor = Color.FromArgb(33, 37, 41);
            dgvMP.ThemeStyle.RowsStyle.BorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvMP.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 10F);
            dgvMP.ThemeStyle.RowsStyle.ForeColor = Color.White;
            dgvMP.ThemeStyle.RowsStyle.Height = 25;
            dgvMP.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(114, 117, 119);
            dgvMP.ThemeStyle.RowsStyle.SelectionForeColor = Color.White;
            dgvMP.SelectionChanged += dgvMP_SelectionChanged_1;
            // 
            // gridTitleLabel
            // 
            gridTitleLabel.AutoSize = true;
            gridTitleLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            gridTitleLabel.ForeColor = Color.White;
            gridTitleLabel.Location = new Point(18, 29);
            gridTitleLabel.Margin = new Padding(4, 0, 4, 0);
            gridTitleLabel.Name = "gridTitleLabel";
            gridTitleLabel.Size = new Size(261, 30);
            gridTitleLabel.TabIndex = 1;
            gridTitleLabel.Text = "Configuraciones Activas";
            // 
            // txtID
            // 
            txtID.CustomizableEdges = customizableEdges11;
            txtID.DefaultText = "";
            txtID.Font = new Font("Segoe UI", 9F);
            txtID.Location = new Point(0, 0);
            txtID.Margin = new Padding(4, 3, 4, 3);
            txtID.Name = "txtID";
            txtID.PasswordChar = '\0';
            txtID.PlaceholderText = "";
            txtID.SelectedText = "";
            txtID.ShadowDecoration.CustomizableEdges = customizableEdges12;
            txtID.Size = new Size(23, 23);
            txtID.TabIndex = 7;
            txtID.Visible = false;
            // 
            // Frm_MercadoPagoConf
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(20, 20, 20);
            ClientSize = new Size(1440, 925);
            Controls.Add(mainContainer);
            Controls.Add(txtID);
            Margin = new Padding(4, 3, 4, 3);
            Name = "Frm_MercadoPagoConf";
            Text = "Mercado Pago Configuration";
            Load += Frm_MercadoPagoConf_Load;
            mainContainer.ResumeLayout(false);
            leftPanel.ResumeLayout(false);
            leftPanel.PerformLayout();
            rightPanel.ResumeLayout(false);
            rightPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMP).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel mainContainer;
        private Guna.UI2.WinForms.Guna2Panel leftPanel;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2TextBox txtAccesstoken;
        private System.Windows.Forms.Label label2;
        private Guna.UI2.WinForms.Guna2TextBox txtPublickey;
        private System.Windows.Forms.Label label3;
        private Guna.UI2.WinForms.Guna2TextBox txtDeviceId;
        private Guna.UI2.WinForms.Guna2Button btnModificar;
        private System.Windows.Forms.Panel rightPanel;
        private System.Windows.Forms.Label gridTitleLabel;
        private Guna.UI2.WinForms.Guna2DataGridView dgvMP;
        private Guna.UI2.WinForms.Guna2TextBox txtID;
    }
}