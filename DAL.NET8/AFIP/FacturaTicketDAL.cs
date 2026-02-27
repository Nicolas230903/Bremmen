using BE.Afip;
using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.AFIP
{
    public class FacturaTicketDAL
    {
        private Acceso acc = new Acceso();

        #region Query

        private readonly string GET_NC_DETALLE = @"
        BEGIN
            SET NOCOUNT ON;
            select 
                ncd.Producto_ID,
                pr.Descripcion,
                pr.Codigo,
		        pr.Nombre,
                ncd.Cantidad,
                ncd.ImporteAplicado,
		        ncd.IvaPorcentaje,
		        pr.Nombre as Rubro
            FROM NotaCreditoDetalle ncd
            INNER JOIN Productos pr ON ncd.Producto_ID = pr.Producto_ID
            WHERE ncd.NotaCredito_ID =1036
        END";

        private readonly string GET_NC_TICKET = @"BEGIN
	        SET NOCOUNT ON;
	
	        SELECT
		        NC.NotaCredito_ID,
                e.Nombre AS EmpresaNombre,
                e.CUIT AS EmpresaCuit,
                e.Direccion AS EmpresaDireccion,
                e.Telefono,
                e.Email,
                e.CondicionIva,
                e.IIBB,
                e.InicioActividades,
                c.Nombre + ' ' + c.Apellido AS ClienteNombre,
                c.CUIT AS ClienteCuit,
                c.Direccion,
                c.IvaSituacion,
                NC.Importe AS Total,
                NC.MontoIva AS IVA,
                (NC.Importe - NC.MontoIva) AS SubTotal, 
                NC.CAE,
                NC.VencimientoCAE,
                NC.QrUrl,
                NC.PuntoVenta,
                NC.NroNC,
                NC.TipoComprobante,
                PP.FormaPago,
		        NC.TipoNC
            FROM NotaCredito NC
            INNER JOIN Cliente c 
                ON NC.Cliente_ID = c.Cliente_ID
            LEFT JOIN PresupuestoPago PP 
                ON PP.Operacion_ID = NC.NotaCredito_ID
		        AND NC.TipoNC = 'Contado'   -- 🔹 Solo une si es contado
            CROSS JOIN Empresa e
            WHERE NC.NotaCredito_ID = @ID;
        END";

        private readonly string GET_ND_DETALLE = @"
        BEGIN
            SET NOCOUNT ON;
            select 
	            nd.NotaDebito_ID,
	            nd.Observaciones AS ProductoNombre,
                
	            ndd.ImporteAplicado
            FROM NotaDebitoDetalle ndd
		    INNER JOIN NotaDebito ND ON ND.NotaDebito_ID = ndd.NotaDebito_ID
            WHERE ndd.NotaDebito_ID = @ID
        END";

        private readonly string GET_ND_TICKET = @"BEGIN
	        SET NOCOUNT ON;
	
	        SELECT
		        ND.NotaDebito_ID,
                e.Nombre AS EmpresaNombre,
                e.CUIT AS EmpresaCuit,
                e.Direccion AS EmpresaDireccion,
                e.Telefono,
                e.Email,
                e.CondicionIva,
                e.IIBB,
                e.InicioActividades,
                c.Nombre + ' ' + c.Apellido AS ClienteNombre,
                c.CUIT AS ClienteCuit,
                c.Direccion,
                c.IvaSituacion,
                ND.Importe AS Total,
                ND.MontoIva AS IVA,
                (ND.Importe - ND.MontoIva) AS SubTotal, 
                ND.CAE,
                ND.VtoCAE,
                ND.QrUrl,
                ND.PuntoVenta,
                ND.NroComprobante,
                ND.TipoComprobante,
                PP.FormaPago,
		        ND.TipoND
            FROM NotaDebito ND
            INNER JOIN Cliente c 
                ON ND.Cliente_ID = c.Cliente_ID
            LEFT JOIN PresupuestoPago PP 
                ON PP.Operacion_ID = ND.NotaDebito_ID
		        AND ND.TipoND = 'Contado'   -- 🔹 Solo une si es contado
            CROSS JOIN Empresa e
            WHERE ND.NotaDebito_ID = @ID;
        END";

        #endregion
        public BE.Afip.FacturaTicket ObtenerFactura(int presupuestoId)
        {
            BE.Afip.FacturaTicket factura = new BE.Afip.FacturaTicket();

            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Venta_ID", presupuestoId)
            };

            DataTable dt = acc.Leer("GetFacturaTicket", sp);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                factura.Operacion_ID = presupuestoId;
                factura.EmpresaNombre = row["EmpresaNombre"].ToString();
                factura.EmpresaCuit = row["EmpresaCuit"].ToString();
                factura.EmpresaDireccion = row["EmpresaDireccion"].ToString();
                factura.IIBB = row["IIBB"].ToString();
                factura.InicioActividades = Convert.ToDateTime(row["InicioActividades"]);
                factura.FormaPago = row["FormaPago"].ToString();
                int puntoVenta = Convert.ToInt32(row["PuntoVenta"]);
                int nroComprobante = Convert.ToInt32(row["NroComprobante"]);
                factura.TipoVenta = row["TipoVenta"].ToString();
                factura.NroComprobante = $"{puntoVenta:D4}-{nroComprobante:D8}";
                factura.CbteTipo = row["CbteTipo"].ToString();
                factura.CondicionIVA = row["CondicionIva"].ToString();
                factura.ClienteDireecion = row["Direccion"].ToString();
                factura.ClienteIVA = row["IvaSituacion"].ToString();
                factura.ClienteNombre = row["ClienteNombre"].ToString();
                factura.ClienteCuit = row["ClienteCuit"].ToString();
                factura.DescuentoGenerar = Convert.ToDecimal(row["DescuentoGeneralPorc"]);
                factura.SubTotal = Convert.ToDecimal(row["SubTotal"]);
                factura.Total = Convert.ToDecimal(row["Total"]);
                factura.IVA = Convert.ToDecimal(row["IVA"]);
                factura.CAE = row["CAE"].ToString();
                factura.VtoCAE = Convert.ToDateTime(row["VtoCAE"]);
                factura.QrUrl = row["QrUrl"].ToString();
            }

            // Obtener detalle
            SqlParameter[] spDetalle = { new SqlParameter("@Venta_ID", presupuestoId) };
            DataTable detalle = acc.Leer("GetFacturaDetalle", spDetalle);
            foreach (DataRow d in detalle.Rows)
            {
                factura.Detalles.Add(new FacturaDetalle
                {
                    Producto_ID = Convert.ToInt32(d["Producto_ID"].ToString()),
                    Nombre = d["Nombre"].ToString(),
                    Descripcion = d["Descripcion"].ToString(),
                    Codigo = d["Codigo"].ToString(),
                    Cantidad = Convert.ToInt32(d["Cantidad"]),
                    PrecioUnitario = Convert.ToDecimal(d["PrecioUnitario"].ToString()),
                    IvaPorcentaje = Convert.ToDecimal(d["IvaPorcentaje"].ToString()),
                    DescuentoPorc = Convert.ToDecimal(d["Descuento"].ToString()),
                    Categoria = d["Rubro"].ToString(),
                    Total = Convert.ToDecimal(d["Total"])
                });
            }

            return factura;
        }

        public BE.Afip.FacturaTicket ObtenerNC(int Ncid)
        {
            BE.Afip.FacturaTicket factura = new BE.Afip.FacturaTicket();

            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@ID", Ncid)
            };

            DataTable dt = acc.LeerQuery(GET_NC_TICKET, sp);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                factura.Operacion_ID = Ncid;
                factura.EmpresaNombre = row["EmpresaNombre"].ToString();
                factura.EmpresaCuit = row["EmpresaCuit"].ToString();
                factura.EmpresaDireccion = row["EmpresaDireccion"].ToString();
                factura.IIBB = row["IIBB"].ToString();
                factura.InicioActividades = Convert.ToDateTime(row["InicioActividades"]);
                factura.FormaPago = row["FormaPago"].ToString();
                int puntoVenta = Convert.ToInt32(row["PuntoVenta"]);
                int nroComprobante = Convert.ToInt32(row["NroNC"]);
                factura.TipoVenta = row["TipoNC"].ToString();
                factura.NroComprobante = $"{puntoVenta:D4}-{nroComprobante:D8}";
                factura.CbteTipo = row["TipoComprobante"].ToString();
                factura.CondicionIVA = row["CondicionIva"].ToString();
                factura.ClienteDireecion = row["Direccion"].ToString();
                factura.ClienteIVA = row["IvaSituacion"].ToString();
                factura.ClienteNombre = row["ClienteNombre"].ToString();
                factura.ClienteCuit = row["ClienteCuit"].ToString();
                factura.SubTotal = Convert.ToDecimal(row["SubTotal"]);
                factura.Total = Convert.ToDecimal(row["Total"]);
                factura.IVA = Convert.ToDecimal(row["IVA"]);
                factura.CAE = row["CAE"].ToString();
                factura.VtoCAE = Convert.ToDateTime(row["VencimientoCAE"]);
                factura.QrUrl = row["QrUrl"].ToString();
            }

            // Obtener detalle
            SqlParameter[] spDetalle = { new SqlParameter("@ID", Ncid) };
            DataTable detalle = acc.LeerQuery(GET_NC_DETALLE, spDetalle);
            foreach (DataRow d in detalle.Rows)
            {
                factura.Detalles.Add(new FacturaDetalle
                {
                    Nombre = d["Nombre"].ToString(),
                    Descripcion = d["Descripcion"].ToString(),
                    Cantidad = Convert.ToInt32(d["Cantidad"]),
                    Total = Convert.ToDecimal(d["ImporteAplicado"]),
                    IvaPorcentaje = Convert.ToInt32(d["IvaPorcentaje"]),
                    Categoria = d["Rubro"].ToString(),
                    Codigo = d["Codigo"].ToString()
                });
            }

            return factura;
        }

        public BE.Afip.FacturaTicket ObtenerND(int NDid)
        {
            BE.Afip.FacturaTicket factura = new BE.Afip.FacturaTicket();

            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@ID", NDid)
            };

            DataTable dt = acc.LeerQuery(GET_ND_TICKET, sp);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                factura.Operacion_ID = NDid;
                factura.EmpresaNombre = row["EmpresaNombre"].ToString();
                factura.EmpresaCuit = row["EmpresaCuit"].ToString();
                factura.EmpresaDireccion = row["EmpresaDireccion"].ToString();
                factura.IIBB = row["IIBB"].ToString();
                factura.InicioActividades = Convert.ToDateTime(row["InicioActividades"]);
                factura.FormaPago = row["FormaPago"].ToString();
                int puntoVenta = Convert.ToInt32(row["PuntoVenta"]);
                int nroComprobante = Convert.ToInt32(row["NroComprobante"]);
                factura.TipoVenta = row["TipoND"].ToString();
                factura.NroComprobante = $"{puntoVenta:D4}-{nroComprobante:D8}";
                factura.CbteTipo = row["TipoComprobante"].ToString();
                factura.CondicionIVA = row["CondicionIva"].ToString();
                factura.ClienteDireecion = row["Direccion"].ToString();
                factura.ClienteIVA = row["IvaSituacion"].ToString();
                factura.ClienteNombre = row["ClienteNombre"].ToString();
                factura.ClienteCuit = row["ClienteCuit"].ToString();
                factura.SubTotal = Convert.ToDecimal(row["SubTotal"]);
                factura.Total = Convert.ToDecimal(row["Total"]);
                factura.IVA = Convert.ToDecimal(row["IVA"]);
                factura.CAE = row["CAE"].ToString();
                factura.VtoCAE = Convert.ToDateTime(row["VtoCAE"]);
                factura.QrUrl = row["QrUrl"].ToString();
            }

            // Obtener detalle
            SqlParameter[] spDetalle = { new SqlParameter("@ID", NDid) };
            DataTable detalle = acc.LeerQuery(GET_ND_DETALLE, spDetalle);
            foreach (DataRow d in detalle.Rows)
            {
                factura.Detalles.Add(new FacturaDetalle
                {
                    Nombre = d["ProductoNombre"].ToString(),
                    //Cantidad = Convert.ToInt32(d["Cantidad"]),
                    Total = Convert.ToDecimal(d["ImporteAplicado"]),
                });
            }

            return factura;
        }


    }
}
