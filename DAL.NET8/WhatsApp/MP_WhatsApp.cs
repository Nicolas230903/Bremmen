using BE.WhatsApp;
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.WhatsApp
{
    public class MP_WhatsApp
    {

        Acceso acc = new Acceso();

        private readonly string UPDATE_DATOS = @"
        UPDATE WhatsAppConfig SET 
            PhoneNumberId = @phonenumber,
            AccessToken = @accesstoken,
            BusinessId = @bussinesid
        WHERE Id = @id";
        public DataTable ObtenerConfig()
        {
            string query = "SELECT TOP 1 * FROM WhatsAppConfig ORDER BY Id DESC";
            
            return acc.LeerQuery(query);
        }

        public int UPDATEDATOS(WhatsappConfig wp)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@id",wp.Id),
                new SqlParameter("@phonenumber",wp.PhoneID),
                new SqlParameter("@accesstoken",wp.accessToken),
                new SqlParameter("@bussinesid",wp.BusinessId),
            };

            return acc.EscribirQuery(UPDATE_DATOS, sp);
        }
    }
}
