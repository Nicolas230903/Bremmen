using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace BLL.Galicia
{
    public static class ApiGalicia
    {
        private static readonly string ApiKey = "TU_API_KEY_GALICIA";
        private static readonly string Convenio = "TU_NUMERO_CONVENIO";

        private static readonly string BaseUrl = "https://api.bancogalicia.com.ar/open-banking/payments";

        public static async Task<DataTable> ObtenerPagosAsync(DateTime? desde = null, DateTime? hasta = null)
        {
            using (var client = new HttpClient())
            {
                // Autenticación
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", ApiKey);

                // Construir URL con parámetros
                string url = $"{BaseUrl}?convenio={Convenio}";
                if (desde.HasValue) url += $"&from={desde:yyyy-MM-dd}";
                if (hasta.HasValue) url += $"&to={hasta:yyyy-MM-dd}";

                var response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();

                string json = await response.Content.ReadAsStringAsync();
                JObject result = JObject.Parse(json);

                // Crear DataTable para devolver al formulario
                var dt = new DataTable();
                dt.Columns.Add("ID");
                dt.Columns.Add("Fecha");
                dt.Columns.Add("Cliente");
                dt.Columns.Add("Monto", typeof(decimal));
                dt.Columns.Add("Estado");
                dt.Columns.Add("Medio");

                // ⚠️ La estructura de JSON depende del API de Galicia.
                // Supongamos que la respuesta tiene un nodo "payments"
                foreach (var item in result["payments"])
                {
                    string id = (string)item["id"];
                    string fecha = (string)item["date"] ?? "N/A";
                    string cliente = (string)item["payer"]?["name"] ?? "N/A";
                    decimal monto = (decimal?)item["amount"] ?? 0;
                    string estado = (string)item["status"] ?? "N/A";
                    string medio = (string)item["method"] ?? "N/A";

                    dt.Rows.Add(id, fecha, cliente, monto, estado, medio);
                }

                return dt;
            }
        }
    }
}
