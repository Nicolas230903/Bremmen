namespace GUI.NET8.Modales
{
    partial class md_ImportarPedido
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
            guna2HtmlLabel2 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            btnCrearPresupuesto = new FontAwesome.Sharp.IconButton();
            SuspendLayout();
            // 
            // guna2HtmlLabel2
            // 
            guna2HtmlLabel2.BackColor = Color.Transparent;
            guna2HtmlLabel2.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            guna2HtmlLabel2.Location = new Point(13, 11);
            guna2HtmlLabel2.Margin = new Padding(4, 3, 4, 3);
            guna2HtmlLabel2.Name = "guna2HtmlLabel2";
            guna2HtmlLabel2.Size = new Size(157, 30);
            guna2HtmlLabel2.TabIndex = 24;
            guna2HtmlLabel2.Text = "Importar Pedido";
            // 
            // btnCrearPresupuesto
            // 
            btnCrearPresupuesto.BackColor = Color.FromArgb(74, 144, 226);
            btnCrearPresupuesto.FlatStyle = FlatStyle.Flat;
            btnCrearPresupuesto.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCrearPresupuesto.ForeColor = Color.White;
            btnCrearPresupuesto.IconChar = FontAwesome.Sharp.IconChar.FileInvoice;
            btnCrearPresupuesto.IconColor = Color.White;
            btnCrearPresupuesto.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnCrearPresupuesto.IconSize = 30;
            btnCrearPresupuesto.Location = new Point(13, 47);
            btnCrearPresupuesto.Margin = new Padding(4, 3, 4, 3);
            btnCrearPresupuesto.Name = "btnCrearPresupuesto";
            btnCrearPresupuesto.Size = new Size(250, 46);
            btnCrearPresupuesto.TabIndex = 23;
            btnCrearPresupuesto.Text = "IMPORTAR";
            btnCrearPresupuesto.TextAlign = ContentAlignment.MiddleRight;
            btnCrearPresupuesto.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnCrearPresupuesto.UseVisualStyleBackColor = false;
            btnCrearPresupuesto.Click += btnCrearPresupuesto_Click;
            // 
            // md_ImportarPedido
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(287, 109);
            Controls.Add(guna2HtmlLabel2);
            Controls.Add(btnCrearPresupuesto);
            Name = "md_ImportarPedido";
            Text = "md_ImportarPedido";
            Load += md_ImportarPedido_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel2;
        private FontAwesome.Sharp.IconButton btnCrearPresupuesto;
    }
}