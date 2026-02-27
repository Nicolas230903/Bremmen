using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.NET8.Compras
{
    public class AplicacionPagoDTO
    {
        public int OperacionId { get; set; }
        public decimal ImporteAplicado { get; set; }

        public string NroVenta {  get; set; }
    }
}
