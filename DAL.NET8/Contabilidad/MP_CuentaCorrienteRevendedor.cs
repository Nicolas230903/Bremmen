using BE.NET8.Contabilidad;
using BE.NET8.Entidades;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.NET8.Contabilidad
{
    public class MP_CuentaCorrienteRevendedor
    {
        Acceso acc = new Acceso();

        #region Querys
        private readonly string InsertMov = @"
        BEGIN
            DECLARE @SaldoAnterior DECIMAL(18,2)

            SELECT TOP 1 @SaldoAnterior = Saldo
            FROM CuentaCorrienteRevendedor
            WHERE Vendedor_ID = @Vendedor_ID
            ORDER BY Movimiento_ID DESC

            SET @SaldoAnterior = ISNULL(@SaldoAnterior, 0)

            DECLARE @NuevoSaldo DECIMAL(18,2)

            IF @TipoMovimiento = 'D'
                SET @NuevoSaldo = @SaldoAnterior + @Importe
            ELSE
                SET @NuevoSaldo = @SaldoAnterior - @Importe

            INSERT INTO CuentaCorrienteRevendedor
            (
                Vendedor_ID, Fecha, TipoMovimiento, Importe, Saldo, Referencia
            )
            VALUES
            (
                @Vendedor_ID, @Fecha, @TipoMovimiento, @Importe, @NuevoSaldo, @Referencia
            )
        END";

        private readonly string UpdateMov = @"
        BEGIN
            DECLARE @SaldoAnterior DECIMAL(18,2)

            -- Saldo anterior al movimiento
            SELECT TOP 1 @SaldoAnterior = Saldo
            FROM CuentaCorrienteRevendedor
            WHERE Vendedor_ID = @Vendedor_ID
              AND Movimiento_ID < @Movimiento_ID
            ORDER BY Movimiento_ID DESC

            SET @SaldoAnterior = ISNULL(@SaldoAnterior, 0)

            -- Actualizo el movimiento
            UPDATE CuentaCorrienteRevendedor
            SET
                Fecha = @Fecha,
                Importe = @Importe,
                Referencia = @Referencia
            WHERE Movimiento_ID = @Movimiento_ID

            -- Recalculo saldos desde ese movimiento en adelante
            UPDATE c
            SET
                @SaldoAnterior =
                    CASE
                        WHEN c.TipoMovimiento = 'D'
                            THEN @SaldoAnterior + c.Importe
                        ELSE
                            @SaldoAnterior - c.Importe
                    END,
                Saldo = @SaldoAnterior
            FROM CuentaCorrienteRevendedor c
            WHERE c.Vendedor_ID = @Vendedor_ID
              AND c.Movimiento_ID >= @Movimiento_ID
        END;";

        private readonly string DeleteMov = @"
        BEGIN
            DECLARE @SaldoAnterior DECIMAL(18,2)

            -- Saldo anterior al movimiento a borrar
            SELECT TOP 1 @SaldoAnterior = Saldo
            FROM CuentaCorrienteRevendedor
            WHERE Vendedor_ID = @Vendedor_ID
              AND Movimiento_ID < @Movimiento_ID
            ORDER BY Movimiento_ID DESC

            SET @SaldoAnterior = ISNULL(@SaldoAnterior, 0)

            -- Borro el movimiento
            DELETE FROM CuentaCorrienteRevendedor
            WHERE Movimiento_ID = @Movimiento_ID

            -- Recalculo los saldos posteriores
            UPDATE c
            SET
                @SaldoAnterior =
                    CASE
                        WHEN c.TipoMovimiento = 'D'
                            THEN @SaldoAnterior + c.Importe
                        ELSE
                            @SaldoAnterior - c.Importe
                    END,
                Saldo = @SaldoAnterior
            FROM CuentaCorrienteRevendedor c
            WHERE c.Vendedor_ID = @Vendedor_ID
              AND c.Movimiento_ID > @Movimiento_ID
        END;";

        private readonly string GetCC = @"
        BEGIN
            DECLARE @FechaInicio DATETIME = @FechaDesde;

            -- 🔹 Buscar última fecha con saldo = 0
            IF @DesdeSaldoCero = 1
            BEGIN
                SELECT TOP 1 @FechaInicio = Fecha
                FROM CuentaCorrienteRevendedor
                WHERE Vendedor_ID = @Vendedor_ID
                  AND Saldo = 0
                ORDER BY Fecha DESC;
            END

            SELECT
                v.Codigo AS CodigoRevendedor,
                cc.Fecha,
                cc.Referencia,

                -- 🔹 Importe total de la venta (solo en DEBE)
               	vt.Total AS ImporteVenta,

                -- 🔹 Debe
                CASE 
                    WHEN cc.TipoMovimiento = 'D' THEN cc.Importe
                    ELSE 0
                END AS Debe,

                -- 🔹 Haber
                CASE 
                    WHEN cc.TipoMovimiento = 'H' THEN cc.Importe
                    ELSE 0
                END AS Haber,

                cc.Saldo
            FROM CuentaCorrienteRevendedor cc
            INNER JOIN Vendedores v 
                ON v.Vendedor_ID = cc.Vendedor_ID
            LEFT JOIN Venta vt
                ON vt.NroComprobante = cc.Referencia
            WHERE cc.Vendedor_ID = @Vendedor_ID
              AND (@FechaInicio IS NULL OR cc.Fecha >= @FechaInicio)
              AND (@FechaHasta IS NULL OR cc.Fecha <= @FechaHasta)
            ORDER BY cc.Movimiento_ID;
        END";

        #endregion

        public int InsertMovimiento(CuentaCorrienteRevendedor mov,DateTime Fecha)
        {
            SqlParameter[] sp =
            {
                new SqlParameter("@Vendedor_ID", mov.Vendedor_ID),
                new SqlParameter("@TipoMovimiento", mov.TipoMovimiento),
                new SqlParameter("@Fecha",Fecha),
                new SqlParameter("@Importe", mov.Importe),
                new SqlParameter("@Referencia", mov.Referencia)
            };

            return acc.EscribirQuery(InsertMov, sp);
        }

        public int ModificaMovimiento(CuentaCorrienteRevendedor mov, DateTime Fecha)
        {
            SqlParameter[] sp =
            {
                new SqlParameter("@Vendedor_ID", mov.Vendedor_ID),
                new SqlParameter("@Movimiento_ID",mov.Movimiento_ID),
                new SqlParameter("Fecha",Fecha),
                new SqlParameter("Importe",mov.Importe),
                new SqlParameter("Referencia",mov.Referencia)
            };

            return acc.EscribirQuery(UpdateMov, sp);
        }

        public int DeleteMovimiento(CuentaCorrienteRevendedor mov)
        {
            SqlParameter[] sp =
            {
                new SqlParameter("@Vendedor_ID",mov.Vendedor_ID),
                new SqlParameter("@Movimiento_ID",mov.Movimiento_ID)
            };

           return acc.EscribirQuery(DeleteMov,sp);
        }
        public DataTable GetCuentaCorriente(int vendedorId,bool desdeSaldoCero)
        {
            SqlParameter[] sp =
            {
                new SqlParameter("@Vendedor_ID", vendedorId),
                new SqlParameter("@DesdeUltimoSaldoCero", desdeSaldoCero)
            };

            return acc.Leer("GetCuentasCorrientesRevendedores", sp);
        }


    }
}
