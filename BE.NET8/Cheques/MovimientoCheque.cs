using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE.Cheques
{
    public class MovimientoCheque
    {
        public int MovimientoCheque_ID { get; set; }
        public int Cheque_ID { get; set; }
        
        // Tipo de movimiento: Recepcion, Deposito, Pago, Retiro, Transferencia, Rechazo
        public string TipoMovimiento { get; set; }
        
        // Origen y destino
        public string Origen { get; set; } // "Cliente", "Cartera", "Banco", etc.
        public string Destino { get; set; } // "Cartera", "Proveedor", "Banco", etc.
        
        // Montos
        public decimal MontoMovimiento { get; set; }
        public decimal SaldoAnterior { get; set; }
        public decimal SaldoPosterior { get; set; }
        
        // Relaciones
        public int? OperacionRelacionada_ID { get; set; } // Venta, Compra, etc.
        public string TipoOperacionRelacionada { get; set; } // "Venta", "Compra", "Retiro"
        public int? Cliente_ID { get; set; }
        public int? Proveedor_ID { get; set; }
        
        // Fechas y usuarios
        public DateTime FechaMovimiento { get; set; }
        public string UsuarioMovimiento { get; set; }
        public string Observaciones { get; set; }
        
        // Datos bancarios para depósitos
        public string BancoDestino { get; set; }
        public string CuentaDestino { get; set; }
        public string NumeroDeposito { get; set; }
        public DateTime? FechaAcreditacion { get; set; }
        
        // Control
        public bool Activo { get; set; }
        
        // Propiedad de navegación
        public Cheque Cheque { get; set; }
    }
}
