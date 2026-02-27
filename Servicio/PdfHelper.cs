
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servicio
{
    public static class PdfHelper
    {
        public static void UnirPdfs(List<string> archivosPdf, string archivoSalida)
        {
            using(PdfDocument outputDocument = new PdfDocument())
            {
                foreach (string archivo in archivosPdf)
                {
                    using (PdfDocument inputDocument = PdfReader.Open(archivo, PdfDocumentOpenMode.Import))
                    {
                        for (int i = 0; i < inputDocument.PageCount; i++)
                        {
                            outputDocument.AddPage(inputDocument.Pages[i]);
                        }
                    }
                }

                outputDocument.Save(archivoSalida);
            }
        }

    }
}
