using BE.Entidades;
using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BE;

namespace DAL.Mapers
{
    public class MP_NotaCredito
    {
        private readonly Acceso acc = new Acceso();

        #region Query

        private string UPDATE_ESTADO = @"UPDATE NotaCredito SET Estado = @Estado WHERE NotaCredito_ID = @ID";

        private string InsertCAE = @"UPDATE NotaCredito SET CAE = @CAE, 
        VencimientoCAE = @Vto, 
        NroNC = @Num,
        CbteHasta = @Num,
        CbteDesde = @Num,
        QrUrl = @QrUrl,
        PuntoVenta = @pvta, 
        FechaAutorizacion = @fecha,
        TipoComprobante = @cbte
        WHERE NotaCredito_ID = @ID";


        private string Get_Cliente_NC = @"SELECT C.CUIT,C.DNI,C.TipoDocumentoAfip,C.IvaSituacion FROM NotaCredito NC
        INNER JOIN Cliente C ON C.Cliente_ID = NC.Cliente_ID
        WHERE NC.NotaCredito_ID = @ID";

        private string GET_NC = @"SELECT 
            NC.Estado,
            NC.TipoNC,
            NC.NotaCredito_ID,
            NC.NroNC,
            NC.FechaNC,
            Cl.RazonSocial,
	        Cl.CUIT,
            STUFF(( 
                SELECT ', ' + CAST(Dv2.Producto_ID AS NVARCHAR) 
                FROM NotaCreditoDetalle Dv2 
                WHERE Dv2.NotaCredito_ID = NC.NotaCredito_ID 
                FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS Producto_IDs,
            STUFF((
                SELECT ', ' + P.Descripcion
                FROM NotaCreditoDetalle Dv2
                INNER JOIN Productos P ON P.Producto_ID = Dv2.Producto_ID
                WHERE Dv2.NotaCredito_ID = NC.NotaCredito_ID
                FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS Productos,
            STUFF((
                SELECT ', ' + CAST(Dv2.Cantidad AS NVARCHAR)
                FROM NotaCreditoDetalle Dv2
                WHERE Dv2.NotaCredito_ID = NC.NotaCredito_ID
                FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS Cantidades,
            SUM(ncd.Cantidad) AS TotalCantidad,
            SUM(pp.MontoIngresado + Pp.Vuelto) AS Pago,
	        Pp.Vuelto AS Vuelto,
            SUM(Ncd.ImporteAplicado) AS Total,
            Pp.FormaPago,
	        Nc.CAE,
	        NC.VencimientoCAE
        FROM 
            NotaCredito NC	
        INNER JOIN 
            Cliente Cl ON Cl.Cliente_ID = NC.Cliente_ID
        INNER JOIN 
            NotaCreditoDetalle Ncd ON Ncd.NotaCredito_ID = NC.NotaCredito_ID
          LEFT JOIN PresupuestoPago PP 
                ON PP.Operacion_ID = NC.NotaCredito_ID
               AND NC.TipoNC = 'Contado'
        WHERE NC.Estado = 'EMITIDO'
        GROUP BY 
            NC.Estado,NC.TipoNC,NC.NotaCredito_ID, NC.NroNC, NC.FechaNC, Cl.RazonSocial,Cl.CUIT,Pp.MontoIngresado,Pp.FormaPago,Nc.CAE,Nc.VencimientoCAE,Pp.Vuelto";

        private string GET_NC_X_ID = @"
        SELECT 
            NotaCredito_ID,
            Cliente_ID,
            FechaNC,
            Importe,
            NroNC,
            CodigoCliente,
            Observaciones,
            Caja_ID,
            PuntoVenta,
            TipoComprobante,
            CbteDesde,
            CbteHasta,
            CAE,
            VencimientoCAE,
            Estado,
            FechaAutorizacion,
            BaseImponible,
            MontoIva
        FROM NotasCredito
        WHERE NotaCredito_ID = @ncid";

        private string GET_DETALLE_NC_ID = @"SELECT 
            NCDetalle_ID,
            NotaCredito_ID,
            V.Venta_ID,
            ImporteAplicado,
			P.Producto_ID,
			P.Nombre,
            NDD.Descripcion,
			CAST(ImporteAplicado/ NULLIF(NDD.Cantidad,0) AS DECIMAL(10,2)) AS PrecioUnitario,
            FacturaTipo,
            FacturaPtoVta,
            FacturaNro,
            FacturaFecha,
            NDD.Cantidad,
            NotaDebito_ID,
            NDD.IvaPorcentaje,
            NDD.Deposito_ID,
			R.Nombre
        FROM NotaCreditoDetalle NDD
		INNER JOIN Venta V ON V.Venta_ID = NDD.Venta_ID
		INNER JOIN Productos P ON P.Producto_ID = NDD.Producto_ID
		INNER JOIN IVAS I ON I.IDIva = P.IdIva
		INNER JOIN Rubro R ON R.Rubro_ID = P.Rubro_ID
        WHERE NotaCredito_ID = @ncid";


        private string OBTENER_VENDEDOR = @"
        SELECT TOP 1
            C.RazonSocial,
            C.Telefono,
            V.Vendedor_ID,
            V.PorcentajeComision,
            V.Tipo,
            V.Telefono AS TelefonoVendedor,
            V.Nombre AS NombreVendedor,
            Vt.NroNC
        FROM Cliente C
        INNER JOIN Vendedores V ON V.Vendedor_ID = C.Vendedor_ID
        INNER JOIN NotaCredito Vt ON Vt.Cliente_ID = C.Cliente_ID
        WHERE C.Cliente_ID = @ClienteID
        ORDER BY 
            Vt.FechaNC DESC,
            Vt.NotaCredito_ID DESC";

        #endregion
        public int InsertNotaCredito(NotaCredito nc, DataTable detalle)
        {
            SqlParameter outputId = new SqlParameter("@NotaCredito_ID", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            SqlParameter[] sp = new SqlParameter[]
            {
            new SqlParameter("@Cliente_ID", nc.Cliente_ID),
            new SqlParameter("@FechaNC", nc.FechaNC),
            new SqlParameter("@Importe", nc.Importe),
            new SqlParameter("@CodigoCliente", nc.CodigoCliente),
            new SqlParameter("@Observaciones", nc.Observaciones ?? (object)DBNull.Value),
            new SqlParameter("@Caja_ID", nc.Caja_ID),
            new SqlParameter("@PuntoVenta", nc.PuntoVenta),
            new SqlParameter("@TipoComprobante", nc.TipoComprobante),
            new SqlParameter("@BaseImponible", nc.BaseImpinble),
            new SqlParameter("@MontoIva", nc.MontoIva),
            new SqlParameter("@Deposito", nc.Deposito), 
            new SqlParameter("@TipoNC",nc.TipoNC),
            new SqlParameter("@DetalleNC", detalle)
            {
                SqlDbType = SqlDbType.Structured,
                TypeName = "NotaCreditoDetalleType1"
            },
            outputId
            };

            acc.ObetenerDatos("InsertNotaCredito", sp);
            return (int)(outputId.Value == DBNull.Value ? 0 : outputId.Value);
        }

        public int ConfirmarNC(int ncid, int depositoId)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                 
                  new SqlParameter("@NotaCredito_ID",ncid),
            };

            return acc.Escribir("ConfirmarNotaCredito", sp);

        }


        public Clientes ObtenerVendedor(int clienteId)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@ClienteID",clienteId)
            };

            DataTable dt = acc.LeerQuery(OBTENER_VENDEDOR, sp);

            if (dt.Rows.Count == 0) return null;

            DataRow r = dt.Rows[0];

            return new Clientes
            {
                Vendedor_ID = Convert.ToInt32(r["Vendedor_ID"].ToString()),
                PorcentajeComisionVendedor = Convert.ToDecimal(r["PorcentajeComision"].ToString()),
                TipoVendedor = r["Tipo"].ToString(),
                RazonSocial = r["RazonSocial"].ToString(),
                Telefono = r["Telefono"].ToString(),
                TelefonoVendedor = r["TelefonoVendedor"].ToString(),
                NombreVendedor = r["NombreVendedor"].ToString(),
                NroComprobante = r["NroNC"].ToString()
            };

        }
        public int UpdateEstado(string estado, int id)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@ID",id),
                new SqlParameter("@Estado",estado)
            };

            return acc.EscribirQuery(UPDATE_ESTADO, sp);
        }

        public int InsertarCAE(int id, string cae, string vto, long num, string qr, string pvta, string cbteTipo,DateTime fecha)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@ID",id),
                new SqlParameter("@CAE",cae),
                new SqlParameter("@Vto",vto),
                new SqlParameter("@Num",num),
                new SqlParameter("@QrUrl",qr),
                new SqlParameter("@fecha",fecha),
                new SqlParameter("@pvta",pvta),
                new SqlParameter("@cbte",cbteTipo)

            };

            return acc.EscribirQuery(InsertCAE, sp);
        }

        public DataTable GetNC()
        {
            return acc.LeerQuery(GET_NC);
        }
        public DataTable GetClienteNC(int presid)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@ID",presid)
            };

            return acc.LeerQuery(Get_Cliente_NC, sp);
        }

        public DataTable GetFacturasPorCliente(int clienteId, string Tipoventa)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
            new SqlParameter("@Cliente_ID", clienteId),
            new SqlParameter("@TipoVenta",Tipoventa)
            };
            return acc.Leer("GetFacturasPorCliente", sp);
        }

        public DataTable GetDetalleFactura(int presupuestoId)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
            new SqlParameter("@Venta_ID", presupuestoId)
            };
            return acc.Leer("GetDetalleFactura", sp);
        }

        public NotaCredito ObtenerNC(int id)
        {
            SqlParameter[] sp = new SqlParameter[]
           {
                new SqlParameter("@ncid",id)
           };

            DataTable dt = acc.LeerQuery(GET_NC_X_ID, sp);

            if (dt.Rows.Count == 0)
                return null;

            DataRow row = dt.Rows[0];

            return new NotaCredito
            {
                NotaCredito_ID = (int)row["NotaCredito_ID"],
                Cliente_ID = (int)row["Cliente_ID"],
                FechaNC = (DateTime)row["FechaNC"],
                Importe = (decimal)row["Importe"],
                NroNC = row["NroNC"].ToString(),
                CodigoCliente = row["CodigoCliente"].ToString(),
                Observaciones = row["Observaciones"].ToString(),
                Caja_ID = (int)row["Caja_ID"],
                PuntoVenta = (int)row["PuntoVenta"],
                TipoComprobante = (int)row["TipoComprobante"],
                CbteHasta = row["CbteHasta"].ToString(),
                BaseImpinble = (decimal)row["BaseImponible"],
                MontoIva = (decimal)row["MontoIva"]
            };
        }


        public DataTable GetDetalleNCXId(int ncid)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@ncid",ncid)
            };
            return acc.LeerQuery(GET_DETALLE_NC_ID, sp);
        }
    }
}
