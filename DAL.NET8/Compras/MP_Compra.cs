using BE.Compras;
using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace DAL.Compras
{
    public class MP_Compra
    {
        private readonly Acceso acc = new Acceso();

        #region querys
        private readonly string GET_COMPRAS = @"
        SELECT 
            C.Estado,
            C.TipoPago,
            C.Compra_ID,
            C.NroComprobante,
            C.Fecha,
            Pr.Nombre,
            Pr.CUIT,
            STUFF(( 
                SELECT ', ' + CAST(Dv2.Producto_ID AS NVARCHAR) 
                FROM CompraDetalle Dv2 
                WHERE Dv2.Compra_ID = C.Compra_ID 
                FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS Producto_IDs,
            STUFF((
                SELECT ', ' + P.Descripcion
                FROM CompraDetalle Dv2
                INNER JOIN Productos P ON P.Producto_ID = Dv2.Producto_ID
                WHERE Dv2.Compra_ID = C.Compra_ID
                FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS Productos,
            STUFF((
                SELECT ', ' + CAST(Dv2.Cantidad AS NVARCHAR)
                FROM CompraDetalle Dv2
                WHERE Dv2.Compra_ID = c.Compra_ID
                FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS Cantidades,
            SUM(Dc.Cantidad) AS TotalCantidad,
            Pp.MontoIngresado AS Pago,
            SUM(Pp.MontoIngresado - Pp.MontoVenta) AS Vuelto,
            SUM(Dc.Subtotal) AS Total,
            Pp.FormaPago
        FROM 
            Compras C
        INNER JOIN 
            Proveedores Pr ON Pr.Proveedor_ID = C.Proveedor_ID
        INNER JOIN 
            CompraDetalle Dc ON Dc.Compra_ID = C.Compra_ID
          LEFT JOIN PresupuestoPago PP 
                ON PP.Operacion_ID = C.Compra_ID
               AND C.TipoPago = 'Contado'
        WHERE C.Estado = 'EMITIDO'
        GROUP BY 
            C.Estado,C.TipoPago,C.Compra_ID, C.NroComprobante, C.Fecha, Pr.Nombre,Pr.CUIT,Pp.MontoIngresado,Pp.FormaPago";
        #endregion

        public int InsertCompra(Compra compra, DataTable detalleCompra)
        {
            SqlParameter[] parametros = new SqlParameter[]
            {
                new SqlParameter("@Proveedor_ID", compra.Proveedor_ID),
                new SqlParameter("@Fecha", compra.Fecha),
                new SqlParameter("@Importe", compra.Total),
                new SqlParameter("@Usuario_ID", compra.Usuario_ID),
                new SqlParameter("@PtoVta", compra.PtoVta),
                new SqlParameter("@Neto", compra.Neto),
                new SqlParameter("@MontoIva", compra.MontoIva),
                new SqlParameter("@CodigoProveedor", compra.codigo),
                new SqlParameter("@TipoPago", compra.TipoPago),
                new SqlParameter("@DetalleCompra", detalleCompra)
                {
                    SqlDbType = SqlDbType.Structured,
                    TypeName = "dbo.DetalleCompraType1" // 👈 tu TVP
                },
                new SqlParameter("@Compra_ID", SqlDbType.Int) { Direction = ParameterDirection.Output }
            };

            acc.ObetenerDatos("InsertCompra", parametros);

            return Convert.ToInt32(parametros[10].Value); // Devuelve Compra_ID
        }

        // ConfirmarCompra
        public void ConfirmarCompra(int compraId, string codigoProveedor)
        {
            SqlParameter[] parametros = new SqlParameter[]
            {
                new SqlParameter("@Compra_ID", compraId),
  
                new SqlParameter("@CodigoProveedor", codigoProveedor)
            };

            acc.Escribir("ConfirmarCompra", parametros);
        }
   
        public DataTable GetCompras()
        {
            return acc.LeerQuery(GET_COMPRAS);
        }

        public DataTable MontoComprasPorFecha(DateTime fechaInicio, DateTime fechaFin)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@FechaInicio", fechaInicio),
                new SqlParameter("@FechaFin", fechaFin)
            };
            return acc.Leer("ObtenerComprasPorfecha", sp);
        }

        public DataTable ComprasPorFecha(DateTime fechaInicio, DateTime fechaFin)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@FechaInicio", fechaInicio),
                new SqlParameter("@FechaFin", fechaFin)
            };
            return acc.Leer("ObtenerDetallesComprasPorfecha", sp);
        }

    }
}
