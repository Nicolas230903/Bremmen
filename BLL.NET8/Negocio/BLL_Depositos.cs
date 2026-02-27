using DAL.NET8.Mapers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.NET8.Negocio
{
    public class BLL_Depositos
    {
        MP_Deposito dal = new MP_Deposito();

        public DataTable GetDepositos()
        {
            return dal.GetDepositos();
        }

        public int Guardar(int id,string nombre)
        {
            int result;
            if(id == 0)
            {
                result = dal.InsertDeposito(nombre);
            }
            else
            {
                result = dal.UpdateDeposito(nombre, id);
            }

            return result;
        }
    }
}
