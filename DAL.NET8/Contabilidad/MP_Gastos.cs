using BE.NET8.Contabilidad;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.NET8.Contabilidad
{
    public class MP_Gastos
    {
        Acceso acc = new Acceso();

        #region Querys

        //ABM

        public string INSERT_GASTOS = @"
        BEGIN
            INSERT INTO Gastos
            (
                Fecha, Nombre,Observaciones
            )
            VALUES
            (
                GETDATE(), @Nombre, @Observaciones
            );
        END";

        public string DELETE_GASTOS = @"DELETE FROM Gastos WHERE Gasto_ID = @id";

        public string UPDATE_GASTOS = @"UPDATE Gastos SET Nombre = @Nombre, Observaciones = @obs WHERE Gasto_ID = @id";

        //CONSULTA

        public string GET_GASTOS = @"SELECT Gasto_ID,Observaciones,Nombre FROM Gastos";

        //CUENTA CORRIENTE

        private readonly string InsertMov = @"
        BEGIN
            DECLARE @SaldoAnterior DECIMAL(18,2)

            SELECT TOP 1 @SaldoAnterior = Saldo
            FROM CuentaCorrienteGastos
            WHERE Gasto_ID = @Gasto_ID
            ORDER BY Movimiento_ID DESC

            SET @SaldoAnterior = ISNULL(@SaldoAnterior, 0)

            DECLARE @NuevoSaldo DECIMAL(18,2)

            IF @TipoMovimiento = 'D'
                SET @NuevoSaldo = @SaldoAnterior + @Importe
            ELSE
                SET @NuevoSaldo = @SaldoAnterior - @Importe

            INSERT INTO CuentaCorrienteGastos
            (
                Gasto_ID, Fecha, TipoMovimiento, Importe, Saldo, Referencia
            )
            VALUES
            (
                @Gasto_ID, @Fecha, @TipoMovimiento, @Importe, @NuevoSaldo, @Referencia
            )
        END";

        private readonly string UpdateMov = @"
        BEGIN
            DECLARE @SaldoAnterior DECIMAL(18,2)

            -- Saldo anterior al movimiento
            SELECT TOP 1 @SaldoAnterior = Saldo
            FROM CuentaCorrienteGastos
            WHERE Gasto_ID = @Gasto_ID
              AND Movimiento_ID < @Movimiento_ID
            ORDER BY Movimiento_ID DESC

            SET @SaldoAnterior = ISNULL(@SaldoAnterior, 0)

            -- Actualizo el movimiento
            UPDATE CuentaCorrienteGastos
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
            FROM CuentaCorrienteGastos c
            WHERE c.Gasto_ID = @Gasto_ID
              AND c.Movimiento_ID >= @Movimiento_ID
        END;";

        private readonly string DeleteMov = @"
        BEGIN
            DECLARE @SaldoAnterior DECIMAL(18,2)

            -- Saldo anterior al movimiento a borrar
            SELECT TOP 1 @SaldoAnterior = Saldo
            FROM CuentaCorrienteGastos
            WHERE Gasto_ID = @Gasto_ID
              AND Movimiento_ID < @Movimiento_ID
            ORDER BY Movimiento_ID DESC

            SET @SaldoAnterior = ISNULL(@SaldoAnterior, 0)

            -- Borro el movimiento
            DELETE FROM CuentaCorrienteGastos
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
            FROM CuentaCorrienteGastos c
            WHERE c.Gasto_ID = @Gasto_ID
              AND c.Movimiento_ID > @Movimiento_ID
        END;";
        #endregion

        //ABM
        public int InsertGastos(Gastos gs)
        {
            SqlParameter[] sp =
            {
                new SqlParameter("@Nombre",gs.Nombre),
                new SqlParameter("@Observaciones",gs.Observaciones)
            };

           return acc.EscribirQuery(INSERT_GASTOS, sp);
        }

        public int DeleteGastos(int id)
        {
            SqlParameter[] sp =
            {
                new SqlParameter("@id",id),
            };

            return acc.EscribirQuery(DELETE_GASTOS, sp);
        }

        public int UpdateGastos(Gastos gs)
        {
            SqlParameter[] sp =
            {
                new SqlParameter("@id",gs.Gasto_ID),
                new SqlParameter("@Nombre",gs.Nombre),
                new SqlParameter("@obs",gs.Observaciones)
            };

            return acc.EscribirQuery(UPDATE_GASTOS, sp);
        }

        //CONSULTA
        public DataTable GetGastos()
        {
            return acc.LeerQuery(GET_GASTOS);
        }

        public DataTable GetCuentaCorriente(int GastoID, bool desdeSaldoCero)
        {
            SqlParameter[] sp =
            {
                new SqlParameter("@Gasto_ID", GastoID),
                new SqlParameter("@DesdeUltimoSaldoCero", desdeSaldoCero)
            };

            return acc.Leer("GetCuentasCorrientesGastos", sp);
        }

        //CUENTA CORRIENTE
        public int InsertMovimiento(CuentaCorrienteGastos mov, DateTime Fecha)
        {
            SqlParameter[] sp =
            {
                new SqlParameter("@Gasto_ID", mov.Gastos_ID),
                new SqlParameter("@TipoMovimiento", mov.TipoMovimiento),
                new SqlParameter("@Fecha",Fecha),
                new SqlParameter("@Importe", mov.Importe),
                new SqlParameter("@Referencia", mov.Referencia)
            };

            return acc.EscribirQuery(InsertMov, sp);
        }

        public int ModificaMovimiento(CuentaCorrienteGastos mov, DateTime Fecha)
        {
            SqlParameter[] sp =
            {
                new SqlParameter("@Gasto_ID", mov.Gastos_ID),
                new SqlParameter("@Movimiento_ID",mov.Movimiento_ID),
                new SqlParameter("Fecha",Fecha),
                new SqlParameter("Importe",mov.Importe),
                new SqlParameter("Referencia",mov.Referencia)
            };

            return acc.EscribirQuery(UpdateMov, sp);
        }

        public int DeleteMovimiento(CuentaCorrienteGastos mov)
        {
            SqlParameter[] sp =
            {
                new SqlParameter("@Gasto_ID",mov.Gastos_ID),
                new SqlParameter("@Movimiento_ID",mov.Movimiento_ID)
            };

            return acc.EscribirQuery(DeleteMov, sp);
        }
    }
}
