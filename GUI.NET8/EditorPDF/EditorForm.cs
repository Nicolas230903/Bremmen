////using System;
////using System.Windows.Forms;
////using BE.NET8.PlantillasPDF;
////using BE.PlantillasPDF;
////using BLL.PlantillaPDF;
////using GUI.NET8.EditorPDF;
////using QuestPDF.Helpers;

////namespace GUI.NET8.EditorPDF
////{
////    public partial class EditorForm : Form
////    {
////        public PdfCanvas canvas;
////        public TemplateModel plantillaActual = new TemplateModel();

////        public string TipoDocumento => cmbTipo.Text;
////        public EditorForm()
////        {
////            InitializeComponent();
////            InitCanvas();
////            this.KeyPreview = true;
////            this.KeyDown += EditorForm_KeyDown;
////        }

////        private void InitCanvas()
////        {
////            canvas = new PdfCanvas();
////            canvas.Left = 20;
////            canvas.Top = 20;

////            canvas.EditorFormRef = this;
////            panelCanvasContainer.Controls.Add(canvas);
////            canvas.SetZoom(1.0f);
////        }

////        // ===================================================
////        // ARCHIVO
////        // ===================================================
////        private void BtnNuevo_Click(object sender, EventArgs e)
////        {
////            plantillaActual = new TemplateModel();
////            canvas.Controls.Clear();
////        }

////        private void BtnAbrir_Click(object sender, EventArgs e)
////        {
////            using var dlg = new OpenFileDialog();
////            dlg.Filter = "Plantillas JSON|*.json";

////            if (dlg.ShowDialog() == DialogResult.OK)
////            {
////                // 1) Cargar plantilla desde JSON
////                var loaded = TemplateManager.LoadTemplate(dlg.FileName);

////                // 2) Limpiar completamente el canvas
////                canvas.Controls.Clear();

////                // 3) Reemplazar la plantilla actual por la nueva
////                plantillaActual = loaded;

////                // 4) Agregar overlays basados en la plantilla recién cargada
////                foreach (var block in plantillaActual.Blocks)
////                    AddOverlay(block);
////            }
////        }

////        BLL_PlantillaPDF bll = new BLL_PlantillaPDF();
////        private void BtnGuardar_Click(object sender, EventArgs e)
////        {
////            using var dlg = new SaveFileDialog();
////            dlg.Filter = "Plantillas JSON|*.json";

////            if (dlg.ShowDialog() == DialogResult.OK)
////            {
////                TemplateManager.SaveTemplate(plantillaActual, dlg.FileName);

////                bll.GuardarPlantillaPresupuesto("Plantilla PDF", cmbTipo.Text, plantillaActual, dlg.FileName);
////                MessageBox.Show("Plantilla guardada correctamente.");
////            }
////        }

////        // ===================================================
////        // BLOQUES
////        // ===================================================
////        private void BtnTexto_Click(object sender, EventArgs e)
////        {
////            var block = new TextBlock
////            {
////                Id = Guid.NewGuid().ToString(),
////                Type = "Text",
////                Text = "Texto aquí",
////                X = 50,
////                Y = 50,
////                Width = 200,
////                Height = 30
////            };

////            plantillaActual.Blocks.Add(block);
////            AddOverlay(block);
////        }

////        private void BtnImagen_Click(object sender, EventArgs e)
////        {
////            using var dlg = new OpenFileDialog();
////            dlg.Filter = "Imágenes|*.png;*.jpg;*.jpeg";

////            if (dlg.ShowDialog() == DialogResult.OK)
////            {
////                var block = new ImageBlock
////                {
////                    Id = Guid.NewGuid().ToString(),
////                    Type = "Image",
////                    ImagePath = dlg.FileName,
////                    X = 30,
////                    Y = 30,
////                    Width = 150,
////                    Height = 150
////                };

////                plantillaActual.Blocks.Add(block);
////                AddOverlay(block);
////            }
////        }

////        private void BtnLinea_Click(object sender, EventArgs e)
////        {
////            var block = new LineBlock
////            {
////                Id = Guid.NewGuid().ToString(),
////                Type = "Line",
////                X = 10,
////                Y = 200,
////                Width = 300,
////                Height = 1,
////                Thickness = 2,
////                Color = "#000000",
////                Horizontal = true
////            };

////            plantillaActual.Blocks.Add(block);
////            AddOverlay(block);
////        }

////        private void BtnRect_Click(object sender, EventArgs e)
////        {
////            var block = new RectBlock
////            {
////                Id = Guid.NewGuid().ToString(),
////                Type = "Rect",
////                X = 40,
////                Y = 40,
////                Width = 200,
////                Height = 100,
////                BorderColor = "#000000",
////                BorderWidth = 1
////            };

////            plantillaActual.Blocks.Add(block);
////            AddOverlay(block);
////        }

////        private void BtnTabla_Click(object sender, EventArgs e)
////        {
////            var block = new TableBlock
////            {
////                Id = Guid.NewGuid().ToString(),
////                Type = "Table",
////                X = 20,
////                Y = 300,
////                Width = 450,
////                Height = 200
////            };

////            plantillaActual.Blocks.Add(block);
////            AddOverlay(block);
////        }

////        // ===================================================
////        // ZOOM
////        // ===================================================
////        private void BtnZoomIn_Click(object sender, EventArgs e) => canvas.SetZoom(canvas.Zoom + 0.1f);
////        private void BtnZoomOut_Click(object sender, EventArgs e) => canvas.SetZoom(canvas.Zoom - 0.1f);
////        private void BtnZoomReset_Click(object sender, EventArgs e) => canvas.SetZoom(1.0f);

////        // ===================================================
////        // MÉTODO GENERAL PARA AGREGAR OVERLAYS
////        // ===================================================
////        private void AddOverlay(BaseBlock block)
////        {
////            var overlay = new PdfBlockOverlay
////            {
////                CanvasRef = canvas,
////                LinkedBlock = block
////            };

////            overlay.Left = (int)block.X;
////            overlay.Top = (int)block.Y;

////            // 📌 Tamaño correcto
////            overlay.Width = (int)block.Width;

////            if (block is TableBlock)
////                overlay.Height = 80;      // solo muestra referencia visual
////            else
////                overlay.Height = (int)block.Height;

////            // QR especial
////            if (block is QrBlock)
////                overlay.BackColor = Color.LightGreen;

////            overlay.OnChanged += BlockOverlayChanged;

////            canvas.Controls.Add(overlay);
////            overlay.BringToFront();
////        }



////        private void BlockOverlayChanged(PdfBlockOverlay ov)
////        {
////            if (ov.LinkedBlock == null)
////                return;

////            ov.LinkedBlock.X = ov.Left;
////            ov.LinkedBlock.Y = ov.Top;
////            ov.LinkedBlock.Width = ov.Width;

////            // ❌ La tabla no debe guardar altura
////            if (ov.LinkedBlock is not TableBlock)
////            {
////                ov.LinkedBlock.Height = ov.Height;
////            }
////        }


////        private void EditorForm_Load(object sender, EventArgs e)
////        {
////            cmbTipo.Items.Add("Ticket");
////            cmbTipo.Items.Add("Ticket Factura");
////            cmbTipo.Items.Add("Presupuesto");
////            cmbTipo.Items.Add("Factura");
////            cmbTipo.Items.Add("Remito");
////            cmbTipo.Items.Add("Compra");
////            cmbTipo.Items.Add("Pedido");


////            cmbTipo.SelectedIndex = 0;
////        }

////        private void MoverBloqueConFlechas(Keys keyCode)
////        {
////            // Verifica si un bloque está seleccionado
////            var selectedOverlay = canvas.Controls.OfType<PdfBlockOverlay>()
////                                                 .FirstOrDefault(overlay => overlay.Focused); // Asegúrate de que Focused sea true en el bloque seleccionado

////            if (selectedOverlay == null)
////                return; // No se hace nada si no hay bloque seleccionado

////            const int moveDistance = 10; // Distancia de movimiento (en píxeles)

////            switch (keyCode)
////            {
////                case Keys.Up:
////                    selectedOverlay.Top -= moveDistance;
////                    break;
////                case Keys.Down:
////                    selectedOverlay.Top += moveDistance;
////                    break;
////                case Keys.Left:
////                    selectedOverlay.Left -= moveDistance;
////                    break;
////                case Keys.Right:
////                    selectedOverlay.Left += moveDistance;
////                    break;
////            }

////            // Después de mover el bloque, actualiza su posición
////            selectedOverlay.Invalidate(); // Redibujar el bloque
////            BlockOverlayChanged(selectedOverlay); // Actualiza la posición en el objeto real (LinkedBlock)
////        }



////        private void EditorForm_KeyDown(object sender, KeyEventArgs e)
////        {
////            if (e.KeyCode == Keys.Up || e.KeyCode == Keys.Down || e.KeyCode == Keys.Left || e.KeyCode == Keys.Right)
////            {
////                MoverBloqueConFlechas(e.KeyCode); // Mover el bloque según la tecla presionada
////            }
////        }

////        private void btnQR_Click(object sender, EventArgs e)
////        {
////            // Crear un bloque QR
////            var block = new QrBlock
////            {
////                Id = Guid.NewGuid().ToString(),  // ID único para el bloque
////                Type = "QR",                     // Tipo de bloque (se usa para identificarlos)
////                Value = "{QR}",                  // El valor que usaremos para el QR
////                X = 100,                         // Posición X
////                Y = 100,                         // Posición Y
////                Width = 100,                     // Ancho
////                Height = 100                     // Alto
////            };

////            // Agregar el bloque QR a la lista de bloques
////            plantillaActual.Blocks.Add(block);

////            // Agregar la visualización en el canvas (editor)
////            AddOverlay(block);
////        }

////        private void cmbTamañoPapel_SelectedIndexChanged(object sender, EventArgs e)
////        {
////            switch (cmbTamañoPapel.Text)
////            {
////                case "A4":
////                    plantillaActual.PageSize = "A4";
////                    plantillaActual.PageWidth = PageSizes.A4.Width;
////                    plantillaActual.PageHeight = PageSizes.A4.Height;
////                    plantillaActual.Continuous = false;
////                    break;

////                case "Ticket 80mm":
////                    plantillaActual.PageSize = "Ticket80";
////                    plantillaActual.PageWidth = 226;   // 80mm
////                    plantillaActual.PageHeight = 0;    // alto dinámico
////                    plantillaActual.Continuous = true;
////                    break;

////                case "Ticket 58mm":
////                    plantillaActual.PageSize = "Ticket58";
////                    plantillaActual.PageWidth = 165;  // 58mm
////                    plantillaActual.PageHeight = 0;
////                    plantillaActual.Continuous = true;
////                    break;
////            }

////            canvas.SetPageSize(
////                plantillaActual.PageWidth,
////                plantillaActual.PageHeight
////            );
////        }
////    }
////}
