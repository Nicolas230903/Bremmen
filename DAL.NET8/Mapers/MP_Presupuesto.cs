using BE;
using BE.Entidades;
using System;
using System.ComponentModel;
using System.Data;
using Microsoft.Data.SqlClient;

namespace DAL.Mapers
{
    public class MP_Presupuesto
    {
        private readonly Acceso acc = new Acceso();

        #region Querys
       
        private string Get_Presupuesto = @" 
        SELECT 
            Pr.Presupuesto_ID,
            Pr.NroComprobante,
            Pr.FechaRegistro,
            Cl.RazonSocial,
            Cl.CUIT,
            STUFF(( 
                SELECT ', ' + CAST(Dp2.Producto_ID AS NVARCHAR) 
                FROM DetallePresupuesto Dp2 
                WHERE Dp2.Presupuesto_ID = Pr.Presupuesto_ID 
                FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS Producto_IDs,
            STUFF((
                SELECT ', ' + P.Descripcion
                FROM DetallePresupuesto Dp2
                INNER JOIN Productos P ON P.Producto_ID = Dp2.Producto_ID
                WHERE Dp2.Presupuesto_ID = Pr.Presupuesto_ID
                FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS Productos,
            STUFF((
                SELECT ', ' + CAST(Dp2.Cantidad AS NVARCHAR)
                FROM DetallePresupuesto Dp2
                WHERE Dp2.Presupuesto_ID = Pr.Presupuesto_ID
                FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS Cantidades,
            SUM(Dp.Cantidad) AS TotalCantidad,
		    Pp.MontoIngresado AS Pago,
		    SUM(Pp.MontoIngresado - Pp.MontoVenta) AS Vuelto,
            SUM(Dp.Total) AS Total,
            Pr.CAE,
            Pr.VtoCae,
		    Pp.FormaPago
        FROM 
            Presupuesto Pr
        INNER JOIN 
            Cliente Cl ON Cl.Cliente_ID = Pr.Cliente_ID
        INNER JOIN 
            DetallePresupuesto Dp ON Dp.Presupuesto_ID = Pr.Presupuesto_ID
	    INNER JOIN 
		    PresupuestoPago Pp ON Pp.Presupuesto_ID = Pr.Presupuesto_ID
        GROUP BY 
            Pr.Presupuesto_ID, Pr.NroComprobante, Pr.FechaRegistro, Cl.RazonSocial, Cl.CUIT,Pp.MontoIngresado,Pp.FormaPago,Pr.CAE,Pr.VtoCae;";

        private string Get_Prod_Print = @"
        SELECT 
            P.Producto_ID,
            P.Codigo,
            P.Descripcion,
            P.Nombre,
            Dp.Cantidad,
            CAST(Dp.Total / NULLIF(Dp.Cantidad,0) AS DECIMAL(10,2)) AS PrecioUnitario,
            Dp.Total,
			Dp.DescuentoLineaPorc AS Descuento,
            Dp.IvaPorcentaje,
            D.Nombre as Deposito,
            R.Nombre AS Rubro
        FROM DetallePresupuesto Dp
        INNER JOIN Productos P ON P.Producto_ID = Dp.Producto_ID
        INNER JOIN IVAS I ON I.IdIVA = P.IdIVA
        INNER JOIN Rubro R ON R.Rubro_ID = P.Rubro_ID
        INNER JOIN Stock S ON S.Producto_ID = P.Producto_ID
        INNER JOIN Depositos D ON D.Deposito_ID = S.Deposito_ID
                WHERE Dp.Presupuesto_ID = @Presupuesto_ID;";

        private string GET_DATOS_CLIENTE_PRES = @"SELECT * FROM Presupuesto P
        INNER JOIN Cliente C ON C.Cliente_ID = P.Cliente_ID
        WHERE Presupuesto_ID = @PresupuestoID";

         private string GET_PRESUPUESTOS = @"
    SELECT 
     P.Estado,
     P.Presupuesto_ID,
     P.NroComprobante,
     P.FechaRegistro,
     Cl.RazonSocial,
     Cl.CUIT,
     Cl.Codigo,
     P.MontoIva,
     P.BaseImponible,
     STUFF(( 
         SELECT ', ' + CAST(Dv2.Producto_ID AS NVARCHAR) 
         FROM DetallePresupuesto Dv2 
         WHERE Dv2.Presupuesto_ID = P.Presupuesto_ID 
         FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS Producto_IDs,
     STUFF((
         SELECT ', ' + Pr.Nombre
         FROM DetallePresupuesto Dv2
         INNER JOIN Productos Pr ON Pr.Producto_ID = Dv2.Producto_ID
         WHERE Dv2.Presupuesto_ID = P.Presupuesto_ID
         FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS Productos,
     STUFF((
         SELECT ', ' + CAST(Dv2.Cantidad AS NVARCHAR)
         FROM DetallePresupuesto Dv2
         WHERE Dv2.Presupuesto_ID = P.Presupuesto_ID
         FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS Cantidades,
     SUM(dp.Cantidad) AS TotalCantidad,
	 P.DescuentoGeneralPorc,
     P.MontoTotal AS Total
 FROM 
     Presupuesto P
 INNER JOIN 
     Cliente Cl ON Cl.Cliente_ID = P.Cliente_ID
 INNER JOIN 
     DetallePresupuesto dp ON dp.Presupuesto_ID = P.Presupuesto_ID
 GROUP BY 
     P.Estado,P.Presupuesto_ID,P.NroComprobante,P.FechaRegistro,P.MontoIva,P.BaseImponible, Cl.RazonSocial,Cl.CUIT,Cl.Codigo,P.DescuentoGeneralPorc,P.MontoTotal";

        private readonly string GET_PRES_ID = @"SELECT p.Presupuesto_ID, p.NroComprobante, p.FechaRegistro,c.Cliente_ID,c.Codigo,
                             c.RazonSocial, c.CUIT, p.MontoTotal, p.DescuentoGeneralPorc, p.NroComprobante
                      FROM Presupuesto p
                      INNER JOIN Cliente c ON p.Cliente_ID = c.Cliente_ID
                      WHERE p.Presupuesto_ID = @Presupuesto_ID";

        private readonly string GET_DETALLE_PRESUPUESTO_EDIT = @"
            SELECT 
                 DP.Producto_ID,
	             PR.Codigo,
	             Pr.Nombre,
                 PR.Descripcion,
				 S.Cantidad as Stock,
                 DP.Cantidad,
	             DP.IvaPorcentaje,
	             Dp.Total,
	             Dp.Deposito_ID,
	             DP.DescuentoLineaPorc,
                 CAST(DP.Total / NULLIF(DP.Cantidad, 0) AS DECIMAL(10,2)) AS PrecioUnitario
             FROM DetallePresupuesto DP
             INNER JOIN Productos PR ON PR.Producto_ID = DP.Producto_ID
			 INNER JOIN Stock S ON S.Producto_ID = PR.Producto_ID
            WHERE DP.Presupuesto_ID = @presID";
        #endregion
        public bool ExistePedido(string nroPedido)
        {
            string sql = @"SELECT 1 
                   FROM Presupuesto 
                   WHERE NroComprobante = @nro";

            SqlParameter[] sp =
            {
                new SqlParameter("@nro", nroPedido)
            };

            object result = acc.ObetenerDatosQuery(sql, sp);

            return result != null && result != DBNull.Value;
        }


        public int InsertarPresupuesto(Presupuesto ps, DataTable DetallePresupuesto,int userid)
        {
            SqlParameter outputId = new SqlParameter("@Presupuesto_ID", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Cliente_ID",ps.Cliente_ID),
                new SqlParameter("@MontoTotal",ps.MontoTotal),
                new SqlParameter("@SubTotal",ps.SubTotal),
                new SqlParameter("@FechaRegistro",ps.FechaRegisto),
                new SqlParameter("@NroComprobante",ps.NroComrpobantes),
                new SqlParameter("@DetallePresupuesto", DetallePresupuesto),
                new SqlParameter("@MontoIva",ps.MontoIva),
                new SqlParameter("@BaseImponible",ps.BaseImponible),
                new SqlParameter("@TipoPresupuesto",ps.TipoPresupuesto),
                new SqlParameter("@DescuentoGeneralPorc",ps.DescGeneral),
                new SqlParameter("@UsuarioID",userid),
                outputId
            };

            acc.Escribir("InsertPresupuesto", sp);

            return (int)outputId.Value;
        }

        public DataTable ObtenerPresupuestoPorID(string id)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Presupuesto_ID",id)
            };

            return acc.LeerQuery(GET_PRES_ID, sp);
        }

        public DataTable GetDetPres(string id)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@presID",id)
            };

            return acc.LeerQuery(GET_DETALLE_PRESUPUESTO_EDIT, sp);
        }

        public DataTable GetDatosClientePres(int id)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@PresupuestoID",id)
            };

            return acc.LeerQuery(GET_DATOS_CLIENTE_PRES, sp);
        }

        public DataTable GetPresupuestos()
        {
            return acc.LeerQuery(GET_PRESUPUESTOS);
        }
       
        public DataTable GetImagenProdcuto(int id)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Producto_ID",id)
            };

            return acc.Leer("GetImagenProducto", sp);
        }

        public DataTable GetProdPrint(int id)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Presupuesto_ID",id)
            };

            return acc.LeerQuery(Get_Prod_Print,sp);
        }

        public DataTable GetPDFPres(string nroseg)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@NroSeg",nroseg)
            };

            return acc.Leer("VerPDFPres",sp);
        }
        public DataTable GetDetallePresupuesto(string presupuestoID)
        {

            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@NroPresupesto", presupuestoID),
            };

            return acc.Leer("GetDetallePresupuestos", sp);
        }

        public void EliminarPresupuesto(string id)
        {
            try
            {
                string sqlDelete = @"DELETE FROM DetallePresupuesto WHERE Presupuesto_ID = @Presupuesto_ID";

                SqlParameter[] spDel = new SqlParameter[]
                {
                  new SqlParameter("@Presupuesto_ID", id)
                };
                acc.EscribirQuery(sqlDelete, spDel);


                string DeletePres = @"DELETE FROM Presupuesto WHERE Presupuesto_ID = @Presupuesto_ID";

                SqlParameter[] spDelete = new SqlParameter[]
                {
                    new SqlParameter("@Presupuesto_ID", id)
                };
                acc.EscribirQuery(DeletePres, spDelete);
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void ActualizarPresupuesto(string id, DataTable detalle,int clienteID)
        {
            try
            {
                // 🔹 1. Borrar todo el detalle existente
                string sqlDelete = @"DELETE FROM DetallePresupuesto WHERE Presupuesto_ID = @Presupuesto_ID";

                SqlParameter[] spDel = new SqlParameter[]
                {
                  new SqlParameter("@Presupuesto_ID", id)
                };
                acc.EscribirQuery(sqlDelete, spDel);

                // 🔹 2. Insertar todo de nuevo
                string sqlInsert = @"
                INSERT INTO DetallePresupuesto
                (Presupuesto_ID, Producto_ID, Cantidad, Total, Neto, FechaRegistro, IvaPorcentaje, Deposito_ID, DescuentoLineaPorc)
                VALUES (@Presupuesto_ID, @Producto_ID, @Cantidad, @Total, @Neto, GETDATE(), @IvaPorcentaje, @Deposito_ID, @DescuentoLineaPorc)";

                foreach (DataRow row in detalle.Rows)
                {
                    if (row.RowState == DataRowState.Deleted) continue;

                    SqlParameter[] spIns = new SqlParameter[]
                    {
                    new SqlParameter("@Presupuesto_ID", id),
                    new SqlParameter("@Producto_ID", row["Producto_ID"]),
                    new SqlParameter("@Cantidad", row["Cantidad"]),
                    new SqlParameter("@Total", row["Total"]),
                    new SqlParameter("@Neto", row["Neto"]),
                    new SqlParameter("@IvaPorcentaje", row["IvaPorcentaje"]),
                    new SqlParameter("@Deposito_ID", row["Deposito_ID"]),
                    new SqlParameter("@DescuentoLineaPorc", row["DescuentoLineaPorc"])
                    };

                    acc.EscribirQuery(sqlInsert, spIns);
                }

                // 🔹 3. Recalcular el total del presupuesto
                string sqlTotal = @"
                UPDATE Presupuesto
          

                SET MontoTotal = (
                    SELECT SUM(Total)
                    FROM DetallePresupuesto
                    WHERE Presupuesto_ID = @Presupuesto_ID
                ),
                    BaseImponible = (
                    SELECT SUM(Neto)
                    FROM DetallePresupuesto
                    WHERE Presupuesto_ID = @Presupuesto_ID
                ),
                    MontoIva = (
                    SELECT SUM(Total - Neto)
                    FROM DetallePresupuesto
                    WHERE Presupuesto_ID = @Presupuesto_ID
                ),
                Cliente_ID = @id
                WHERE Presupuesto_ID = @Presupuesto_ID";

                SqlParameter[] spTotal = new SqlParameter[]
                {
                    new SqlParameter("@Presupuesto_ID", id),
                    new SqlParameter("@id",clienteID)
                };
                acc.EscribirQuery(sqlTotal, spTotal);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar presupuesto: " + ex.Message, ex);
            }
        }


        public int UtilizoPresupuesto(int presupuestoID)
        {
            SqlParameter[] sp = new SqlParameter[]
          {
            new SqlParameter("@Presupuesto_ID", presupuestoID),
          };

            return acc.Escribir("UtilizoPresupuesto", sp);
        }
        public DataTable GetEstados()
        {
            return acc.Leer("GetEstados");
        }
        public int ObtenerCorrelativo()
        {

            // Llamar a 'ObetenerDatos' para ejecutar el procedimiento y obtener el correlativo
            object result = acc.ObetenerDatos("ObtenerCorrelativo");

            // Validar que el resultado no sea nulo y convertirlo a entero
            if (result != null && result != DBNull.Value)
            {
                return Convert.ToInt32(result);
            }

            // Retornar 0 si no hay un valor válido
            return 0;
        }

        public DataTable GetPresupuesto()
        {
            return acc.LeerQuery(Get_Presupuesto);
        }

        public DataTable GetPresupuestosSinUsar()
        {
            return acc.Leer("GetPresupuestosSinUzar");
        }

    }
}
