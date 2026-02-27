using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE.MercadoPago
{
    public static class PagoQRBuffer
    {
        public static bool HayPago = false;
        public static decimal Monto = 0;
        public static string PagoId = "";
        public static string Metodo = "";
    }
}
