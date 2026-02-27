using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE.NET8.Contabilidad
{
    public class CuentaCorrienteRevendedor
    {
        public int Movimiento_ID { get; set; }
        public int Vendedor_ID { get; set; }
        public DateTime Fecha { get; set; }
        public string TipoMovimiento { get; set; } // D / H
        public decimal Importe { get; set; }
        public decimal Saldo { get; set; }
        public string Referencia { get; set; }

        public decimal Debe {  get; set; }
        public decimal Haber { get; set; }
        public string Dias {  get; set; }
    }
}
