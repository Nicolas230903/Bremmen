using BE;
using BE.Entidades;
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Dynamic;
using BE.Afip;
//using System.Runtime.InteropServices.WindowsRuntime;

namespace DAL.Mapers
{
    public class MP_Venta
    {

        private readonly Acceso acc = new Acceso();

        #region Querys

        private string InsertCAE = @"UPDATE Venta SET CAE = @CAE, 
        VtoCae = @Vto, 
        NroComprobante = @Num,
        QrUrl = @QrUrl,
        PuntoVenta = @pvta, 
        CbteTipo = @cbte
        WHERE Venta_ID = @ID";

        private string Get_Facturas = @"
        SELECT 
            V.Estado,
            V.TipoVenta,
            V.Venta_ID,
            V.NroComprobante,
            V.FechaRegistro,
            Cl.RazonSocial,
            Cl.CUIT,

            STUFF((
                SELECT ', ' + CAST(Dv2.Producto_ID AS NVARCHAR)
                FROM Detalle_Venta Dv2
                WHERE Dv2.Venta_ID = V.Venta_ID
                FOR XML PATH(''), TYPE
            ).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS Producto_IDs,

            STUFF((
                SELECT ', ' + P.Nombre
                FROM Detalle_Venta Dv2
                JOIN Productos P ON P.Producto_ID = Dv2.Producto_ID
                WHERE Dv2.Venta_ID = V.Venta_ID
                FOR XML PATH(''), TYPE
            ).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS Productos,
            STUFF((
                        SELECT ', ' + CAST(Dv2.Cantidad AS NVARCHAR)
                        FROM Detalle_Venta Dv2
                        WHERE Dv2.Venta_ID = V.Venta_ID
                        FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS Cantidades,
            SUM(Dv.Cantidad) AS TotalCantidad,
            PP.Pago,
            SUM(Dv.Total) AS Total,
	        pp.Vuelto,
            PP.FormaPago,
            V.CAE,
            V.VtoCae

        FROM Venta V
        JOIN Cliente Cl ON Cl.Cliente_ID = V.Cliente_ID
        JOIN Detalle_Venta Dv ON Dv.Venta_ID = V.Venta_ID

        LEFT JOIN (
            SELECT 
                Operacion_ID,
                SUM(MontoIngresado + Vuelto) AS Pago,
                MAX(FormaPago) AS FormaPago,
		        Vuelto
            FROM PresupuestoPago
            GROUP BY Operacion_ID,Vuelto
        ) PP ON PP.Operacion_ID = V.Venta_ID

        WHERE V.Estado = 'EMITIDO'

        GROUP BY 
            V.Estado, V.TipoVenta, V.Venta_ID,
            V.NroComprobante, V.FechaRegistro,
            Cl.RazonSocial, Cl.CUIT,
            PP.Pago, PP.FormaPago,PP.Vuelto,
            V.CAE, V.VtoCae;
        ";

        private string Get_Tickets = @"
          SELECT 
            V.Estado,
            V.TipoVenta,
            V.Venta_ID,
            V.NroComprobante,
            V.FechaRegistro,
            Cl.RazonSocial,
            Cl.CUIT,

            STUFF((
                SELECT ', ' + CAST(Dv2.Producto_ID AS NVARCHAR)
                FROM Detalle_Venta Dv2
                WHERE Dv2.Venta_ID = V.Venta_ID
                FOR XML PATH(''), TYPE
            ).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS Producto_IDs,

            STUFF((
                SELECT ', ' + P.Nombre
                FROM Detalle_Venta Dv2
                JOIN Productos P ON P.Producto_ID = Dv2.Producto_ID
                WHERE Dv2.Venta_ID = V.Venta_ID
                FOR XML PATH(''), TYPE
            ).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS Productos,
            STUFF((
                        SELECT ', ' + CAST(Dv2.Cantidad AS NVARCHAR)
                        FROM Detalle_Venta Dv2
                        WHERE Dv2.Venta_ID = V.Venta_ID
                        FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS Cantidades,
            SUM(Dv.Cantidad) AS TotalCantidad,
            PP.Pago,
            SUM(Dv.Total) AS Total,
	        pp.Vuelto,
            PP.FormaPago,
            V.CAE,
            V.VtoCae

        FROM Venta V
        JOIN Cliente Cl ON Cl.Cliente_ID = V.Cliente_ID
        JOIN Detalle_Venta Dv ON Dv.Venta_ID = V.Venta_ID

        LEFT JOIN (
            SELECT 
                Operacion_ID,
                SUM(MontoIngresado + Vuelto) AS Pago,
                MAX(FormaPago) AS FormaPago,
		        Vuelto
            FROM PresupuestoPago
            GROUP BY Operacion_ID,Vuelto
        ) PP ON PP.Operacion_ID = V.Venta_ID

        WHERE V.Estado IN('EMITIDO','TICKETEADO')

        GROUP BY 
            V.Estado, V.TipoVenta, V.Venta_ID,
            V.NroComprobante, V.FechaRegistro,
            Cl.RazonSocial, Cl.CUIT,
            PP.Pago, PP.FormaPago,PP.Vuelto,
            V.CAE, V.VtoCae;
        ";

        private string Get_Cliente_Fact = @"SELECT C.CUIT,C.DNI,C.TipoDocumentoAfip,C.IvaSituacion FROM Venta V
        INNER JOIN Cliente C ON C.Cliente_ID = V.Cliente_ID
        WHERE V.Venta_ID = @ID";

        private string UPDATE_TICKETEADO = @"UPDATE Venta SET Estado = @Estado WHERE Venta_ID = @ID";

        private string GET_EMPRESA = @"SELECT * FROM Empresa";

        private string OBTENER_VENTA_POR_ID = @"SELECT * FROM Venta WHERE Venta_ID = @ID";

        private string OBTENER_DETALLE_VENTA_POR_ID = @"SELECT * FROM Detalle_Venta WHERE Venta_ID = @Venta_ID";

        private string OBTENER_PENDIENTES = @" SELECT 
            Venta_ID,
            Cliente_ID,
            FechaRegistro,
            NroComprobante,
            Neto,
            MontoIva,
            Total,
            TipoVenta
        FROM Venta
        WHERE Estado = 'PENDIENTE'
        ORDER BY FechaRegistro ASC";

        private string OBTENER_VENDEDOR = @"
        SELECT TOP 1
            C.RazonSocial,
            C.Telefono,
            C.CUIT,
            C.Direccion,
            V.Vendedor_ID,
            V.PorcentajeComision,
            V.Tipo,
            V.Telefono AS TelefonoVendedor,
            V.Nombre AS NombreVendedor,
            Vt.NroComprobante
        FROM Cliente C
        INNER JOIN Vendedores V ON V.Vendedor_ID = C.Vendedor_ID
        INNER JOIN Venta Vt ON Vt.Cliente_ID = C.Cliente_ID
        WHERE C.Cliente_ID = @ClienteID
        ORDER BY 
            Vt.FechaRegistro DESC,
            Vt.Venta_ID DESC;";

        private string GET_FORMAS_PAGOS_TICKET = @"SELECT FormaPago, MontoIngresado FROM PresupuestoPago WHERE Operacion_ID = @VentaID";

        private string Get_Prod_Print = @"SELECT 
         P.Producto_ID,
         P.Codigo,
         CASE
			WHEN P.Producto_Id IN (32,33) 
				THEN Dv.Descripcion
			ELSE P.Nombre
		 END AS Descripcion,
         P.Nombre,
         Dv.Cantidad,
         CAST(Dv.Total / NULLIF(Dv.Cantidad,0) AS DECIMAL(10,2)) AS PrecioUnitario,
         Dv.Total,
	     Dv.DescuentoLineaPorc AS Descuento,
         Dv.IvaPorcentaje,
         R.Nombre AS Rubro
     FROM Detalle_Venta Dv
     INNER JOIN Productos P ON P.Producto_ID = Dv.Producto_ID
     INNER JOIN IVAS I ON I.IdIVA = P.IdIVA
     INNER JOIN Rubro R ON R.Rubro_ID = P.Rubro_ID
             WHERE Dv.Venta_ID = @VentaID;";

        private string GET_VENTA_ID = @"SELECT NroComprobante, Total, DescuentoGeneralPorc ,Cliente_ID, FechaRegistro FROM Venta WHERE Venta_ID = @id";
            #endregion

        public DataTable GetPendientes()
        {
            return acc.LeerQuery(OBTENER_PENDIENTES);
        }


        public void ImportarStaging(DataTable dt)
        {
            acc.BulkInsert("Venta_Staging", dt);
        }
        public DataSet EjecutarImportacionConResultado(int cajaId)
        {
            return acc.LeerConResultados(
                "ImportarVentasDesdeStaging",
                new SqlParameter[]
                {
            new SqlParameter("@Caja_ID", cajaId)
                }
            );
        }

        public DataTable GetProdPrint(int ventaid)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@VentaID",ventaid)
            };

            return acc.LeerQuery(Get_Prod_Print, sp);
        }

        public Venta GetVentaXID(int ventaid)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@id",ventaid)
            };

            DataTable dt = acc.LeerQuery(GET_VENTA_ID, sp);

            if (dt.Rows.Count == 0) return null;

            DataRow r = dt.Rows[0];

            return new Venta
            {
                Total = Convert.ToDecimal(r["Total"].ToString()),
                DescGeneral = Convert.ToDecimal(r["DescuentoGeneralPorc"].ToString()),
                NroComrpobantes = r["NroComprobante"].ToString(),
                FechaRegisto = Convert.ToDateTime(r["FechaRegistro"].ToString()),
                Cliente_ID = Convert.ToInt32(r["Cliente_ID"].ToString())
            };
        }

        public Clientes ObtenerVendedor(int clienteId)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@ClienteID",clienteId)
            };

            DataTable dt = acc.LeerQuery(OBTENER_VENDEDOR,sp);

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
                NroComprobante = r["NroComprobante"].ToString(),
                Direccion = r["Direccion"].ToString(),
                CUIT = r["CUIT"].ToString()
            };

        }

        public int ObtenerCorrelativo()
        {
            object result = acc.ObetenerDatos("ObtenerCorrelativoVenta");

            if (result != null && result != DBNull.Value)
            {
                string valor = result.ToString(); // "VT-00016"

                // Extraer solo números
                string soloNumero = new string(valor.Where(char.IsDigit).ToArray());

                if (int.TryParse(soloNumero, out int correlativo))
                {
                    return correlativo; // 16
                }
            }

            return 0;
        }

        public int InsertarVenta(Venta vt, DataTable DetalleVenta, int cajaid)
        {
            SqlParameter outputId = new SqlParameter("@Venta_ID", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Cliente_ID",vt.Cliente_ID),
                new SqlParameter("@FechaRegistro",vt.FechaRegisto),
                new SqlParameter("@Importe",vt.Total),
                new SqlParameter("@Caja_ID",cajaid),
                new SqlParameter("@Observaciones", vt.Observacion ?? (object)DBNull.Value),
                new SqlParameter("@PuntoVenta",vt.PuntoVenta),
                new SqlParameter("@Neto",vt.Neto),
                new SqlParameter("@BaseImponible",vt.BaseImponible),
                new SqlParameter("@MontoIva",vt.MontoIva),
                new SqlParameter("@DescuentoGeneralPorc",vt.DescGeneral),
                new SqlParameter("@CargaFinan",vt.CargaFinanciera),
                new SqlParameter("@TipoVenta",vt.TipoVenta),
                new SqlParameter("@DetalleVenta", DetalleVenta),
                outputId
            
            };

            acc.Escribir("InsertVenta", sp);
            return (int)(outputId.Value == DBNull.Value ? 0 : outputId.Value);
        }

        public DataTable GetCAEInfo(int ventaId)
        {
            string query = "SELECT CAE FROM Venta WHERE Venta_ID = @id";
            SqlParameter[] parametros = { new SqlParameter("@id", ventaId) };
            return acc.LeerQuery(query, parametros);
        }


        public int ConvertirPresAVenta(int PresId, int cajaId)
        {
            SqlParameter outputId = new SqlParameter("@Venta_ID", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Presupuesto_ID",PresId),
                new SqlParameter("@Caja_ID",cajaId),
                outputId
            };

            acc.Escribir("ConvertirPresupuestoAVenta", sp);
            return (int)outputId.Value;
        }

        public Venta ObtenerVentaPorId(int idventa)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@ID",idventa)
            };

          DataTable dt = acc.LeerQuery(OBTENER_VENTA_POR_ID, sp);

            if (dt.Rows.Count == 0) return null;

            DataRow row = dt.Rows[0];

            return new Venta
            {
                Venta_ID = idventa,
                Cliente_ID = Convert.ToInt32(row["Cliente_ID"]),
                FechaRegisto = Convert.ToDateTime(row["FechaRegistro"]),
                Neto = Convert.ToDecimal(row["Neto"]),
                Total = Convert.ToDecimal(row["Total"]),
                MontoIva = Convert.ToDecimal(row["MontoIva"]),
                //Deposito = row["Deposito"] != DBNull.Value ? Convert.ToInt32(row["Deposito"]) : 0,
                TipoVenta = row["TipoVenta"].ToString()
            };
        }

        public DataTable ObtenerDetalleVenta(int ventaId)
        {
            SqlParameter[] sp = new SqlParameter[]
             {
                new SqlParameter("@Venta_ID",ventaId)
             };

            return acc.LeerQuery(OBTENER_DETALLE_VENTA_POR_ID, sp);
        }

        public DataTable GetFpTicket(int ventaId)
        {
            SqlParameter[] sp = new SqlParameter[]
             {
                new SqlParameter("@VentaID",ventaId)
             };

            return acc.LeerQuery(GET_FORMAS_PAGOS_TICKET, sp);
        }

        public int ConfirmarVenta(int Ventaid, string codigocliente)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                
                  new SqlParameter("@Venta_ID",Ventaid),
                  new SqlParameter("@CodigoCliente",codigocliente)
            };

            return acc.Escribir("ConfirmarVenta", sp);
           
        }

        public void InsertarFormaPago(FormaPago fp, string tipoMovimiento, int cajaId)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Operacion_ID", fp.Operacion_ID),
                new SqlParameter("@FormaPago", fp.Metodo),
                new SqlParameter("@MontoI", fp.MontoIngresado),
                new SqlParameter("@MontoV", fp.MontoVenta),
                new SqlParameter("@cupon", fp.Cupon),
                new SqlParameter("@Cuotas", (object)fp.Cuotas ?? DBNull.Value),
                new SqlParameter("@ValorCuota", (object)fp.ValorCuota ?? DBNull.Value),
                new SqlParameter("@OperacionTipo", tipoMovimiento),
                new SqlParameter("@Vuelto", fp.Vuelto),
                new SqlParameter("@Caja_ID", cajaId)
            };

            acc.Escribir("InsertFormaPago", sp);
        }

        public object ObtenerCorelativo()
        {
            return acc.ObetenerDatos("ObtenerCorrelativoVenta");
        }

        public int UpdateEstado(string estado,int id)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@ID",id),
                new SqlParameter("@Estado",estado)
            };

            return acc.EscribirQuery(UPDATE_TICKETEADO, sp);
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
                new SqlParameter("@pvta",pvta),
                new SqlParameter("@cbte",cbteTipo)

            };

            return acc.EscribirQuery(InsertCAE, sp);
        }

        public DataTable GetEmpresa()
        {
            return acc.LeerQuery(GET_EMPRESA);
        }
        public DataTable GetFacturas()
        {
            return acc.LeerQuery(Get_Facturas);
        }

        public DataTable GetTickets()
        {
            return acc.LeerQuery(Get_Tickets);
        }


        public DataTable GetClienteFac(int presid)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@ID",presid)
            };

            return acc.LeerQuery(Get_Cliente_Fact, sp);
        }

        public DataTable GetVentas(string NroComprobante)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@NroComprobante", NroComprobante),
            };

            return acc.Leer("GetVenta", sp);
        }
        public DataTable GetVenta()
        {
            return acc.Leer("GetVentas");
        }

 
        public DataTable GetArchivosVenta(int venta_Id)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Venta_ID",venta_Id)
            };

            return acc.Leer("GetArchivosVentas", sp);
        }

        public DataTable ventasPorFecha(DateTime fechaInicio, DateTime fechaFin)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@FechaInicio", fechaInicio),
                new SqlParameter("@FechaFin", fechaFin)
            };
            return acc.Leer("ObtenerDetallesVentasPorFecha", sp);
        }


        public DataTable VentaPorFechayCliente(DateTime fechaInicio, DateTime fechaFin, int Cliente_ID)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@FechaInicio", fechaInicio),
                new SqlParameter("@FechaFin", fechaFin),
                new SqlParameter("@Cliente_ID", Cliente_ID)
            };
            return acc.Leer("ObtenerDetallesVentasPorFechaYCliente", sp);
        }
    }
}
