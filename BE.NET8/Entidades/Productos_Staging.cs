using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE.NET8.Entidades
{
    public class Productos_Staging
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string PrecioCosto { get; set; }
        public string PrecioLista { get; set; }
        public string StockMinimo { get; set; }
        public string CodBarras { get; set; }
        public string Activo { get; set; }
        public string Rubro_ID { get; set; }
        public string Proveedor_ID { get; set; }
    }
}
