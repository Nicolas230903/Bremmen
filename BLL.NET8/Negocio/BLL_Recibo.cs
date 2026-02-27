using BE.Entidades;
using DAL.Mapers;
using DocumentFormat.OpenXml.Bibliography;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Negocio
{
    public class BLL_Recibo
    {
        public MP_Recibo obj = new MP_Recibo();

        public int AnularRecibo(int reciboid, int userid)
        {
            return obj.AnularRecibo(reciboid, userid);
        }

        public int GuardarReciboSinDetalle(Recibo rp)
        {
            return obj.GuardarReciboSinDetalle(rp);
        }

        public void AnularRecibo(int reciboId)
        {
            obj.AnularRecibo(reciboId);
        }
        public Recibo GetRecibo(int id)
        {
            return obj.GetRecibo(id);
        }
        public int ModificarRecibo(int ReciboID, decimal monto,DateTime Fecha)
        {
            return obj.ModificarRecibo(ReciboID, monto,Fecha);
        }
        public int InsertRecibo(Recibo rc, DataTable detalle,int cajaid)
        {
            if (rc.Cliente_ID <= 0)
                throw new ArgumentException("El cliente es obligatorio");

            if (rc.Importe <= 0)
                throw new ArgumentException("El importe debe ser mayor a 0");

            if (detalle == null || detalle.Rows.Count == 0)
                throw new ArgumentException("Debe cargar al menos un detalle");

            // Llamada a la DAL
            int Recibo = obj.InsertRecibo(rc, detalle,cajaid);

            obj.VerificarAjusteRecibo(
                  rc.FechaRecibo,
                  rc.Importe,
                  rc.NroRecibo   // o rc.Recibo_ID / referencia que uses
              );

            return Recibo;

        }


        public DataTable GetFacturasPendientes(int clienteid)
        {
            DataTable dt = obj.GetFacturasPendientes(clienteid);
            if (dt == null || dt.Rows.Count == 0)
                return dt;

            decimal saldo = obj.GetSaldoCuentaCorriente(clienteid);

            // Si el saldo de la cuenta corriente es 0, el cliente no debe nada: todas las facturas se consideran pagadas.
            if (saldo == 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    if (row.RowState == DataRowState.Deleted) continue;
                    if (dt.Columns.Contains("Pendiente")) row["Pendiente"] = 0m;
                    if (dt.Columns.Contains("Estado")) row["Estado"] = "Cancelado";
                    if (dt.Columns.Contains("Pagado") && dt.Columns.Contains("Total"))
                        row["Pagado"] = row["Total"];
                }
            }
            // Si el cliente tiene saldo a favor (saldo < 0), aplicamos ese crédito a las facturas MÁS ANTIGUAS primero (FIFO).
            // Así se salda primero lo que ya venía debiendo (ej. VT-11693 con 100 pendiente) y "no me debe nada" en esa factura.
            // Además actualizamos "Total" (Monto) para que muestre el monto efectivo: total - crédito aplicado a esa factura.
            else if (saldo < 0)
            {
                decimal credito = -saldo;
                var filasOrdenadas = dt.AsEnumerable()
                    .OrderBy(r => r.Field<DateTime>("FechaRegistro"))
                    .ThenBy(r => r.Field<int>("Operacion_ID"))
                    .ToList();
                foreach (DataRow row in filasOrdenadas)
                {
                    decimal pendiente = Convert.ToDecimal(row["Pendiente"]);
                    decimal creditoAplicado = Math.Min(credito, pendiente);
                    decimal pendienteAjustado = Math.Max(0, pendiente - credito);
                    row["Pendiente"] = pendienteAjustado;
                    // Que en "Monto" (Total) se vea el monto menos lo que estaba a favor aplicado a esta factura.
                    if (dt.Columns.Contains("Total") && creditoAplicado > 0)
                    {
                        decimal totalActual = Convert.ToDecimal(row["Total"]);
                        row["Total"] = totalActual - creditoAplicado;
                    }
                    if (dt.Columns.Contains("Estado") && pendienteAjustado <= 0)
                        row["Estado"] = "Cancelado";
                    credito -= creditoAplicado;
                }
            }

            // Solo devolver facturas que aún deben: sacar las canceladas o con Pendiente <= 0.
            if (dt.Columns.Contains("Pendiente"))
            {
                for (int i = dt.Rows.Count - 1; i >= 0; i--)
                {
                    DataRow row = dt.Rows[i];
                    if (row.RowState == DataRowState.Deleted) continue;
                    decimal pend = row["Pendiente"] == DBNull.Value ? 0 : Convert.ToDecimal(row["Pendiente"]);
                    if (pend <= 0)
                        row.Delete();
                }
                dt.AcceptChanges();
            }

            return dt;
        }

    
        public DataTable GetRecibos(int clienteid)
        {
            return obj.GetRecibos(clienteid);    
        }

    }
}
