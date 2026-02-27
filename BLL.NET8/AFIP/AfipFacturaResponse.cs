using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace BLL.AFIP
{
    public class AfipFacturaResponse
    {
        public string ResultadoCabecera { get; set; }
        public string ResultadoDetalle { get; set; }
        public string NumeroComprobante { get; set; }
        public string CAE { get; set; }
        public string VencimientoCAE { get; set; }
        public string Errores { get; set; }
        public string PuntoVenta {  get; set; }
        public string CbteTipo { get; set; }
        public string Observaciones {  get; set; }
        public string cbteHasta {  get; set; }
    }
}
