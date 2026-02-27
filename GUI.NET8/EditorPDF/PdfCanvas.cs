//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace GUI.NET8.EditorPDF
//{
//    public class PdfCanvas : Panel
//    {
//        public float Zoom = 1.0F;
//        //public EditorForm EditorFormRef { get; set; }

//        public float PageWidth { get; private set; } = 595;
//        public float PageHeight { get; private set; } = 842;

//        public PdfCanvas()
//        {
//            DoubleBuffered = true;
//            BackColor = Color.White;
//        }
//        public void SetPageSize(float width, float height)
//        {
//            PageWidth = width;
//            PageHeight = height == 0 ? 1500 : height; 

//            this.Width = (int)(PageWidth * Zoom);
//            this.Height = (int)(PageHeight * Zoom);

//            Invalidate();
//        }

//        public void SetZoom(float zoom)
//        {
//            Zoom = zoom;

//            Width = (int)(PageWidth * Zoom);
//            Height = (int)(PageHeight * Zoom);


//            foreach (Control c in Controls)
//            {
//                if (c is PdfBlockOverlay ov)
//                {
//                    var b = ov.LinkedBlock;

//                    ov.Left = (int)(b.X * Zoom);
//                    ov.Top = (int)(b.Y * Zoom);
//                    ov.Width = (int)(b.Width * Zoom);
//                    ov.Height = (int)(b.Height * Zoom);
//                }
//            }

//            Invalidate();
//        }

//        //protected override void OnPaint(PaintEventArgs e)
//        //{
//        //    base.OnPaint(e);

//        //    using Pen p = new Pen(Color.LightGray, 1);

//        //    int grid = (int)(10 * Zoom);
//        //    if (grid < 5) grid = 5;

//        //    // Grilla vertical
//        //    for (int x = 0; x < Width; x += grid)
//        //        e.Graphics.DrawLine(p, x, 0, x, Height);

//        //    // Grilla horizontal
//        //    for (int y = 0; y < Height; y += grid)
//        //        e.Graphics.DrawLine(p, 0, y, Width, y);
//        //}
//    }
//}
