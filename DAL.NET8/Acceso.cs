using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;

namespace DAL
{
    public class Acceso
    {
        private SqlConnection conector;
        SqlCommand cmd = new SqlCommand();


        private readonly string connCentral;
        public Acceso()
        {

            connCentral = "Server=VACCDBA.mssql.somee.com;Database=VACCDBA;User Id=Tifon24_SQLLogin_1;Password=12c6aoc8fw;TrustServerCertificate=True;"; // Nico

            conector = new SqlConnection(connCentral);
            cmd = new SqlCommand();
        }

        public void Conectar()
        {
            if (conector.State != ConnectionState.Open)
            {
                try
                {
                    conector.Open(); // intenta CENTRAL
                }
                catch
                {
                        throw new Exception("Servidor central no disponible y local deshabilitado.");
                }
            }
        }

        public void Desconectar()
        {
            if (conector.State != ConnectionState.Closed)
            {
                conector.Close();
            }
        }



        public DataTable Leer(string st, SqlParameter[] parametros = null)
        {

            DataTable tabla = new DataTable();
            SqlDataAdapter adaptador = new SqlDataAdapter(st, conector);


            adaptador.SelectCommand.CommandType = CommandType.StoredProcedure;

            if (parametros != null)
            {
                adaptador.SelectCommand.Parameters.AddRange(parametros);
            }

            adaptador.Fill(tabla);
            return tabla;
        }

        public DataTable LeerQuery(string query, SqlParameter[] parametros = null)
        {
            DataTable tabla = new DataTable();

            using (SqlConnection cn = new SqlConnection(connCentral))
            using (SqlDataAdapter adaptador = new SqlDataAdapter(query, cn))
            {
                adaptador.SelectCommand.CommandType = CommandType.Text;

                if (parametros != null)
                    adaptador.SelectCommand.Parameters.AddRange(parametros);

                cn.Open();
                adaptador.Fill(tabla);
            }

            return tabla;
        }


        public void EjecutarLiquidacionAutomatica()
        {
            using (SqlConnection cn = new SqlConnection(connCentral))
            {
                cn.Open();

                using (SqlCommand cmd = new SqlCommand(
                    "SP_LiquidarComisionesPendientes", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@Porcentaje", SqlDbType.Decimal)
                                  .Value = 5; // o lo que uses

                    cmd.ExecuteNonQuery();
                }
            }
        }



        // ---------------- Escribir Query ----------------
        public int EscribirQuery(string query, SqlParameter[] parametros)
        {
            int r = 0;
            try
            {
                Conectar(); // intenta CENTRAL
                cmd = new SqlCommand(query, conector)
                {
                    CommandType = CommandType.Text
                };
                cmd.Parameters.AddRange(parametros);
                TR = conector.BeginTransaction();
                cmd.Transaction = TR;
                r = cmd.ExecuteNonQuery();
                TR.Commit();
            }
            catch
            {

                TR.Rollback();

            }
            finally { Desconectar(); }
            return r;
        }



        public int Escribir(string storeProc, SqlParameter[] parametros = null)
        {
            int r = 0;
            try
            {
                Conectar();
                cmd = new SqlCommand(storeProc, conector)
                {
                    CommandType = CommandType.StoredProcedure
                };

                if (parametros != null)
                    cmd.Parameters.AddRange(parametros);

                TR = conector.BeginTransaction();
                cmd.Transaction = TR;
                r = cmd.ExecuteNonQuery();
                TR.Commit();

            }
            catch
            {

                TR.Rollback();
    
            }
            finally { Desconectar(); }
            return r;
        }

        SqlTransaction TR;

        void AceptarTX()
        {
            TR.Commit();
        }

        void CancelarTX()
        {
            TR.Rollback();
        }

        public void BulkInsert(string tablaDestino, DataTable dt)
        {
            Conectar();
            using (SqlBulkCopy bulk = new SqlBulkCopy(conector, SqlBulkCopyOptions.Default, TR))
            {
                bulk.DestinationTableName = tablaDestino;

                foreach (DataColumn col in dt.Columns)
                {
                    bulk.ColumnMappings.Add(col.ColumnName, col.ColumnName);
                }

                try
                {
                    bulk.WriteToServer(dt);
                }
                catch
                {
                    CancelarTX();
                    throw;
                }
                finally
                {
                    Desconectar();
                }
            }
        }


        public object ObetenerDatos(string storeProc, SqlParameter[] parametros = null)
        {
            Conectar();

            SqlCommand cmd = new SqlCommand(storeProc, conector);
            cmd.CommandType = CommandType.StoredProcedure;

            if (parametros != null) cmd.Parameters.AddRange(parametros);

            object Resultado = cmd.ExecuteScalar();

            Desconectar();

            return Resultado;
        }
        public DataSet LeerConResultados(string sp, SqlParameter[] parametros = null)
        {
            DataSet ds = new DataSet();

            Conectar();

            using (SqlCommand cmd = new SqlCommand(sp, conector))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                if (parametros != null)
                    cmd.Parameters.AddRange(parametros);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
            }

            Desconectar();

            return ds;
        }

        public object ObetenerDatosQuery(string query, SqlParameter[] parametros = null)
        {
            Conectar();

            SqlCommand cmd = new SqlCommand(query, conector);
            cmd.CommandType = CommandType.Text;

            if (parametros != null) cmd.Parameters.AddRange(parametros);

            object Resultado = cmd.ExecuteScalar();

            Desconectar();

            return Resultado;
        }

        public DataTable ObtenerTablaQuery(string query, SqlParameter[] parametros = null)
        {
            Conectar();

            SqlCommand cmd = new SqlCommand(query, conector);
            cmd.CommandType = CommandType.Text;

            if (parametros != null) cmd.Parameters.AddRange(parametros);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            Desconectar();

            return dt;
        }
    }
}
