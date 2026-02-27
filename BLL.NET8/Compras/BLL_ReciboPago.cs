using BE.Compras;
using DAL.Compras;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Compras
{
    public class BLL_ReciboPago
    {

        MP_ReciboPago dal = new MP_ReciboPago();

        public int InserReciboPago(ReciboPago rp, DataTable detalle, int cajaid)
        {
            return dal.InsertReciboPago(rp,detalle, cajaid);
        }

        public DataTable GET_COMPRAS(int prid)
        {
            return dal.GetComprasPendientes(prid);
        }

        public int GuardarReciboSinDetalle(ReciboPago rp, int cajaId, int? usuarioId)
        {
            return dal.GuardarReciboSinDetalle(rp,cajaId, usuarioId);
        }

        public void AnularRecibo(int reciboId)
        {
            dal.AnularRecibo(reciboId);
        }
    }
}
