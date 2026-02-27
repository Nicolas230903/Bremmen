using BE.Entidades;
using System;
using System.Collections.Generic;

namespace BE.Compras
{
    public class Compra:IOperacion
    {

        public int Compra_ID { get; set; }
        public int Proveedor_ID { get; set; }
        public DateTime Fecha { get; set; }
        public string TipoPago { get; set; } // Contado / Credito
        public string NroComprobante { get; set; }
        public decimal Total { get; set; }
        public string Estado { get; set; } // EMITIDO / CANCELADO
        public int Usuario_ID { get; set; }
        public string PtoVta {  get; set; }
        public decimal MontoIva {  get; set; }
        public decimal Neto {  get; set; }

        public int Deposito { get; set; }
        public int PorcIva {  get; set; }

        public string codigo {  get; set; }
        public List<CompraDetalle> Detalles { get; set; } = new List<CompraDetalle>();

        public int Cliente_ID
        {
            get => Proveedor_ID;
            set => Proveedor_ID = value;
        }
        decimal IOperacion.Importe { get => Total; set => Total = value; }
        public string CodigoCliente { get => codigo; set => codigo = value; }
    }
    public class CompraDetalle
    {
        public int Detalle_ID { get; set; }
        public int Compra_ID { get; set; }
        public int Producto_ID { get; set; }
        public decimal Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public int Deposito_ID { get; set; }
        public decimal IvaPorcentaje {  get; set; } 
        public decimal Subtotal => Cantidad * PrecioUnitario;
    }
}
