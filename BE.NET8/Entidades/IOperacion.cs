using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE.Entidades
{
    public interface IOperacion
    {
        int Cliente_ID { get; set; }
        decimal Importe { get; set; }       // 👈 monto de la operación (sea venta o NC)
        string CodigoCliente { get; set; }

        decimal MontoIva {  get; set; }
    }
}
