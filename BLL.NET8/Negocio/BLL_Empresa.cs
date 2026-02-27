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
    public class BLL_Empresa
    {
        MP_Empresa dal = new MP_Empresa();

        public int UpdateEmpresa(Empresa ep)
        {
            return dal.UpdateEmpresa(ep);
        }

        public DataTable GetEmpresa()
        {
            return dal.GetEmpresa();
        }
    }
}
