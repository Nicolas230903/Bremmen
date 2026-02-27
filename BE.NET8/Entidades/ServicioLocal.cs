using Microsoft.SqlServer.Server;
using System;
using System.Globalization;

namespace BE.Entidades
{
    public class ServicioLocal
    {
        public int ServicioLocal_ID { get; set; }
        public int Venta_ID { get; set; }
        public DateTime FechaSalida { get; set; }
        public DateTime FechaLlegada { get; set; }
        public bool Etiquetado { get; set; }
        public string PosAran { get; set; }
        public int Transporte_ID { get; set; }
        public string Despachante { get; set; }
        public bool Seguimmiento { get; set; }
        public byte[] FichaTecnica { get; set; }
        public int Estado_ID { get; set; }
        public string NroSeguimiento { get; set; }
        public string Extencion { get; set; }
        public byte[] Despacho { get; set; }
        public string ExtDespacho { get; set; }
        public byte[] FcTrader { get; set; }
        public string ExtTrader { get; set; }
        public byte[] FcDespachantes { get; set; }
        public string ExtDespachante { get; set; }
        public byte[] FcAgencia { get; set; }
        public string ExtAgencia { get; set; }
        public byte[] FcDeposito { get; set; }
        public string ExtDeposito { get; set; }
        public byte[] Rendicion { get; set; }
        public string ExtRendicion { get; set; }
        public byte[] Vep { get; set; }
        public string ExtVep { get; set; }
        public byte[] Archivo1 { get; set; }
        public string ExtArchivo1 { get; set; }
        public byte[] Archivo2 { get; set; }
        public string ExtArchivo2 { get; set; }
        public byte[] Archivo3 { get; set; }
        public string ExtArchivo3 { get; set; }
        public byte[] Archivo4 { get; set; }
        public string ExtArchivo4 { get; set; }
        public byte[] Archivo5 { get; set; }
        public string ExtArchivo5 { get; set; }


        public int CLiente_ID { get; set; }

        public string Sedi { get; set; }
        public string BLAWB { get; set; }
        public string Contenedor {  get; set; }

        public DateTime Giro {  get; set; }
        public DateTime FechaDespacho { get; set; }

    }
}
