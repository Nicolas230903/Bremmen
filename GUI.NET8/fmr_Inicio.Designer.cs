namespace Markbal
{
    partial class fmr_Inicio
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
            panel3 = new Panel();
            guna2HtmlLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblBusqueda = new Label();
            txtNroComp = new TextBox();
            dtgvProductos = new DataGridView();
            btnEnviar = new Guna.UI2.WinForms.Guna2Button();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtgvProductos).BeginInit();
            SuspendLayout();
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.Controls.Add(guna2HtmlLabel1);
            panel3.Controls.Add(lblBusqueda);
            panel3.Controls.Add(txtNroComp);
            panel3.Dock = DockStyle.Top;
            panel3.Location = new Point(0, 0);
            panel3.Margin = new Padding(5, 6, 5, 6);
            panel3.Name = "panel3";
            panel3.Size = new Size(1924, 58);
            panel3.TabIndex = 3;
            // 
            // guna2HtmlLabel1
            // 
            guna2HtmlLabel1.BackColor = Color.Transparent;
            guna2HtmlLabel1.Location = new Point(33, 25);
            guna2HtmlLabel1.Margin = new Padding(4, 3, 4, 3);
            guna2HtmlLabel1.Name = "guna2HtmlLabel1";
            guna2HtmlLabel1.Size = new Size(72, 17);
            guna2HtmlLabel1.TabIndex = 5;
            guna2HtmlLabel1.Text = "PRODUCTOS";
            // 
            // lblBusqueda
            // 
            lblBusqueda.AutoSize = true;
            lblBusqueda.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBusqueda.ForeColor = Color.FromArgb(108, 117, 125);
            lblBusqueda.Location = new Point(413, 12);
            lblBusqueda.Margin = new Padding(4, 0, 4, 0);
            lblBusqueda.Name = "lblBusqueda";
            lblBusqueda.Size = new Size(119, 28);
            lblBusqueda.TabIndex = 3;
            lblBusqueda.Text = "Buscar por:";
            // 
            // txtNroComp
            // 
            txtNroComp.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNroComp.Location = new Point(579, 12);
            txtNroComp.Margin = new Padding(4, 3, 4, 3);
            txtNroComp.Name = "txtNroComp";
            txtNroComp.Size = new Size(461, 27);
            txtNroComp.TabIndex = 4;
            txtNroComp.TextChanged += txtNroComp_TextChanged;
            // 
            // dtgvProductos
            // 
            dtgvProductos.AllowUserToAddRows = false;
            dtgvProductos.AllowUserToDeleteRows = false;
            dtgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dtgvProductos.BackgroundColor = Color.White;
            dtgvProductos.BorderStyle = BorderStyle.None;
            dtgvProductos.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(74, 144, 226);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(54, 124, 206);
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dtgvProductos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dtgvProductos.ColumnHeadersHeight = 45;
            dtgvProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(52, 58, 64);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(230, 240, 255);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(52, 58, 64);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dtgvProductos.DefaultCellStyle = dataGridViewCellStyle2;
            dtgvProductos.EnableHeadersVisualStyles = false;
            dtgvProductos.GridColor = Color.FromArgb(222, 226, 230);
            dtgvProductos.Location = new Point(0, 58);
            dtgvProductos.Margin = new Padding(4, 3, 4, 3);
            dtgvProductos.MultiSelect = false;
            dtgvProductos.Name = "dtgvProductos";
            dtgvProductos.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(52, 58, 64);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(230, 240, 255);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(52, 58, 64);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dtgvProductos.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dtgvProductos.RowHeadersVisible = false;
            dtgvProductos.RowTemplate.Height = 35;
            dtgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgvProductos.Size = new Size(2002, 642);
            dtgvProductos.TabIndex = 4;
            // 
            // btnEnviar
            // 
            btnEnviar.CustomizableEdges = customizableEdges1;
            btnEnviar.DisabledState.BorderColor = Color.DarkGray;
            btnEnviar.DisabledState.CustomBorderColor = Color.DarkGray;
            btnEnviar.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnEnviar.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnEnviar.Font = new Font("Segoe UI", 9F);
            btnEnviar.ForeColor = Color.White;
            btnEnviar.Location = new Point(281, 735);
            btnEnviar.Margin = new Padding(4, 3, 4, 3);
            btnEnviar.Name = "btnEnviar";
            btnEnviar.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnEnviar.Size = new Size(288, 54);
            btnEnviar.TabIndex = 9;
            btnEnviar.Text = "Enviar";
            // 
            // fmr_Inicio
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1924, 818);
            Controls.Add(btnEnviar);
            Controls.Add(dtgvProductos);
            Controls.Add(panel3);
            Margin = new Padding(4, 3, 4, 3);
            Name = "fmr_Inicio";
            Text = "fmr_Inicio";
            Load += fmr_Inicio_Load;
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dtgvProductos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label lblBusqueda;
        private System.Windows.Forms.TextBox txtNroComp;
        private System.Windows.Forms.DataGridView dtgvProductos;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel1;
        private Guna.UI2.WinForms.Guna2Button btnEnviar;
    }
}