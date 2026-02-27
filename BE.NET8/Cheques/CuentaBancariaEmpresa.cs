using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE.Cheques
{
    public class CuentaBancariaEmpresa
    {
        public int CuentaBancariaEmpresa_ID { get; set; }
        public string Banco { get; set; }
        public string NumeroCuenta { get; set; }
        public string TipoCuenta { get; set; } // CajaAhorro, CuentaCorriente
        public string CBU { get; set; }
        public string Alias { get; set; }
        public string Sucursal { get; set; }
        public string TitularCuenta { get; set; }
        public string CUITTitular { get; set; }
        
        // Control de chequeras
        public int ChequeraActual { get; set; }
        public int PrimerChequeNumero { get; set; }
        public int UltimoChequeNumero { get; set; }
        public int ProximoChequeNumero { get; set; }
        
        // Estado
        public bool Activa { get; set; }
        public DateTime FechaApertura { get; set; }
        public DateTime? FechaCierre { get; set; }
        public string MotivoCierre { get; set; }
        
        // Límites y configuraciones
        public decimal LimiteDiario { get; set; }
        public decimal LimiteMensual { get; set; }
        public bool PermiteCheques { get; set; }
        public int DiasAcreditacionCheques { get; set; } // Días que tardan en acreditarse los depósitos
        
        public DateTime FechaRegistro { get; set; }
        public string UsuarioRegistro { get; set; }
        public string Observaciones { get; set; }
    }
}
