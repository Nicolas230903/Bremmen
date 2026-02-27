namespace GUI.NET8.EditorPDF
{
    partial class FrmPropiedadesPDF
    {
        private System.ComponentModel.IContainer components = null;

        private TextBox txtX;
        private TextBox txtY;
        private TextBox txtWidth;
        private TextBox txtHeight;

        private Label lblX;
        private Label lblY;
        private Label lblWidth;
        private Label lblHeight;

        private TextBox txtTexto;
        private Label lblTexto;

        private NumericUpDown numFont;
        private Label lblFont;

        private Button btnColor;
        private Label lblColor;

        private NumericUpDown numThickness;
        private Label lblThickness;

        private Button btnAceptar;
        private Button btnCancelar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtX = new TextBox();
            txtY = new TextBox();
            txtWidth = new TextBox();
            txtHeight = new TextBox();
            lblX = new Label();
            lblY = new Label();
            lblWidth = new Label();
            lblHeight = new Label();
            txtTexto = new TextBox();
            lblTexto = new Label();
            numFont = new NumericUpDown();
            lblFont = new Label();
            btnColor = new Button();
            lblColor = new Label();
            numThickness = new NumericUpDown();
            lblThickness = new Label();
            btnAceptar = new Button();
            btnCancelar = new Button();
            ((System.ComponentModel.ISupportInitialize)numFont).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numThickness).BeginInit();
            SuspendLayout();
            // 
            // txtX
            // 
            txtX.Location = new Point(120, 20);
            txtX.Name = "txtX";
            txtX.Size = new Size(80, 23);
            txtX.TabIndex = 1;
            // 
            // txtY
            // 
            txtY.Location = new Point(120, 60);
            txtY.Name = "txtY";
            txtY.Size = new Size(80, 23);
            txtY.TabIndex = 3;
            // 
            // txtWidth
            // 
            txtWidth.Location = new Point(120, 100);
            txtWidth.Name = "txtWidth";
            txtWidth.Size = new Size(80, 23);
            txtWidth.TabIndex = 5;
            // 
            // txtHeight
            // 
            txtHeight.Location = new Point(120, 140);
            txtHeight.Name = "txtHeight";
            txtHeight.Size = new Size(80, 23);
            txtHeight.TabIndex = 7;
            // 
            // lblX
            // 
            lblX.Location = new Point(20, 20);
            lblX.Name = "lblX";
            lblX.Size = new Size(100, 23);
            lblX.TabIndex = 0;
            lblX.Text = "Posición X:";
            // 
            // lblY
            // 
            lblY.Location = new Point(20, 60);
            lblY.Name = "lblY";
            lblY.Size = new Size(100, 23);
            lblY.TabIndex = 2;
            lblY.Text = "Posición Y:";
            // 
            // lblWidth
            // 
            lblWidth.Location = new Point(20, 100);
            lblWidth.Name = "lblWidth";
            lblWidth.Size = new Size(100, 23);
            lblWidth.TabIndex = 4;
            lblWidth.Text = "Ancho:";
            // 
            // lblHeight
            // 
            lblHeight.Location = new Point(20, 140);
            lblHeight.Name = "lblHeight";
            lblHeight.Size = new Size(100, 23);
            lblHeight.TabIndex = 6;
            lblHeight.Text = "Alto:";
            // 
            // txtTexto
            // 
            txtTexto.Location = new Point(20, 220);
            txtTexto.Multiline = true;
            txtTexto.Name = "txtTexto";
            txtTexto.Size = new Size(300, 80);
            txtTexto.TabIndex = 9;
            // 
            // lblTexto
            // 
            lblTexto.Location = new Point(20, 190);
            lblTexto.Name = "lblTexto";
            lblTexto.Size = new Size(100, 23);
            lblTexto.TabIndex = 8;
            lblTexto.Text = "Texto:";
            // 
            // numFont
            // 
            numFont.Location = new Point(150, 320);
            numFont.Maximum = new decimal(new int[] { 60, 0, 0, 0 });
            numFont.Minimum = new decimal(new int[] { 6, 0, 0, 0 });
            numFont.Name = "numFont";
            numFont.Size = new Size(120, 23);
            numFont.TabIndex = 11;
            numFont.Value = new decimal(new int[] { 12, 0, 0, 0 });
            // 
            // lblFont
            // 
            lblFont.Location = new Point(20, 320);
            lblFont.Name = "lblFont";
            lblFont.Size = new Size(100, 23);
            lblFont.TabIndex = 10;
            lblFont.Text = "Tamaño fuente:";
            // 
            // btnColor
            // 
            btnColor.Location = new Point(150, 360);
            btnColor.Name = "btnColor";
            btnColor.Size = new Size(60, 25);
            btnColor.TabIndex = 13;
            btnColor.Text = "...";
            btnColor.Click += btnColor_Click;
            // 
            // lblColor
            // 
            lblColor.Location = new Point(20, 360);
            lblColor.Name = "lblColor";
            lblColor.Size = new Size(100, 23);
            lblColor.TabIndex = 12;
            lblColor.Text = "Color:";
            // 
            // numThickness
            // 
            numThickness.Location = new Point(150, 400);
            numThickness.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numThickness.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numThickness.Name = "numThickness";
            numThickness.Size = new Size(120, 23);
            numThickness.TabIndex = 15;
            numThickness.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblThickness
            // 
            lblThickness.Location = new Point(20, 400);
            lblThickness.Name = "lblThickness";
            lblThickness.Size = new Size(100, 23);
            lblThickness.TabIndex = 14;
            lblThickness.Text = "Grosor línea:";
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(40, 450);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(100, 23);
            btnAceptar.TabIndex = 16;
            btnAceptar.Text = "Aceptar";
            btnAceptar.Click += btnAceptar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(160, 450);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(100, 23);
            btnCancelar.TabIndex = 17;
            btnCancelar.Text = "Cancelar";
            btnCancelar.Click += btnCancelar_Click;
            // 
            // FrmPropiedadesPDF
            // 
            ClientSize = new Size(360, 520);
            Controls.Add(lblX);
            Controls.Add(txtX);
            Controls.Add(lblY);
            Controls.Add(txtY);
            Controls.Add(lblWidth);
            Controls.Add(txtWidth);
            Controls.Add(lblHeight);
            Controls.Add(txtHeight);
            Controls.Add(lblTexto);
            Controls.Add(txtTexto);
            Controls.Add(lblFont);
            Controls.Add(numFont);
            Controls.Add(lblColor);
            Controls.Add(btnColor);
            Controls.Add(lblThickness);
            Controls.Add(numThickness);
            Controls.Add(btnAceptar);
            Controls.Add(btnCancelar);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FrmPropiedadesPDF";
            Text = "Propiedades del bloque";
            ((System.ComponentModel.ISupportInitialize)numFont).EndInit();
            ((System.ComponentModel.ISupportInitialize)numThickness).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
