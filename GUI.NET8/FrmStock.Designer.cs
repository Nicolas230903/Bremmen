namespace VACC
{
    partial class FrmStock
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
            dgvStock = new Guna.UI2.WinForms.Guna2DataGridView();
            panelTop = new Panel();
            btnActualizar = new Guna.UI2.WinForms.Guna2Button();
            txtBusqueda = new Guna.UI2.WinForms.Guna2TextBox();
            lblBusqueda = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvStock).BeginInit();
            panelTop.SuspendLayout();
            SuspendLayout();
            // 
            // dgvStock
            // 
            dgvStock.AllowUserToAddRows = false;
            dgvStock.AllowUserToDeleteRows = false;
            dgvStock.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(50, 50, 50);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(70, 180, 100);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dgvStock.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvStock.BackgroundColor = Color.FromArgb(30, 30, 30);
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(46, 139, 87);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(46, 139, 87);
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvStock.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvStock.ColumnHeadersHeight = 40;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(35, 35, 35);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.Gainsboro;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(70, 180, 100);
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvStock.DefaultCellStyle = dataGridViewCellStyle3;
            dgvStock.Dock = DockStyle.Fill;
            dgvStock.GridColor = Color.FromArgb(50, 50, 50);
            dgvStock.Location = new Point(0, 117);
            dgvStock.Name = "dgvStock";
            dgvStock.RowHeadersVisible = false;
            dgvStock.RowHeadersWidth = 51;
            dgvStock.RowTemplate.DefaultCellStyle.BackColor = Color.FromArgb(35, 35, 35);
            dgvStock.RowTemplate.DefaultCellStyle.ForeColor = Color.Gainsboro;
            dgvStock.RowTemplate.Height = 35;
            dgvStock.Size = new Size(1806, 514);
            dgvStock.TabIndex = 1;
            dgvStock.ThemeStyle.AlternatingRowsStyle.BackColor = Color.FromArgb(50, 50, 50);
            dgvStock.ThemeStyle.AlternatingRowsStyle.Font = null;
            dgvStock.ThemeStyle.AlternatingRowsStyle.ForeColor = Color.White;
            dgvStock.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = Color.FromArgb(70, 180, 100);
            dgvStock.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = Color.White;
            dgvStock.ThemeStyle.BackColor = Color.FromArgb(30, 30, 30);
            dgvStock.ThemeStyle.GridColor = Color.FromArgb(50, 50, 50);
            dgvStock.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(46, 139, 87);
            dgvStock.ThemeStyle.HeaderStyle.BorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvStock.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dgvStock.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            dgvStock.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvStock.ThemeStyle.HeaderStyle.Height = 40;
            dgvStock.ThemeStyle.ReadOnly = false;
            dgvStock.ThemeStyle.RowsStyle.BackColor = Color.White;
            dgvStock.ThemeStyle.RowsStyle.BorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvStock.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 9F);
            dgvStock.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(71, 69, 94);
            dgvStock.ThemeStyle.RowsStyle.Height = 35;
            dgvStock.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dgvStock.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(71, 69, 94);
            dgvStock.CellEndEdit += dgvStock_CellEndEdit;
            // 
            // panelTop
            // 
            panelTop.BackColor = Color.FromArgb(25, 25, 25);
            panelTop.Controls.Add(btnActualizar);
            panelTop.Controls.Add(txtBusqueda);
            panelTop.Controls.Add(lblBusqueda);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Padding = new Padding(20);
            panelTop.Size = new Size(1806, 117);
            panelTop.TabIndex = 2;
            // 
            // btnActualizar
            // 
            btnActualizar.BorderRadius = 8;
            btnActualizar.CustomizableEdges = customizableEdges1;
            btnActualizar.DisabledState.BorderColor = Color.DarkGray;
            btnActualizar.DisabledState.CustomBorderColor = Color.DarkGray;
            btnActualizar.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnActualizar.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnActualizar.FillColor = Color.FromArgb(46, 139, 87);
            btnActualizar.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnActualizar.ForeColor = Color.White;
            btnActualizar.HoverState.FillColor = Color.FromArgb(60, 179, 113);
            btnActualizar.Location = new Point(409, 34);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnActualizar.Size = new Size(150, 48);
            btnActualizar.TabIndex = 8;
            btnActualizar.Text = "Guardar Cambios";
            btnActualizar.Click += btnActualizar_Click;
            // 
            // txtBusqueda
            // 
            txtBusqueda.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtBusqueda.BorderRadius = 8;
            txtBusqueda.CustomizableEdges = customizableEdges3;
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
            txtBusqueda.Location = new Point(56, 46);
            txtBusqueda.Margin = new Padding(4);
            txtBusqueda.MinimumSize = new Size(200, 20);
            txtBusqueda.Name = "txtBusqueda";
            txtBusqueda.PasswordChar = '\0';
            txtBusqueda.PlaceholderText = "Buscar por código, descripción, etc.";
            txtBusqueda.SelectedText = "";
            txtBusqueda.ShadowDecoration.CustomizableEdges = customizableEdges4;
            txtBusqueda.Size = new Size(304, 50);
            txtBusqueda.TabIndex = 1;
            txtBusqueda.TextChanged += txtBusqueda_TextChanged;
            // 
            // lblBusqueda
            // 
            lblBusqueda.AutoSize = true;
            lblBusqueda.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBusqueda.ForeColor = Color.FromArgb(160, 200, 160);
            lblBusqueda.Location = new Point(56, 20);
            lblBusqueda.Name = "lblBusqueda";
            lblBusqueda.Size = new Size(133, 20);
            lblBusqueda.TabIndex = 7;
            lblBusqueda.Text = "Filtro de Búsqueda";
            // 
            // FrmStock
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1806, 631);
            Controls.Add(dgvStock);
            Controls.Add(panelTop);
            Name = "FrmStock";
            Text = "FrmStock";
            Load += FrmStock_Load;
            ((System.ComponentModel.ISupportInitialize)dgvStock).EndInit();
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2DataGridView dgvStock;
        private Panel panelTop;
        private Guna.UI2.WinForms.Guna2TextBox txtBusqueda;
        private Label lblBusqueda;
        private Guna.UI2.WinForms.Guna2Button btnActualizar;
    }
}