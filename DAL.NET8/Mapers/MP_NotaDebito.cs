using BE.Entidades;
using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using BE;

namespace DAL.Mapers
{
    public class MP_NotaDebito
    {
        private readonly Acceso acc = new Acceso();

        #region Querys
        private readonly string GET_FACTURAS_CLIENTES = @" 
            SELECT 
            V.Venta_ID,
            V.NroComprobante,
            V.FechaRegistro,
            V.Total,
            V.PuntoVenta,
            V.CbteTipo AS TipoComprobante,
            V.NroComprobante AS FacturaNro,
            V.FechaRegistro AS FacturaFecha,

            -- 👇 Solo sumo las ND que estén EMITIDAS
            ISNULL(SUM(CASE WHEN ND.Estado = 'EMITIDO' THEN ndd.ImporteAplicado ELSE 0 END),0) AS TotalNdAplicadas,

            -- 👇 Total + ND aplicadas emitidas
            V.Total + ISNULL(SUM(CASE WHEN ND.Estado = 'EMITIDO' THEN ndd.ImporteAplicado ELSE 0 END),0) AS Pendiente

        FROM Venta V
        LEFT JOIN NotaDebitoDetalle ndd ON V.Venta_ID = ndd.Venta_ID
        LEFT JOIN NotaDebito ND ON ND.NotaDebito_ID = ndd.NotaDebito_ID

        WHERE V.Cliente_ID = @Cliente_ID
          AND V.Estado = 'EMITIDO' 
          AND V.TipoVenta = @TipoVenta

        GROUP BY V.Venta_ID, V.NroComprobante, V.FechaRegistro, 
                 V.Total, V.PuntoVenta, V.CbteTipo

        HAVING (
            V.Total + ISNULL(SUM(CASE WHEN ND.Estado = 'EMITIDO' THEN ndd.ImporteAplicado ELSE 0 END),0)
        ) > 0";

        private string UPDATE_ESTADO = @"UPDATE NotaDebito SET Estado = @Estado WHERE NotaDebito_ID = @ID";

        private string InsertCAE = @"UPDATE NotaDebito SET CAE = @CAE, 
        VtoCAE = @Vto, 
        NroND = @Num,
        NroComprobante = @Num,
        QrUrl = @QrUrl,
        PuntoVenta = @pvta, 
        FacturaFecha = @fecha,
        TipoComprobante = @cbte
        WHERE NotaDebito_ID = @ID";

        private string GET_ND = @"
        SELECT 
            ND.Estado,
            ND.TipoND,
            ND.NotaDebito_ID,
            ND.NroComprobante,
            nd.FechaND,
            Cl.RazonSocial,
            Cl.CUIT,
            ND.Observaciones,
            SUM(pp.MontoIngresado + Pp.Vuelto) AS Pago,
            Pp.Vuelto AS Vuelto,
            SUM(ndd.ImporteAplicado) AS Total,
            Pp.FormaPago,
            ND.CAE,
            ND.VtoCAE
        FROM 
            NotaDebito ND
        INNER JOIN 
            Cliente Cl ON Cl.Cliente_ID = ND.Cliente_ID
        INNER JOIN 
            NotaDebitoDetalle ndd ON ndd.NotaDebito_ID = ND.NotaDebito_ID
          LEFT JOIN PresupuestoPago PP 
                ON PP.Operacion_ID = Nd.NotaDebito_ID
               AND Nd.TipoND = 'Contado'
        WHERE ND.Estado = 'EMITIDO'
        GROUP BY 
            ND.Estado,ND.TipoND,ND.NotaDebito_ID, ND.NroComprobante,nd.Observaciones, ND.FechaND, Cl.RazonSocial,Cl.CUIT,Pp.MontoIngresado,Pp.FormaPago,nd.CAE,ND.VtoCAE,Pp.Vuelto";

        private string Get_Cliente_ND = @"SELECT C.CUIT,C.DNI,C.TipoDocumentoAfip,C.IvaSituacion FROM NotaDebito ND
        INNER JOIN Cliente C ON C.Cliente_ID = ND.Cliente_ID
        WHERE ND.NotaDebito_ID = @ID";

        private string OBTENER_VENDEDOR = @"
        SELECT TOP 1
            C.RazonSocial,
            C.Telefono,
            V.Vendedor_ID,
            V.PorcentajeComision,
            V.Tipo,
            V.Telefono AS TelefonoVendedor,
            V.Nombre AS NombreVendedor,
            Vt.NroND
        FROM Cliente C
        INNER JOIN Vendedores V ON V.Vendedor_ID = C.Vendedor_ID
        INNER JOIN NotaDebito Vt ON Vt.Cliente_ID = C.Cliente_ID
        WHERE C.Cliente_ID = @ClienteID
        ORDER BY 
            Vt.FechaND DESC,
            Vt.NotaDebito_ID DESC;";

        private string GET_ND_X_ID = @" SELECT 
         NotaDebito_ID,
         Cliente_ID,
         FechaND,
         Importe,
         NroND,
         CodigoCliente,
         Observaciones,
         Caja_ID,
         PuntoVenta,
         TipoComprobante,
         CAE,
         VtoCAE,
         Estado,
         BaseImponible,
         MontoIva
     FROM NotaDebito
     WHERE NotaDebito_ID = @ndid;";

        private string GET_DETALLE_ND_ID = @" SELECT 
            NotaDebitoDetalle_ID,
            ND.NotaDebito_ID,
            Venta_ID,
			ND.Observaciones AS Descripcion,
            ImporteAplicado,
            FacturaTipo,
            FacturaPtoVta,
            FacturaNro,
            ND.FacturaFecha,
            IvaPorcentaje,
            Deposito_ID
        FROM NotaDebitoDetalle NDD
		inner join NotaDebito ND ON ND.NotaDebito_ID = NDD.NotaDebito_ID
        WHERE ND.NotaDebito_ID = @ndid";

        #endregion

        public int InsertNotaDebito(NotaDebito nd, DataTable detalle)
        {
            SqlParameter outputId = new SqlParameter("@NotaDebito_ID", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            SqlParameter[] sp = new SqlParameter[]
            {
            new SqlParameter("@Cliente_ID", nd.Cliente_ID),
            new SqlParameter("@FechaND", nd.FechaND),
            new SqlParameter("@Importe", nd.Importe),
            new SqlParameter("@CodigoCliente", nd.CodigoCliente),
            new SqlParameter("@Observaciones",  nd.Observaciones ?? (object)DBNull.Value),
            new SqlParameter("@Caja_ID", nd.Caja_ID),
            new SqlParameter("@PuntoVenta", nd.PuntoVenta),
            new SqlParameter("@TipoComprobante", nd.TipoComprobante),
            new SqlParameter("@BaseImponible", nd.BaseImponible),
            new SqlParameter("@MontoIva", nd.MontoIva),
            new SqlParameter("@TipoND", nd.TipoND),
            new SqlParameter("@DetalleNota", detalle)
            {
                SqlDbType = SqlDbType.Structured,
                TypeName = "DetalleNotaDebitoType"
            },
            outputId
            };

            acc.ObetenerDatos("InsertNotaDebito", sp);
            return (int)(outputId.Value == DBNull.Value ? 0 : outputId.Value);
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
                NroComprobante = r["NroND"].ToString()
            };

        }
        public int ConfirmarND(int ndid)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@NotaDebito_ID",ndid)
            };

            return acc.Escribir("ConfirmarNotaDebito", sp);
        }

        public DataTable GetFacturasClientes(int clienteid,string tipoND)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Cliente_ID",clienteid),
                new SqlParameter("@TipoVenta",tipoND)
            };

            return acc.LeerQuery(GET_FACTURAS_CLIENTES,sp);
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

        public int InsertarCAE(int id, string cae, string vto, long num, string qr, string pvta, string cbteTipo)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@ID",id),
                new SqlParameter("@CAE",cae),
                new SqlParameter("@Vto",vto),
                new SqlParameter("@Num",num),
                new SqlParameter("@QrUrl",qr),
                new SqlParameter("@fecha",DateTime.Now),
                new SqlParameter("@pvta",pvta),
                new SqlParameter("@cbte",cbteTipo)

            };

            return acc.EscribirQuery(InsertCAE, sp);
        }

        public DataTable GetDetalleNDXId(int ndid)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@ndid",ndid)
            };
            return acc.LeerQuery(GET_DETALLE_ND_ID, sp);
        }

        public DataTable GetND()
        {
            return acc.LeerQuery(GET_ND);
        }

        public DataTable GetClienteND(int presid)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@ID",presid)
            };

            return acc.LeerQuery(Get_Cliente_ND, sp);
        }

        public NotaDebito ObtenerND(int id)
        {
            SqlParameter[] sp = new SqlParameter[]
           {
                new SqlParameter("@ncid",id)
           };

            DataTable dt = acc.LeerQuery(GET_ND_X_ID, sp);

            if (dt.Rows.Count == 0)
                return null;

            DataRow row = dt.Rows[0];

            return new NotaDebito
            {
                NotaDebito_ID = (int)row["NotaDebito_ID"],
                Cliente_ID = (int)row["Cliente_ID"],
                FechaND = (DateTime)row["FechaND"],
                Importe = (decimal)row["Importe"],
                NroND = row["NroND"].ToString(),
                CodigoCliente = row["CodigoCliente"].ToString(),
                Observaciones = row["Observaciones"].ToString(),
                Caja_ID = (int)row["Caja_ID"],
                PuntoVenta = (int)row["PuntoVenta"],
                TipoComprobante = (int)row["TipoComprobante"],
                BaseImponible = (decimal)row["BaseImponible"],
                MontoIva = (decimal)row["MontoIva"]
            };
        }

    }
}
