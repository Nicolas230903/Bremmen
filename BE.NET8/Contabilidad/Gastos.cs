using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE.NET8.Contabilidad
{
    public class Gastos
    {
        public int Gasto_ID {  get; set; }
        public string Nombre { get; set; }
        public string Observaciones { get; set; }
        public DateTime Fecha { get; set; }
    }
}
