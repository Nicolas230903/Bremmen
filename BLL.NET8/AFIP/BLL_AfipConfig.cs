using BE.Afip;
using DAL.AFIP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.AFIP
{
    public class BLL_AfipConfig
    {
        MP_AfipConfig dal = new MP_AfipConfig();

        public AfipConfig GetDatos()
        {
            return dal.ObtenerConfig();
        }

        public void Guardar(AfipConfig config)
        {
            dal.Guardar(config);
        }
    }
}
