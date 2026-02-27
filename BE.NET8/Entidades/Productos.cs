using System;

namespace BE
{
    public class Productos
    {
        private int producto_ID;

        public int Producto_ID
        {
            get { return producto_ID; }
            set { producto_ID = value; }
        }
        private string codigo;

        public string Codigo
        {
            get { return codigo; }
            set { codigo = value; }
        }
        private string nombre;

        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }
        private string descripcion;


        public string Descripcion
        {
            get { return descripcion; }
            set { descripcion = value; }
        }
   
        public decimal Stock { get; set; }
        public int Proveedor_ID { get; set; }
        private bool activo;

        public bool Activo
        {
            get { return activo; }
            set { activo = value; }
        }
        private DateTime fechaCreacion;

        public DateTime FechaCreacion
        {
            get { return fechaCreacion; }
            set { fechaCreacion = value; }
        }
        private decimal precioCosto;

        public decimal PrecioCosto
        {
            get { return precioCosto; }
            set { precioCosto = value; }
        }
      
       
        private int rubro_ID;

        public int Rubro_ID
        {
            get { return rubro_ID; }
            set { rubro_ID = value; }
        }
        private byte[] imagen;

        public byte[] Imagen
        {
            get { return imagen; }
            set { imagen = value; }
        }

        public string CodBarras { get; set; }

        public string ExtencionImagen { get; set; }

        public decimal Utilidad { get; set; }

        public int IdIva {  get; set; }

        public decimal PorcentajeX10 { get; set; }
        public decimal PorcentajeX20 { get; set; }
        public decimal PorcentajeX25 { get; set; }
        public decimal PorcentajeX50 { get; set; }
        public decimal PorcentajeX100 { get; set; }
        public decimal PorcentajeXBulto { get; set; }
        public decimal PrecioX10 { get; set; }
        public decimal PrecioX20 { get; set; }
        public decimal PrecioX25 { get; set; }
        public decimal PrecioX50 { get; set; }
        public decimal PrecioX100 { get; set; }
        public decimal PrecioXBulto { get; set; }
        public decimal PrecioXUnidad { get; set; }
        public int Deposito { get; set; }

        public decimal Descuento { get; set; }
        public decimal PrecioLista { get; set; }
        public decimal StockMinimo {  get; set; }

        public decimal PorcentajeIva { get; set; }

    }
}
