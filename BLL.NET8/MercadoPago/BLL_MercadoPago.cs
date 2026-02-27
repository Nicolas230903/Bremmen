using BE.MercadoPago;
using DAL.Mercado_Pago;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.MercadoPago
{
    public class BLL_MercadoPago
    {
        Mp_MercadoPago dal = new Mp_MercadoPago();

        public DataTable GetDatos()
        {
            return dal.GetDatos();
        }

        public int Guardar(Mpconfig mp)
        {
            if (mp.ID == 0)
            {
                return dal.InsertDatos(mp);
            }
            else
            {
                return dal.UpdateDatos(mp);
            }
        }


    }
}
