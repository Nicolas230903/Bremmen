namespace VACC.Modales
{
    partial class FrmCargando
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
            lblMetodo = new Guna.UI2.WinForms.Guna2HtmlLabel();
            SuspendLayout();
            // 
            // lblMetodo
            // 
            lblMetodo.AutoSize = false;
            lblMetodo.BackColor = Color.Transparent;
            lblMetodo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblMetodo.Location = new Point(13, 12);
            lblMetodo.Margin = new Padding(4, 3, 4, 3);
            lblMetodo.Name = "lblMetodo";
            lblMetodo.Size = new Size(279, 56);
            lblMetodo.TabIndex = 1;
            lblMetodo.Text = "Aguarde, se están cargando los precios.\r\nNo apague el sistema.\r\n";
            lblMetodo.Click += lblMetodo_Click;
            // 
            // FrmCargando
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(297, 72);
            Controls.Add(lblMetodo);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmCargando";
            Text = "FrmCargando";
            ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2HtmlLabel lblMetodo;
    }
}