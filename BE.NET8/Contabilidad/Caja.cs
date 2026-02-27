using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE.Contabilidad
{
    public class Caja
    {
        public int Caja_ID { get; set; }
        public DateTime FechaApertura { get; set; }
        public DateTime? FechaCierre { get; set; }
        public decimal SaldoInicial { get; set; }
        public decimal? SaldoFinal { get; set; }
        public int UsuarioID { get; set; }
        public string Estado { get; set; } // ABIERTA / CERRADA
    }
}
