using BE;
using BE.Contabilidad;
using BE.Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Linq;
//using System.Management.Instrumentation;
using System.Text;
using System.Threading.Tasks;
using BE.Compras;

namespace DAL.Mapers
{
    public class MP_Recibo
    {

        private readonly Acceso acc = new Acceso();

        #region Querys
        private readonly string GET_FACTURAS_PENDIENTES = @"
      WITH Comprobantes AS (
    -- Facturas
    SELECT 
        V.Venta_ID AS Operacion_ID,
        'Factura' AS Tipo,
        CAST(V.NroComprobante AS NVARCHAR(50)) AS NroComprobante,
        V.FechaRegistro,
        V.Total
    FROM Venta V
    WHERE V.Cliente_ID = @Cliente_ID
      AND V.Estado = 'EMITIDO'
      AND V.TipoVenta = 'Credito'

    UNION ALL

    -- Notas de Débito
    SELECT 
        ND.NotaDebito_ID AS Operacion_ID,
        'Nota Débito' AS Tipo,
        CAST(ND.NroComprobante AS NVARCHAR(50)) AS NroComprobante,
        ND.FechaND AS FechaRegistro,
        ND.Importe AS Total
    FROM NotaDebito ND
    WHERE ND.Cliente_ID = @Cliente_ID
      AND ND.Estado = 'EMITIDO'
      AND ND.TipoND = 'Credito'
)
SELECT 
    C.Operacion_ID,
    C.Tipo,
    C.NroComprobante,
    C.FechaRegistro,

    C.Total - ISNULL(NC.TotalNC,0) AS Total,

    ISNULL(SUM(
        CASE 
            WHEN R.Estado = 'EMITIDO' 
            THEN RD.ImporteAplicado 
            ELSE 0 
        END
    ), 0) AS Pagado,

    (C.Total - ISNULL(NC.TotalNC,0))
      - ISNULL(SUM(
            CASE 
                WHEN R.Estado = 'EMITIDO' 
                THEN RD.ImporteAplicado 
                ELSE 0 
            END
        ), 0) AS Pendiente,

    CASE 
        WHEN (C.Total - ISNULL(NC.TotalNC,0))
             - ISNULL(SUM(
                    CASE 
                        WHEN R.Estado = 'EMITIDO' 
                        THEN RD.ImporteAplicado 
                        ELSE 0 
                    END
               ), 0) = 0 THEN 'Cancelado'
        WHEN ISNULL(SUM(
                CASE 
                    WHEN R.Estado = 'EMITIDO' 
                    THEN RD.ImporteAplicado 
                    ELSE 0 
                END
            ), 0) = 0 THEN 'Pendiente'
        ELSE 'Parcial'
    END AS Estado

FROM Comprobantes C
LEFT JOIN ReciboDetalle RD 
    ON C.Operacion_ID = RD.Operacion_ID
LEFT JOIN Recibo R 
    ON RD.Recibo_ID = R.Recibo_ID

OUTER APPLY (
    SELECT SUM(NC.Importe) AS TotalNC
    FROM NotaCredito NC
    INNER JOIN NotaCreditoDetalle NCD 
        ON NCD.NotaCredito_ID = NC.NotaCredito_ID
    WHERE NC.Cliente_ID = @Cliente_ID
      AND NC.Estado = 'EMITIDO'
      AND NC.TipoNC = 'Credito'
      AND (
            (C.Tipo = 'Factura' AND NCD.Venta_ID = C.Operacion_ID)
         OR (C.Tipo = 'Nota Débito' AND NCD.NotaDebito_ID = C.Operacion_ID)
      )
) NC

GROUP BY
    C.Operacion_ID,
    C.Tipo,
    C.NroComprobante,
    C.FechaRegistro,
    C.Total,
    NC.TotalNC

HAVING
    (C.Total - ISNULL(NC.TotalNC,0))
    - ISNULL(SUM(
        CASE 
            WHEN R.Estado = 'EMITIDO' 
            THEN RD.ImporteAplicado 
            ELSE 0 
        END
    ), 0) > 0

ORDER BY C.FechaRegistro;
";

        private readonly string GET_SALDO_CUENTA_CORRIENTE = @"
            SELECT ISNULL(SUM(Debe) - SUM(Haber), 0) AS Saldo
            FROM CuentasCorrientes
            WHERE Cliente_ID = @Cliente_ID;
        ";

        private string ANULAR_RECIBO = @" SET NOCOUNT ON;

        BEGIN TRY
            BEGIN TRANSACTION;

            -- Validar que esté emitido
            IF NOT EXISTS (SELECT 1 FROM Recibo WHERE Recibo_ID = @Recibo_ID AND Estado = 'EMITIDO')
            BEGIN
                RAISERROR('El recibo no existe o ya está anulado.', 16, 1);
                ROLLBACK TRANSACTION;
                RETURN;
            END

            -- Actualizar estado
            UPDATE Recibo
            SET Estado = 'ANULADO',
                UsuarioAnulacion = @Usuario,
                FechaAnulacion = GETDATE()
            WHERE Recibo_ID = @Recibo_ID;

            UPDATE MovimientoCaja
             SET TipoMovimiento = 'ANULADO'
            WHERE Operacion_ID = @Recibo_ID;

            COMMIT TRANSACTION;
        END TRY
        BEGIN CATCH
            ROLLBACK TRANSACTION;
            THROW;
        END CATCH";

        private string MODIFICAR_RECIBO = @"
             SET NOCOUNT ON;

        BEGIN TRY
            BEGIN TRANSACTION;

            -- Validar que esté emitido
            IF NOT EXISTS (SELECT 1 FROM Recibo WHERE Recibo_ID = @Recibo_ID AND Estado = 'EMITIDO')
            BEGIN
                RAISERROR('El recibo no existe o ya está anulado.', 16, 1);
                ROLLBACK TRANSACTION;
                RETURN;
            END

            -- Actualizar estado
            UPDATE Recibo
            SET Importe = @Importe,
                FechaRecibo = @Fecha
            WHERE Recibo_ID = @Recibo_ID;

            UPDATE ReciboDetalle
               SET 
                  ImporteAplicado = @Importe
            WHERE Recibo_ID = @Recibo_ID;

            UPDATE MovimientoCaja
             SET Monto = @Importe
            WHERE Operacion_ID = @Recibo_ID;

            UPDATE CuentasCorrientes
              SET Haber = @Importe,
                  FechaRegistro = @Fecha
            WHERE Recibo_ID = @Recibo_ID;

            COMMIT TRANSACTION;
        END TRY
        BEGIN CATCH
            ROLLBACK TRANSACTION;
            THROW;
        END CATCH
        ";

        private string GET_RECIBO = @"select TOP 1 NroRecibo,V.NroComprobante,R.FechaRecibo,R.Importe,C.RazonSocial,R.Observaciones FROM ReciboDetalle RD
INNER JOIN Venta V ON V.Venta_ID = RD.Operacion_ID
INNER JOIN Recibo R ON R.Recibo_ID = RD.Recibo_ID
INNER JOIN Cliente C ON C.Cliente_ID = R.Cliente_ID
WHERE R.Cliente_ID = @id
ORDER BY
R.FechaRecibo DESC,
R.Recibo_ID DESC";
        #endregion

        public Recibo GetRecibo(int id)
        {
           
            SqlParameter[] sp = new SqlParameter[]
            {
            new SqlParameter("@id",id)
            };

            DataTable dt = acc.LeerQuery(GET_RECIBO, sp);

            if (dt.Rows.Count == 0) return null;

            DataRow r = dt.Rows[0];

            return new Recibo
            {
                Observaciones = r["Observaciones"].ToString(),
                NroRecibo = r["NroRecibo"].ToString(),
                FechaRecibo = Convert.ToDateTime(r["FechaRecibo"].ToString()),
                Importe = Convert.ToDecimal(r["Importe"].ToString()),
                ClienteRs = r["RazonSocial"].ToString(),
                NroVenta = r["NroComprobante"].ToString()         
            };

            
        }

        public void AnularRecibo(int reciboId)
        {
            string qry = @"
                UPDATE Recibo
                SET Estado = 'ANULADO'
                WHERE Recibo_ID = @ReciboId";

            SqlParameter[] p =
            {
                new SqlParameter("@ReciboId", reciboId)
            };

            acc.EscribirQuery(qry, p);
        }

        public int GuardarReciboSinDetalle(Recibo rp)
        {
            int reciboid;

            string qryUltimo = @"SELECT MAX(NroRecibo) FROM Recibo";
            object ultimoObj = acc.ObetenerDatosQuery(qryUltimo);

            int num = 1;

            if (ultimoObj != null && ultimoObj != DBNull.Value)
            {
                num = int.Parse(ultimoObj.ToString().Substring(3)) + 1;
            }

            string nroRecibo = $"R-{num:00000}";

            string qryRecibo = @"  INSERT INTO Recibo
                    (Cliente_ID, FechaRecibo, Importe, NroRecibo, Estado, Observaciones)
                    VALUES
                    (@Cliente_ID, @Fecha, @ImporteTotal, @NroRecibo, 'EMITIDO', @Obs);

                    SELECT SCOPE_IDENTITY();";


            SqlParameter[] sp =
            {
                new SqlParameter("@Cliente_ID",rp.Cliente_ID),
                new SqlParameter("@Fecha",rp.FechaRecibo),
                new SqlParameter("@ImporteTotal",rp.Importe),
                new SqlParameter("@NroRecibo",nroRecibo),
                new SqlParameter("@Obs",rp.Observaciones),          
            };

            var reciboID = acc.ObetenerDatosQuery(qryRecibo, sp);

            reciboid = Convert.ToInt32(reciboID);

            string qryCC = @"INSERT INTO CuentasCorrientes
                    (Cliente_ID, FechaRegistro, Descripcion, Debe, Haber, Recibo_ID)
                    VALUES
                    (@Cliente_ID, @Fecha, @Descripcion, 0, @Haber, @Recibo_ID);";

            SqlParameter[] PS =
            {
                new SqlParameter("@Cliente_ID",rp.Cliente_ID),
                new SqlParameter("@Fecha",rp.FechaRecibo),
                new SqlParameter("@Haber",rp.Importe),
                new SqlParameter("@Recibo_ID",reciboid),
                new SqlParameter("@Descripcion", $"RC-SI-{nroRecibo}")
            };

            acc.EscribirQuery(qryCC, PS);

            return reciboid;
        }

        public void VerificarAjusteRecibo(DateTime fechaRecibo, decimal importe, string referencia)
        {

            SqlParameter[] sp =
            {
                new SqlParameter("@FechaRecibo",fechaRecibo),
                new SqlParameter("@Importe",importe),
                new SqlParameter("@Porcentaje",5),
                new SqlParameter("@Referencia",referencia)
            };

            acc.Escribir("SP_VerificarAjusteRecibo",sp);  
        }

        public int InsertRecibo(Recibo rc, DataTable detalle,int cajaid)
        {
            SqlParameter outputId = new SqlParameter("@Recibo_ID", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Cliente_ID", rc.Cliente_ID),
                new SqlParameter("@FechaRecibo", rc.FechaRecibo),
                new SqlParameter("@Importe", rc.Importe),
                //new SqlParameter("@NroRecibo", rc.NroRecibo),
                new SqlParameter("@CodigoCliente", rc.CodigoCliente),
                new SqlParameter("@Observaciones", rc.Observaciones ?? (object)DBNull.Value),
                new SqlParameter("@DetalleRecibo", detalle),
                new SqlParameter("@Caja_ID",cajaid),
                outputId
            };

            acc.ObetenerDatos("InsertRecibo", sp);
            return (int)(outputId.Value == DBNull.Value ? 0 : outputId.Value);
        }

        public int ModificarRecibo(int ReciboID, decimal monto, DateTime Fecha)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Recibo_ID",ReciboID),
                new SqlParameter("@Importe",monto),
                new SqlParameter("@Fecha",Fecha)
            };

            return acc.EscribirQuery(MODIFICAR_RECIBO,sp);
        }
        public int AnularRecibo(int reciboid, int userid)
        {
            SqlParameter[] sp = new SqlParameter[]
          {
                new SqlParameter("@Recibo_ID", reciboid),
                new SqlParameter("@Usuario", userid)
          };

            return acc.EscribirQuery(ANULAR_RECIBO, sp);
        }

        public decimal GetSaldoCuentaCorriente(int clienteId)
        {
            SqlParameter[] sp = new SqlParameter[] { new SqlParameter("@Cliente_ID", clienteId) };
            DataTable dt = acc.LeerQuery(GET_SALDO_CUENTA_CORRIENTE, sp);
            if (dt.Rows.Count == 0 || dt.Rows[0]["Saldo"] == DBNull.Value)
                return 0;
            return Convert.ToDecimal(dt.Rows[0]["Saldo"]);
        }

        public DataTable GetFacturasPendientes(int clienteid)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Cliente_ID",clienteid)
            };

            return acc.LeerQuery(GET_FACTURAS_PENDIENTES, sp); 
        }
        public DataTable GetRecibo(string nroventa)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@NroVenta",nroventa)
            };
            return acc.Leer("GetRecibo", sp);
        }
    

        public DataTable GetRecibos(int clienteid)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Cliente_ID",clienteid)
            };

            return acc.Leer("GetRecibos",sp);
        }

        public int UpdateRecibo(Recibo rc)
        {
            SqlParameter[] sp = new SqlParameter[]{
                new SqlParameter("@ReciboID",rc.Recibo_ID),
                //new SqlParameter("@EsOficial",rc.EsOficial),
                //new SqlParameter("@MontoRecibo",rc.MontoRecibo)
            };

            return acc.Escribir("UpdateRecibo", sp);
        }
    }
}
