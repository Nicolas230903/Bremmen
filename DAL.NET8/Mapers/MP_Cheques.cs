using BE;
using BE.Cheques;
using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace DAL.Mapers
{
    public class MP_Cheques
    {
        private readonly Acceso acc = new Acceso();

        #region Queries

        private readonly string INSERT_CHEQUE = @"
            INSERT INTO Cheques (
                NumeroCheque, Importe, FechaEmision, FechaVencimiento, 
                Banco, Sucursal, CuentaBancaria, Titular, CUITTitular, 
                Observaciones, Estado, TipoCheque, Cliente_ID, Proveedor_ID, 
                OperacionOrigen_ID, TipoOperacionOrigen, FechaRegistro, 
                UsuarioRegistro
            )
            VALUES (
                @NumeroCheque, @Importe, @FechaEmision, @FechaVencimiento, 
                @Banco, @Sucursal, @CuentaBancaria, @Titular, @CUITTitular, 
                @Observaciones, @Estado, @TipoCheque, @Cliente_ID, @Proveedor_ID, 
                @OperacionOrigen_ID, @TipoOperacionOrigen, @FechaRegistro, 
                @UsuarioRegistro
            );
            SELECT SCOPE_IDENTITY();";

        private readonly string UPDATE_CHEQUE = @"
            UPDATE Cheques SET
                NumeroCheque = @NumeroCheque,
                Importe = @Importe,
                FechaEmision = @FechaEmision,
                FechaVencimiento = @FechaVencimiento,
                Banco = @Banco,
                Sucursal = @Sucursal,
                CuentaBancaria = @CuentaBancaria,
                Titular = @Titular,
                CUITTitular = @CUITTitular,
                Observaciones = @Observaciones,
                Estado = @Estado,
                FechaDeposito = @FechaDeposito,
                FechaPago = @FechaPago,
                FechaRetiro = @FechaRetiro,
                Activo = @Activo
            WHERE Cheque_ID = @Cheque_ID";

        private readonly string GET_CHEQUE_BY_ID = @"
            SELECT * FROM Cheques 
            WHERE Cheque_ID = @Cheque_ID AND Activo = 1";

        private readonly string GET_CHEQUE_BY_NUMERO = @"
            SELECT * FROM Cheques 
            WHERE NumeroCheque = @NumeroCheque AND Activo = 1";

        private readonly string GET_CHEQUES_BY_ESTADO = @"
            SELECT * FROM Cheques 
            WHERE Estado = @Estado AND Activo = 1 
            ORDER BY FechaVencimiento";

        private readonly string GET_CHEQUES_EN_CARTERA = @"
            SELECT * FROM Cheques 
            WHERE Estado = 'EnCartera' AND Activo = 1 
            ORDER BY FechaVencimiento";

        private readonly string GET_CHEQUES_BY_CLIENTE = @"
            SELECT * FROM Cheques 
            WHERE Cliente_ID = @Cliente_ID AND Activo = 1 
            ORDER BY FechaVencimiento";

        private readonly string GET_CHEQUES_BY_VENCIMIENTO = @"
            SELECT * FROM Cheques 
            WHERE FechaVencimiento BETWEEN @FechaDesde AND @FechaHasta 
            AND Activo = 1 
            ORDER BY FechaVencimiento";

        private readonly string BUSCAR_CHEQUES = @"
            SELECT * FROM Cheques 
            WHERE (NumeroCheque LIKE @Filtro OR 
                   Banco LIKE @Filtro OR 
                   Titular LIKE @Filtro OR 
                   CUITTitular LIKE @Filtro)
            AND Activo = 1 
            ORDER BY FechaVencimiento";

        private readonly string DELETE_CHEQUE = @"
            UPDATE Cheques SET Activo = 0 
            WHERE Cheque_ID = @Cheque_ID";

        private readonly string EXISTE_NUMERO_CHEQUE = @"
            SELECT COUNT(*) FROM Cheques 
            WHERE NumeroCheque = @NumeroCheque AND Activo = 1";

        private readonly string EXISTE_NUMERO_CHEQUE_EXCEPTO = @"
            SELECT COUNT(*) FROM Cheques 
            WHERE NumeroCheque = @NumeroCheque AND Activo = 1 
            AND Cheque_ID != @Cheque_ID";

        #endregion

        #region Cheques Base

        public int InsertCheque(Cheque cheque)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@NumeroCheque", cheque.NumeroCheque),
                new SqlParameter("@Importe", cheque.Importe),
                new SqlParameter("@FechaEmision", cheque.FechaEmision),
                new SqlParameter("@FechaVencimiento", cheque.FechaVencimiento),
                new SqlParameter("@Banco", cheque.Banco),
                new SqlParameter("@Sucursal", cheque.Sucursal ?? (object)DBNull.Value),
                new SqlParameter("@CuentaBancaria", cheque.CuentaBancaria ?? (object)DBNull.Value),
                new SqlParameter("@Titular", cheque.Titular),
                new SqlParameter("@CUITTitular", cheque.CUITTitular ?? (object)DBNull.Value),
                new SqlParameter("@Observaciones", cheque.Observaciones ?? (object)DBNull.Value),
                new SqlParameter("@Estado", cheque.Estado),
                new SqlParameter("@TipoCheque", cheque.TipoCheque),
                new SqlParameter("@Cliente_ID", cheque.Cliente_ID ?? (object)DBNull.Value),
                new SqlParameter("@Proveedor_ID", cheque.Proveedor_ID ?? (object)DBNull.Value),
                new SqlParameter("@OperacionOrigen_ID", cheque.OperacionOrigen_ID ?? (object)DBNull.Value),
                new SqlParameter("@TipoOperacionOrigen", cheque.TipoOperacionOrigen ?? (object)DBNull.Value),
                new SqlParameter("@FechaRegistro", cheque.FechaRegistro),
                new SqlParameter("@UsuarioRegistro", cheque.UsuarioRegistro)
            };

            return acc.ObtenerEscalar(INSERT_CHEQUE, sp);
        }

        public bool UpdateCheque(Cheque cheque)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Cheque_ID", cheque.Cheque_ID),
                new SqlParameter("@NumeroCheque", cheque.NumeroCheque),
                new SqlParameter("@Importe", cheque.Importe),
                new SqlParameter("@FechaEmision", cheque.FechaEmision),
                new SqlParameter("@FechaVencimiento", cheque.FechaVencimiento),
                new SqlParameter("@Banco", cheque.Banco),
                new SqlParameter("@Sucursal", cheque.Sucursal ?? (object)DBNull.Value),
                new SqlParameter("@CuentaBancaria", cheque.CuentaBancaria ?? (object)DBNull.Value),
                new SqlParameter("@Titular", cheque.Titular),
                new SqlParameter("@CUITTitular", cheque.CUITTitular ?? (object)DBNull.Value),
                new SqlParameter("@Observaciones", cheque.Observaciones ?? (object)DBNull.Value),
                new SqlParameter("@Estado", cheque.Estado),
                new SqlParameter("@FechaDeposito", cheque.FechaDeposito ?? (object)DBNull.Value),
                new SqlParameter("@FechaPago", cheque.FechaPago ?? (object)DBNull.Value),
                new SqlParameter("@FechaRetiro", cheque.FechaRetiro ?? (object)DBNull.Value),
                new SqlParameter("@Activo", cheque.Activo)
            };

            return acc.Ejecutar(UPDATE_CHEQUE, sp);
        }

        public DataTable GetChequeById(int chequeId)
        {
            SqlParameter[] sp = { new SqlParameter("@Cheque_ID", chequeId) };
            return acc.ObtenerDatos(GET_CHEQUE_BY_ID, sp);
        }

        public DataTable GetChequeByNumero(string numeroCheque)
        {
            SqlParameter[] sp = { new SqlParameter("@NumeroCheque", numeroCheque) };
            return acc.ObtenerDatos(GET_CHEQUE_BY_NUMERO, sp);
        }

        public DataTable GetChequesByEstado(string estado)
        {
            SqlParameter[] sp = { new SqlParameter("@Estado", estado) };
            return acc.ObtenerDatos(GET_CHEQUES_BY_ESTADO, sp);
        }

        public DataTable GetChequesEnCartera()
        {
            return acc.ObtenerDatos(GET_CHEQUES_EN_CARTERA);
        }

        public DataTable GetChequesByCliente(int clienteId)
        {
            SqlParameter[] sp = { new SqlParameter("@Cliente_ID", clienteId) };
            return acc.ObtenerDatos(GET_CHEQUES_BY_CLIENTE, sp);
        }

        public DataTable GetChequesByVencimiento(DateTime fechaDesde, DateTime fechaHasta)
        {
            SqlParameter[] sp = {
                new SqlParameter("@FechaDesde", fechaDesde),
                new SqlParameter("@FechaHasta", fechaHasta)
            };
            return acc.ObtenerDatos(GET_CHEQUES_BY_VENCIMIENTO, sp);
        }

        public DataTable BuscarCheques(string filtro)
        {
            SqlParameter[] sp = { 
                new SqlParameter("@Filtro", "%" + filtro + "%")
            };
            return acc.ObtenerDatos(BUSCAR_CHEQUES, sp);
        }

        public bool DeleteCheque(int chequeId)
        {
            SqlParameter[] sp = { new SqlParameter("@Cheque_ID", chequeId) };
            return acc.Ejecutar(DELETE_CHEQUE, sp);
        }

        public bool ExisteNumeroCheque(string numeroCheque)
        {
            SqlParameter[] sp = { new SqlParameter("@NumeroCheque", numeroCheque) };
            int count = Convert.ToInt32(acc.ObtenerEscalar(EXISTE_NUMERO_CHEQUE, sp));
            return count > 0;
        }

        public bool ExisteNumeroCheque(string numeroCheque, int chequeId)
        {
            SqlParameter[] sp = {
                new SqlParameter("@NumeroCheque", numeroCheque),
                new SqlParameter("@Cheque_ID", chequeId)
            };
            int count = Convert.ToInt32(acc.ObtenerEscalar(EXISTE_NUMERO_CHEQUE_EXCEPTO, sp));
            return count > 0;
        }

        #endregion

        #region Cheques Propios

        private readonly string INSERT_CHEQUE_PROPIO = @"
            INSERT INTO ChequesPropios (
                Cheque_ID, NumeroCuentaEmpresa, CuentaBancariaEmpresa_ID, 
                Firmante, CargoFirmante, AutorizadoPor, MotivoEmision
            )
            VALUES (
                @Cheque_ID, @NumeroCuentaEmpresa, @CuentaBancariaEmpresa_ID, 
                @Firmante, @CargoFirmante, @AutorizadoPor, @MotivoEmision
            );
            SELECT SCOPE_IDENTITY();";

        private readonly string GET_CHEQUE_PROPIO_BY_ID = @"
            SELECT cp.*, c.* 
            FROM ChequesPropios cp
            INNER JOIN Cheques c ON cp.Cheque_ID = c.Cheque_ID
            WHERE cp.ChequePropio_ID = @ChequePropio_ID AND c.Activo = 1";

        private readonly string GET_CHEQUE_PROPIO_BY_CHEQUE_ID = @"
            SELECT cp.*, c.* 
            FROM ChequesPropios cp
            INNER JOIN Cheques c ON cp.Cheque_ID = c.Cheque_ID
            WHERE cp.Cheque_ID = @Cheque_ID AND c.Activo = 1";

        public int InsertChequePropio(ChequePropio chequePropio)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Cheque_ID", chequePropio.Cheque_ID),
                new SqlParameter("@NumeroCuentaEmpresa", chequePropio.NumeroCuentaEmpresa),
                new SqlParameter("@CuentaBancariaEmpresa_ID", chequePropio.CuentaBancariaEmpresa_ID),
                new SqlParameter("@Firmante", chequePropio.Firmante),
                new SqlParameter("@CargoFirmante", chequePropio.CargoFirmante ?? (object)DBNull.Value),
                new SqlParameter("@AutorizadoPor", chequePropio.AutorizadoPor ?? (object)DBNull.Value),
                new SqlParameter("@MotivoEmision", chequePropio.MotivoEmision ?? (object)DBNull.Value)
            };

            return acc.ObtenerEscalar(INSERT_CHEQUE_PROPIO, sp);
        }

        public DataTable GetChequePropioById(int chequePropioId)
        {
            SqlParameter[] sp = { new SqlParameter("@ChequePropio_ID", chequePropioId) };
            return acc.ObtenerDatos(GET_CHEQUE_PROPIO_BY_ID, sp);
        }

        public DataTable GetChequePropioByChequeId(int chequeId)
        {
            SqlParameter[] sp = { new SqlParameter("@Cheque_ID", chequeId) };
            return acc.ObtenerDatos(GET_CHEQUE_PROPIO_BY_CHEQUE_ID, sp);
        }

        #endregion

        #region Cheques Terceros

        private readonly string INSERT_CHEQUE_TERCERO = @"
            INSERT INTO ChequesTerceros (
                Cheque_ID, ClienteNombre, ClienteDNI, ClienteCUIT, 
                ClienteDireccion, ClienteTelefono, Verificado, 
                FechaVerificacion, VerificadoPor, ObservacionesVerificacion,
                RutaImagenFrente, RutaImagenDorso, ScoreRiesgo, 
                MotivoRechazo, FechaRechazo
            )
            VALUES (
                @Cheque_ID, @ClienteNombre, @ClienteDNI, @ClienteCUIT, 
                @ClienteDireccion, @ClienteTelefono, @Verificado, 
                @FechaVerificacion, @VerificadoPor, @ObservacionesVerificacion,
                @RutaImagenFrente, @RutaImagenDorso, @ScoreRiesgo, 
                @MotivoRechazo, @FechaRechazo
            );
            SELECT SCOPE_IDENTITY();";

        private readonly string GET_CHEQUE_TERCERO_BY_ID = @"
            SELECT ct.*, c.* 
            FROM ChequesTerceros ct
            INNER JOIN Cheques c ON ct.Cheque_ID = c.Cheque_ID
            WHERE ct.ChequeTercero_ID = @ChequeTercero_ID AND c.Activo = 1";

        private readonly string GET_CHEQUE_TERCERO_BY_CHEQUE_ID = @"
            SELECT ct.*, c.* 
            FROM ChequesTerceros ct
            INNER JOIN Cheques c ON ct.Cheque_ID = c.Cheque_ID
            WHERE ct.Cheque_ID = @Cheque_ID AND c.Activo = 1";

        private readonly string GET_CHEQUES_TERCEROS_NO_VERIFICADOS = @"
            SELECT ct.*, c.* 
            FROM ChequesTerceros ct
            INNER JOIN Cheques c ON ct.Cheque_ID = c.Cheque_ID
            WHERE ct.Verificado = 0 AND c.Activo = 1 AND c.Estado = 'EnCartera'
            ORDER BY c.FechaVencimiento";

        public int InsertChequeTercero(ChequeTercero chequeTercero)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Cheque_ID", chequeTercero.Cheque_ID),
                new SqlParameter("@ClienteNombre", chequeTercero.ClienteNombre ?? (object)DBNull.Value),
                new SqlParameter("@ClienteDNI", chequeTercero.ClienteDNI ?? (object)DBNull.Value),
                new SqlParameter("@ClienteCUIT", chequeTercero.ClienteCUIT ?? (object)DBNull.Value),
                new SqlParameter("@ClienteDireccion", chequeTercero.ClienteDireccion ?? (object)DBNull.Value),
                new SqlParameter("@ClienteTelefono", chequeTercero.ClienteTelefono ?? (object)DBNull.Value),
                new SqlParameter("@Verificado", chequeTercero.Verificado),
                new SqlParameter("@FechaVerificacion", chequeTercero.FechaVerificacion ?? (object)DBNull.Value),
                new SqlParameter("@VerificadoPor", chequeTercero.VerificadoPor ?? (object)DBNull.Value),
                new SqlParameter("@ObservacionesVerificacion", chequeTercero.ObservacionesVerificacion ?? (object)DBNull.Value),
                new SqlParameter("@RutaImagenFrente", chequeTercero.RutaImagenFrente ?? (object)DBNull.Value),
                new SqlParameter("@RutaImagenDorso", chequeTercero.RutaImagenDorso ?? (object)DBNull.Value),
                new SqlParameter("@ScoreRiesgo", chequeTercero.ScoreRiesgo),
                new SqlParameter("@MotivoRechazo", chequeTercero.MotivoRechazo ?? (object)DBNull.Value),
                new SqlParameter("@FechaRechazo", chequeTercero.FechaRechazo ?? (object)DBNull.Value)
            };

            return acc.ObtenerEscalar(INSERT_CHEQUE_TERCERO, sp);
        }

        public DataTable GetChequeTerceroById(int chequeTerceroId)
        {
            SqlParameter[] sp = { new SqlParameter("@ChequeTercero_ID", chequeTerceroId) };
            return acc.ObtenerDatos(GET_CHEQUE_TERCERO_BY_ID, sp);
        }

        public DataTable GetChequeTerceroByChequeId(int chequeId)
        {
            SqlParameter[] sp = { new SqlParameter("@Cheque_ID", chequeId) };
            return acc.ObtenerDatos(GET_CHEQUE_TERCERO_BY_CHEQUE_ID, sp);
        }

        public DataTable GetChequesTercerosNoVerificados()
        {
            return acc.ObtenerDatos(GET_CHEQUES_TERCEROS_NO_VERIFICADOS);
        }

        #endregion

        #region Movimientos

        private readonly string INSERT_MOVIMIENTO = @"
            INSERT INTO MovimientosCheques (
                Cheque_ID, TipoMovimiento, Origen, Destino, 
                MontoMovimiento, SaldoAnterior, SaldoPosterior,
                OperacionRelacionada_ID, TipoOperacionRelacionada,
                Cliente_ID, Proveedor_ID, FechaMovimiento, 
                UsuarioMovimiento, Observaciones, BancoDestino, 
                CuentaDestino, NumeroDeposito, FechaAcreditacion, Activo
            )
            VALUES (
                @Cheque_ID, @TipoMovimiento, @Origen, @Destino, 
                @MontoMovimiento, @SaldoAnterior, @SaldoPosterior,
                @OperacionRelacionada_ID, @TipoOperacionRelacionada,
                @Cliente_ID, @Proveedor_ID, @FechaMovimiento, 
                @UsuarioMovimiento, @Observaciones, @BancoDestino, 
                @CuentaDestino, @NumeroDeposito, @FechaAcreditacion, @Activo
            );
            SELECT SCOPE_IDENTITY();";

        private readonly string GET_MOVIMIENTOS_BY_CHEQUE = @"
            SELECT mc.*, c.NumeroCheque, c.Importe 
            FROM MovimientosCheques mc
            INNER JOIN Cheques c ON mc.Cheque_ID = c.Cheque_ID
            WHERE mc.Cheque_ID = @Cheque_ID AND mc.Activo = 1
            ORDER BY mc.FechaMovimiento";

        public int InsertMovimiento(MovimientoCheque movimiento)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Cheque_ID", movimiento.Cheque_ID),
                new SqlParameter("@TipoMovimiento", movimiento.TipoMovimiento),
                new SqlParameter("@Origen", movimiento.Origen),
                new SqlParameter("@Destino", movimiento.Destino),
                new SqlParameter("@MontoMovimiento", movimiento.MontoMovimiento),
                new SqlParameter("@SaldoAnterior", movimiento.SaldoAnterior),
                new SqlParameter("@SaldoPosterior", movimiento.SaldoPosterior),
                new SqlParameter("@OperacionRelacionada_ID", movimiento.OperacionRelacionada_ID ?? (object)DBNull.Value),
                new SqlParameter("@TipoOperacionRelacionada", movimiento.TipoOperacionRelacionada ?? (object)DBNull.Value),
                new SqlParameter("@Cliente_ID", movimiento.Cliente_ID ?? (object)DBNull.Value),
                new SqlParameter("@Proveedor_ID", movimiento.Proveedor_ID ?? (object)DBNull.Value),
                new SqlParameter("@FechaMovimiento", movimiento.FechaMovimiento),
                new SqlParameter("@UsuarioMovimiento", movimiento.UsuarioMovimiento),
                new SqlParameter("@Observaciones", movimiento.Observaciones ?? (object)DBNull.Value),
                new SqlParameter("@BancoDestino", movimiento.BancoDestino ?? (object)DBNull.Value),
                new SqlParameter("@CuentaDestino", movimiento.CuentaDestino ?? (object)DBNull.Value),
                new SqlParameter("@NumeroDeposito", movimiento.NumeroDeposito ?? (object)DBNull.Value),
                new SqlParameter("@FechaAcreditacion", movimiento.FechaAcreditacion ?? (object)DBNull.Value),
                new SqlParameter("@Activo", movimiento.Activo)
            };

            return acc.ObtenerEscalar(INSERT_MOVIMIENTO, sp);
        }

        public DataTable GetMovimientosByCheque(int chequeId)
        {
            SqlParameter[] sp = { new SqlParameter("@Cheque_ID", chequeId) };
            return acc.ObtenerDatos(GET_MOVIMIENTOS_BY_CHEQUE, sp);
        }

        #endregion

        #region Reportes

        private readonly string GET_RESUMEN_CARTERA = @"
            SELECT 
                Estado,
                TipoCheque,
                COUNT(*) AS Cantidad,
                SUM(Importe) AS TotalImporte,
                MIN(FechaVencimiento) AS ProximoVencimiento,
                MAX(FechaVencimiento) AS UltimoVencimiento
            FROM Cheques 
            WHERE Activo = 1
            GROUP BY Estado, TipoCheque";

        public DataTable GetResumenCartera()
        {
            return acc.ObtenerDatos(GET_RESUMEN_CARTERA);
        }

        #endregion
    }
}
