using BE.Entidades;
using System;
using System.Web;

namespace BE
{
    public class Venta:IOperacion
    {
        private int venta_ID;

        public int Venta_ID
        {
            get { return venta_ID; }
            set { venta_ID = value; }
        }
      
        private int cliente_ID;

        public int Cliente_ID
        {
            get { return cliente_ID; }
            set { cliente_ID = value; }
        }

        public decimal CargaFinanciera { get; set; }

        private decimal total;

        public decimal Total
        {
            get { return total; }
            set { total = value; }
        }
       
        private DateTime fechaRegisto;

        public DateTime FechaRegisto
        {
            get { return fechaRegisto; }
            set { fechaRegisto = value; }
        }

        private string nroComrpobantes;

        public string NroComrpobantes
        {
            get { return nroComrpobantes; }
            set { nroComrpobantes = value; }
        }

        private string observacion;

        public string Observacion
        {
            get { return observacion; }
            set { observacion = value; }
        }

        public decimal DescGeneral { get; set; }

        public decimal Neto { get; set; }
        private int? presupuesto_ID;

        public int? Presupuesto_ID
        {
            get { return presupuesto_ID; }
            set { presupuesto_ID = value; }
        }

        public int Deposito {  get; set; }
        public decimal BaseImponible { get; set; }
        public int PuntoVenta { get; set; }
        public string CodCliente { get; set; }

        public decimal MontoIva { get; set; }
        public string CodigoCliente
        {
            get => CodCliente;
            set => CodCliente = value;
        }
        decimal IOperacion.Importe { get => total; set => total = value; }

        public string TipoVenta { get; set; }
    }
}
