//namespace GUI.NET8.EditorPDF
//{
//    partial class EditorForm
//    {
//        private System.ComponentModel.IContainer components = null;

//        private Panel panelToolbar;
//        private Button btnNuevo;
//        private Button btnAbrir;
//        private Button btnGuardar;

//        private Button btnTexto;
//        private Button btnImagen;
//        private Button btnLinea;
//        private Button btnRect;
//        private Button btnTabla;

//        private Button btnZoomIn;
//        private Button btnZoomOut;
//        private Button btnZoomReset;

//        private Panel panelCanvasContainer;

//        protected override void Dispose(bool disposing)
//        {
//            if (disposing && (components != null))
//                components.Dispose();
//            base.Dispose(disposing);
//        }

//        private void InitializeComponent()
//        {
//            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
//            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
//            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
//            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
//            panelToolbar = new Panel();
//            guna2HtmlLabel2 = new Guna.UI2.WinForms.Guna2HtmlLabel();
//            cmbTamañoPapel = new Guna.UI2.WinForms.Guna2ComboBox();
//            btnQR = new Button();
//            guna2HtmlLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
//            cmbTipo = new Guna.UI2.WinForms.Guna2ComboBox();
//            btnNuevo = new Button();
//            btnAbrir = new Button();
//            btnGuardar = new Button();
//            btnTexto = new Button();
//            btnImagen = new Button();
//            btnLinea = new Button();
//            btnRect = new Button();
//            btnTabla = new Button();
//            btnZoomIn = new Button();
//            btnZoomOut = new Button();
//            btnZoomReset = new Button();
//            panelCanvasContainer = new Panel();
//            panelToolbar.SuspendLayout();
//            SuspendLayout();
//            // 
//            // panelToolbar
//            // 
//            panelToolbar.BackColor = Color.FromArgb(230, 230, 230);
//            panelToolbar.Controls.Add(guna2HtmlLabel2);
//            panelToolbar.Controls.Add(cmbTamañoPapel);
//            panelToolbar.Controls.Add(btnQR);
//            panelToolbar.Controls.Add(guna2HtmlLabel1);
//            panelToolbar.Controls.Add(cmbTipo);
//            panelToolbar.Controls.Add(btnNuevo);
//            panelToolbar.Controls.Add(btnAbrir);
//            panelToolbar.Controls.Add(btnGuardar);
//            panelToolbar.Controls.Add(btnTexto);
//            panelToolbar.Controls.Add(btnImagen);
//            panelToolbar.Controls.Add(btnLinea);
//            panelToolbar.Controls.Add(btnRect);
//            panelToolbar.Controls.Add(btnTabla);
//            panelToolbar.Controls.Add(btnZoomIn);
//            panelToolbar.Controls.Add(btnZoomOut);
//            panelToolbar.Controls.Add(btnZoomReset);
//            panelToolbar.Dock = DockStyle.Top;
//            panelToolbar.Location = new Point(0, 0);
//            panelToolbar.Name = "panelToolbar";
//            panelToolbar.Padding = new Padding(5);
//            panelToolbar.Size = new Size(1417, 64);
//            panelToolbar.TabIndex = 1;
//            // 
//            // guna2HtmlLabel2
//            // 
//            guna2HtmlLabel2.BackColor = Color.Transparent;
//            guna2HtmlLabel2.Location = new Point(495, 3);
//            guna2HtmlLabel2.Name = "guna2HtmlLabel2";
//            guna2HtmlLabel2.Size = new Size(79, 17);
//            guna2HtmlLabel2.TabIndex = 15;
//            guna2HtmlLabel2.Text = "Tamaño papel";
//            // 
//            // cmbTamañoPapel
//            // 
//            cmbTamañoPapel.BackColor = Color.Transparent;
//            cmbTamañoPapel.CustomizableEdges = customizableEdges1;
//            cmbTamañoPapel.DrawMode = DrawMode.OwnerDrawFixed;
//            cmbTamañoPapel.DropDownStyle = ComboBoxStyle.DropDownList;
//            cmbTamañoPapel.FocusedColor = Color.FromArgb(94, 148, 255);
//            cmbTamañoPapel.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
//            cmbTamañoPapel.Font = new Font("Segoe UI", 10F);
//            cmbTamañoPapel.ForeColor = Color.FromArgb(68, 88, 112);
//            cmbTamañoPapel.ItemHeight = 30;
//            cmbTamañoPapel.Items.AddRange(new object[] { "A4", "Ticket 80mm", "Ticket 58mm" });
//            cmbTamañoPapel.Location = new Point(495, 21);
//            cmbTamañoPapel.Name = "cmbTamañoPapel";
//            cmbTamañoPapel.ShadowDecoration.CustomizableEdges = customizableEdges2;
//            cmbTamañoPapel.Size = new Size(202, 36);
//            cmbTamañoPapel.TabIndex = 14;
//            cmbTamañoPapel.SelectedIndexChanged += cmbTamañoPapel_SelectedIndexChanged;
//            // 
//            // btnQR
//            // 
//            btnQR.Location = new Point(1149, 18);
//            btnQR.Name = "btnQR";
//            btnQR.Size = new Size(80, 40);
//            btnQR.TabIndex = 13;
//            btnQR.Text = "QR";
//            btnQR.Click += btnQR_Click;
//            // 
//            // guna2HtmlLabel1
//            // 
//            guna2HtmlLabel1.BackColor = Color.Transparent;
//            guna2HtmlLabel1.Location = new Point(283, 4);
//            guna2HtmlLabel1.Name = "guna2HtmlLabel1";
//            guna2HtmlLabel1.Size = new Size(104, 17);
//            guna2HtmlLabel1.TabIndex = 12;
//            guna2HtmlLabel1.Text = "Tipo Comprobante";
//            // 
//            // cmbTipo
//            // 
//            cmbTipo.BackColor = Color.Transparent;
//            cmbTipo.CustomizableEdges = customizableEdges3;
//            cmbTipo.DrawMode = DrawMode.OwnerDrawFixed;
//            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
//            cmbTipo.FocusedColor = Color.FromArgb(94, 148, 255);
//            cmbTipo.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
//            cmbTipo.Font = new Font("Segoe UI", 10F);
//            cmbTipo.ForeColor = Color.FromArgb(68, 88, 112);
//            cmbTipo.ItemHeight = 30;
//            cmbTipo.Location = new Point(283, 22);
//            cmbTipo.Name = "cmbTipo";
//            cmbTipo.ShadowDecoration.CustomizableEdges = customizableEdges4;
//            cmbTipo.Size = new Size(202, 36);
//            cmbTipo.TabIndex = 11;
//            // 
//            // btnNuevo
//            // 
//            btnNuevo.Location = new Point(10, 17);
//            btnNuevo.Name = "btnNuevo";
//            btnNuevo.Size = new Size(80, 40);
//            btnNuevo.TabIndex = 0;
//            btnNuevo.Text = "Nuevo";
//            btnNuevo.Click += BtnNuevo_Click;
//            // 
//            // btnAbrir
//            // 
//            btnAbrir.Location = new Point(100, 17);
//            btnAbrir.Name = "btnAbrir";
//            btnAbrir.Size = new Size(80, 40);
//            btnAbrir.TabIndex = 1;
//            btnAbrir.Text = "Abrir";
//            btnAbrir.Click += BtnAbrir_Click;
//            // 
//            // btnGuardar
//            // 
//            btnGuardar.Location = new Point(190, 17);
//            btnGuardar.Name = "btnGuardar";
//            btnGuardar.Size = new Size(80, 40);
//            btnGuardar.TabIndex = 2;
//            btnGuardar.Text = "Guardar";
//            btnGuardar.Click += BtnGuardar_Click;
//            // 
//            // btnTexto
//            // 
//            btnTexto.Location = new Point(703, 18);
//            btnTexto.Name = "btnTexto";
//            btnTexto.Size = new Size(80, 40);
//            btnTexto.TabIndex = 3;
//            btnTexto.Text = "Texto";
//            btnTexto.Click += BtnTexto_Click;
//            // 
//            // btnImagen
//            // 
//            btnImagen.Location = new Point(793, 18);
//            btnImagen.Name = "btnImagen";
//            btnImagen.Size = new Size(80, 40);
//            btnImagen.TabIndex = 4;
//            btnImagen.Text = "Imagen";
//            btnImagen.Click += BtnImagen_Click;
//            // 
//            // btnLinea
//            // 
//            btnLinea.Location = new Point(883, 18);
//            btnLinea.Name = "btnLinea";
//            btnLinea.Size = new Size(80, 40);
//            btnLinea.TabIndex = 5;
//            btnLinea.Text = "Línea";
//            btnLinea.Click += BtnLinea_Click;
//            // 
//            // btnRect
//            // 
//            btnRect.Location = new Point(973, 18);
//            btnRect.Name = "btnRect";
//            btnRect.Size = new Size(80, 40);
//            btnRect.TabIndex = 6;
//            btnRect.Text = "Rect";
//            btnRect.Click += BtnRect_Click;
//            // 
//            // btnTabla
//            // 
//            btnTabla.Location = new Point(1063, 18);
//            btnTabla.Name = "btnTabla";
//            btnTabla.Size = new Size(80, 40);
//            btnTabla.TabIndex = 7;
//            btnTabla.Text = "Tabla";
//            btnTabla.Click += BtnTabla_Click;
//            // 
//            // btnZoomIn
//            // 
//            btnZoomIn.Location = new Point(1253, 17);
//            btnZoomIn.Name = "btnZoomIn";
//            btnZoomIn.Size = new Size(40, 40);
//            btnZoomIn.TabIndex = 8;
//            btnZoomIn.Text = "+";
//            btnZoomIn.Click += BtnZoomIn_Click;
//            // 
//            // btnZoomOut
//            // 
//            btnZoomOut.Location = new Point(1299, 17);
//            btnZoomOut.Name = "btnZoomOut";
//            btnZoomOut.Size = new Size(40, 40);
//            btnZoomOut.TabIndex = 9;
//            btnZoomOut.Text = "-";
//            btnZoomOut.Click += BtnZoomOut_Click;
//            // 
//            // btnZoomReset
//            // 
//            btnZoomReset.Location = new Point(1345, 16);
//            btnZoomReset.Name = "btnZoomReset";
//            btnZoomReset.Size = new Size(60, 40);
//            btnZoomReset.TabIndex = 10;
//            btnZoomReset.Text = "100%";
//            btnZoomReset.Click += BtnZoomReset_Click;
//            // 
//            // panelCanvasContainer
//            // 
//            panelCanvasContainer.AutoScroll = true;
//            panelCanvasContainer.BackColor = Color.DarkGray;
//            panelCanvasContainer.Dock = DockStyle.Fill;
//            panelCanvasContainer.Location = new Point(0, 64);
//            panelCanvasContainer.Name = "panelCanvasContainer";
//            panelCanvasContainer.Size = new Size(1417, 704);
//            panelCanvasContainer.TabIndex = 0;
//            // 
//            // EditorForm
//            // 
//            BackColor = Color.FromArgb(245, 245, 245);
//            ClientSize = new Size(1417, 768);
//            Controls.Add(panelCanvasContainer);
//            Controls.Add(panelToolbar);
//            Name = "EditorForm";
//            Text = "Editor de Plantillas PDF";
//            WindowState = FormWindowState.Maximized;
//            Load += EditorForm_Load;
//            KeyDown += EditorForm_KeyDown;
//            panelToolbar.ResumeLayout(false);
//            panelToolbar.PerformLayout();
//            ResumeLayout(false);
//        }

//        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel1;
//        private Guna.UI2.WinForms.Guna2ComboBox cmbTipo;
//        private Button btnQR;
//        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel2;
//        private Guna.UI2.WinForms.Guna2ComboBox cmbTamañoPapel;
//    }
//}
