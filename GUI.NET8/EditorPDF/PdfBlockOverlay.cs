//using BE.NET8.PlantillasPDF;
//using SkiaSharp;
//using System;
//using System.Collections.Generic;
//using System.Drawing.Imaging;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace GUI.NET8.EditorPDF
//{
//    public class PdfBlockOverlay: Panel
//    {
//        public BaseBlock LinkedBlock;
//        public PdfCanvas CanvasRef { get; set; }

//        private const int HANDLE = 10;
//        private bool dragging = false;
//        private bool resizing = false;
//        private Point dragStart;

//        public Action<PdfBlockOverlay> OnChanged;

//        public PdfBlockOverlay()
//        {
//            BackColor = Color.FromArgb(40, Color.DeepSkyBlue);
//            BorderStyle = BorderStyle.FixedSingle;
//            Cursor = Cursors.SizeAll;

//            this.MouseDown += OnMouseDown;
//            this.MouseMove += OnMouseMove;
//            this.MouseUp += OnMouseUp;
//            this.ContextMenuStrip = CrearMenu();
//            this.DoubleClick += PdfBlockOverlay_DoubleClick;
//            this.SetStyle(ControlStyles.Selectable, true); // Hacer que el panel sea seleccionable
//            this.TabStop = true;
//        }
//        protected override void OnPaint(PaintEventArgs e)
//        {
//            base.OnPaint(e);

//            // Dibujar cuadrado de resizemira 
//            if (LinkedBlock is not TableBlock)
//            {
//                e.Graphics.FillRectangle(
//                    Brushes.DeepSkyBlue,
//                    Width - HANDLE, Height - HANDLE,
//                    HANDLE, HANDLE
//                );
//            }

//            // PREVIEW TEXTO
//            if (LinkedBlock is TextBlock tb)
//            {
//                using var font = new Font(tb.FontFamily, tb.FontSize,
//                    (tb.Bold ? FontStyle.Bold : FontStyle.Regular) |
//                    (tb.Italic ? FontStyle.Italic : FontStyle.Regular));

//                using var brush = new SolidBrush(Color.Black);

//                e.Graphics.DrawString(tb.Text, font, brush, new PointF(5, 5));
//            }

//            // PREVIEW QR
//            if (LinkedBlock is QrBlock qrBlock)
//            {
//                // Generar el QR (si aún no está generado)
//                var qrImage = GenerateQrImage(qrBlock.Value);

//                // Convertir SKImage a System.Drawing.Image
//                using (var ms = new System.IO.MemoryStream())
//                {
//                    // Convertimos SKImage a PNG y lo guardamos en el MemoryStream
//                    qrImage.Encode(SKEncodedImageFormat.Png, 100).SaveTo(ms);

//                    using (var img = System.Drawing.Image.FromStream(ms))
//                    {
//                        // Dibujar la imagen en el Graphics del Panel o Canvas
//                        e.Graphics.DrawImage(img, 0, 0, Width, Height);
//                    }
//                }
//            }


//            // PREVIEW TABLA (solo borde, sin header feo)
//            if (LinkedBlock is TableBlock tbl)
//            {
//                using Pen pen = new Pen(Color.DeepSkyBlue, 2);
//                e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);

//                int colX = 0;
//                using var headerBrush = new SolidBrush(Color.FromArgb(200, Color.LightGray));
//                using var textBrush = new SolidBrush(Color.Black);

//                foreach (var col in tbl.Columns.Where(c => c.Visible).OrderBy(x => x.Order))
//                {
//                    e.Graphics.FillRectangle(headerBrush, colX, 0, col.Width, 25);
//                    e.Graphics.DrawRectangle(Pens.Black, colX, 0, col.Width, 25);
//                    e.Graphics.DrawString(col.Title, this.Font, textBrush, colX + 4, 5);

//                    colX += (int)col.Width;
//                }
//            }

//            // PREVIEW LÍNEA
//            if (LinkedBlock is LineBlock lb)
//            {
//                using var pen = new Pen(ColorTranslator.FromHtml(lb.Color), lb.Thickness);

//                if (lb.Horizontal)
//                {
//                    // Línea horizontal centrada verticalmente
//                    int y = Height / 2;
//                    e.Graphics.DrawLine(pen, 0, y, Width, y);
//                }
//                else
//                {
//                    // Línea vertical centrada horizontalmente
//                    int x = Width / 2;
//                    e.Graphics.DrawLine(pen, x, 0, x, Height);
//                }

//            }


//            // PREVIEW IMAGEN
//            if (LinkedBlock is ImageBlock ib && !string.IsNullOrEmpty(ib.ImagePath))
//            {
//                try
//                {
//                    using var img = Image.FromFile(ib.ImagePath);
//                    e.Graphics.DrawImage(img, new Rectangle(0, 0, Width, Height));
//                }
//                catch
//                {
//                    // Si falla, dibuja un recuadro rojo
//                    using Pen pen = new Pen(Color.Red, 2);
//                    e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
//                }
//            }

//        }

//        private SKImage GenerateQrImage(string value)
//        {
        
//            if (string.IsNullOrWhiteSpace(value))
//            {
//                throw new ArgumentException("El texto para generar el QR no puede estar vacío.");
//            }

//            var writer = new ZXing.BarcodeWriterPixelData
//            {
//                Format = ZXing.BarcodeFormat.QR_CODE,
//                Options = new ZXing.Common.EncodingOptions
//                {
//                    Height = 300,
//                    Width = 300,
//                    Margin = 0
//                }
//            };

//            var pixelData = writer.Write(value);

//            // Crear la imagen a partir de los datos del QR
//            using (var bitmap = new Bitmap(pixelData.Width, pixelData.Height))
//            {
//                var data = bitmap.LockBits(new Rectangle(0, 0, pixelData.Width, pixelData.Height),
//                                           ImageLockMode.WriteOnly,
//                                           bitmap.PixelFormat);

//                System.Runtime.InteropServices.Marshal.Copy(pixelData.Pixels, 0, data.Scan0, pixelData.Pixels.Length);
//                bitmap.UnlockBits(data);

//                // Convertir Bitmap a SKImage
//                using (var stream = new System.IO.MemoryStream())
//                {
//                    bitmap.Save(stream, ImageFormat.Png);
//                    return SKImage.FromEncodedData(stream.ToArray());
//                }
//            }
//        }

//        private ContextMenuStrip CrearMenu()
//        {
//            var menu = new ContextMenuStrip();

//            // ============================
//            // 1) Propiedades
//            // ============================
//            var propiedades = new ToolStripMenuItem("Propiedades");
//            propiedades.Click += (s, e) =>
//            {
//                if (LinkedBlock is TableBlock tb)
//                {
//                    var frm = new FrmEditarTabla(tb);
//                    if (frm.ShowDialog() == DialogResult.OK)
//                    {
//                        OnChanged?.Invoke(this);
//                        Invalidate();
//                    }
//                }
//                else
//                {
//                    var frm = new FrmPropiedadesPDF(LinkedBlock);
//                    if (frm.ShowDialog() == DialogResult.OK)
//                    {
//                        OnChanged?.Invoke(this);
//                        Invalidate();
//                    }
//                }
//            };

//            // ============================
//            // 2) Marcar como footer
//            // ============================
//            var moverAbajo = new ToolStripMenuItem("Ubicar debajo de la tabla (Footer)");
//            moverAbajo.Click += (s, e) =>
//            {
//                if (LinkedBlock != null)
//                {
//                    LinkedBlock.FlowBelowTable = true;
//                    MessageBox.Show("Este bloque se mostrará en la última página, debajo de la tabla.");
//                }
//            };

//            // ============================
//            // 3) Quitar del footer
//            // ============================
//            var quitarFooter = new ToolStripMenuItem("Quitar del Footer");
//            quitarFooter.Click += (s, e) =>
//            {
//                if (LinkedBlock != null)
//                {
//                    LinkedBlock.FlowBelowTable = false;
//                    MessageBox.Show("Este bloque ya no está en el Footer.");
//                }
//            };

//            // ============================
//            // 4) Eliminar
//            // ============================
//            var eliminar = new ToolStripMenuItem("Eliminar");
//            eliminar.Click += (s, e) =>
//            {
//                if (LinkedBlock != null && CanvasRef != null)
//                {
//                    var bloqueReal = CanvasRef.EditorFormRef.plantillaActual.Blocks
//                                        .FirstOrDefault(b => b.Id == LinkedBlock.Id);

//                    if (bloqueReal != null)
//                        CanvasRef.EditorFormRef.plantillaActual.Blocks.Remove(bloqueReal);
//                }

//                this.Parent.Controls.Remove(this);
//            };

//            // ============================
//            // AGREGAR EN ORDEN CORRECTO
//            // ============================
//            menu.Items.Add(propiedades);
//            menu.Items.Add(new ToolStripSeparator());

//            menu.Items.Add(moverAbajo);
//            menu.Items.Add(quitarFooter);

//            menu.Items.Add(new ToolStripSeparator());
//            menu.Items.Add(eliminar);

//            return menu;
//        }

//        protected override bool IsInputKey(Keys keyData)
//        {
//            return keyData == Keys.Delete || base.IsInputKey(keyData);
//        }

//        protected override void OnKeyDown(KeyEventArgs e)
//        {
//            base.OnKeyDown(e);

//            if (this.Focused) // Solo mover el bloque si está seleccionado
//            {
//                const int moveDistance = 10; // Distancia de movimiento en píxeles

//                switch (e.KeyCode)
//                {
//                    case Keys.Up:
//                        this.Top -= moveDistance; // Mueve el bloque hacia arriba
//                        break;
//                    case Keys.Down:
//                        this.Top += moveDistance; // Mueve el bloque hacia abajo
//                        break;
//                    case Keys.Left:
//                        this.Left -= moveDistance; // Mueve el bloque hacia la izquierda
//                        break;
//                    case Keys.Right:
//                        this.Left += moveDistance; // Mueve el bloque hacia la derecha
//                        break;
//                }

//                // Redibujar el bloque
//                Invalidate(); // Esto hace que el bloque se actualice con la nueva posición
//                OnChanged?.Invoke(this); // Si necesitas notificar cambios a otros elementos
//            }
//        }

//        private void PdfBlockOverlay_DoubleClick(object sender, EventArgs e)
//        {
//            if (LinkedBlock is TextBlock tb)
//            {
//                var frm = new FrmEditarTexto(tb.Text);

//                if (frm.ShowDialog() == DialogResult.OK)
//                {
//                    tb.Text = frm.Resultado;
//                    Invalidate();
//                    OnChanged?.Invoke(this);
//                }
//            }
//        }
//        public bool Focused { get; set; }
//        private void OnMouseDown(object sender, MouseEventArgs e)
//        {
//            if (e.Button == MouseButtons.Left)
//            {
//                this.Focused = true;
//                this.Parent.Controls.OfType<PdfBlockOverlay>().ToList()
//                    .ForEach(overlay => overlay.Focused = false);
//            }

//            // 🚫 NO RESIZE PARA TABLAS
//            if (LinkedBlock is TableBlock)
//            {
//                dragging = true;
//                dragStart = e.Location;
//                return;
//            }

//            // Resize normal para otros bloques
//            if (e.X >= Width - HANDLE && e.Y >= Height - HANDLE)
//            {
//                resizing = true;
//                Cursor = Cursors.SizeNWSE;
//            }
//            else
//            {
//                dragging = true;
//                dragStart = e.Location;
//            }
//        }


//        private void PdfBlockOverlay_KeyDown(object sender, KeyEventArgs e)
//        {
//            if (this.Focused) // Solo mover el bloque si está seleccionado
//            {
//                const int moveDistance = 10; // Distancia de movimiento en píxeles

//                switch (e.KeyCode)
//                {
//                    case Keys.Up:
//                        this.Top -= moveDistance;
//                        break;
//                    case Keys.Down:
//                        this.Top += moveDistance;
//                        break;
//                    case Keys.Left:
//                        this.Left -= moveDistance;
//                        break;
//                    case Keys.Right:
//                        this.Left += moveDistance;
//                        break;
//                }

//                // Actualiza la posición en el modelo de datos (LinkedBlock)
//                if (LinkedBlock != null)
//                {
//                    LinkedBlock.X = this.Left;
//                    LinkedBlock.Y = this.Top;
//                }

//                Invalidate(); // Redibujar el bloque
//                OnChanged?.Invoke(this); // Notificar cambios
//            }
//        }

//        private void OnMouseMove(object sender, MouseEventArgs e)
//        {
//            if (LinkedBlock is TableBlock)
//            {
//                // NO HACER RESIZE
//            }
//            else if (resizing)
//            {
//                Width = Math.Max(20, e.X);
//                Height = Math.Max(20, e.Y);
//            }


//            if (dragging)
//            {
//                Left += e.X - dragStart.X;
//                Top += e.Y - dragStart.Y;

//                OnChanged?.Invoke(this);

//                // SNAP A 5PX
//                if (Math.Abs(Left % 5) < 3) Left -= Left % 5;
//                if (Math.Abs(Top % 5) < 3) Top -= Top % 5;

//                OnChanged?.Invoke(this);
//            }

            
//        }

//        private void OnMouseUp(object sender, MouseEventArgs e)
//        {
//            dragging = false;
//            resizing = false;
//            Cursor = Cursors.Default;

//            // ========= NUEVO PARA LÍNEAS ==========
//            if (LinkedBlock is LineBlock lb)
//            {
//                if (Width > Height)
//                {
//                    lb.Horizontal = true;
//                    Height = 20;   // altura mínima horizontal
//                }
//                else
//                {
//                    lb.Horizontal = false;
//                    Width = 20;    // ancho mínimo vertical
//                }

//                OnChanged?.Invoke(this);
//                Invalidate();
//            }
//        }

//    }
//}
