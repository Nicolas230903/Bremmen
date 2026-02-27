//using System;
//using System.Collections.Generic;
//using Microsoft.Data.SqlClient;
//using System.Data;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace DAL
//{
//    public class SincronizacionLocal
//    {
//        private readonly string connCentral = "Data Source=NICOLAS;Initial Catalog=Pini;Integrated Security=True;TrustServerCertificate=True;";
//        //private readonly string connCentral = "Data Source = SERVIDOR\\MSSQLSERVER01,1435; Initial Catalog = PapelKorn2; User Id = usuarioRed2; Password = PK1234; TrustServerCertificate = True;";

//        private readonly string connLocal1 = "Data Source=CAJA1;Initial Catalog=PapelKorn2;Integrated Security=True;TrustServerCertificate=True;";
//        private readonly string connLocal2 = "Data Source=DESKTOP-E1U4VIP\\SQLEXPRESS;Initial Catalog=PapelKorn2;Integrated Security=True;TrustServerCertificate=True;";

//        // 🔹 Lista de tablas maestras que querés mantener actualizadas
//        private readonly string[] tablasSincronizables =
//        {
//            "Clientes",
//            "Productos",
//            "Proveedores",
//            "FormasPago",
//            "Depositos",
//            "Stock"
//        };

//        // 🔹 Detecta automáticamente cuál base local está disponible
//        private string ObtenerConexionLocalDisponible()
//        {
//            if (ProbarConexion(connLocal1))
//            {
//                Console.WriteLine("✅ Sincronizando con CAJA1");
//                return connLocal1;
//            }
//            else if (ProbarConexion(connLocal2))
//            {
//                Console.WriteLine("⚠️ CAJA1 no disponible, usando DESKTOP-BDFQGFP\\SQLEXPRESS");
//                return connLocal2;
//            }
//            else
//            {
//                Console.WriteLine("❌ Ninguna base local disponible para sincronizar.");
//                return null;
//            }
//        }


//        private bool ProbarConexion(string cadena)
//        {
//            try
//            {
//                var builder = new SqlConnectionStringBuilder(cadena)
//                {
//                    ConnectTimeout = 2
//                };
//                using (var conn = new SqlConnection(builder.ConnectionString))
//                {
//                    conn.Open();
//                    return true;
//                }
//            }
//            catch
//            {
//                return false;
//            }
//        }


//        public void SincronizarTablasBase()
//        {
//            string connLocal = ObtenerConexionLocalDisponible();
//            if (connLocal == null)
//                return; // 🚫 Ninguna conexión local disponible

//            foreach (var tabla in tablasSincronizables)
//            {
//                try
//                {
//                    SincronizarTabla(tabla, connLocal);
//                    Console.WriteLine($"✅ Tabla {tabla} sincronizada correctamente.");
//                }
//                catch (Exception ex)
//                {
//                    Console.WriteLine($"⚠️ Error al sincronizar {tabla}: {ex.Message}");
//                }
//            }
//        }

//        private DataTable ObtenerDatosCentrales(string tabla)
//        {
//            using (SqlConnection conn = new SqlConnection(connCentral))
//            {
//                conn.Open();
//                using (SqlDataAdapter da = new SqlDataAdapter($"SELECT * FROM {tabla}", conn))
//                {
//                    DataTable dt = new DataTable();
//                    da.Fill(dt);
//                    return dt;
//                }
//            }
//        }

//        private void SincronizarTabla(string tabla, string connLocal)
//        {
//            DataTable datosCentral = ObtenerDatosCentrales(tabla);

//            using (SqlConnection connLocalSql = new SqlConnection(connLocal))
//            {
//                connLocalSql.Open();

//                foreach (DataRow fila in datosCentral.Rows)
//                {
//                    var columnas = string.Join(",", datosCentral.Columns.Cast<DataColumn>().Select(c => c.ColumnName));
//                    var parametros = string.Join(",", datosCentral.Columns.Cast<DataColumn>().Select(c => "@" + c.ColumnName));

//                    string pk = datosCentral.Columns[0].ColumnName; // 👈 asumimos que la primera columna es la PK

//                    string updateQuery = $"UPDATE {tabla} SET " +
//                        string.Join(",", datosCentral.Columns.Cast<DataColumn>().Skip(1).Select(c => $"{c.ColumnName}=@{c.ColumnName}")) +
//                        $" WHERE {pk}=@{pk}; " +
//                        $"IF @@ROWCOUNT=0 INSERT INTO {tabla} ({columnas}) VALUES ({parametros});";

//                    using (SqlCommand cmd = new SqlCommand(updateQuery, connLocalSql))
//                    {
//                        foreach (DataColumn col in datosCentral.Columns)
//                        {
//                            cmd.Parameters.AddWithValue("@" + col.ColumnName, fila[col.ColumnName] ?? DBNull.Value);
//                        }

//                        cmd.ExecuteNonQuery();
//                    }
//                }
//            }
//        }
//    }
//}
