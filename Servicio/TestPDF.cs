//using QuestPDF.Fluent;
//using QuestPDF.Infrastructure;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Servicio
//{
//    public class TestPDF : IDocument
//    {
//        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

//        public void Compose(IDocumentContainer container)
//        {
//            container.Page(page =>
//            {
//                page.Content().Canvas((canvas, size) =>
//                {
//                    canvas.Translate(50, 50);


//                    var style = TextStyle.Default
//                        .Size(24)
//                        .Bold();

//                    canvas.DrawText("Hola mundo!", style);
//                });
//            });
//        }
//    }
//}