using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using BE.Cheques;
using Microsoft.Data.SqlClient;

namespace DAL.Cheques
{
    public class MovimientoChequeDAL
    {
        private readonly Acceso _acceso;

        public MovimientoChequeDAL()
        {
            _acceso = new Acceso();
        }

        public int InsertarMovimiento(MovimientoCheque movimiento)
        {
            string query = @"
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

            SqlParameter[] parameters = {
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

            return _acceso.EscribirQuery(query, parameters);
        }

        public List<MovimientoCheque> ObtenerMovimientosPorCheque(int chequeId)
        {
            string query = @"
                SELECT mc.*, c.NumeroCheque, c.Importe 
                FROM MovimientosCheques mc
                INNER JOIN Cheques c ON mc.Cheque_ID = c.Cheque_ID
                WHERE mc.Cheque_ID = @Cheque_ID AND mc.Activo = 1
                ORDER BY mc.FechaMovimiento";

            SqlParameter[] parameters = { new SqlParameter("@Cheque_ID", chequeId) };

            DataTable dt = _acceso.LeerQuery(query, parameters);
            List<MovimientoCheque> movimientos = new List<MovimientoCheque>();

            foreach (DataRow row in dt.Rows)
            {
                movimientos.Add(MapearMovimiento(row));
            }

            return movimientos;
        }

        public List<MovimientoCheque> ObtenerMovimientosPorFecha(DateTime fechaDesde, DateTime fechaHasta)
        {
            string query = @"
                SELECT mc.*, c.NumeroCheque, c.Importe 
                FROM MovimientosCheques mc
                INNER JOIN Cheques c ON mc.Cheque_ID = c.Cheque_ID
                WHERE mc.FechaMovimiento BETWEEN @FechaDesde AND @FechaHasta 
                AND mc.Activo = 1
                ORDER BY mc.FechaMovimiento DESC";

            SqlParameter[] parameters = {
                new SqlParameter("@FechaDesde", fechaDesde),
                new SqlParameter("@FechaHasta", fechaHasta)
            };

            DataTable dt = _acceso.LeerQuery(query, parameters);
            List<MovimientoCheque> movimientos = new List<MovimientoCheque>();

            foreach (DataRow row in dt.Rows)
            {
                movimientos.Add(MapearMovimiento(row));
            }

            return movimientos;
        }

        public List<MovimientoCheque> ObtenerMovimientosPorTipo(string tipoMovimiento)
        {
            string query = @"
                SELECT mc.*, c.NumeroCheque, c.Importe 
                FROM MovimientosCheques mc
                INNER JOIN Cheques c ON mc.Cheque_ID = c.Cheque_ID
                WHERE mc.TipoMovimiento = @TipoMovimiento AND mc.Activo = 1
                ORDER BY mc.FechaMovimiento DESC";

            SqlParameter[] parameters = { new SqlParameter("@TipoMovimiento", tipoMovimiento) };

            DataTable dt = _acceso.LeerQuery(query, parameters);
            List<MovimientoCheque> movimientos = new List<MovimientoCheque>();

            foreach (DataRow row in dt.Rows)
            {
                movimientos.Add(MapearMovimiento(row));
            }

            return movimientos;
        }

        public List<MovimientoCheque> ObtenerMovimientosPorCliente(int clienteId)
        {
            string query = @"
                SELECT mc.*, c.NumeroCheque, c.Importe 
                FROM MovimientosCheques mc
                INNER JOIN Cheques c ON mc.Cheque_ID = c.Cheque_ID
                WHERE mc.Cliente_ID = @Cliente_ID AND mc.Activo = 1
                ORDER BY mc.FechaMovimiento DESC";

            SqlParameter[] parameters = { new SqlParameter("@Cliente_ID", clienteId) };

            DataTable dt = _acceso.LeerQuery(query, parameters);
            List<MovimientoCheque> movimientos = new List<MovimientoCheque>();

            foreach (DataRow row in dt.Rows)
            {
                movimientos.Add(MapearMovimiento(row));
            }

            return movimientos;
        }

        public List<MovimientoCheque> ObtenerMovimientosPorProveedor(int proveedorId)
        {
            string query = @"
                SELECT mc.*, c.NumeroCheque, c.Importe 
                FROM MovimientosCheques mc
                INNER JOIN Cheques c ON mc.Cheque_ID = c.Cheque_ID
                WHERE mc.Proveedor_ID = @Proveedor_ID AND mc.Activo = 1
                ORDER BY mc.FechaMovimiento DESC";

            SqlParameter[] parameters = { new SqlParameter("@Proveedor_ID", proveedorId) };

            DataTable dt = _acceso.LeerQuery(query, parameters);
            List<MovimientoCheque> movimientos = new List<MovimientoCheque>();

            foreach (DataRow row in dt.Rows)
            {
                movimientos.Add(MapearMovimiento(row));
            }

            return movimientos;
        }

        private MovimientoCheque MapearMovimiento(DataRow row)
        {
            var movimiento = new MovimientoCheque
            {
                MovimientoCheque_ID = Convert.ToInt32(row["MovimientoCheque_ID"]),
                Cheque_ID = Convert.ToInt32(row["Cheque_ID"]),
                TipoMovimiento = row["TipoMovimiento"].ToString(),
                Origen = row["Origen"].ToString(),
                Destino = row["Destino"].ToString(),
                MontoMovimiento = Convert.ToDecimal(row["MontoMovimiento"]),
                SaldoAnterior = Convert.ToDecimal(row["SaldoAnterior"]),
                SaldoPosterior = Convert.ToDecimal(row["SaldoPosterior"]),
                OperacionRelacionada_ID = row["OperacionRelacionada_ID"] != DBNull.Value ? (int?)Convert.ToInt32(row["OperacionRelacionada_ID"]) : null,
                TipoOperacionRelacionada = row["TipoOperacionRelacionada"] != DBNull.Value ? row["TipoOperacionRelacionada"].ToString() : null,
                Cliente_ID = row["Cliente_ID"] != DBNull.Value ? (int?)Convert.ToInt32(row["Cliente_ID"]) : null,
                Proveedor_ID = row["Proveedor_ID"] != DBNull.Value ? (int?)Convert.ToInt32(row["Proveedor_ID"]) : null,
                FechaMovimiento = Convert.ToDateTime(row["FechaMovimiento"]),
                UsuarioMovimiento = row["UsuarioMovimiento"].ToString(),
                Observaciones = row["Observaciones"] != DBNull.Value ? row["Observaciones"].ToString() : null,
                BancoDestino = row["BancoDestino"] != DBNull.Value ? row["BancoDestino"].ToString() : null,
                CuentaDestino = row["CuentaDestino"] != DBNull.Value ? row["CuentaDestino"].ToString() : null,
                NumeroDeposito = row["NumeroDeposito"] != DBNull.Value ? row["NumeroDeposito"].ToString() : null,
                FechaAcreditacion = row["FechaAcreditacion"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row["FechaAcreditacion"]) : null,
                Activo = Convert.ToBoolean(row["Activo"])
            };

            // Crear el objeto Cheque básico
            movimiento.Cheque = new Cheque
            {
                NumeroCheque = row["NumeroCheque"].ToString(),
                Importe = Convert.ToDecimal(row["Importe"])
            };

            return movimiento;
        }
    }
}
