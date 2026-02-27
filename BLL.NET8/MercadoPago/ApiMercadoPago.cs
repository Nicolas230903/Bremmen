using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using DAL.Mercado_Pago;
using BE.MercadoPago;

namespace BLL.MercadoPago
{
    public class ApiMercadoPago
    {
        private readonly string _accessToken;

        public ApiMercadoPago()
        {
            Mp_MercadoPago dal = new Mp_MercadoPago();
            DataTable dt = dal.GetDatos();
            if (dt.Rows.Count == 0)
                throw new Exception("No hay configuración de Mercado Pago.");

            DataRow row = dt.Rows[0];  // primer registro

            _accessToken = row["AccessToken"].ToString();

            if (string.IsNullOrEmpty(_accessToken))
                throw new Exception("El Access Token no está configurado.");
        }

        public async Task<DataTable> ObtenerPagosAsync()
        {
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", _accessToken);

                var response = await client.GetAsync("https://api.mercadopago.com/v1/payments/search?sort=date_created&criteria=desc&limit=10");

                response.EnsureSuccessStatusCode();
                string json = await response.Content.ReadAsStringAsync();

                JObject result = JObject.Parse(json);

                var dt = new DataTable();
                dt.Columns.Add("ID");
                dt.Columns.Add("Fecha");
                dt.Columns.Add("Cliente");
                dt.Columns.Add("Monto", typeof(decimal));
                dt.Columns.Add("Estado");
                dt.Columns.Add("Medio");

                foreach (var item in result["results"])
                {
                    string id = (string)item["id"];

                    // 🔹 Buscar fecha: primero date_approved, si no existe usar date_created
                    string fechaRaw = item["date_approved"]?.ToString() ?? item["date_created"]?.ToString();
                    string fecha = "N/A";
                    if (!string.IsNullOrEmpty(fechaRaw) && DateTime.TryParse(fechaRaw, out DateTime fechaOk))
                    {
                        fecha = fechaOk.ToString("dd/MM/yyyy HH:mm");
                    }

                    // 🔹 Cliente: si no hay email, usar id de payer o "N/A"
                    string cliente = item["payer"]?["email"]?.ToString();
                    if (string.IsNullOrEmpty(cliente))
                        cliente = item["payer"]?["id"]?.ToString() ?? "N/A";

                    decimal monto = item["transaction_amount"]?.ToObject<decimal>() ?? 0;
                    string estado = item["status"]?.ToString() ?? "N/A";

                    // 🔹 Medio de pago
                    string medio = item["payment_type_id"]?.ToString() ?? "N/A";
                    if ((string)item["point_of_interaction"]?["business_info"]?["sub_unit"] == "qr")
                        medio = "QR";
                    else if (medio == "bank_transfer")
                        medio = "Transferencia bancaria";
                    else if (medio == "account_money")
                        medio = "Dinero en cuenta";
                    else if (medio == "credit_card")
                        medio = "Tarjeta de crédito";
                    else if (medio == "debit_card")
                        medio = "Tarjeta de débito";

                    dt.Rows.Add(id, fecha, cliente, monto, estado, medio);
                }
                return dt;
            }
        }
    }
}
