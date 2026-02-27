using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class BLL_Sincronizacion
    {
        private readonly Acceso acc = new Acceso();

        public void SincronizarPendientes()
        {
            DataTable pendientes = acc.ObtenerTablaQuery(
            "SELECT OperacionID, NombreOperacion, Datos FROM OperacionesPendientes WHERE EstadoSync=0");

            foreach (DataRow row in pendientes.Rows)
            {
                string nombreOperacion = row["NombreOperacion"].ToString();
                string datos = row["Datos"].ToString();

                try
                {
                    // 1. Reconstruir parámetros
                    var parametros = Newtonsoft.Json.JsonConvert
                        .DeserializeObject<Dictionary<string, object>>(datos);

                    List<SqlParameter> sqlParams = new List<SqlParameter>();
                    foreach (var kv in parametros)
                        sqlParams.Add(new SqlParameter(kv.Key, kv.Value ?? DBNull.Value));

                    // 2. Ejecutar en CENTRAL
                    acc.Escribir(nombreOperacion, sqlParams.ToArray());

                    // 3. Marcar como sincronizado
                    acc.EscribirQuery("UPDATE OperacionesPendientes SET EstadoSync=1 WHERE OperacionID=@id",
                        new SqlParameter[] { new SqlParameter("@id", row["OperacionID"]) });
                }
                catch (Exception ex)
                {
                    // loguear y seguir con el próximo
                    Console.WriteLine($"❌ Error al sincronizar {nombreOperacion}: {ex.Message}");
                }
            }
        }
    }
}
