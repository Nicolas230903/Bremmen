namespace VACC.Modales
{
    partial class md_SeleccionComprasPendientes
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
            dgvCC = new Guna.UI2.WinForms.Guna2DataGridView();
            panelFooter = new Panel();
            btnRegistrarPago = new Guna.UI2.WinForms.Guna2Button();
            txtImportePago = new Guna.UI2.WinForms.Guna2TextBox();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvCC).BeginInit();
            panelFooter.SuspendLayout();
            SuspendLayout();
            // 
            // dgvCC
            // 
            dgvCC.AllowUserToAddRows = false;
            dgvCC.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(40, 40, 40);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dgvCC.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvCC.BackgroundColor = Color.FromArgb(30, 30, 30);
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(46, 139, 87);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvCC.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvCC.ColumnHeadersHeight = 35;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(30, 30, 30);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle3.ForeColor = Color.Gainsboro;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(70, 180, 100);
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvCC.DefaultCellStyle = dataGridViewCellStyle3;
            dgvCC.Dock = DockStyle.Fill;
            dgvCC.GridColor = Color.FromArgb(50, 50, 50);
            dgvCC.Location = new Point(0, 0);
            dgvCC.Name = "dgvCC";
            dgvCC.RowHeadersVisible = false;
            dgvCC.Size = new Size(1496, 340);
            dgvCC.TabIndex = 28;
            dgvCC.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            dgvCC.ThemeStyle.AlternatingRowsStyle.Font = null;
            dgvCC.ThemeStyle.AlternatingRowsStyle.ForeColor = Color.Empty;
            dgvCC.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = Color.Empty;
            dgvCC.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = Color.Empty;
            dgvCC.ThemeStyle.BackColor = Color.FromArgb(30, 30, 30);
            dgvCC.ThemeStyle.GridColor = Color.FromArgb(50, 50, 50);
            dgvCC.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(100, 88, 255);
            dgvCC.ThemeStyle.HeaderStyle.BorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvCC.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 9F);
            dgvCC.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            dgvCC.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvCC.ThemeStyle.HeaderStyle.Height = 35;
            dgvCC.ThemeStyle.ReadOnly = false;
            dgvCC.ThemeStyle.RowsStyle.BackColor = Color.White;
            dgvCC.ThemeStyle.RowsStyle.BorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvCC.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 9F);
            dgvCC.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(71, 69, 94);
            dgvCC.ThemeStyle.RowsStyle.Height = 25;
            dgvCC.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dgvCC.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(71, 69, 94);
            // 
            // panelFooter
            // 
            panelFooter.BackColor = Color.FromArgb(35, 35, 35);
            panelFooter.Controls.Add(btnRegistrarPago);
            panelFooter.Controls.Add(txtImportePago);
            panelFooter.Controls.Add(label3);
            panelFooter.Dock = DockStyle.Bottom;
            panelFooter.Location = new Point(0, 340);
            panelFooter.Name = "panelFooter";
            panelFooter.Size = new Size(1496, 104);
            panelFooter.TabIndex = 29;
            // 
            // btnRegistrarPago
            // 
            btnRegistrarPago.BorderRadius = 5;
            btnRegistrarPago.CustomizableEdges = customizableEdges1;
            btnRegistrarPago.FillColor = Color.FromArgb(46, 139, 87);
            btnRegistrarPago.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRegistrarPago.ForeColor = Color.White;
            btnRegistrarPago.Location = new Point(217, 43);
            btnRegistrarPago.Name = "btnRegistrarPago";
            btnRegistrarPago.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnRegistrarPago.Size = new Size(188, 40);
            btnRegistrarPago.TabIndex = 9;
            btnRegistrarPago.Text = "ACEPTAR";
            btnRegistrarPago.Click += btnRegistrarPago_Click;
            // 
            // txtImportePago
            // 
            txtImportePago.BorderRadius = 5;
            txtImportePago.CustomizableEdges = customizableEdges3;
            txtImportePago.DefaultText = "";
            txtImportePago.FillColor = Color.FromArgb(45, 45, 45);
            txtImportePago.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            txtImportePago.ForeColor = Color.FromArgb(70, 180, 100);
            txtImportePago.Location = new Point(7, 53);
            txtImportePago.Name = "txtImportePago";
            txtImportePago.PasswordChar = '\0';
            txtImportePago.PlaceholderText = "";
            txtImportePago.SelectedText = "";
            txtImportePago.ShadowDecoration.CustomizableEdges = customizableEdges4;
            txtImportePago.Size = new Size(180, 30);
            txtImportePago.TabIndex = 6;
            txtImportePago.TextAlign = HorizontalAlignment.Right;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.White;
            label3.Location = new Point(7, 35);
            label3.Name = "label3";
            label3.Size = new Size(99, 15);
            label3.TabIndex = 5;
            label3.Text = "IMPORTE RECIBO";
            // 
            // md_SeleccionComprasPendientes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1496, 444);
            Controls.Add(dgvCC);
            Controls.Add(panelFooter);
            Name = "md_SeleccionComprasPendientes";
            Text = "md_SeleccionComprasPendientes";
            Load += md_SeleccionComprasPendientes_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCC).EndInit();
            panelFooter.ResumeLayout(false);
            panelFooter.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2DataGridView dgvCC;
        private Panel panelFooter;
        private Guna.UI2.WinForms.Guna2Button btnRegistrarPago;
        private Guna.UI2.WinForms.Guna2TextBox txtImportePago;
        private Label label3;
    }
}