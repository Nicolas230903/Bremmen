using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using BE.Cheques;
using Microsoft.Data.SqlClient;

namespace DAL.Cheques
{
    public class ChequePropioDAL
    {
        private readonly Acceso _acceso;

        public ChequePropioDAL()
        {
            _acceso = new Acceso();
        }

        public int InsertarChequePropio(ChequePropio chequePropio)
        {
            string query = @"
                INSERT INTO ChequesPropios (
                    Cheque_ID, NumeroCuentaEmpresa, CuentaBancariaEmpresa_ID, 
                    Firmante, CargoFirmante, AutorizadoPor, MotivoEmision
                )
                VALUES (
                    @Cheque_ID, @NumeroCuentaEmpresa, @CuentaBancariaEmpresa_ID, 
                    @Firmante, @CargoFirmante, @AutorizadoPor, @MotivoEmision
                );
                SELECT SCOPE_IDENTITY();";

            SqlParameter[] parameters = {
                new SqlParameter("@Cheque_ID", chequePropio.Cheque_ID),
                new SqlParameter("@NumeroCuentaEmpresa", chequePropio.NumeroCuentaEmpresa),
                new SqlParameter("@CuentaBancariaEmpresa_ID", chequePropio.CuentaBancariaEmpresa_ID),
                new SqlParameter("@Firmante", chequePropio.Firmante),
                new SqlParameter("@CargoFirmante", chequePropio.CargoFirmante ?? (object)DBNull.Value),
                new SqlParameter("@AutorizadoPor", chequePropio.AutorizadoPor ?? (object)DBNull.Value),
                new SqlParameter("@MotivoEmision", chequePropio.MotivoEmision ?? (object)DBNull.Value)
            };

            return _acceso.EscribirQuery(query, parameters);
        }

        public int ActualizarChequePropio(ChequePropio chequePropio)
        {
            string query = @"
                UPDATE ChequesPropios SET
                    NumeroCuentaEmpresa = @NumeroCuentaEmpresa,
                    CuentaBancariaEmpresa_ID = @CuentaBancariaEmpresa_ID,
                    Firmante = @Firmante,
                    CargoFirmante = @CargoFirmante,
                    AutorizadoPor = @AutorizadoPor,
                    MotivoEmision = @MotivoEmision
                WHERE ChequePropio_ID = @ChequePropio_ID";

            SqlParameter[] parameters = {
                new SqlParameter("@ChequePropio_ID", chequePropio.ChequePropio_ID),
                new SqlParameter("@NumeroCuentaEmpresa", chequePropio.NumeroCuentaEmpresa),
                new SqlParameter("@CuentaBancariaEmpresa_ID", chequePropio.CuentaBancariaEmpresa_ID),
                new SqlParameter("@Firmante", chequePropio.Firmante),
                new SqlParameter("@CargoFirmante", chequePropio.CargoFirmante ?? (object)DBNull.Value),
                new SqlParameter("@AutorizadoPor", chequePropio.AutorizadoPor ?? (object)DBNull.Value),
                new SqlParameter("@MotivoEmision", chequePropio.MotivoEmision ?? (object)DBNull.Value)
            };

            return _acceso.EscribirQuery(query, parameters);
        }

        public ChequePropio ObtenerChequePropioPorId(int chequePropioId)
        {
            string query = @"
                SELECT cp.*, c.* 
                FROM ChequesPropios cp
                INNER JOIN Cheques c ON cp.Cheque_ID = c.Cheque_ID
                WHERE cp.ChequePropio_ID = @ChequePropio_ID AND c.Activo = 1";

            SqlParameter[] parameters = { new SqlParameter("@ChequePropio_ID", chequePropioId) };

            DataTable dt = _acceso.LeerQuery(query, parameters);
            if (dt.Rows.Count > 0)
            {
                return MapearChequePropio(dt.Rows[0]);
            }
            return null;
        }

        public ChequePropio ObtenerChequePropioPorChequeId(int chequeId)
        {
            string query = @"
                SELECT cp.*, c.* 
                FROM ChequesPropios cp
                INNER JOIN Cheques c ON cp.Cheque_ID = c.Cheque_ID
                WHERE cp.Cheque_ID = @Cheque_ID AND c.Activo = 1";

            SqlParameter[] parameters = { new SqlParameter("@Cheque_ID", chequeId) };

            DataTable dt = _acceso.LeerQuery(query, parameters);
            if (dt.Rows.Count > 0)
            {
                return MapearChequePropio(dt.Rows[0]);
            }
            return null;
        }

        public List<ChequePropio> ObtenerChequesPropiosPorCuenta(int cuentaBancariaId)
        {
            string query = @"
                SELECT cp.*, c.* 
                FROM ChequesPropios cp
                INNER JOIN Cheques c ON cp.Cheque_ID = c.Cheque_ID
                WHERE cp.CuentaBancariaEmpresa_ID = @CuentaBancariaEmpresa_ID AND c.Activo = 1
                ORDER BY c.FechaVencimiento";

            SqlParameter[] parameters = { new SqlParameter("@CuentaBancariaEmpresa_ID", cuentaBancariaId) };

            DataTable dt = _acceso.LeerQuery(query, parameters);
            List<ChequePropio> cheques = new List<ChequePropio>();

            foreach (DataRow row in dt.Rows)
            {
                cheques.Add(MapearChequePropio(row));
            }

            return cheques;
        }

        public List<ChequePropio> ObtenerTodosChequesPropios()
        {
            string query = @"
                SELECT cp.*, c.* 
                FROM ChequesPropios cp
                INNER JOIN Cheques c ON cp.Cheque_ID = c.Cheque_ID
                WHERE c.Activo = 1
                ORDER BY c.FechaVencimiento";

            DataTable dt = _acceso.LeerQuery(query);
            List<ChequePropio> cheques = new List<ChequePropio>();

            foreach (DataRow row in dt.Rows)
            {
                cheques.Add(MapearChequePropio(row));
            }

            return cheques;
        }

        public int EliminarChequePropio(int chequePropioId)
        {
            string query = @"
                DELETE FROM ChequesPropios 
                WHERE ChequePropio_ID = @ChequePropio_ID";

            SqlParameter[] parameters = { new SqlParameter("@ChequePropio_ID", chequePropioId) };

            return _acceso.EscribirQuery(query, parameters);
        }

        private ChequePropio MapearChequePropio(DataRow row)
        {
            var chequePropio = new ChequePropio
            {
                ChequePropio_ID = Convert.ToInt32(row["ChequePropio_ID"]),
                NumeroCuentaEmpresa = row["NumeroCuentaEmpresa"].ToString(),
                CuentaBancariaEmpresa_ID = Convert.ToInt32(row["CuentaBancariaEmpresa_ID"]),
                Firmante = row["Firmante"].ToString(),
                CargoFirmante = row["CargoFirmante"] != DBNull.Value ? row["CargoFirmante"].ToString() : null,
                AutorizadoPor = row["AutorizadoPor"] != DBNull.Value ? row["AutorizadoPor"].ToString() : null,
                MotivoEmision = row["MotivoEmision"] != DBNull.Value ? row["MotivoEmision"].ToString() : null
            };

            // Mapear datos del cheque base
            chequePropio.Cheque_ID = Convert.ToInt32(row["Cheque_ID"]);
            chequePropio.NumeroCheque = row["NumeroCheque"].ToString();
            chequePropio.Importe = Convert.ToDecimal(row["Importe"]);
            chequePropio.FechaEmision = Convert.ToDateTime(row["FechaEmision"]);
            chequePropio.FechaVencimiento = Convert.ToDateTime(row["FechaVencimiento"]);
            chequePropio.Banco = row["Banco"].ToString();
            chequePropio.Sucursal = row["Sucursal"] != DBNull.Value ? row["Sucursal"].ToString() : null;
            chequePropio.CuentaBancaria = row["CuentaBancaria"] != DBNull.Value ? row["CuentaBancaria"].ToString() : null;
            chequePropio.Titular = row["Titular"].ToString();
            chequePropio.CUITTitular = row["CUITTitular"] != DBNull.Value ? row["CUITTitular"].ToString() : null;
            chequePropio.Observaciones = row["Observaciones"] != DBNull.Value ? row["Observaciones"].ToString() : null;
            chequePropio.Estado = row["Estado"].ToString();
            chequePropio.TipoCheque = row["TipoCheque"].ToString();
            chequePropio.Cliente_ID = row["Cliente_ID"] != DBNull.Value ? (int?)Convert.ToInt32(row["Cliente_ID"]) : null;
            chequePropio.Proveedor_ID = row["Proveedor_ID"] != DBNull.Value ? (int?)Convert.ToInt32(row["Proveedor_ID"]) : null;
            chequePropio.OperacionOrigen_ID = row["OperacionOrigen_ID"] != DBNull.Value ? (int?)Convert.ToInt32(row["OperacionOrigen_ID"]) : null;
            chequePropio.TipoOperacionOrigen = row["TipoOperacionOrigen"] != DBNull.Value ? row["TipoOperacionOrigen"].ToString() : null;
            chequePropio.FechaRegistro = Convert.ToDateTime(row["FechaRegistro"]);
            chequePropio.FechaDeposito = row["FechaDeposito"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row["FechaDeposito"]) : null;
            chequePropio.FechaPago = row["FechaPago"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row["FechaPago"]) : null;
            chequePropio.FechaRetiro = row["FechaRetiro"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row["FechaRetiro"]) : null;
            chequePropio.Activo = Convert.ToBoolean(row["Activo"]);
            chequePropio.UsuarioRegistro = row["UsuarioRegistro"].ToString();

            return chequePropio;
        }
    }
}
