using BE.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE.Compras
{
    public class ReciboPago:IOperacion
    {
        public int Recibo_ID { get; set; }
        public int Proveedor_ID { get; set; }
        public DateTime Fecha { get; set; }
        public decimal ImporteTotal { get; set; }
        public string Estado { get; set; }
        public string CodigoProveedor { get; set; }   // 👈 lo usás en cuentas corrientes
        public int Caja_ID { get; set; }              // 👈 si se paga contado
        public string Observaciones { get; set; }     // 👈 opcional

        public decimal MontoIva => 0;

        public List<ReciboPagoDetalle> Detalles { get; set; } = new List<ReciboPagoDetalle>();

        public int Cliente_ID { get => Proveedor_ID; set => Proveedor_ID = value; }
        public decimal Importe { get => ImporteTotal; set => ImporteTotal = value; }
        public string CodigoCliente { get => CodigoProveedor; set => CodigoProveedor = value; }
        decimal IOperacion.MontoIva { get => MontoIva ; set => throw new NotImplementedException(); }
    }

    public class ReciboPagoDetalle
    {
        public int ReciboDetalle_ID { get; set; }
        public int Recibo_ID { get; set; }
        public int Operacion_ID { get; set; }   // 👈 en DB es la FK a Compra
        public decimal ImporteAplicado { get; set; }
    }
}
