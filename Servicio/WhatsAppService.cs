
using DAL.WhatsApp;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class WhatsAppService
    {
        private readonly string phoneNumberId;
        private readonly string accessToken;

        public WhatsAppService()
        {
           MP_WhatsApp bll = new MP_WhatsApp();
           DataTable dt = bll.ObtenerConfig();

            if (dt.Rows.Count == 0)
                throw new Exception("No hay configuración de WhatsApp en la base de datos.");

            phoneNumberId = dt.Rows[0]["PhoneNumberId"].ToString();
            accessToken = dt.Rows[0]["AccessToken"].ToString();
        }
        public async Task<string> SubirArchivoWhatsApp(string rutaArchivo)
        {
            using (var client = new HttpClient())
            {
                var url = $"https://graph.facebook.com/v22.0/{phoneNumberId}/media";

                var form = new MultipartFormDataContent();
                client.DefaultRequestHeaders.Add("Authorization", $"Bearer {accessToken}");

                var fileBytes = File.ReadAllBytes(rutaArchivo);
                var fileContent = new ByteArrayContent(fileBytes);
                fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse("application/pdf");
                form.Add(fileContent, "file", Path.GetFileName(rutaArchivo));

                form.Add(new StringContent("application/pdf"), "type");
                form.Add(new StringContent("Presupuesto"), "messaging_product");
                form.Add(new StringContent("whatsapp"), "messaging_product");

                var response = await client.PostAsync(url, form);
                var contenido = await response.Content.ReadAsStringAsync();
                return contenido;
            }
        }

        public async Task<string> EnviarWhatsAppPDFTemplate(
        string telefono,
        string mediaId,
        string nombreCliente
        )
        {
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add(
                    "Authorization",
                    $"Bearer {accessToken}"
                );

                var data = new
                {
                    messaging_product = "whatsapp",
                    to = telefono,
                    type = "template",
                    template = new
                    {
                        name = "envio_presupuesto_pdf", // 👈 EXACTO como en Meta
                        language = new
                        {
                            code = "es_AR"
                        },
                        components = new object[]
                        {
                    new
                    {
                        type = "header",
                        parameters = new object[]
                        {
                            new
                            {
                                type = "document",
                                document = new
                                {
                                    id = mediaId
                                }
                            }
                        }
                    },
                    new
                    {
                        type = "body",
                        parameters = new object[]
                        {
                            new
                            {
                                type = "text",
                                text = nombreCliente // {{1}}
                            }
                        }
                    }
                        }
                    }
                };

                string json = JsonConvert.SerializeObject(data, Formatting.Indented);
                Debug.WriteLine(json); // 👈 CLAVE

                var response = await client.PostAsync(
                    $"https://graph.facebook.com/v22.0/{phoneNumberId}/messages",
                    new StringContent(json, Encoding.UTF8, "application/json")
                );

                string result = await response.Content.ReadAsStringAsync();
                Debug.WriteLine(result);

                return result;
            }
        }


    }
}
