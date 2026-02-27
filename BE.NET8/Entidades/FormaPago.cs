using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE.Entidades
{
    public class FormaPago
    {
        public int FormaPago_ID { get; set; }
        public int Operacion_ID { get; set; }
        public string Metodo { get; set; } 
        public decimal MontoIngresado { get; set; }
        public decimal MontoVenta { get; set; }
        public int? Cuotas { get; set; }
        public decimal? ValorCuota { get; set; }

        public string Cupon {get; set; }

        public decimal Vuelto { get; set; }
        
        // Datos para pagos con cheques
        public int? Cheque_ID { get; set; }
        public string NumeroCheque { get; set; }
        public string BancoCheque { get; set; }
        public DateTime? FechaVencimientoCheque { get; set; }
        public string TipoCheque { get; set; } // "Propio" o "Tercero"
        
        // Datos para transferencias bancarias
        public string BancoDestino { get; set; }
        public string CuentaDestino { get; set; }
        public string CBU { get; set; }
        public string NumeroOperacionBancaria { get; set; }
        public DateTime? FechaTransferencia { get; set; }
        
        // Datos para depósitos
        public string NumeroDeposito { get; set; }
        public DateTime? FechaDeposito { get; set; }
        public string BancoDeposito { get; set; }

    }
}
