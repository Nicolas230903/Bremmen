using BE.Compras;
using BE.Contabilidad;
using BE.Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BE;

namespace DAL.Compras
{
    public class MP_ReciboPago
    {
        private readonly Acceso acc = new Acceso();

        #region Queys

        private readonly string GET_COMPRAS = @"
        WITH Comprobantes AS (
            SELECT 
                C.Compra_ID AS Operacion_ID,
                'Compra' AS Tipo,
                C.NroComprobante,
                C.Fecha,
                C.Total
            FROM Compras C
            WHERE C.Proveedor_ID = 2
              AND C.Estado = 'EMITIDO'
              AND C.TipoPago = 'Credito'
        )
        SELECT 
            C.Operacion_ID,
            C.Tipo,
            C.NroComprobante,
            C.Fecha,
            C.Total,
            ISNULL(SUM(CASE WHEN RP.Estado = 'EMITIDO' THEN RPD.ImporteAplicado ELSE 0 END), 0) AS Pagado,
            C.Total - ISNULL(SUM(CASE WHEN RP.Estado = 'EMITIDO' THEN RPD.ImporteAplicado ELSE 0 END), 0) AS Pendiente,
            CASE 
                WHEN C.Total - ISNULL(SUM(CASE WHEN RP.Estado = 'EMITIDO' THEN RPD.ImporteAplicado ELSE 0 END), 0) = 0 THEN 'Cancelado'
                WHEN ISNULL(SUM(CASE WHEN RP.Estado = 'EMITIDO' THEN RPD.ImporteAplicado ELSE 0 END), 0) = 0 THEN 'Pendiente'
                ELSE 'Parcial'
            END AS Estado
        FROM Comprobantes C
        LEFT JOIN ReciboPagoDetalle RPD ON C.Operacion_ID = RPD.Operacion_ID
        LEFT JOIN ReciboPago RP ON RPD.Recibo_ID = RP.Recibo_ID
        GROUP BY 
            C.Operacion_ID,
            C.Tipo,
            C.NroComprobante,
            C.Fecha,
            C.Total
        HAVING 
            C.Total - ISNULL(SUM(CASE WHEN RP.Estado = 'EMITIDO' THEN RPD.ImporteAplicado ELSE 0 END), 0) > 0
        ORDER BY C.Fecha;";


        #endregion

        public int InsertReciboPago(ReciboPago rp, DataTable detalle, int cajaid)
        {
            SqlParameter outputId = new SqlParameter("@Recibo_ID", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Proveedor_ID", rp.Proveedor_ID),
                new SqlParameter("@Fecha", rp.Fecha),
                new SqlParameter("@Importe", rp.ImporteTotal),
                //new SqlParameter("@NroRecibo", rc.NroRecibo),
                new SqlParameter("@CodigoProveedor", rp.CodigoProveedor),
                new SqlParameter("@Observaciones", rp.Observaciones ?? (object)DBNull.Value),
                new SqlParameter("@DetalleRecibo", detalle),
                new SqlParameter("@Caja_ID",cajaid),
                outputId
            };

            acc.Escribir("InsertReciboPago", sp);
            return (int)(outputId.Value == DBNull.Value ? 0 : outputId.Value);
        }


        public DataTable GetComprasPendientes(int proveedorId)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Proveedor_ID",proveedorId)
            };

            return acc.LeerQuery(GET_COMPRAS, sp);
        }

        public int GuardarReciboSinDetalle(ReciboPago rp, int cajaId, int? usuarioId)
        {
            int reciboid;

            string qryUltimo = @"SELECT MAX(NroRecibo) FROM ReciboPago";
            object ultimoObj = acc.ObetenerDatosQuery(qryUltimo);

            int num = 1;

            if (ultimoObj != null && ultimoObj != DBNull.Value)
            {
                num = int.Parse(ultimoObj.ToString().Substring(3)) + 1;
            }

            string nroRecibo = $"RP-{num:00000}";

            string qryRecibo = @"  INSERT INTO ReciboPago
                    (Proveedor_ID, Fecha, ImporteTotal, NroRecibo, Estado, Observaciones, Caja_ID, Usuario_ID)
                    VALUES
                    (@Proveedor_ID, @Fecha, @ImporteTotal, @NroRecibo, 'EMITIDO', @Obs, @Caja_ID, @Usuario_ID);

                    SELECT SCOPE_IDENTITY();";


            SqlParameter[] sp =
            {
                new SqlParameter("@Proveedor_ID",rp.Proveedor_ID),
                new SqlParameter("@Fecha",rp.Fecha),
                new SqlParameter("@ImporteTotal",rp.Importe),
                new SqlParameter("@NroRecibo",nroRecibo),
                new SqlParameter("@Obs",rp.Observaciones),
                new SqlParameter("@Caja_ID",cajaId),
                new SqlParameter("@Usuario_ID", (object)usuarioId ?? DBNull.Value)
            };

            var reciboID = acc.ObetenerDatosQuery(qryRecibo, sp);

            reciboid = Convert.ToInt32(reciboID);

            string qryCC = @"INSERT INTO CuentasCorrientesProveedores
                    (Proveedor_ID, FechaRegistro, Descripcion, Debe, Haber, ReciboPago_ID)
                    VALUES
                    (@Proveedor_ID, @Fecha, @Descripcion, @Debe, 0, @ReciboPago_ID);";

            SqlParameter[] PS =
            {
                new SqlParameter("@Proveedor_ID",rp.Proveedor_ID),
                new SqlParameter("@Fecha",rp.Fecha),
                new SqlParameter("@Debe",rp.Importe),
                new SqlParameter("@ReciboPago_ID",reciboid),
                new SqlParameter("@Descripcion", $"RC-SI-{nroRecibo}")
            };

            acc.EscribirQuery(qryCC, PS);

            return reciboid;
        }

        public void AnularRecibo(int reciboId)
        {
            string qry = @"
                UPDATE ReciboPago
                SET Estado = 'ANULADO'
                WHERE Recibo_ID = @ReciboId";

                    SqlParameter[] p =
                    {
                new SqlParameter("@ReciboId", reciboId)
            };

            acc.EscribirQuery(qry, p);
        }
    }
}
