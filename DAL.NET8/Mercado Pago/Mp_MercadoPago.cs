using BE.MercadoPago;
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Mercado_Pago
{
    public class Mp_MercadoPago
    {
        Acceso acc = new Acceso();

        private string GET_DATOS = @"SELECT * FROM MercadoPagoConfig";

        private string INSERT_DATOS = @"INSERT INTO MercadoPagoConfig(AccessToken,PublicKey,Integrado,DeviceID)
        VALUES(@token,@key,@integrado,@DeviceId)";

        private string UPDATE_DATOS = @"UPDATE MercadoPagoConfig SET
         AccessToken = @token,
         PublicKey = @key,
         Integrado = @Integrado
         DeviceID = @DeviceId
        WHERE Id = @id";

        public int InsertDatos(Mpconfig mp)
        {
            SqlParameter[] sqlParameters = new SqlParameter[]
            {
                new SqlParameter("@token",mp.AccessToken),
                new SqlParameter("@key",mp.PublicKey),
                new SqlParameter("@integrado",mp.integrado),
                new SqlParameter("@DeviceId",mp.DeviceID),
            };

            return acc.EscribirQuery(INSERT_DATOS, sqlParameters);  
        }

        public int UpdateDatos(Mpconfig mp)
        {
            SqlParameter[] sqlParameters = new SqlParameter[]
            {
                new SqlParameter("@token",mp.AccessToken),
                new SqlParameter("@key",mp.PublicKey),
                new SqlParameter("@integrado",mp.integrado),
                new SqlParameter("@DeviceId",mp.DeviceID),
                new SqlParameter("@id",mp.ID),
            };

            return acc.EscribirQuery(UPDATE_DATOS, sqlParameters);
        }

        public DataTable GetDatos()
        {
            return acc.LeerQuery(GET_DATOS);
        }
    }
}
