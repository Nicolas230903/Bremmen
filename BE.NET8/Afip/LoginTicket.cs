using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE.Afip
{
    public class LoginTicket
    {
        public string Token { get; set; }
        public string Sign { get; set; }
        public DateTime ExpirationTime { get; set; }
    }
}
