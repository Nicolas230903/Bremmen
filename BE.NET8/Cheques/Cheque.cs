using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE.Cheques
{
    public class Cheque
    {
        public int Cheque_ID { get; set; }
        public string NumeroCheque { get; set; }
        public decimal Importe { get; set; }
        public DateTime FechaEmision { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public string Banco { get; set; }
        public string Sucursal { get; set; }
        public string CuentaBancaria { get; set; }
        public string Titular { get; set; }
        public string CUITTitular { get; set; }
        public string Observaciones { get; set; }
        
        // Estados: EnCartera, Depositado, Pagado, Rechazado, Retirado
        public string Estado { get; set; }
        
        // Tipo: Propio, Tercero
        public string TipoCheque { get; set; }
        
        // Relaciones
        public int? Cliente_ID { get; set; } // Para cheques de terceros
        public int? Proveedor_ID { get; set; } // Para pagos a proveedores
        public int? OperacionOrigen_ID { get; set; } // Venta/Compra original
        public string TipoOperacionOrigen { get; set; } // "Venta" o "Compra"
        
        public DateTime FechaRegistro { get; set; }
        public DateTime? FechaDeposito { get; set; }
        public DateTime? FechaPago { get; set; }
        public DateTime? FechaRetiro { get; set; }
        
        // Control de concurrencia
        public bool Activo { get; set; }
        public string UsuarioRegistro { get; set; }
    }
}
