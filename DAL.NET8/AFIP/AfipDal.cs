using BE.Afip;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace DAL.AFIP
{
    public  class AfipDal
    {
        public string ObtenerCmsFirmado(string ltrXml)
        {
            try
            {
                var cfg = new MP_AfipConfig().ObtenerConfig();

                if(cfg == null)
                {
                    throw new Exception("No existe configuración AFIP en la base de datos.");
                }
                if (string.IsNullOrWhiteSpace(cfg.CertificadoPath))
                    throw new Exception("La ruta del certificado AFIP no está configurada.");

                if (string.IsNullOrWhiteSpace(cfg.CertificadoPassword))
                    throw new Exception("La contraseña del certificado AFIP no está configurada.");


                var cert = new X509Certificate2(
                    cfg.CertificadoPath,
                    cfg.CertificadoPassword,
                    X509KeyStorageFlags.MachineKeySet |
                    X509KeyStorageFlags.PersistKeySet |
                    X509KeyStorageFlags.Exportable);

                Console.WriteLine("=============================================");
                Console.WriteLine("🔐 Certificado AFIP Cargado");
                Console.WriteLine("Ruta      : " + cfg.CertificadoPath);
                Console.WriteLine("CUIT      : " + cfg.Cuit);
                Console.WriteLine("Ambiente  : " + cfg.Ambiente);
                Console.WriteLine("Subject   : " + cert.Subject);
                Console.WriteLine("Válido    : " + cert.NotBefore + " → " + cert.NotAfter);
                Console.WriteLine("Clave Privada: " + cert.HasPrivateKey);
                Console.WriteLine("=============================================");

                if (!cert.HasPrivateKey)
                    throw new Exception("El PFX no contiene clave privada. Reexportá el certificado incluyendo la clave privada.");

                var content = Encoding.UTF8.GetBytes(ltrXml);
                var cms = new System.Security.Cryptography.Pkcs.SignedCms(
                    new System.Security.Cryptography.Pkcs.ContentInfo(content));

                var signer = new System.Security.Cryptography.Pkcs.CmsSigner(cert)
                {
                    IncludeOption = X509IncludeOption.EndCertOnly
                };

                cms.ComputeSignature(signer);

                return Convert.ToBase64String(cms.Encode());
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ Error en ObtenerCmsFirmado: " + ex.Message);
                throw;
            }
        }


    }
}
