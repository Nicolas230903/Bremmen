using BE.Entidades;
using System;

namespace BE
{
    public class Presupuesto
    {
        private int presupuesto_ID;

        public int Presupuesto_ID
        {
            get { return presupuesto_ID; }
            set { presupuesto_ID = value; }
        }
   
        private int cliente_ID;

        public int Cliente_ID
        {
            get { return cliente_ID; }
            set { cliente_ID = value; }
        }

        private decimal montoTotal;

        public decimal MontoTotal
        {
            get { return montoTotal; }
            set { montoTotal = value; }
        }

        private decimal subTotal;

        public decimal SubTotal
        {
            get { return subTotal; }
            set { subTotal = value; }
        }

        private DateTime fechaRegisto;

        public DateTime FechaRegisto
        {
            get { return fechaRegisto; }
            set { fechaRegisto = value; }
        }

        public decimal DescGeneral { get; set; }

        private string nroComrpobantes;

        public string NroComrpobantes
        {
            get { return nroComrpobantes; }
            set { nroComrpobantes = value; }
        }

        public decimal MontoIva { get; set; }

        public string TipoPresupuesto {get;set; }
        public decimal BaseImponible { get; set; }
     
    }
}
