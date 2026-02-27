using BE.Afip;
using DAL.AFIP;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace BLL.AFIP
{
    public class AfipService
    {
        private AfipDal _dal = new AfipDal();
        private MP_AfipConfig _cfgbll = new MP_AfipConfig();

        private static readonly Dictionary<string, LoginTicket> _cachedTickets = new Dictionary<string, LoginTicket>();


        /// </summary>
        public LoginTicket Autenticar(string serviceId = "wsfe", bool force = false)
        {
            var cfg = _cfgbll.ObtenerConfig();
            if(cfg == null)
                throw new Exception("No existe configuración AFIP en la base de datos.");

            string wsaaUrl = cfg.Ambiente == "HOMO"
               ? "https://wsaahomo.afip.gov.ar/ws/services/LoginCms"
               : "https://wsaa.afip.gov.ar/ws/services/LoginCms";

            string taFile = GetTAPath(cfg.Ambiente, serviceId);

            // 1️⃣ Verificar si ya hay un ticket cacheado por servicio
            if (!force && _cachedTickets.ContainsKey(serviceId))
            {
                var t = _cachedTickets[serviceId];
                if (t.ExpirationTime > DateTime.Now.AddMinutes(5))
                    return t;
            }

            // 2️⃣ Verificar si hay TA guardado en disco
            if (!force && File.Exists(taFile))
            {
                var doc = XDocument.Load(taFile);
                var exp = DateTime.Parse(doc.Descendants("expirationTime").First().Value);

                if (exp > DateTime.Now.AddMinutes(5))
                {
                    var t = new LoginTicket
                    {
                        Token = doc.Descendants("token").First().Value,
                        Sign = doc.Descendants("sign").First().Value,
                        ExpirationTime = exp
                    };
                    _cachedTickets[serviceId] = t;
                    return t;
                }
            }

            // 3️⃣ Generar nuevo ticket para este servicio
            string ltrXml = BuildLoginTicketRequest(serviceId);
            string cms = _dal.ObtenerCmsFirmado(ltrXml);
            string soapResponse = CallWsaaLoginCms(cms, wsaaUrl);

    
            var nuevoTicket = ParseLoginCmsResponse(soapResponse);
            GuardarTA(nuevoTicket, cfg.Ambiente, serviceId);
            _cachedTickets[serviceId] = nuevoTicket;

            return nuevoTicket;
        }

        private string GetTAPath(string ambiente,string serviceId)
        {
            string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "AFIP_TA", ambiente);

            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            return Path.Combine(folder, $"{serviceId}_TA.xml");
        }

        private void GuardarTA(LoginTicket ticket,string ambiente ,string serviceId)
        {
            var doc = new XDocument(
                new XElement("loginTicketResponse",
                    new XElement("token", ticket.Token),
                    new XElement("sign", ticket.Sign),
                    new XElement("expirationTime", ticket.ExpirationTime.ToString("yyyy-MM-ddTHH:mm:ss"))
                )
            );

            string taFile = GetTAPath(ambiente,serviceId);
            doc.Save(taFile);
        }

        private string BuildLoginTicketRequest(string serviceId)
        {
            long uniqueId = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            DateTime generationTime = DateTime.Now.AddMinutes(-10);
            DateTime expirationTime = DateTime.Now.AddHours(12);

            return $@"
            <loginTicketRequest version=""1.0"">
              <header>
                <uniqueId>{uniqueId}</uniqueId>
                <generationTime>{generationTime:yyyy-MM-ddTHH:mm:ss}</generationTime>
                <expirationTime>{expirationTime:yyyy-MM-ddTHH:mm:ss}</expirationTime>
              </header>
              <service>{serviceId}</service>
            </loginTicketRequest>";
        }

        private string CallWsaaLoginCms(string cms, string wsaaUrl)
        {
            string soapRequest = $@"
            <soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:wsaa=""http://wsaa.view.sua.dvadac.desein.afip.gov"">
              <soapenv:Header/>
              <soapenv:Body>
                <wsaa:loginCms>
                  <wsaa:in0>{cms}</wsaa:in0>
                </wsaa:loginCms>
              </soapenv:Body>
            </soapenv:Envelope>";

            using (var client = new HttpClient())
            {
                var content = new StringContent(soapRequest, Encoding.UTF8, "text/xml");
                content.Headers.Clear();
                content.Headers.Add("Content-Type", "text/xml; charset=utf-8");
                content.Headers.Add("SOAPAction", "\"\"");

                var response = client.PostAsync(wsaaUrl, content).Result;
                return response.Content.ReadAsStringAsync().Result;
            }
        }

        private LoginTicket ParseLoginCmsResponse(string soapResponse)
        {
            var soapXml = XDocument.Parse(soapResponse);

            // Verificar si hay Fault
            var fault = soapXml.Descendants(XName.Get("Fault", "http://schemas.xmlsoap.org/soap/envelope/")).FirstOrDefault();
            if (fault != null)
            {
                string code = fault.Element("faultcode")?.Value;
                string message = fault.Element("faultstring")?.Value;
                throw new Exception($"WSAA devolvió un Fault: {code} - {message}");
            }

            XNamespace ns = "http://wsaa.view.sua.dvadac.desein.afip.gov";
            var loginCmsReturn = soapXml.Descendants(ns + "loginCmsReturn").FirstOrDefault();
            if (loginCmsReturn == null)
                throw new Exception("No se encontró loginCmsReturn en la respuesta WSAA.");

            var ticketXml = XDocument.Parse(loginCmsReturn.Value);

            return new LoginTicket
            {
                Token = ticketXml.Descendants("token").First().Value,
                Sign = ticketXml.Descendants("sign").First().Value,
                ExpirationTime = DateTime.Parse(ticketXml.Descendants("expirationTime").First().Value)
            };
        }
    }
}
