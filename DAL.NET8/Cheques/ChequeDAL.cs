using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using BE.Cheques;
using Microsoft.Data.SqlClient;

namespace DAL.Cheques
{
    public class ChequeDAL
    {
        private readonly Acceso _acceso;

        public ChequeDAL()
        {
            _acceso = new Acceso();
        }

        public int InsertarCheque(Cheque cheque)
        {
            string query = @"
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

           SqlParameter[] parameters = {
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

            return _acceso.EscribirQuery(query, parameters);
        }

        public int ActualizarCheque(Cheque cheque)
        {
            string query = @"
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

            SqlParameter[] parameters = {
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

            return _acceso.EscribirQuery(query, parameters);
        }

        public Cheque ObtenerChequePorId(int chequeId)
        {
            string query = "SELECT * FROM Cheques WHERE Cheque_ID = @Cheque_ID AND Activo = 1";
            SqlParameter[] parameters = { new SqlParameter("@Cheque_ID", chequeId) };

            DataTable dt = _acceso.LeerQuery(query, parameters);
            if (dt.Rows.Count > 0)
            {
                return MapearCheque(dt.Rows[0]);
            }
            return null;
        }

        public Cheque ObtenerChequePorNumero(string numeroCheque)
        {
            string query = "SELECT * FROM Cheques WHERE NumeroCheque = @NumeroCheque AND Activo = 1";
            SqlParameter[] parameters = { new SqlParameter("@NumeroCheque", numeroCheque) };

            DataTable dt = _acceso.LeerQuery(query, parameters);
            if (dt.Rows.Count > 0)
            {
                return MapearCheque(dt.Rows[0]);
            }
            return null;
        }

        public List<Cheque> ObtenerChequesPorEstado(string estado)
        {
            string query = "SELECT * FROM Cheques WHERE Estado = @Estado AND Activo = 1 ORDER BY FechaVencimiento";
            SqlParameter[] parameters = { new SqlParameter("@Estado", estado) };

            DataTable dt = _acceso.LeerQuery(query, parameters);
            List<Cheque> cheques = new List<Cheque>();

            foreach (DataRow row in dt.Rows)
            {
                cheques.Add(MapearCheque(row));
            }

            return cheques;
        }

        public List<Cheque> ObtenerChequesEnCartera()
        {
            return ObtenerChequesPorEstado("EnCartera");
        }

        public List<Cheque> ObtenerChequesPorCliente(int clienteId)
        {
            string query = "SELECT * FROM Cheques WHERE Cliente_ID = @Cliente_ID AND Activo = 1 ORDER BY FechaVencimiento";
            SqlParameter[] parameters = { new SqlParameter("@Cliente_ID", clienteId) };

            DataTable dt = _acceso.LeerQuery(query, parameters);
            List<Cheque> cheques = new List<Cheque>();

            foreach (DataRow row in dt.Rows)
            {
                cheques.Add(MapearCheque(row));
            }

            return cheques;
        }

        public List<Cheque> ObtenerChequesPorVencimiento(DateTime fechaDesde, DateTime fechaHasta)
        {
            string query = @"
                SELECT * FROM Cheques 
                WHERE FechaVencimiento BETWEEN @FechaDesde AND @FechaHasta 
                AND Activo = 1 
                ORDER BY FechaVencimiento";

            SqlParameter[] parameters = {
                new SqlParameter("@FechaDesde", fechaDesde),
                new SqlParameter("@FechaHasta", fechaHasta)
            };

            DataTable dt = _acceso.LeerQuery(query, parameters);
            List<Cheque> cheques = new List<Cheque>();

            foreach (DataRow row in dt.Rows)
            {
                cheques.Add(MapearCheque(row));
            }

            return cheques;
        }

        public List<Cheque> BuscarCheques(string filtro)
        {
            string query = @"
                SELECT * FROM Cheques 
                WHERE (NumeroCheque LIKE @Filtro OR 
                       Banco LIKE @Filtro OR 
                       Titular LIKE @Filtro OR 
                       CUITTitular LIKE @Filtro)
                AND Activo = 1 
                ORDER BY FechaVencimiento";

            SqlParameter[] parameters = { 
                new SqlParameter("@Filtro", "%" + filtro + "%")
            };

            DataTable dt = _acceso.LeerQuery(query, parameters);
            List<Cheque> cheques = new List<Cheque>();

            foreach (DataRow row in dt.Rows)
            {
                cheques.Add(MapearCheque(row));
            }

            return cheques;
        }

        public int EliminarCheque(int chequeId)
        {
            string query = "UPDATE Cheques SET Activo = 0 WHERE Cheque_ID = @Cheque_ID";
            SqlParameter[] parameters = { new SqlParameter("@Cheque_ID", chequeId) };

            return _acceso.Escribir(query, parameters);
        }

        public bool ExisteNumeroCheque(string numeroCheque, int? chequeId = null)
        {
            string query = "SELECT COUNT(*) FROM Cheques WHERE NumeroCheque = @NumeroCheque AND Activo = 1";
            
            if (chequeId.HasValue)
            {
                query += " AND Cheque_ID != @Cheque_ID";
            }

            SqlParameter[] parameters = chequeId.HasValue
                ? new[] {
                    new SqlParameter("@NumeroCheque", numeroCheque),
                    new SqlParameter("@Cheque_ID", chequeId.Value)
                }
                : new[] {
                    new SqlParameter("@NumeroCheque", numeroCheque)
                };

            int count = Convert.ToInt32(_acceso.ObetenerDatosQuery(query, parameters));
            return count > 0;
        }

        private Cheque MapearCheque(DataRow row)
        {
            return new Cheque
            {
                Cheque_ID = Convert.ToInt32(row["Cheque_ID"]),
                NumeroCheque = row["NumeroCheque"].ToString(),
                Importe = Convert.ToDecimal(row["Importe"]),
                FechaEmision = Convert.ToDateTime(row["FechaEmision"]),
                FechaVencimiento = Convert.ToDateTime(row["FechaVencimiento"]),
                Banco = row["Banco"].ToString(),
                Sucursal = row["Sucursal"] != DBNull.Value ? row["Sucursal"].ToString() : null,
                CuentaBancaria = row["CuentaBancaria"] != DBNull.Value ? row["CuentaBancaria"].ToString() : null,
                Titular = row["Titular"].ToString(),
                CUITTitular = row["CUITTitular"] != DBNull.Value ? row["CUITTitular"].ToString() : null,
                Observaciones = row["Observaciones"] != DBNull.Value ? row["Observaciones"].ToString() : null,
                Estado = row["Estado"].ToString(),
                TipoCheque = row["TipoCheque"].ToString(),
                Cliente_ID = row["Cliente_ID"] != DBNull.Value ? (int?)Convert.ToInt32(row["Cliente_ID"]) : null,
                Proveedor_ID = row["Proveedor_ID"] != DBNull.Value ? (int?)Convert.ToInt32(row["Proveedor_ID"]) : null,
                OperacionOrigen_ID = row["OperacionOrigen_ID"] != DBNull.Value ? (int?)Convert.ToInt32(row["OperacionOrigen_ID"]) : null,
                TipoOperacionOrigen = row["TipoOperacionOrigen"] != DBNull.Value ? row["TipoOperacionOrigen"].ToString() : null,
                FechaRegistro = Convert.ToDateTime(row["FechaRegistro"]),
                FechaDeposito = row["FechaDeposito"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row["FechaDeposito"]) : null,
                FechaPago = row["FechaPago"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row["FechaPago"]) : null,
                FechaRetiro = row["FechaRetiro"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row["FechaRetiro"]) : null,
                Activo = Convert.ToBoolean(row["Activo"]),
                UsuarioRegistro = row["UsuarioRegistro"].ToString()
            };
        }
    }
}
