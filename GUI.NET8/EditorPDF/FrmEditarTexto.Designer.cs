namespace GUI.NET8.EditorPDF
{
    partial class FrmEditarTexto
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtContenido;
        private Button btnOk;
        private Button btnCancelar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtContenido = new TextBox();
            btnOk = new Button();
            btnCancelar = new Button();
            SuspendLayout();
            // 
            // txtContenido
            // 
            txtContenido.Font = new Font("Segoe UI", 10F);
            txtContenido.Location = new Point(10, 10);
            txtContenido.Multiline = true;
            txtContenido.Name = "txtContenido";
            txtContenido.ScrollBars = ScrollBars.Vertical;
            txtContenido.Size = new Size(360, 250);
            txtContenido.TabIndex = 0;
            // 
            // btnOk
            // 
            btnOk.Location = new Point(200, 270);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(80, 30);
            btnOk.TabIndex = 1;
            btnOk.Text = "Aceptar";
            btnOk.Click += btnOk_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(290, 270);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(80, 30);
            btnCancelar.TabIndex = 2;
            btnCancelar.Text = "Cancelar";
            btnCancelar.Click += btnCancelar_Click;
            // 
            // FrmEditarTexto
            // 
            ClientSize = new Size(486, 375);
            Controls.Add(txtContenido);
            Controls.Add(btnOk);
            Controls.Add(btnCancelar);
            Name = "FrmEditarTexto";
            Text = "Editar texto";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
