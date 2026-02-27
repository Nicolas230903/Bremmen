using BE.Afip;
using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Xml.Linq;

namespace BLL.AFIP
{
    public class AfipWsPadronService
    {
        // URL de homologación
        // Producción A13:
        private readonly string _wsPadronUrl = "https://aws.afip.gov.ar/sr-padron/webservices/personaServiceA5";
        //private readonly string _wsPadronUrl = "https://awshomo.afip.gov.ar/sr-padron/webservices/personaServiceA5";

        // Producción:
        // private readonly string _wsPadronUrl = "https://aws.afip.gov.ar/sr-padron/webservices/personaServiceA5";

        public AfipPersona BuscarPersona(LoginTicket ticket, string cuitEmpresa, long cuitCliente)
        {
            // ⚠️ Importante: los parámetros van sin prefijo a5:
                    string soap = $@"
      <soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/""
                  xmlns:a5=""http://a5.soap.ws.server.puc.sr/"">
           <soapenv:Header/>
           <soapenv:Body>
              <a5:getPersona_v2>
                 <token>{ticket.Token}</token>
                 <sign>{ticket.Sign}</sign>
                 <cuitRepresentada>{cuitEmpresa}</cuitRepresentada>
                 <idPersona>{cuitCliente}</idPersona>
                </a5:getPersona_v2>
           </soapenv:Body>
        </soapenv:Envelope>";

            var request = (HttpWebRequest)WebRequest.Create(_wsPadronUrl);
            request.Method = "POST";
            request.ContentType = "text/xml; charset=utf-8";
            request.Headers.Add("SOAPAction", "\"http://a5.soap.ws.server.puc.sr/getPersona_v2\"");
            request.Timeout = 60000;

            // Enviar SOAP
            using (var stream = request.GetRequestStream())
            {
                var bytes = Encoding.UTF8.GetBytes(soap);
                stream.Write(bytes, 0, bytes.Length);
            }

            string xml;
            try
            {
                using (var response = (HttpWebResponse)request.GetResponse())
                using (var reader = new StreamReader(response.GetResponseStream()))
                {
                    xml = reader.ReadToEnd();
                }
            }
            catch (WebException ex)
            {
                using (var reader = new StreamReader(ex.Response.GetResponseStream()))
                {
                    string errorXml = reader.ReadToEnd();
                    File.WriteAllText("padron_error.xml", errorXml);
                    throw new Exception("Error AFIP: " + errorXml, ex);
                }
            }

            File.WriteAllText("padron_response.xml", xml); // debug

            var xdoc = XDocument.Parse(xml);
            XNamespace ns = "http://a5.soap.ws.server.puc.sr/";


            var personaNode = xdoc.Descendants()
                  .FirstOrDefault(e => e.Name.LocalName == "personaReturn");

            if (personaNode == null)
                throw new Exception("No se encontró personaReturn en la respuesta.");

            // Verifico si vino un errorConstancia
            var errorConstancia = personaNode.Descendants()
                .FirstOrDefault(e => e.Name.LocalName == "errorConstancia");
            if (errorConstancia != null)
            {
                string apellidoError = personaNode.Descendants()
                    .FirstOrDefault(e => e.Name.LocalName == "apellido")
                    ?.Value;

                string idpersona = personaNode.Descendants().FirstOrDefault(e => e.Name.LocalName == "idPersona")?.Value;

                string numeroDocumento1 = null;
                if (!string.IsNullOrEmpty(idpersona) && idpersona.Length == 11)
                {
                    // Saco los 2 primeros y el último dígito
                    numeroDocumento1 = idpersona.Substring(2, idpersona.Length - 3);
                }

                string nombreError = personaNode.Descendants()
                    .FirstOrDefault(e => e.Name.LocalName == "nombre")
                    ?.Value;

                string apellidoFinal = "Consumidor";
                string nombreFinal = "Final";

                if (!string.IsNullOrWhiteSpace(apellidoError))
                {
                    var partes = apellidoError.Trim().Split(' ', (char)StringSplitOptions.RemoveEmptyEntries);

                    if (partes.Length > 0)
                        apellidoFinal = partes[0]; // primera palabra = apellido

                    if (partes.Length > 1)
                        nombreFinal = string.Join(" ", partes.Skip(1)); // el resto = nombre
                }
                else if (!string.IsNullOrWhiteSpace(nombreError))
                {
                    // fallback si viene en <nombre>
                    nombreFinal = nombreError;
                }

                string razonSocialError = $"{nombreFinal} {apellidoFinal}".Trim();

                return new AfipPersona
                {
                    RazonSocial = razonSocialError,
                    Nombre = nombreFinal,
                    Apellido = apellidoFinal,
                    CondicionIVA = "Consumidor Final",
                    NumeroDocumento = numeroDocumento1,
                    EstadoClave = "ACTIVO",
                    Direccion = null,
                    Localidad = null,
                    Provincia = null
                };
            }



            // ✅ Metadata
            var metadata = personaNode.Descendants().FirstOrDefault(e => e.Name.LocalName == "metadata");
            string fechaHora = metadata?.Descendants().FirstOrDefault(e => e.Name.LocalName == "fechaHora")?.Value;
            string servidor = metadata?.Descendants().FirstOrDefault(e => e.Name.LocalName == "servidor")?.Value;

            // ✅ Datos Generales
            var datosGenerales = personaNode.Descendants().FirstOrDefault(e => e.Name.LocalName == "datosGenerales");
            string tipoDocumento = datosGenerales?.Descendants().FirstOrDefault(e => e.Name.LocalName == "tipoClave")?.Value;
            string idPersona = datosGenerales?.Descendants().FirstOrDefault(e => e.Name.LocalName == "idPersona")?.Value;
            string apellido = datosGenerales?.Descendants().FirstOrDefault(e => e.Name.LocalName == "apellido")?.Value;
            string nombre = datosGenerales?.Descendants().FirstOrDefault(e => e.Name.LocalName == "nombre")?.Value;
            string razonSocial = datosGenerales?.Descendants().FirstOrDefault(e => e.Name.LocalName == "razonSocial")?.Value
                                ?? $"{nombre} {apellido}";
            string tipoPersona = datosGenerales?.Descendants().FirstOrDefault(e => e.Name.LocalName == "tipoPersona")?.Value;
            string estadoClave = datosGenerales?.Descendants().FirstOrDefault(e => e.Name.LocalName == "estadoClave")?.Value;
            // ✅ Nomenclador (tomo el primero que aparezca en actividades)
            string nomenclador = personaNode
                .Descendants()
                .FirstOrDefault(x => x.Name.LocalName == "nomenclador")
                ?.Value;

            // ✅ Domicilio Fiscal
            var domicilioFiscal = datosGenerales?.Descendants().FirstOrDefault(e => e.Name.LocalName == "domicilioFiscal");
            string direccion = domicilioFiscal?.Descendants().FirstOrDefault(e => e.Name.LocalName == "direccion")?.Value;
            string localidad = domicilioFiscal?.Descendants().FirstOrDefault(e => e.Name.LocalName == "localidad")?.Value;
            string provincia = domicilioFiscal?.Descendants().FirstOrDefault(e => e.Name.LocalName == "descripcionProvincia")?.Value;
            string codigoPostal = domicilioFiscal?.Descendants().FirstOrDefault(e => e.Name.LocalName == "codPostal")?.Value;

            string numeroDocumento = null;
            if (!string.IsNullOrEmpty(idPersona) && idPersona.Length == 11)
            {
                // Saco los 2 primeros y el último dígito
                numeroDocumento = idPersona.Substring(2, idPersona.Length - 3);
            }


            // ✅ Categoria Monotributo (si existe)
            string categoriaMonotributo = personaNode
                .Descendants().FirstOrDefault(e => e.Name.LocalName == "categoriaMonotributo")
                ?.Descendants().FirstOrDefault(e => e.Name.LocalName == "descripcionCategoria")
                ?.Value;

            // ✅ Condición IVA
            string condicionIVA = "Consumidor Final";

            // Monotributo (idImpuesto = 20)
            var impMonotributo = personaNode.Descendants()
                .FirstOrDefault(e => e.Name.LocalName == "impuesto" &&
                                     e.Descendants().Any(x => x.Name.LocalName == "idImpuesto" && x.Value == "20"));

            if (impMonotributo != null &&
                impMonotributo.Descendants().FirstOrDefault(x => x.Name.LocalName == "estadoImpuesto")?.Value == "AC")
            {
                condicionIVA = "Monotributista";
            }

            // IVA Responsable Inscripto (idImpuesto = 30)
            var impIVA = personaNode.Descendants()
                .FirstOrDefault(e => e.Name.LocalName == "impuesto" &&
                                     e.Descendants().Any(x => x.Name.LocalName == "idImpuesto" && x.Value == "30"));

            if (impIVA != null)
            {
                string estado = impIVA.Descendants().FirstOrDefault(x => x.Name.LocalName == "estadoImpuesto")?.Value;
                if (estado == "AC")
                    condicionIVA = "Responsable Inscripto";
                else if (estado == "NA")
                    condicionIVA = "Exento";
            }

            // ✅ Construir objeto final
            return new AfipPersona
            {
                RazonSocial = razonSocial,
                Nomenclador = nomenclador,
                Nombre = nombre,
                Apellido = apellido,
                TipoPersona = tipoPersona,
                EstadoClave = estadoClave,
                Direccion = direccion,
                Localidad = localidad,
                TipoDocumento = tipoDocumento,
                NumeroDocumento = numeroDocumento,
                Provincia = provincia,
                CodigoPostal = codigoPostal,
                CategoriaMonotributo = categoriaMonotributo,
                CondicionIVA = condicionIVA
            };
        }

        public string Dummy(LoginTicket ticket, string cuitEmpresa)
        {
            string soap = @"
           <soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/""
                  xmlns:a13=""http://a13.soap.ws.server.puc.sr/"">
   <soapenv:Header/>
   <soapenv:Body>
      <a13:dummy/>
   </soapenv:Body>
</soapenv:Envelope>";


            var request = (HttpWebRequest)WebRequest.Create(_wsPadronUrl);
            request.Method = "POST";
            request.ContentType = "text/xml; charset=utf-8";
            request.Headers.Add("SOAPAction", "\"http://a13.soap.ws.server.puc.sr/dummy\"");
            request.Timeout = 60000;

            // Enviar SOAP
            using (var stream = request.GetRequestStream())
            {
                var bytes = Encoding.UTF8.GetBytes(soap);
                stream.Write(bytes, 0, bytes.Length);
            }

            string xml;
            using (var response = (HttpWebResponse)request.GetResponse())
            using (var reader = new StreamReader(response.GetResponseStream()))
            {
                xml = reader.ReadToEnd();
            }

            File.WriteAllText("padron_dummy_response.xml", xml);

            // Parsear la respuesta
            var xdoc = XDocument.Parse(xml);

            // Tomar los valores sin importar namespace
            var appServer = xdoc.Descendants().FirstOrDefault(e => e.Name.LocalName == "appserver")?.Value;
            var dbServer = xdoc.Descendants().FirstOrDefault(e => e.Name.LocalName == "dbserver")?.Value;
            var authServer = xdoc.Descendants().FirstOrDefault(e => e.Name.LocalName == "authserver")?.Value;

            return $"AppServer: {appServer}, DbServer: {dbServer}, AuthServer: {authServer}";

        }


        public class AfipPersona
        {
            public string Nombre { get; set; }
            public string RazonSocial {  get; set; }
            public string Apellido { get; set; }
            public string TipoPersona { get; set; }
            public string Nomenclador { get; set; }
            public string EstadoClave { get; set; }


            public string TipoDocumento { get; set; }
            public string NumeroDocumento { get; set; }

            // Domicilio
            public string Direccion { get; set; }
            public string Localidad { get; set; }
            public string Provincia { get; set; }
            public string CodigoPostal { get; set; }

            // Fiscal
            public string CategoriaMonotributo { get; set; }
            public string CondicionIVA { get; set; }
        }
    }
}
