using BE.Afip;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Globalization;
using Newtonsoft.Json;
using DAL.AFIP;
using System.Runtime.InteropServices;


namespace BLL.AFIP
{
    public class AfipWsFeService
    {

   
        private readonly MP_AfipConfig _cfg = new MP_AfipConfig();
        private readonly string _wsfeUrl;
        private readonly long _cuit;
        
        public AfipWsFeService()
        {
            var cfg = _cfg.ObtenerConfig();

            if (cfg == null)
                throw new Exception("No existe configuración AFIP en la base de datos.");

            _cuit = cfg.Cuit;

            // 🔹 URL según ambiente
            _wsfeUrl = cfg.Ambiente == "HOMO"
                ? "https://wswhomo.afip.gov.ar/wsfev1/service.asmx"
                : "https://servicios1.afip.gov.ar/wsfev1/service.asmx";
        }
        public int ObtenerUltimoComprobante(LoginTicket ticket, int puntoVenta, int tipoCbte)
        {
            string soap = $@"
            <soap:Envelope xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:ar=""http://ar.gov.afip.dif.FEV1/"">
              <soap:Header/>
              <soap:Body>
                <ar:FECompUltimoAutorizado>
                  <ar:Auth>
                    <ar:Token>{ticket.Token}</ar:Token>
                    <ar:Sign>{ticket.Sign}</ar:Sign>
                    <ar:Cuit>{_cuit}</ar:Cuit>
                  </ar:Auth>
                  <ar:PtoVta>{puntoVenta}</ar:PtoVta>
                  <ar:CbteTipo>{tipoCbte}</ar:CbteTipo>
                </ar:FECompUltimoAutorizado>
              </soap:Body>
            </soap:Envelope>";

            using (var client = new HttpClient())
            {
                var content = new StringContent(soap, Encoding.UTF8, "text/xml");
                content.Headers.Clear();
                content.Headers.Add("Content-Type", "text/xml; charset=utf-8");
                content.Headers.Add("SOAPAction", "http://ar.gov.afip.dif.FEV1/FECompUltimoAutorizado");

                var response = client.PostAsync(_wsfeUrl, content).Result;
                string xml = response.Content.ReadAsStringAsync().Result;

                // Guardar para debug
                File.WriteAllText("ultimo_response.xml", xml);

                var xdoc = XDocument.Parse(xml);
                XNamespace ns = "http://ar.gov.afip.dif.FEV1/";

                var nro = xdoc.Descendants(ns + "CbteNro").FirstOrDefault();
                return nro != null ? int.Parse(nro.Value) : -1;
            }
        }

        private string ConstruirCbteAsoc(AfipFacturaRequest req)
        {
            // Si es consumidor final sin identificar, no mando CUIT/DNI asociado
            if (req.DocTipo == 99)
            {
                return $@"
                <ar:CbtesAsoc>
                  <ar:CbteAsoc>
                    <ar:Tipo>{req.CbteAsocTipo}</ar:Tipo>
                    <ar:PtoVta>{req.PuntoVenta}</ar:PtoVta>
                    <ar:Nro>{req.CbteAsocNro}</ar:Nro>
                    <ar:CbteFch>{req.CbteAsocFecha}</ar:CbteFch>
                  </ar:CbteAsoc>
                </ar:CbtesAsoc>";
            }

            // Caso normal (CUIT, DNI, etc.)
            return $@"
            <ar:CbtesAsoc>
              <ar:CbteAsoc>
                <ar:Tipo>{req.CbteAsocTipo}</ar:Tipo>
                <ar:PtoVta>{req.PuntoVenta}</ar:PtoVta>
                <ar:Nro>{req.CbteAsocNro}</ar:Nro>
                <ar:Cuit>{req.DocNro}</ar:Cuit>
                <ar:CbteFch>{req.CbteAsocFecha}</ar:CbteFch>
              </ar:CbteAsoc>
            </ar:CbtesAsoc>";
        }


        public AfipFacturaResponse EnviarFactura(LoginTicket ticket, AfipFacturaRequest req)
        {
            DateTime hoy = DateTime.Today;

            string bloqueCbteAsoc = "";

            if (req.TipoComprobante == 2 || req.TipoComprobante == 3 || // ND/NC A
                req.TipoComprobante == 7 || req.TipoComprobante == 8 || // ND/NC B
                req.TipoComprobante == 12 || req.TipoComprobante == 13) // ND/NC C
            {
                bloqueCbteAsoc = ConstruirCbteAsoc(req);
            }


            // 🔹 Armar el bloque de IVA según el tipo de comprobante
            string bloqueIva;
            if (req.TipoComprobante == 11 || req.TipoComprobante == 12 || req.TipoComprobante == 13) // Factura C
            {
                bloqueIva = "<ar:ImpIVA>0.00</ar:ImpIVA>";
            }
            else
            {
                bloqueIva = $@"<ar:ImpIVA>{req.ImporteIVA.ToString("0.00", CultureInfo.InvariantCulture)}</ar:ImpIVA>
                <ar:Iva>";

                        foreach (var item in req.Ivas)
                        {
                            bloqueIva += $@"
                  <ar:AlicIva>
                    <ar:Id>{item.Id}</ar:Id>
                    <ar:BaseImp>{item.BaseImp.ToString("0.00", CultureInfo.InvariantCulture)}</ar:BaseImp>
                    <ar:Importe>{item.Importe.ToString("0.00", CultureInfo.InvariantCulture)}</ar:Importe>
                  </ar:AlicIva>";
                        }

                bloqueIva += "</ar:Iva>";
            }


            string soap = $@"
            <soap:Envelope xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/""
                           xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance""
                           xmlns:xsd=""http://www.w3.org/2001/XMLSchema""
                           xmlns:ar=""http://ar.gov.afip.dif.FEV1/"">
              <soap:Header/>
              <soap:Body>
                <ar:FECAESolicitar>
                  <ar:Auth>
                    <ar:Token>{ticket.Token}</ar:Token>
                    <ar:Sign>{ticket.Sign}</ar:Sign>
                    <ar:Cuit>{_cuit}</ar:Cuit>
                  </ar:Auth>
                  <ar:FeCAEReq>
                    <ar:FeCabReq>
                      <ar:CantReg>1</ar:CantReg>
                      <ar:PtoVta>{req.PuntoVenta}</ar:PtoVta>
                      <ar:CbteTipo>{req.TipoComprobante}</ar:CbteTipo>
                    </ar:FeCabReq>
                    <ar:FeDetReq>
                      <ar:FECAEDetRequest>
                        <ar:Concepto>1</ar:Concepto> <!-- 1 = productos -->
                        <ar:DocTipo>{req.DocTipo}</ar:DocTipo>
                        <ar:DocNro>{req.DocNro}</ar:DocNro>
                        <ar:CbteDesde>{req.NumeroComprobante}</ar:CbteDesde>
                        <ar:CbteHasta>{req.NumeroComprobante}</ar:CbteHasta>
                        <ar:CbteFch>{hoy:yyyyMMdd}</ar:CbteFch>
                        {bloqueCbteAsoc}
                        <ar:ImpTotal>{req.ImporteTotal.ToString("0.00", CultureInfo.InvariantCulture)}</ar:ImpTotal>
                        <ar:ImpTotConc>{req.ImpTotConc.ToString("0.00", CultureInfo.InvariantCulture)}</ar:ImpTotConc>
                        <ar:ImpNeto>{req.ImporteNeto.ToString("0.00", CultureInfo.InvariantCulture)}</ar:ImpNeto>
                        <ar:ImpTrib>{req.ImpTrib.ToString("0.00", CultureInfo.InvariantCulture)}</ar:ImpTrib>
                        <ar:FchServDesde></ar:FchServDesde>
                        <ar:FchServHasta></ar:FchServHasta>
                        <ar:FchVtoPago></ar:FchVtoPago>
                        <ar:MonId>PES</ar:MonId>
                        <ar:MonCotiz>1.00</ar:MonCotiz>
                        <ar:MonCotizSpecified>true</ar:MonCotizSpecified>
                        <ar:CondicionIVAReceptorId>{req.CondicionIVAReceptorId}</ar:CondicionIVAReceptorId>
                        <ar:CondicionIVAReceptorIdSpecified>true</ar:CondicionIVAReceptorIdSpecified>
                        {bloqueIva}
                      </ar:FECAEDetRequest>
                    </ar:FeDetReq>
                  </ar:FeCAEReq>
                </ar:FECAESolicitar>
              </soap:Body>
            </soap:Envelope>";


            using (var client = new HttpClient())
            {
                var content = new StringContent(soap, Encoding.UTF8, "text/xml");
                content.Headers.Clear();
                content.Headers.Add("Content-Type", "text/xml; charset=utf-8");
                content.Headers.Add("SOAPAction", "http://ar.gov.afip.dif.FEV1/FECAESolicitar");


                var response = client.PostAsync(_wsfeUrl, content).Result;
                string xml = response.Content.ReadAsStringAsync().Result;

                // Guardar todo para debug
                File.WriteAllText("wsfe_response.xml", xml);

                var xdoc = XDocument.Parse(xml);
                XNamespace ns = "http://ar.gov.afip.dif.FEV1/";

                var resp = new AfipFacturaResponse
                {
                    ResultadoCabecera = xdoc.Descendants(ns + "FeCabResp")
                                            .Elements(ns + "Resultado")
                                            .FirstOrDefault()?.Value,
                    ResultadoDetalle = xdoc.Descendants(ns + "FECAEDetResponse")
                                           .Elements(ns + "Resultado")
                                           .FirstOrDefault()?.Value,
                    NumeroComprobante = xdoc.Descendants(ns + "FECAEDetResponse")
                                            .Elements(ns + "CbteDesde")
                                            .FirstOrDefault()?.Value,

                    cbteHasta = xdoc.Descendants(ns + "FECAEDetResponse")
                    .Elements(ns + "CbteHasta")
                    .FirstOrDefault()?.Value,


                    PuntoVenta = xdoc.Descendants(ns + "FeCabResp")
                    .Elements(ns + "PtoVta")
                    .FirstOrDefault()?.Value,

                    CbteTipo = xdoc.Descendants(ns + "FeCabResp")
                    .Elements(ns + "CbteTipo")
                    .FirstOrDefault()?.Value,
          
                    CAE = xdoc.Descendants(ns + "CAE").FirstOrDefault()?.Value,
                    VencimientoCAE = xdoc.Descendants(ns + "CAEFchVto").FirstOrDefault()?.Value,

                    Observaciones = string.Join(" | ",
                     xdoc.Descendants(ns + "Observaciones")
                         .Descendants(ns + "Obs")
                         .Select(o => $"{o.Element(ns + "Code")?.Value}: {o.Element(ns + "Msg")?.Value}")
                         .DefaultIfEmpty()),

                    Errores = string.Join(" | ",
                                xdoc.Descendants(ns + "Err")
                                    .Select(e => $"{e.Element(ns + "Code")?.Value}: {e.Element(ns + "Msg")?.Value}")
                                    .DefaultIfEmpty()),                  
                };

                return resp;

            }
        }


        public string GenerarQrUrl(string fecha, long cuit, int ptoVta, int tipoCmp,
                                    int nroCmp, decimal importe, string moneda, decimal ctz,
                                    int tipoDocRec, long nroDocRec, string tipoCodAut, long codAut)
        {
            var data = new
            {
                ver = 1,
                fecha = fecha,
                cuit = cuit,
                ptoVta = ptoVta,
                tipoCmp = tipoCmp,
                nroCmp = nroCmp,
                importe = importe,
                moneda = moneda,
                ctz = ctz,
                tipoDocRec = tipoDocRec,
                nroDocRec = nroDocRec,
                tipoCodAut = tipoCodAut,
                codAut = codAut
            };

            string json = JsonConvert.SerializeObject(data);
            string base64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(json));

            return "https://www.afip.gob.ar/fe/qr/?p=" + base64;
        }

    }
}
