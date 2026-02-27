-- =============================================
-- SP_LiquidarComisionesPendientes
-- Incluye: movimiento DEBE en CuentaCorrienteRevendedor
-- para vendedores 3 y 8 con descripción "calculo del 5% mensual"
-- =============================================
USE [VACCDBA]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

ALTER PROCEDURE [dbo].[SP_LiquidarComisionesPendientes]
    @Porcentaje DECIMAL(5,2)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE 
        @UltimaEjecucion DATETIME,
        @UltimoPeriodoHasta DATE,
        @PeriodoDesde DATE,
        @PeriodoHasta DATE,
        @TotalComision DECIMAL(18,2),
        @SaldoAnterior DECIMAL(18,2),
        @NuevoSaldo DECIMAL(18,2);

    /* =========================
       0️⃣ Control de ejecución
       ========================= */
    SELECT 
        @UltimaEjecucion = UltimaEjecucion
    FROM ControlProceso
    WHERE Proceso = 'LiquidacionComisiones';

    -- Si ya se ejecutó hoy, salir
    IF @UltimaEjecucion >= CAST(GETDATE() AS DATE)
        RETURN;

    /* =========================
       1️⃣ Último período liquidado
       ========================= */
    SELECT 
        @UltimoPeriodoHasta = MAX(PeriodoHasta)
    FROM LiquidacionComisiones;

    /* =========================
       2️⃣ Calcular próximo período
       ========================= */
    IF @UltimoPeriodoHasta IS NULL
    BEGIN
        SELECT 
            @PeriodoDesde = MIN(FechaRecibo)
        FROM Recibo;
    END
    ELSE
    BEGIN
        SET @PeriodoDesde = DATEADD(DAY, 1, @UltimoPeriodoHasta);
    END

    IF @PeriodoDesde IS NULL
        RETURN;

    SET @PeriodoHasta = EOMONTH(@PeriodoDesde);

    IF @PeriodoHasta > CAST(GETDATE() AS DATE)
        RETURN;

    /* =========================
       3️⃣ Ejecutar liquidación
       ========================= */
    EXEC SP_LiquidarComisionesPeriodo
        @PeriodoDesde = @PeriodoDesde,
        @PeriodoHasta = @PeriodoHasta,
        @Porcentaje   = @Porcentaje;

    /* =========================
       4️⃣ Movimiento DEBE en Cuenta Corriente (solo vendedores 3 y 8)
       Referencia: "calculo del 5% mensual"
       Ambos reciben el total de la comisión (cada uno el 100%, no se reparte).
       ========================= */
    SELECT TOP 1
        @TotalComision = TotalComision
    FROM LiquidacionComisiones
    ORDER BY Liquidacion_ID DESC;

    IF @TotalComision IS NOT NULL AND @TotalComision <> 0
    BEGIN
        -- Vendedor 3: movimiento por el total
        SELECT TOP 1 @SaldoAnterior = Saldo
        FROM CuentaCorrienteRevendedor
        WHERE Vendedor_ID = 3
        ORDER BY Movimiento_ID DESC;
        SET @SaldoAnterior = ISNULL(@SaldoAnterior, 0);
        SET @NuevoSaldo = @SaldoAnterior + @TotalComision;

        INSERT INTO CuentaCorrienteRevendedor
            (Vendedor_ID, Fecha, TipoMovimiento, Importe, Saldo, Referencia)
        VALUES
            (3, GETDATE(), 'D', @TotalComision, @NuevoSaldo, N'calculo del 5% mensual');

        -- Vendedor 8: movimiento por el total
        SELECT TOP 1 @SaldoAnterior = Saldo
        FROM CuentaCorrienteRevendedor
        WHERE Vendedor_ID = 8
        ORDER BY Movimiento_ID DESC;
        SET @SaldoAnterior = ISNULL(@SaldoAnterior, 0);
        SET @NuevoSaldo = @SaldoAnterior + @TotalComision;

        INSERT INTO CuentaCorrienteRevendedor
            (Vendedor_ID, Fecha, TipoMovimiento, Importe, Saldo, Referencia)
        VALUES
            (8, GETDATE(), 'D', @TotalComision, @NuevoSaldo, N'calculo del 5% mensual');
    END

    /* =========================
       5️⃣ Marcar ejecución
       ========================= */
    UPDATE ControlProceso
    SET UltimaEjecucion = GETDATE()
    WHERE Proceso = 'LiquidacionComisiones';
END;
GO
