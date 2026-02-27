using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE.Afip
{
    public class AfipFacturaRequest
    {
        public int PuntoVenta { get; set; }          // Ej: 1
        public int TipoComprobante { get; set; }     // Ej: 6 = Factura B
        public int NumeroComprobante { get; set; }   // correlativo siguiente

        public int DocTipo { get; set; }             // 80 = CUIT, 96 = DNI, 99 = Consumidor final
        public long DocNro { get; set; }             // CUIT/DNI o 0 para CF

        public decimal ImporteTotal { get; set; }    // Total con IVA
        public decimal ImporteNeto { get; set; }     // Neto gravado
        public decimal ImporteIVA { get; set; }      // IVA
        public decimal ImpTrib { get; set; } = 0;
        public decimal ImpTotConc { get; set; } = 0;
        public string Fecha { get; set; }            // formato "yyyyMMdd"
        public List<AfipIvaDetalle> Ivas { get; set; } = new List<AfipIvaDetalle>();
        public int Concepto { get; set; }            // 1 = Productos, 2 = Servicios, 3 = Ambos
        public string Moneda { get; set; }           // "PES"
        public decimal Cotizacion { get; set; }
        public string MonCotizSpecified { get; set; }
        public int CondicionIVAReceptorId { get; set; }
        public string CondicionIVAReceptorIdSpecified { get; set; }


        // ASOC para NC o ND

        public int CbteAsocTipo { get; set; }

        public string CbteAsocFecha {  get; set; }

        public int CbteAsocNro { get; set; }

        public class AfipIvaDetalle
        {
            public int Id { get; set; }         // Código AFIP
            public decimal BaseImp { get; set; }
            public decimal Importe { get; set; }
        }


    }
}
