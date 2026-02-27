using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE.Afip
{
    public class FacturaTicket
    {
        public int Operacion_ID { get; set; }
        public string EmpresaNombre { get; set; }
        public string EmpresaCuit { get; set; }
        public string EmpresaDireccion { get; set; }
        public string IIBB { get; set; }   
        public DateTime InicioActividades { get; set; }
        public string CondicionIVA { get; set; }
        public string NroComprobante { get; set; }
        public string CondicionVenta { get; set; }
        public string FormaPago {  get; set; }
        public string TipoComp { get; set; }
        public string ClienteDireecion { get; set; }
        public string ClienteIVA {  get; set; }
        public string CbteTipo { get; set; }
        public string ClienteNombre { get; set; }
        public string ClienteCuit { get; set; }
        public decimal DescuentoGenerar {  get; set; }
        public decimal Total { get; set; }
        public decimal SubTotal {  get; set; }
        public decimal IVA { get; set; }
        public string CAE { get; set; }
        public DateTime VtoCAE { get; set; }
        public string QrUrl { get; set; }

        public string TipoVenta { get; set; }

        // ⚡ Detalle: lista de ítems de la factura
        public List<FacturaDetalle> Detalles { get; set; } = new List<FacturaDetalle>();
    }

    public class FacturaDetalle
    {
        public int Producto_ID { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Codigo { get; set; }
        public string Categoria { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal IvaPorcentaje { get; set; }
        public decimal DescuentoPorc { get; set; }
        public decimal Total { get; set; }
    }
}
