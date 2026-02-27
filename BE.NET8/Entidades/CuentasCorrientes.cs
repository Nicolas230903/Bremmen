using System;

namespace BE
{
    public class CuentasCorrientes
    {
        public int CuentaCorrienteProv_ID { get; set; }
        public int Proveedor_ID { get; set; }

        private int cuentaCorriente_ID;

        public int CuentaCorriente_ID
        {
            get { return cuentaCorriente_ID; }
            set { cuentaCorriente_ID = value; }
        }

        private int cliente_ID;

        public int Cliente_ID
        {
            get { return cliente_ID; }
            set { cliente_ID = value; }
        }

        public string TipoMovimineto { get; set; }
        public decimal Importe { get; set; }
        private int venta_ID;

        public int Venta_ID
        {
            get { return venta_ID; }
            set { venta_ID = value; }
        }

        private string nroVenta;

        public string NroVenta
        {
            get { return nroVenta; }
            set { nroVenta = value; }
        }

        private decimal debe;

        public decimal Debe
        {
            get { return debe; }
            set { debe = value; }
        }

        private decimal haber;

        public decimal Haber
        {
            get { return haber; }
            set { haber = value; }
        }

        private DateTime fechaRegistro;

        public DateTime FechaRegistro
        {
            get { return fechaRegistro; }
            set { fechaRegistro = value; }
        }


        private string codigoCliente;

        public string CodigoCliente
        {
            get { return codigoCliente; }
            set { codigoCliente = value; }
        }

        private string descripcion;

        public string Descripcion
        {
            get { return descripcion; }
            set { descripcion = value; }
        }

        private bool esOficial;

        public bool EsOficial
        {
            get { return esOficial; }
            set { esOficial = value; }
        }

        public string ExtImagen { get; set; }
        public byte[] ImgComprobante { get; set; }

    }
}
