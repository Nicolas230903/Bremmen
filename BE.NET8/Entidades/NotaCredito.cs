using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE.Entidades
{
    public class NotaCredito: IOperacion
    {
        public int NotaCredito_ID { get; set; }
        public int Cliente_ID { get; set; }
        public DateTime FechaNC { get; set; }
        public string NroNC { get; set; }
        public decimal Importe { get; set; }
        public string CodigoCliente { get; set; }
        public string Observaciones { get; set; }
        public int Caja_ID { get; set; }
        public int PuntoVenta { get; set; }
        public int Deposito {  get; set; }
        public decimal BaseImpinble { get; set; }
        public decimal MontoIva {  get; set; }
        public int TipoComprobante { get; set; }
        public string Estado { get; set; } = "PENDIENTE";

        public string CbteHasta { get; set; }
        public string TipoNC {  get; set; }
    }

    public class NotaCreditoDetalle
    {
        public int Presupuesto_ID { get; set; }
        public decimal ImporteAplicado { get; set; }
        public int FacturaTipo { get; set; }
        public int FacturaPtoVta { get; set; }
        public long FacturaNro { get; set; }
        public DateTime FacturaFecha { get; set; }
        public int Producto_ID { get; set; }
        public decimal Cantidad { get; set; }
    }
}
