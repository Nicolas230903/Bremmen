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
    public class BLL_Compras
    {
        MP_Compra dal = new MP_Compra();

        public int InsertCompra(Compra cp,DataTable detalle)
        {
            return dal.InsertCompra(cp,detalle);
        }

        public void ConfirmarCompra(int compraId, string codigoProveedor)
        {
            dal.ConfirmarCompra(compraId, codigoProveedor);
        }

        public DataTable GetCompras()
        {
            return dal.GetCompras();
        }
    }
}
