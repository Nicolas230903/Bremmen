using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE.Cheques
{
    public class ChequeTercero : Cheque
    {
        public int ChequeTercero_ID { get; set; }
        
        // Datos específicos de cheques de terceros
        public string ClienteNombre { get; set; }
        public string ClienteDNI { get; set; }
        public string ClienteCUIT { get; set; }
        public string ClienteDireccion { get; set; }
        public string ClienteTelefono { get; set; }
        
        // Verificación del cheque
        public bool Verificado { get; set; }
        public DateTime? FechaVerificacion { get; set; }
        public string VerificadoPor { get; set; }
        public string ObservacionesVerificacion { get; set; }
        
        // Documentación adjunta
        public string RutaImagenFrente { get; set; }
        public string RutaImagenDorso { get; set; }
        
        // Control de riesgos
        public int ScoreRiesgo { get; set; } // 1-10, siendo 10 el más riesgoso
        public string MotivoRechazo { get; set; }
        public DateTime? FechaRechazo { get; set; }
        
        // Para diferenciar del cheque base
        public new int Cheque_ID
        {
            get { return base.Cheque_ID; }
            set { base.Cheque_ID = value; }
        }
        
        public ChequeTercero()
        {
            TipoCheque = "Tercero";
            Activo = true;
            Verificado = false;
            ScoreRiesgo = 5; // Valor por defecto
        }
    }
}
