using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE.NET8.PlantillasPDF
{
    public class PresupuestoData
    {
        //COMPROBANTES
        public string TipoComp { get; set; }
        public string Letra { get; set; }
        public string Cobasico { get; set; }
        public string PtoVenta { get; set; }
        public string Numero { get; set; }
        public string Fecha { get; set; }
        public string CondVenta { get; set; }

        public string QR {  get; set; }

        //EMPRESA

        public string DireccionEmpresa {  get; set; }
        public string NombreEmpresa {  get; set; }
        public string CuitEmpresa { get; set; }
        public string CondIvaEmpresa { get; set; }
        public string IIBB {  get; set; }
        public string InicioActEmpresa { get; set; }


        //CLIENTES
        public string ClienteRsocial { get; set; }
        public string ClienteDocumento { get; set; }
        public string ClienteDireccion { get; set; }
        public string ClienteTelefono { get; set; }
        public string ClienteCp {  get; set;}
        public string ClienteCondIva { get; set; }

        //TOTALES
        public decimal Subtotal { get; set; }
        public decimal DescuentoGeneral { get; set; }
        public decimal Total { get; set; }
        public decimal IvaMonto {  get; set; }
        public string CAE {  get; set; }
        public string VtoCae { get; set; }
        public string FormaPago {  get; set; }
        public List<ItemData> Items { get; set; }
    }

    public class ItemData
    {
        public int Producto_ID { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Codigo { get; set; }
        public string Categoria { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal IvaPorcentaje { get; set; }
        public decimal IvaImporte { get; set; }
        public decimal DescuentoPorc { get; set; }
        public decimal DescuentoImporte { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Total { get; set; }
    }
}
