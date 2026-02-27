using BE;
using BE.Afip;
using DAL.AFIP;
using DocumentFormat.OpenXml.Office2013.Excel;
using DocumentFormat.OpenXml.Vml;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace BLL.AFIP
{
    public class FacturaTicketBLL
    {
        private FacturaTicketDAL dal = new FacturaTicketDAL();

        public FacturaTicket ObtenerFactura(int presupuestoId)
        {
            return dal.ObtenerFactura(presupuestoId);
        }

        public FacturaTicket ObtenerNC(int ncid)
        {
            return dal.ObtenerNC(ncid);
        }

        public FacturaTicket ObtenerND(int ndid)
        {
            return dal.ObtenerND(ndid);
        }
    }
}
