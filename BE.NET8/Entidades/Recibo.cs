using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE.Entidades
{
    public class Recibo:IOperacion
    {

        public int Recibo_ID { get; set; }
        public int Cliente_ID { get; set; }
        public DateTime FechaRecibo { get; set; }
        public decimal Importe { get; set; }
        public string NroRecibo { get; set; }
        public string CodigoCliente { get; set; }
        public string Observaciones { get; set; }
        public decimal iva => 0;
        public string ClienteRs { get; set; }
        public string NroVenta { get; set; }

        public decimal MontoIva { get => iva; set => throw new NotImplementedException(); }
    }

    public class ReciboDetalle
    {
        public int? Presupuesto_ID { get; set; } // o Venta_ID si corresponde
        public decimal ImporteAplicado { get; set; }
    }


}
