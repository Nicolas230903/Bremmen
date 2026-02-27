using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE.Afip
{
    public class AfipConfigDynamic
    {
        public string CertificadoPath { get; set; }
        public string CertificadoPassword { get; set; }
        public string WSAAUrl { get; set; }
        public string WSFEUrl { get; set; }
        public long Cuit { get; set; }
        public string Ambiente { get; set; } // HOMO o PROD
        public int PuntoVenta { get; set; }
        public string TaDirectory { get; set; }
    }
}
