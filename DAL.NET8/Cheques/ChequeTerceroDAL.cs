using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using BE.Cheques;
using Microsoft.Data.SqlClient;

namespace DAL.Cheques
{
    public class ChequeTerceroDAL
    {
        private readonly Acceso _acceso;

        public ChequeTerceroDAL()
        {
            _acceso = new Acceso();
        }

        public int InsertarChequeTercero(ChequeTercero chequeTercero)
        {
            string query = @"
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

            SqlParameter[] parameters = {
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

            return _acceso.EscribirQuery(query, parameters);
        }

        public int ActualizarChequeTercero(ChequeTercero chequeTercero)
        {
            string query = @"
                UPDATE ChequesTerceros SET
                    ClienteNombre = @ClienteNombre,
                    ClienteDNI = @ClienteDNI,
                    ClienteCUIT = @ClienteCUIT,
                    ClienteDireccion = @ClienteDireccion,
                    ClienteTelefono = @ClienteTelefono,
                    Verificado = @Verificado,
                    FechaVerificacion = @FechaVerificacion,
                    VerificadoPor = @VerificadoPor,
                    ObservacionesVerificacion = @ObservacionesVerificacion,
                    RutaImagenFrente = @RutaImagenFrente,
                    RutaImagenDorso = @RutaImagenDorso,
                    ScoreRiesgo = @ScoreRiesgo,
                    MotivoRechazo = @MotivoRechazo,
                    FechaRechazo = @FechaRechazo
                WHERE ChequeTercero_ID = @ChequeTercero_ID";

            SqlParameter[] parameters = {
                new SqlParameter("@ChequeTercero_ID", chequeTercero.ChequeTercero_ID),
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

            return _acceso.EscribirQuery(query, parameters);
        }

        public ChequeTercero ObtenerChequeTerceroPorId(int chequeTerceroId)
        {
            string query = @"
                SELECT ct.*, c.* 
                FROM ChequesTerceros ct
                INNER JOIN Cheques c ON ct.Cheque_ID = c.Cheque_ID
                WHERE ct.ChequeTercero_ID = @ChequeTercero_ID AND c.Activo = 1";

            SqlParameter[] parameters = { new SqlParameter("@ChequeTercero_ID", chequeTerceroId) };

            DataTable dt = _acceso.LeerQuery(query, parameters);
            if (dt.Rows.Count > 0)
            {
                return MapearChequeTercero(dt.Rows[0]);
            }
            return null;
        }

        public ChequeTercero ObtenerChequeTerceroPorChequeId(int chequeId)
        {
            string query = @"
                SELECT ct.*, c.* 
                FROM ChequesTerceros ct
                INNER JOIN Cheques c ON ct.Cheque_ID = c.Cheque_ID
                WHERE ct.Cheque_ID = @Cheque_ID AND c.Activo = 1";

            SqlParameter[] parameters = { new SqlParameter("@Cheque_ID", chequeId) };

            DataTable dt = _acceso.LeerQuery(query, parameters);
            if (dt.Rows.Count > 0)
            {
                return MapearChequeTercero(dt.Rows[0]);
            }
            return null;
        }

        public List<ChequeTercero> ObtenerChequesTercerosPorCliente(int clienteId)
        {
            string query = @"
                SELECT ct.*, c.* 
                FROM ChequesTerceros ct
                INNER JOIN Cheques c ON ct.Cheque_ID = c.Cheque_ID
                WHERE c.Cliente_ID = @Cliente_ID AND c.Activo = 1
                ORDER BY c.FechaVencimiento";

            SqlParameter[] parameters = { new SqlParameter("@Cliente_ID", clienteId) };

            DataTable dt = _acceso.LeerQuery(query, parameters);
            List<ChequeTercero> cheques = new List<ChequeTercero>();

            foreach (DataRow row in dt.Rows)
            {
                cheques.Add(MapearChequeTercero(row));
            }

            return cheques;
        }

        public List<ChequeTercero> ObtenerChequesNoVerificados()
        {
            string query = @"
                SELECT ct.*, c.* 
                FROM ChequesTerceros ct
                INNER JOIN Cheques c ON ct.Cheque_ID = c.Cheque_ID
                WHERE ct.Verificado = 0 AND c.Activo = 1 AND c.Estado = 'EnCartera'
                ORDER BY c.FechaVencimiento";

            DataTable dt = _acceso.LeerQuery(query);
            List<ChequeTercero> cheques = new List<ChequeTercero>();

            foreach (DataRow row in dt.Rows)
            {
                cheques.Add(MapearChequeTercero(row));
            }

            return cheques;
        }

        public List<ChequeTercero> ObtenerChequesPorRiesgo(int scoreMinimo, int scoreMaximo)
        {
            string query = @"
                SELECT ct.*, c.* 
                FROM ChequesTerceros ct
                INNER JOIN Cheques c ON ct.Cheque_ID = c.Cheque_ID
                WHERE ct.ScoreRiesgo BETWEEN @ScoreMinimo AND @ScoreMaximo 
                AND c.Activo = 1 AND c.Estado = 'EnCartera'
                ORDER BY ct.ScoreRiesgo DESC, c.FechaVencimiento";

            SqlParameter[] parameters = {
                new SqlParameter("@ScoreMinimo", scoreMinimo),
                new SqlParameter("@ScoreMaximo", scoreMaximo)
            };

            DataTable dt = _acceso.LeerQuery(query, parameters);
            List<ChequeTercero> cheques = new List<ChequeTercero>();

            foreach (DataRow row in dt.Rows)
            {
                cheques.Add(MapearChequeTercero(row));
            }

            return cheques;
        }

        public List<ChequeTercero> ObtenerTodosChequesTerceros()
        {
            string query = @"
                SELECT ct.*, c.* 
                FROM ChequesTerceros ct
                INNER JOIN Cheques c ON ct.Cheque_ID = c.Cheque_ID
                WHERE c.Activo = 1
                ORDER BY c.FechaVencimiento";

            DataTable dt = _acceso.LeerQuery(query);
            List<ChequeTercero> cheques = new List<ChequeTercero>();

            foreach (DataRow row in dt.Rows)
            {
                cheques.Add(MapearChequeTercero(row));
            }

            return cheques;
        }

        public int VerificarCheque(int chequeTerceroId, string verificadoPor, string observaciones)
        {
            string query = @"
                UPDATE ChequesTerceros SET
                    Verificado = 1,
                    FechaVerificacion = GETDATE(),
                    VerificadoPor = @VerificadoPor,
                    ObservacionesVerificacion = @ObservacionesVerificacion
                WHERE ChequeTercero_ID = @ChequeTercero_ID";

            SqlParameter[] parameters = {
                new SqlParameter("@ChequeTercero_ID", chequeTerceroId),
                new SqlParameter("@VerificadoPor", verificadoPor),
                new SqlParameter("@ObservacionesVerificacion", observaciones ?? (object)DBNull.Value)
            };

            return _acceso.EscribirQuery(query, parameters);
        }

        public int RechazarCheque(int chequeTerceroId, string motivoRechazo)
        {
            string query = @"
                UPDATE ChequesTerceros SET
                    MotivoRechazo = @MotivoRechazo,
                    FechaRechazo = GETDATE()
                WHERE ChequeTercero_ID = @ChequeTercero_ID";

            SqlParameter[] parameters = {
                new SqlParameter("@ChequeTercero_ID", chequeTerceroId),
                new SqlParameter("@MotivoRechazo", motivoRechazo)
            };

            return _acceso.EscribirQuery(query, parameters);
        }

        public int EliminarChequeTercero(int chequeTerceroId)
        {
            string query = @"
                DELETE FROM ChequesTerceros 
                WHERE ChequeTercero_ID = @ChequeTercero_ID";

            SqlParameter[] parameters = { new SqlParameter("@ChequeTercero_ID", chequeTerceroId) };

            return _acceso.EscribirQuery(query, parameters);
        }

        private ChequeTercero MapearChequeTercero(DataRow row)
        {
            var chequeTercero = new ChequeTercero
            {
                ChequeTercero_ID = Convert.ToInt32(row["ChequeTercero_ID"]),
                ClienteNombre = row["ClienteNombre"] != DBNull.Value ? row["ClienteNombre"].ToString() : null,
                ClienteDNI = row["ClienteDNI"] != DBNull.Value ? row["ClienteDNI"].ToString() : null,
                ClienteCUIT = row["ClienteCUIT"] != DBNull.Value ? row["ClienteCUIT"].ToString() : null,
                ClienteDireccion = row["ClienteDireccion"] != DBNull.Value ? row["ClienteDireccion"].ToString() : null,
                ClienteTelefono = row["ClienteTelefono"] != DBNull.Value ? row["ClienteTelefono"].ToString() : null,
                Verificado = Convert.ToBoolean(row["Verificado"]),
                FechaVerificacion = row["FechaVerificacion"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row["FechaVerificacion"]) : null,
                VerificadoPor = row["VerificadoPor"] != DBNull.Value ? row["VerificadoPor"].ToString() : null,
                ObservacionesVerificacion = row["ObservacionesVerificacion"] != DBNull.Value ? row["ObservacionesVerificacion"].ToString() : null,
                RutaImagenFrente = row["RutaImagenFrente"] != DBNull.Value ? row["RutaImagenFrente"].ToString() : null,
                RutaImagenDorso = row["RutaImagenDorso"] != DBNull.Value ? row["RutaImagenDorso"].ToString() : null,
                ScoreRiesgo = Convert.ToInt32(row["ScoreRiesgo"]),
                MotivoRechazo = row["MotivoRechazo"] != DBNull.Value ? row["MotivoRechazo"].ToString() : null,
                FechaRechazo = row["FechaRechazo"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row["FechaRechazo"]) : null
            };

            // Mapear datos del cheque base
            chequeTercero.Cheque_ID = Convert.ToInt32(row["Cheque_ID"]);
            chequeTercero.NumeroCheque = row["NumeroCheque"].ToString();
            chequeTercero.Importe = Convert.ToDecimal(row["Importe"]);
            chequeTercero.FechaEmision = Convert.ToDateTime(row["FechaEmision"]);
            chequeTercero.FechaVencimiento = Convert.ToDateTime(row["FechaVencimiento"]);
            chequeTercero.Banco = row["Banco"].ToString();
            chequeTercero.Sucursal = row["Sucursal"] != DBNull.Value ? row["Sucursal"].ToString() : null;
            chequeTercero.CuentaBancaria = row["CuentaBancaria"] != DBNull.Value ? row["CuentaBancaria"].ToString() : null;
            chequeTercero.Titular = row["Titular"].ToString();
            chequeTercero.CUITTitular = row["CUITTitular"] != DBNull.Value ? row["CUITTitular"].ToString() : null;
            chequeTercero.Observaciones = row["Observaciones"] != DBNull.Value ? row["Observaciones"].ToString() : null;
            chequeTercero.Estado = row["Estado"].ToString();
            chequeTercero.TipoCheque = row["TipoCheque"].ToString();
            chequeTercero.Cliente_ID = row["Cliente_ID"] != DBNull.Value ? (int?)Convert.ToInt32(row["Cliente_ID"]) : null;
            chequeTercero.Proveedor_ID = row["Proveedor_ID"] != DBNull.Value ? (int?)Convert.ToInt32(row["Proveedor_ID"]) : null;
            chequeTercero.OperacionOrigen_ID = row["OperacionOrigen_ID"] != DBNull.Value ? (int?)Convert.ToInt32(row["OperacionOrigen_ID"]) : null;
            chequeTercero.TipoOperacionOrigen = row["TipoOperacionOrigen"] != DBNull.Value ? row["TipoOperacionOrigen"].ToString() : null;
            chequeTercero.FechaRegistro = Convert.ToDateTime(row["FechaRegistro"]);
            chequeTercero.FechaDeposito = row["FechaDeposito"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row["FechaDeposito"]) : null;
            chequeTercero.FechaPago = row["FechaPago"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row["FechaPago"]) : null;
            chequeTercero.FechaRetiro = row["FechaRetiro"] != DBNull.Value ? (DateTime?)Convert.ToDateTime(row["FechaRetiro"]) : null;
            chequeTercero.Activo = Convert.ToBoolean(row["Activo"]);
            chequeTercero.UsuarioRegistro = row["UsuarioRegistro"].ToString();

            return chequeTercero;
        }
    }
}
