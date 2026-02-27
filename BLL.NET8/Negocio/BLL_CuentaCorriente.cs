using BE;
using BE.NET8.Contabilidad;
using BE.NET8.Entidades;
using DAL.Mapers;
using DocumentFormat.OpenXml.Bibliography;
using System.Data;

namespace BLL.Negocio
{
    public class BLL_CuentaCorriente
    {
        MP_CuentaCorriente obj = new MP_CuentaCorriente();

        /// <summary>
        /// Corrige la columna Estado: RC-SI-R (recibo saldo inicial) solo descuenta a la fila "SALDO INICIAL";
        /// la fila SALDO INICIAL es PAGA si la suma de los RC-SI-R posteriores la cubre. Ventas: PAGA si existe saldo &lt;= 0 después.
        /// </summary>
        private static void AjustarEstadoSegunSaldo(DataTable dt)
        {
            if (dt == null || dt.Rows.Count == 0) return;
            if (!dt.Columns.Contains("Estado") || !dt.Columns.Contains("Saldo") || !dt.Columns.Contains("Debe")) return;
            bool tieneHaber = dt.Columns.Contains("Haber");
            bool tieneDesc = dt.Columns.Contains("Descripcion");

            static string desc(DataRow r, bool tieneDesc)
            {
                if (!tieneDesc || r["Descripcion"] == DBNull.Value) return "";
                return (r["Descripcion"]?.ToString() ?? "").Trim().ToUpperInvariant();
            }
            static bool esSaldoInicial(string d) => d.StartsWith("SALDO INICIAL", StringComparison.OrdinalIgnoreCase);
            static bool esRcSiR(string d) => d.StartsWith("RC-SI-R", StringComparison.OrdinalIgnoreCase);

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DataRow row = dt.Rows[i];
                if (row.RowState == DataRowState.Deleted) continue;

                decimal debe = 0, haber = 0;
                if (row["Debe"] != DBNull.Value) decimal.TryParse(row["Debe"].ToString(), out debe);
                if (tieneHaber && row["Haber"] != DBNull.Value) decimal.TryParse(row["Haber"].ToString(), out haber);
                string descrip = desc(row, tieneDesc);

                // Recibos (Haber > 0): no llevan estado (ni PAGA ni PENDIENTE), se deja vacío
                if (haber > 0)
                {
                    row["Estado"] = string.Empty;
                    continue;
                }

                if (debe > 0)
                {
                    // Fila "SALDO INICIAL": PAGA solo si la suma de los RC-SI-R posteriores cubre este Debe
                    if (esSaldoInicial(descrip))
                    {
                        decimal sumRcSiR = 0;

                        for (int j = i + 1; j < dt.Rows.Count; j++)
                        {
                            if (dt.Rows[j].RowState == DataRowState.Deleted) continue;
                            if (!tieneDesc || dt.Rows[j]["Descripcion"] == DBNull.Value) continue;
                            if (!esRcSiR(desc(dt.Rows[j], tieneDesc))) continue;
                            if (tieneHaber && dt.Rows[j]["Haber"] != DBNull.Value && decimal.TryParse(dt.Rows[j]["Haber"].ToString(), out decimal h))
                                sumRcSiR += h;
                        }
                        row["Estado"] = sumRcSiR >= debe ? "PAGA" : "PENDIENTE";
                        continue;
                    }

                    // Venta u otro Debe: PAGA si existe alguna fila posterior con Saldo <= 0
                    bool pagado = false;
                    for (int j = i + 1; j < dt.Rows.Count; j++)
                    {
                        if (dt.Rows[j].RowState == DataRowState.Deleted) continue;
                        if (dt.Rows[j]["Saldo"] == DBNull.Value) continue;
                        if (decimal.TryParse(dt.Rows[j]["Saldo"].ToString(), out decimal saldo) && saldo <= 0)
                        {
                            pagado = true;
                            break;
                        }
                    }
                    row["Estado"] = pagado ? "PAGA" : "PENDIENTE";
                }
            }
        }

        public DataTable GetCC(int cliente_Id,bool Ultimocero)
        {
            DataTable dt = obj.GetCC(cliente_Id, Ultimocero);
            AjustarEstadoSegunSaldo(dt);
            return dt;
        }

        public DataTable GetCCProv(int porvid)
        {
            return obj.GetCCProv(porvid);
        }

        //CLIENTE
        public int RegistrarMovimiento(string tipo, int vendedorId,string TipoMov,decimal importe,string referencia,DateTime Fecha)
        {
            var mov = new CuentasCorrientes();
            if(tipo == "C")
            {

                mov.Cliente_ID = vendedorId;
                mov.TipoMovimineto = TipoMov;
                mov.Importe = importe;
                mov.Descripcion = referencia;

            }
            else
            {
                mov.Proveedor_ID = vendedorId;
                mov.TipoMovimineto = TipoMov;
                mov.Importe = importe;
                mov.Descripcion = referencia;
            }
          

            int resultado = obj.InsertMovimiento(mov, Fecha,tipo);

            return resultado;
        }

        public int UpdateMov(int VendedorID, decimal importe, string referencia, DateTime Fecha, int moviID,string tipoMov,string tipo) 
        {
            var mov = new CuentasCorrientes();
            if (tipo == "C")
            {

                mov.Cliente_ID = VendedorID;
                mov.TipoMovimineto = tipoMov;
                mov.Importe = importe;
                mov.Descripcion = referencia;
                mov.CuentaCorriente_ID = moviID;
            }
            else
            {
                mov.Proveedor_ID = VendedorID;
                mov.TipoMovimineto = tipoMov;
                mov.Importe = importe;
                mov.Descripcion = referencia;
                mov.CuentaCorrienteProv_ID = moviID;
            }

            int result = obj.ModificaMovimiento(mov, Fecha,tipo);

            return result;
        }

        public int DeleteMov(int vendedorID, int movID,string tipo)
        {
            var mov = new CuentasCorrientes();
            if (tipo == "C")
            {

                mov.Cliente_ID = vendedorID;
     
                mov.CuentaCorriente_ID = movID;

            }
            else
            {
                mov.Proveedor_ID = vendedorID;

                mov.CuentaCorrienteProv_ID = movID;
            }

            int result = obj.DeleteMovimiento(mov,tipo);

            return result;
        }

        //PROVEEDOR


    }
}
