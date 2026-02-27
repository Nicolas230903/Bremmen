namespace VACC.Modales
{
    partial class md_ExportarExcel
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblRubros;
        private System.Windows.Forms.Label lblProveedores;
        private System.Windows.Forms.CheckedListBox checkedListBoxRubros;
        private System.Windows.Forms.CheckedListBox checkedListBoxProveedores;
        private System.Windows.Forms.Button btnExportar;
        private System.Windows.Forms.Button btnCancelar;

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
            lblRubros = new Label();
            lblProveedores = new Label();
            checkedListBoxRubros = new CheckedListBox();
            checkedListBoxProveedores = new CheckedListBox();
            btnExportar = new Button();
            btnCancelar = new Button();
            SuspendLayout();
            // 
            // lblRubros
            // 
            lblRubros.AutoSize = true;
            lblRubros.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRubros.Location = new Point(20, 15);
            lblRubros.Name = "lblRubros";
            lblRubros.Size = new Size(46, 15);
            lblRubros.TabIndex = 0;
            lblRubros.Text = "Rubros";
            // 
            // lblProveedores
            // 
            lblProveedores.AutoSize = true;
            lblProveedores.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblProveedores.Location = new Point(260, 15);
            lblProveedores.Name = "lblProveedores";
            lblProveedores.Size = new Size(78, 15);
            lblProveedores.TabIndex = 1;
            lblProveedores.Text = "Proveedores";
            // 
            // checkedListBoxRubros
            // 
            checkedListBoxRubros.CheckOnClick = true;
            checkedListBoxRubros.FormattingEnabled = true;
            checkedListBoxRubros.Location = new Point(20, 35);
            checkedListBoxRubros.Name = "checkedListBoxRubros";
            checkedListBoxRubros.Size = new Size(220, 184);
            checkedListBoxRubros.TabIndex = 2;
            // 
            // checkedListBoxProveedores
            // 
            checkedListBoxProveedores.CheckOnClick = true;
            checkedListBoxProveedores.FormattingEnabled = true;
            checkedListBoxProveedores.Location = new Point(260, 35);
            checkedListBoxProveedores.Name = "checkedListBoxProveedores";
            checkedListBoxProveedores.Size = new Size(220, 184);
            checkedListBoxProveedores.TabIndex = 3;
            // 
            // btnExportar
            // 
            btnExportar.Location = new Point(260, 235);
            btnExportar.Name = "btnExportar";
            btnExportar.Size = new Size(100, 30);
            btnExportar.TabIndex = 4;
            btnExportar.Text = "Exportar";
            btnExportar.UseVisualStyleBackColor = true;
            btnExportar.Click += btnExportar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(380, 235);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(100, 30);
            btnCancelar.TabIndex = 5;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // md_ExportarExcel
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(510, 285);
            Controls.Add(btnCancelar);
            Controls.Add(btnExportar);
            Controls.Add(checkedListBoxProveedores);
            Controls.Add(checkedListBoxRubros);
            Controls.Add(lblProveedores);
            Controls.Add(lblRubros);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "md_ExportarExcel";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Exportar lista de precios";
            Load += md_ExportarExcel_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
