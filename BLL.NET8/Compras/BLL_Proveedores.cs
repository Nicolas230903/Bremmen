using BE.Compras;
using DAL.Compras;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Compras
{
    public class BLL_Proveedores
    {
        MP_Proveedores dal = new MP_Proveedores();

        public int InsertProveedores(Proveedores pr)
        {
            return dal.InsertProveedor(pr);
        }

        public int UpdateProveedores(Proveedores pr)
        {
            return dal.UpdateProveedor(pr);
        }

        public int DeleteProveedores(int provedorid)
        {
            return dal.DeleteProveedor(provedorid);
        }

        public DataTable GetProveedores()
        {
            return dal.GetProveedores();
        }
    }
}
