using BE.Afip;
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.AFIP
{
    public class MP_AfipConfig
    {
        Acceso acc = new Acceso();


        private readonly string GET_DATOS = @"SELECT TOP 1 * FROM AfipConfiguracion WHERE AmbienteActual = 1";

        private readonly string GuardarDatos = @" UPDATE AfipConfiguracion SET
                RutaCertificado = @RutaCertificado,
                PasswordCertificado = @PasswordCertificado,
                Cuit = @Cuit,
                PuntoVenta = @PuntoVenta,
                TaDirectory = @TaDirectory,
                EnviaAfip = @afip
                WHERE Id = @ID";


        public AfipConfig ObtenerConfig()
        {
            
            DataTable dt = acc.LeerQuery(GET_DATOS);

            if (dt.Rows.Count == 0) return null;

            DataRow r = dt.Rows[0];

            return new AfipConfig
            {
                CertificadoPath = r["RutaCertificado"].ToString(),
                CertificadoPassword = r["PasswordCertificado"].ToString(),
                WSAAUrl = r["WsaaUrl"].ToString(),
                WSFEUrl = r["WsfeUrl"].ToString(),
                Cuit = Convert.ToInt64(r["Cuit"]),
                Ambiente = r["Ambiente"].ToString(),
                PuntoVenta = Convert.ToInt32(r["PuntoVenta"].ToString()),
                TaDirectory = r["TaDirectory"].ToString(),
                EnviaAfip = Convert.ToBoolean(r["EnviaAfip"].ToString()),
                ID = Convert.ToInt32(r["Id"].ToString())
            };
        }

        public int Guardar(AfipConfig config)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
              new SqlParameter("@RutaCertificado", config.CertificadoPath),
              new SqlParameter("@PasswordCertificado", config.CertificadoPassword),
     
              new SqlParameter("@Cuit", config.Cuit),
   
              new SqlParameter("@PuntoVenta", config.PuntoVenta),
              new SqlParameter("@TaDirectory", config.TaDirectory),
              new SqlParameter("@envia",config.EnviaAfip),
              new SqlParameter("@ID", config.ID),
            };

            return acc.EscribirQuery(GuardarDatos,sp);
        }

       

    }
}
