using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE.Contabilidad
{
    public class MovimientoCaja
    {
        public int Movimiento_ID { get; set; }
        public int Caja_ID { get; set; }
        public DateTime Fecha { get; set; }
        public string TipoMovimiento { get; set; } // VENTA, NC, INGRESO, EGRESO
        public string FormaPago { get; set; }      // EFECTIVO, TARJETA, TRANSFERENCIA
        public decimal Monto { get; set; }
        public string Descripcion { get; set; }
        public int? Presupuesto_ID { get; set; }
    }
}
