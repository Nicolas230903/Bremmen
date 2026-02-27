namespace GUI.NET8.EditorPDF
{
    partial class FrmEditarTabla
    {
        private System.ComponentModel.IContainer components = null;

        private DataGridView dgv;
        private Button btnAgregar;
        private Button btnEliminar;
        private Button btnAceptar;
        private Button btnCancelar;
        private Button btnAgregarEstandar;

        // COLUMNAS DEL DATAGRIDVIEW
        private DataGridViewTextBoxColumn colKey;
        private DataGridViewTextBoxColumn colTitle;
        private DataGridViewCheckBoxColumn colVisible;
        private DataGridViewTextBoxColumn colOrder;
        private DataGridViewTextBoxColumn colWidth;
        private DataGridViewComboBoxColumn colAlign;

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
            dgv = new DataGridView();
            colKey = new DataGridViewTextBoxColumn();
            colTitle = new DataGridViewTextBoxColumn();
            colVisible = new DataGridViewCheckBoxColumn();
            colOrder = new DataGridViewTextBoxColumn();
            colWidth = new DataGridViewTextBoxColumn();
            colAlign = new DataGridViewComboBoxColumn();
            btnAgregar = new Button();
            btnEliminar = new Button();
            btnAceptar = new Button();
            btnCancelar = new Button();
            btnAgregarEstandar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
            SuspendLayout();
            // 
            // dgv
            // 
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.Columns.AddRange(new DataGridViewColumn[] { colKey, colTitle, colVisible, colOrder, colWidth, colAlign });
            dgv.Location = new Point(20, 20);
            dgv.Name = "dgv";
            dgv.RowHeadersVisible = false;
            dgv.Size = new Size(880, 250);
            dgv.TabIndex = 0;
            // 
            // colKey
            // 
            colKey.HeaderText = "Campo";
            colKey.Name = "colKey";
            colKey.Width = 150;
            // 
            // colTitle
            // 
            colTitle.HeaderText = "Título";
            colTitle.Name = "colTitle";
            colTitle.Width = 200;
            // 
            // colVisible
            // 
            colVisible.HeaderText = "Visible";
            colVisible.Name = "colVisible";
            colVisible.Width = 60;
            // 
            // colOrder
            // 
            colOrder.HeaderText = "Orden";
            colOrder.Name = "colOrder";
            colOrder.Width = 60;
            // 
            // colWidth
            // 
            colWidth.HeaderText = "Ancho";
            colWidth.Name = "colWidth";
            colWidth.Width = 80;
            // 
            // colAlign
            // 
            colAlign.HeaderText = "Alineación";
            colAlign.Items.AddRange(new object[] { "Left", "Center", "Right" });
            colAlign.Name = "colAlign";
            colAlign.Width = 90;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(20, 290);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(130, 25);
            btnAgregar.TabIndex = 1;
            btnAgregar.Text = "Agregar columna";
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(386, 290);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(130, 25);
            btnEliminar.TabIndex = 2;
            btnEliminar.Text = "Eliminar columna";
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(304, 340);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(120, 25);
            btnAceptar.TabIndex = 4;
            btnAceptar.Text = "Aceptar";
            btnAceptar.Click += btnAceptar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(578, 340);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(120, 25);
            btnCancelar.TabIndex = 5;
            btnCancelar.Text = "Cancelar";
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnAgregarEstandar
            // 
            btnAgregarEstandar.Location = new Point(726, 290);
            btnAgregarEstandar.Name = "btnAgregarEstandar";
            btnAgregarEstandar.Size = new Size(150, 25);
            btnAgregarEstandar.TabIndex = 3;
            btnAgregarEstandar.Text = "Agregar estándar";
            btnAgregarEstandar.Click += btnAgregarEstandar_Click;
            // 
            // FrmEditarTabla
            // 
            ClientSize = new Size(930, 400);
            Controls.Add(dgv);
            Controls.Add(btnAgregar);
            Controls.Add(btnEliminar);
            Controls.Add(btnAgregarEstandar);
            Controls.Add(btnAceptar);
            Controls.Add(btnCancelar);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FrmEditarTabla";
            Text = "Editar Tabla";
            ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
            ResumeLayout(false);
        }
    }
}
