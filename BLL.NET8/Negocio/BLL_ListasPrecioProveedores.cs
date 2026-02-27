using BE.Entidades;
using DAL.Mapers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Negocio
{
    public class BLL_ListasPrecioProveedores
    {
        MP_ListaPreciosProveedores dal = new MP_ListaPreciosProveedores();

        public DataTable GetListas()
        {
            return dal.GetListas(); 
        }

        public int InsertListas(ListasPreciosProveedores ls)
        {
            return dal.InsertLista(ls);
        }

        public DataTable GetListasActivas()
        {
            return dal.GetListasActivas(); 
        }
        public int UpdateListas(ListasPreciosProveedores ls)
        {
            return dal.UpdateLista(ls);
        }

        public int DESACACT_Lista(int id, int estado)
        {
            return dal.DESACAT_LISTA(id, estado);
        }
    }
}
