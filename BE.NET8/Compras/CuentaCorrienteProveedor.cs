using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE.Compras
{
    public class CuentaCorrienteProveedor
    {
        public int CuentaCorrienteProv_ID { get; set; }
        public int Proveedor_ID { get; set; }
        public int? Compra_ID { get; set; }
        public int? ReciboPago_ID { get; set; }
        public DateTime FechaRegistro { get; set; }
        public string NroComprobante { get; set; }
        public string Descripcion { get; set; }
        public decimal? Debe { get; set; }
        public decimal? Haber { get; set; }
    }
}
