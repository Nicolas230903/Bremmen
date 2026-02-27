using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE.Cheques
{
    public class ChequePropio : Cheque
    {
        public int ChequePropio_ID { get; set; }
        
        // Datos específicos de cheques propios
        public string NumeroCuentaEmpresa { get; set; }
        public int CuentaBancariaEmpresa_ID { get; set; }
        public string Firmante { get; set; }
        public string CargoFirmante { get; set; }
        
        // Control de emisión
        public string AutorizadoPor { get; set; }
        public string MotivoEmision { get; set; }
        
        // Para diferenciar del cheque base
        public new int Cheque_ID
        {
            get { return base.Cheque_ID; }
            set { base.Cheque_ID = value; }
        }
        
        public ChequePropio()
        {
            TipoCheque = "Propio";
            Activo = true;
        }
    }
}
