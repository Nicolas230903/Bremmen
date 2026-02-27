using BE.Contabilidad;
using DAL.Contabilidad;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Contabilidad
{
    public class BLL_Caja
    {
        MP_Caja dal = new MP_Caja();

        public int AbrirCaja(decimal saldoInicial, int usuarioId, int numeroCaja)
        {
            // ⚡️ Podés meter validaciones acá
            if (saldoInicial < 0)
                throw new ArgumentException("El saldo inicial no puede ser negativo.");

            return dal.AbrirCaja(saldoInicial, usuarioId, numeroCaja);
        }

        public int GET_CAJA_ABIERTA(int usuid)
        {
            return dal.GetCajaAbierta(usuid);
        }

        public void RegistrarMovimiento(int cajaId, string tipo, string formaPago, decimal monto, string descripcion, int? presupuestoId)
        {
            MovimientoCaja mov = new MovimientoCaja
            {
                Caja_ID = cajaId,
                TipoMovimiento = tipo,
                FormaPago = formaPago,
                Monto = monto,
                Descripcion = descripcion,
                Presupuesto_ID = presupuestoId
            };
            dal.RegistrarMovimiento(mov);
        }

        public void CerrarCaja(int cajaId,decimal efectivocontado)
        {
            if (cajaId <= 0)
                throw new ArgumentException("El ID de la caja no es válido.");

            if(efectivocontado <= 0)
            {
                throw new ArgumentException("El monto de cierre de caja no es válido.");
            }

            dal.CerrarCaja(cajaId,efectivocontado);
        }

        public DataTable GetMovimientos(int cajaId)
        {
            return dal.GetMovimientos(cajaId);
        }

        public DataTable GET_Totales(int cajaId)
        {
            return dal.GET_Totales(cajaId);
        }

        public DataTable GET_Cajas()
        {
            return dal.GetCajas();
        }
    }
}
