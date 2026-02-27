using BE.NET8.Contabilidad;
using DAL.NET8.Contabilidad;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.NET8.Contabilidad
{
    public class BLL_CuentaCorrienteRevendedor
    {
        MP_CuentaCorrienteRevendedor dal = new MP_CuentaCorrienteRevendedor();

        public void RegistrarVentaRevendedor(
             int vendedorId,
             decimal totalVenta,
             decimal porcentajeComision,
             string referencia)
        {
            decimal comision = totalVenta * (porcentajeComision / 100);
            decimal debe = totalVenta - comision;

            DateTime fecha = DateTime.Now.Date;

            var mov = new CuentaCorrienteRevendedor
            {
                Vendedor_ID = vendedorId,
                TipoMovimiento = "D",
                Importe = debe,
                Referencia = referencia
            };

            dal.InsertMovimiento(mov,fecha);
        }

        public void RegistrarVentaVendedor(
        int vendedorId,
        decimal totalVenta,
        decimal porcentajeComision,
        string referencia)
        {
            decimal comision = totalVenta * (porcentajeComision / 100);

            DateTime fecha = DateTime.Now.Date;

            var mov = new CuentaCorrienteRevendedor
            {
                Vendedor_ID = vendedorId,
                TipoMovimiento = "H", 
                Importe = comision,
                Referencia = referencia
            };

            dal.InsertMovimiento(mov, fecha);
        }


        public int RegistrarMovimiento(
            int vendedorId,
            string TipoMov,
            decimal importe,
            string referencia,
            DateTime Fecha)
        {
            var mov = new CuentaCorrienteRevendedor
            {
                Vendedor_ID = vendedorId,
                TipoMovimiento = TipoMov,
                Importe = importe,
                Referencia = referencia
            };

           int resultado = dal.InsertMovimiento(mov,Fecha);

           return resultado;
        }

       public int UpdateMov(int VendedorID,decimal importe, string referencia, DateTime Fecha,int moviID)
        {

            var mov = new CuentaCorrienteRevendedor
            {
                Vendedor_ID = VendedorID,
                Importe = importe,
                Referencia = referencia,
                Movimiento_ID = moviID
            };

            int result = dal.ModificaMovimiento(mov, Fecha);

            return result;
        }

        public int DeleteMov(int vendedorID, int movID)
        {
           

            var mov = new CuentaCorrienteRevendedor
            {
                Vendedor_ID = vendedorID,
                Movimiento_ID = movID
            };

            int result = dal.DeleteMovimiento(mov);

            return result;
        }

        public DataTable GetCCFiltrada(
            int vendedorId,
            bool desdeSaldoCero)
        {
            return dal.GetCuentaCorriente(vendedorId, desdeSaldoCero);
        }

    }
}
