using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE.IA
{
    public class StockIAResultado
    {
        public int ProductoID { get; set; }
        public string Riesgo { get; set; }
        public int CantidadSugerida { get; set; }
        public string Motivo { get; set; }
        public string Prioridad { get; set; }
    }
}
