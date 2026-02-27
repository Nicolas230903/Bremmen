using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE.Afip
{
    public class AfipConfig
    {
        // Certificado
        public int ID { get; set; }
        //public const string PfxPath = @"C:\OSSL\CertificadoPapelKorn\PKORN_FE_PROD.pfx";
        //public const string PfxPassword = "PKR1234";
        public const string PfxPath = @"C:\OSSL\CertificadoNico\certificado.pfx";
        public const string PfxPassword = "Nicolas10";
        public string CertificadoPath { get; set; }
        public string CertificadoPassword { get; set; }
        public string WSAAUrl { get; set; }
        public string WSFEUrl { get; set; }
        public long Cuit { get; set; }
        public string Ambiente { get; set; } // HOMO o PROD

        public const string PadronA5Url = "https://aws.afip.gov.ar/sr-padron/webservices/personaServiceA5";

        // Se setea dinámicamente antes de autenticar
        public static string ServiceId = "wsfe";  // por defecto facturación

        public int PuntoVenta { get; set; }
        public string TaDirectory { get; set; }

        public bool EnviaAfip {  get; set; }
    }
}
