using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE.Entidades
{
    public class NotaDebito:IOperacion
    {
        public int NotaDebito_ID { get; set; }
        public int Cliente_ID { get; set; }
        public DateTime FechaND { get; set; }
        public decimal Importe { get; set; }
        public string CodigoCliente { get; set; }
        public string Observaciones { get; set; }
        public int Caja_ID { get; set; }
        public int PuntoVenta { get; set; }
        public string NroND { get; set; }
        public int TipoComprobante { get; set; }
        public string Estado { get; set; } = "PENDIENTE";
        public decimal BaseImponible { get; set; }
        public decimal MontoIva { get; set; }
        public string TipoND {  get; set; }

        // 🔹 Campos AFIP
        public string CAE { get; set; }
        public DateTime? VtoCAE { get; set; }
        public long? NroComprobante { get; set; }
        public string QrUrl { get; set; }
    }

    public class NotaDebitoDetalle
    {
        public int Presupuesto_ID { get; set; }
        public decimal ImporteAplicado { get; set; }
        public int FacturaTipo { get; set; }
        public int FacturaPtoVta { get; set; }
        public long FacturaNro { get; set; }
        public DateTime FacturaFecha { get; set; }
    }
}
