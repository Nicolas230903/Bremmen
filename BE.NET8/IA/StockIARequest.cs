using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE.IA
{
    public class StockIARequest
    {
        public int ProductoID { get; set; }
        public string Nombre { get; set; }
        public int StockActual { get; set; }
        public int VentasUltimos30 { get; set; }
        public int VentasDiarias { get; set; }
        public int TiempoReposicion { get; set; }
    }
}
