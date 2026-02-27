using BE.NET8.Contabilidad;
using DAL.NET8.Contabilidad;
using DocumentFormat.OpenXml.Bibliography;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.NET8.Contabilidad
{
    public class BLL_CuentaCorrienteGastos
    {
        MP_Gastos dal = new MP_Gastos();
        public int RegistrarMovimiento(
         int vendedorId,
         string TipoMov,
         decimal importe,
         string referencia,
         DateTime Fecha)
        {
            var mov = new CuentaCorrienteGastos
            {
                Gastos_ID = vendedorId,
                TipoMovimiento = TipoMov,
                Importe = importe,
                Referencia = referencia
            };

            int resultado = dal.InsertMovimiento(mov, Fecha);

            return resultado;
        }

        public int UpdateMov(int VendedorID, decimal importe, string referencia, DateTime Fecha, int moviID, string tipoMov)
        {

            var mov = new CuentaCorrienteGastos
            {
                Gastos_ID = VendedorID,
                TipoMovimiento = tipoMov,
                Importe = importe,
                Referencia = referencia,
                Movimiento_ID = moviID
            };

            int result = dal.ModificaMovimiento(mov, Fecha);

            return result;
        }

        public int DeleteMov(int vendedorID, int movID)
        {


            var mov = new CuentaCorrienteGastos
            {
                Gastos_ID = vendedorID,
                Movimiento_ID = movID
            };

            int result = dal.DeleteMovimiento(mov);

            return result;
        }

        public DataTable GetGastos()
        {
            return dal.GetGastos();
        }

        public DataTable GetMovimientos(int Gastoid,bool ultimo)
        {
            return dal.GetCuentaCorriente(Gastoid, ultimo);
        }
        public int InsertGastos(Gastos gs)
        {
            return dal.InsertGastos(gs);
        }

        public int DeleteGastos(int id)
        {
            return dal.DeleteGastos(id);
        }

        public int UpdateGastos(Gastos gs)
        {
            return dal.UpdateGastos(gs);
        }
    }
}
