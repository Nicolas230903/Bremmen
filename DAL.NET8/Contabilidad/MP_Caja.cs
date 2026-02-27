using BE.Contabilidad;
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Contabilidad
{
    public class MP_Caja
    {
        private readonly Acceso con = new Acceso();

        #region Querys

        private readonly string INSERT_MOV_CAJA = @"INSERT INTO MovimientoCaja 
                     (Caja_ID, TipoMovimiento, FormaPago, Monto, Descripcion, Operacion_ID)
                     VALUES (@Caja_ID, @TipoMovimiento, @FormaPago, @Monto, @Descripcion, @Operacion_ID)";

        private readonly string CERRAR_CAJA = @"
          UPDATE Caja 
          SET FechaCierre = GETDATE(),
              -- 🔹 Solo se suma el efectivo
            SaldoFinal = SaldoInicial +
             ISNULL((
                 SELECT SUM(
                     CASE 
                         WHEN m.FormaPago = 'EFECTIVO' AND m.TipoMovimiento IN ('VENTA','INGRESO') THEN m.Monto
                         WHEN m.FormaPago = 'EFECTIVO' AND m.TipoMovimiento = 'EGRESO' THEN -m.Monto
                     END
                 )
                 FROM MovimientoCaja m
                 WHERE m.Caja_ID = Caja.Caja_ID
              ),0),
              Estado = 'CERRADA',

              -- 🔹 Lo que contó el cajero
              EfectivoContado = @EfectivoContado,

              -- 🔹 Diferencia entre lo contado y lo esperado (solo efectivo)
             Diferencia = @EfectivoContado - (
                    SaldoInicial + ISNULL((
                        SELECT SUM(
                            CASE 
                                WHEN m.FormaPago = 'EFECTIVO' AND m.TipoMovimiento IN ('VENTA','INGRESO') THEN m.Monto
                                WHEN m.FormaPago = 'EFECTIVO' AND m.TipoMovimiento = 'EGRESO' THEN -m.Monto
                            END
                        )
                        FROM MovimientoCaja m
                        WHERE Caja_ID = @Caja_ID
                    ),0)
                ),

              -- 🔹 Rentabilidad del día (ventas sin IVA - costos)
             Rentabilidad = (
                   SELECT ISNULL(SUM((dv.Total) - (dv.Cantidad * p.PrecioCosto)),0)
                    FROM Venta V
                    INNER JOIN Detalle_Venta dv ON dv.Venta_ID = V.Venta_ID
                    INNER JOIN Productos p ON p.Producto_ID = dv.Producto_ID
                   WHERE V.Caja_ID = Caja.Caja_ID AND V.TipoVenta = 'Contado'
               )
          WHERE Caja_ID = @Caja_ID;";


        private readonly string GET_MOVIMIENTOS_CAJA = @"SELECT * FROM MovimientoCaja WHERE Caja_ID = @Caja_ID";

        private readonly string GET_TOTALES = @"
        SELECT 
            ISNULL(SUM(
                CASE 
                    WHEN m.FormaPago = 'EFECTIVO' AND m.TipoMovimiento IN ('VENTA','INGRESO') THEN m.Monto
                    WHEN m.FormaPago = 'EFECTIVO' AND m.TipoMovimiento = 'EGRESO' THEN -m.Monto
                END
            ), 0) + c.SaldoInicial AS TotalEfectivo,

            ISNULL(SUM(
                CASE 
                    WHEN m.FormaPago = 'TRANSFERENCIA' AND m.TipoMovimiento IN ('VENTA','INGRESO') THEN m.Monto
                    WHEN m.FormaPago = 'TRANSFERENCIA' AND m.TipoMovimiento = 'EGRESO' THEN -m.Monto
                END
            ), 0) AS TotalTransferencia,

            ISNULL(SUM(
                CASE 
                    WHEN m.FormaPago = 'DÉBITO' AND m.TipoMovimiento IN ('VENTA','INGRESO') THEN m.Monto
                    WHEN m.FormaPago = 'DÉBITO' AND m.TipoMovimiento = 'EGRESO' THEN -m.Monto
                END
            ), 0) AS TotalDebito,

            ISNULL(SUM(
                CASE 
                    WHEN m.FormaPago = 'CRÉDITO' AND m.TipoMovimiento IN ('VENTA','INGRESO') THEN m.Monto
                    WHEN m.FormaPago = 'CRÉDITO' AND m.TipoMovimiento = 'EGRESO' THEN -m.Monto
                END
            ), 0) AS TotalCredito,

            ISNULL(SUM(
                CASE 
                    WHEN m.FormaPago = 'QR' AND m.TipoMovimiento IN ('VENTA','INGRESO') THEN m.Monto
                    WHEN m.FormaPago = 'QR' AND m.TipoMovimiento = 'EGRESO' THEN -m.Monto
                END
            ), 0) AS TotalQR,

            (
            SELECT ISNULL(SUM(
                (dv.Total) - (dv.Cantidad * p.PrecioCosto)  
            ),0) AS Rentabilidad
            FROM Venta v
            INNER JOIN Detalle_Venta dv ON dv.Venta_ID = v.Venta_ID
            INNER JOIN Productos p ON p.Producto_ID = dv.Producto_ID
            WHERE v.Caja_ID = C.Caja_ID AND V.TipoVenta = 'Contado'
            ) AS Rentabilidad

        FROM Caja c
        LEFT JOIN MovimientoCaja m ON m.Caja_ID = c.Caja_ID
        WHERE c.Caja_ID = @Caja_ID
        GROUP BY c.SaldoInicial,c.Caja_ID;";

        private readonly string GET_CAJAS = @"
        SELECT C.Caja_ID,
               CAST(C.Caja_ID AS VARCHAR(10)) + ' - ' 
               + CONVERT(VARCHAR(10), C.FechaApertura, 103) 
               + ' / ' + ISNULL(CONVERT(VARCHAR(10), C.FechaCierre, 103), 'ABIERTA') 
               + ' - Usuario: ' + U.Nombre AS Descripcion
        FROM Caja C
        INNER JOIN Usuarios U ON C.UsuarioID = U.UserID
        ORDER BY C.FechaApertura DESC;";



        #endregion

        public int AbrirCaja(decimal saldoInicial, int usuarioId, int numeroCaja)
        {
            SqlParameter[] parametros = new SqlParameter[]
            {
            new SqlParameter("@NumeroCaja", numeroCaja),
            new SqlParameter("@SaldoInicial", saldoInicial),
            new SqlParameter("@UsuarioID", usuarioId)
            };

            return Convert.ToInt32(con.ObetenerDatos("ABRIR_CAJA", parametros));
        }

        public void RegistrarMovimiento(MovimientoCaja movcaja)
        {
            SqlParameter[] parametros = {
                new SqlParameter("@Caja_ID", movcaja.Caja_ID),
                new SqlParameter("@TipoMovimiento", movcaja.TipoMovimiento),
                new SqlParameter("@FormaPago", movcaja.FormaPago),
                new SqlParameter("@Monto", movcaja.Monto),
                new SqlParameter("@Descripcion", (object)movcaja.Descripcion ?? DBNull.Value),
                new SqlParameter("@Operacion_ID", (object)movcaja.Presupuesto_ID ?? DBNull.Value)
            };

            con.EscribirQuery(INSERT_MOV_CAJA, parametros);
        }

        public int GetCajaAbierta(int usuarioId)
        {
            SqlParameter[] sps = new SqlParameter[]
            {
                new SqlParameter("@UsuarioID",usuarioId),
        
            };

            return Convert.ToInt32(con.ObetenerDatos("GET_CAJA_ABIERTA", sps));
        }

        public DataTable GET_Totales(int cajaid)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Caja_ID",cajaid)
            };

            return con.LeerQuery(GET_TOTALES, sp);
        }

        public void CerrarCaja(int cajaId, decimal efectivoContado)
        {
            SqlParameter[] parametros = new SqlParameter[]
            {
                new SqlParameter("@Caja_ID", cajaId),
                new SqlParameter("@EfectivoContado", efectivoContado)
            };

            con.EscribirQuery(CERRAR_CAJA, parametros);
        }

        public DataTable GetMovimientos(int cajaId)
        {
   
            SqlParameter[] parametros = { new SqlParameter("@Caja_ID", cajaId) };
            return con.LeerQuery(GET_MOVIMIENTOS_CAJA, parametros);
        }


        public DataTable GetCajas()
        {
            return con.LeerQuery(GET_CAJAS);
        }
    }
}
