using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE.MercadoPago
{
    public class Mpconfig
    {
        public int ID { get; set; } 
        public string AccessToken { get; set; }
        public string PublicKey { get; set; }
        public bool integrado {  get; set; }

        public string DeviceID { get;set; }
        public decimal Amount {  get; set; }
        public string Description {  get; set; }
        public string ExternalReference {  get; set; }
    }
}
