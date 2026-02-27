using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicio
{
    public class PdfFooterEvent: PdfPageEventHelper
    {
        private PdfContentByte cb;
        private BaseFont bf;
        private PdfTemplate template;

        public override void OnOpenDocument(PdfWriter writer, Document document)
        {
            bf = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false);
            cb = writer.DirectContent;
            template = cb.CreateTemplate(50, 50);
        }

        public override void OnEndPage(PdfWriter writer, Document document)
        {
            int pageN = writer.PageNumber;
            string text = "Página " + pageN + " de ";

            float len = bf.GetWidthPoint(text, 8);

            cb.BeginText();
            cb.SetFontAndSize(bf, 8);
            cb.SetTextMatrix(
                document.Right - len,
                document.Bottom - 15
            );
            cb.ShowText(text);
            cb.EndText();

            cb.AddTemplate(template, document.Right, document.Bottom - 15);
        }

        public override void OnCloseDocument(PdfWriter writer, Document document)
        {
            template.BeginText();
            template.SetFontAndSize(bf, 8);
            template.SetTextMatrix(0, 0);
            template.ShowText((writer.PageNumber - 1).ToString());
            template.EndText();
        }
    }
}
