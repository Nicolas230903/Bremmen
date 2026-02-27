using BE.WhatsApp;
using DAL.WhatsApp;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class BLL_WhatsApp
    {
        MP_WhatsApp dal = new MP_WhatsApp();
        public int UpdateDatos(WhatsappConfig wp)
        {
            return dal.UPDATEDATOS(wp);
        }

       public DataTable GetDatos()
        {
            return dal.ObtenerConfig();
        }
    }
}
