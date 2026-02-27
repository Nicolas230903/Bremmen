using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Reportes
{
    public class MP_Reportes
    {

        private Acceso acc = new Acceso();

        #region Query
        // Regla de exclusión en reportes: no incluir Cliente_ID = 1 en consultas con clientes;
        // no incluir Vendedor_ID = 14 en consultas con vendedores.

        private string GET_FAC_PENDIENTES = @"
              SELECT V.Venta_ID,
		cl.Codigo,
       V.Cliente_ID,
       V.Total,
       V.FechaRegistro,
       V.NroComprobante,
       V.Neto,
       V.BaseImponible,
       V.MontoIva,
       V.Estado,
       V.TipoVenta
FROM Venta V
INNER JOIN Cliente cl ON cl.Cliente_ID = v.Cliente_ID
WHERE (V.CAE IS NULL OR V.CAE = '')
  AND V.Estado = 'PENDIENTE'
  AND V.Cliente_ID <> 1
ORDER BY V.FechaRegistro ASC;";

        private string GET_STOCK_MINIMO = @"    SELECT 
        P.Producto_ID,
        P.Codigo,
        P.Nombre,
        P.Descripcion,
        S.Deposito_ID,
        D.Nombre AS Deposito,
        CAST(S.Cantidad AS INT) AS StockActual
    FROM Stock S
    INNER JOIN Productos P ON S.Producto_ID = P.Producto_ID
    INNER JOIN Depositos D ON S.Deposito_ID = D.Deposito_ID
    WHERE S.Cantidad < 5
    ORDER BY S.Cantidad ASC;";

        private string GET_COMISION_RECIBOS = @"
       SELECT 
            SUM(ImporteCobrado) AS TotalCobrado,
            SUM(MiComision)     AS TotalMiComision
        FROM (
            /* =========================
               COBROS DE CLIENTES (RECIBOS)
               ========================= */
            SELECT 
                R.Importe AS ImporteCobrado,
                R.Importe * (@Porcentaje / 100.0) AS MiComision
            FROM Recibo R
            INNER JOIN Cliente C 
                ON R.Cliente_ID = C.Cliente_ID
            INNER JOIN Vendedores VN 
                ON VN.Vendedor_ID = C.Vendedor_ID
            WHERE 
                R.Estado = 'EMITIDO'
                AND C.Cliente_ID <> 1
                AND VN.Vendedor_ID <> 14
                AND (@Desde IS NULL OR R.FechaRecibo >= @Desde)
                AND (@Hasta IS NULL OR R.FechaRecibo <= @Hasta)

            UNION ALL

            /* ===================================
               COBROS DE REVENDEDORES (CTA CORRIENTE)
               =================================== */
            SELECT 
                CC.Importe AS ImporteCobrado,
                CC.Importe * (@Porcentaje / 100.0) AS MiComision
            FROM CuentaCorrienteRevendedor CC
            INNER JOIN Vendedores V 
                ON V.Vendedor_ID = CC.Vendedor_ID
            WHERE 
                CC.TipoMovimiento = 'H'        -- plata que entra
                AND CC.Referencia LIKE 'RC-%'  -- solo pagos por RC
                AND V.Vendedor_ID <> 14
                AND (@Desde IS NULL OR CC.Fecha >= @Desde)
                AND (@Hasta IS NULL OR CC.Fecha <= @Hasta)
        ) T;
        ";

        private string GET_COMISION_VENDEDOR = @"
        SELECT
            V.Vendedor_ID,
            V.Nombre AS Vendedor,
            SUM(Vt.Total) AS TotalVendido,
            SUM(Vt.Total * V.PorcentajeComision / 100) AS Comision
        FROM Venta Vt
        INNER JOIN Cliente CL ON CL.Cliente_ID = Vt.Cliente_ID
        INNER JOIN Vendedores V ON V.Vendedor_ID = CL.Vendedor_ID
        WHERE 
            V.Tipo = 'V'
            AND Vt.Cliente_ID <> 1
            AND V.Vendedor_ID <> 14
            AND Vt.Estado = 'EMITIDO'
            AND (
                (@Desde IS NULL OR Vt.FechaRegistro >= @Desde)
                AND (@Hasta IS NULL OR Vt.FechaRegistro <= @Hasta)
            )
            AND (
                @VendedorID IS NULL 
                OR V.Vendedor_ID = @VendedorID
            )
        GROUP BY 
            V.Vendedor_ID,
            V.Nombre
        ORDER BY 
            V.Nombre;";

        private string GET_COMISION_REVENDEDOR = @"
        	SELECT
    V.Vendedor_ID,
    V.Nombre AS Vendedor,
    SUM(Vt.Total) AS TotalVendido,
    ISNULL(CC.SaldoTotal, 0) AS Saldo
FROM Venta Vt
INNER JOIN Cliente CL ON CL.Cliente_ID = Vt.Cliente_ID
INNER JOIN Vendedores V ON V.Vendedor_ID = CL.Vendedor_ID
LEFT JOIN (
    SELECT 
        Vendedor_ID,
        SUM(
            CASE 
                WHEN TipoMovimiento = 'D' THEN Importe
                ELSE -Importe
            END
        ) AS SaldoTotal
    FROM CuentaCorrienteRevendedor
    GROUP BY Vendedor_ID
) CC ON CC.Vendedor_ID = V.Vendedor_ID
WHERE 
    V.Tipo = 'R'
    AND Vt.Cliente_ID <> 1
    AND V.Vendedor_ID <> 14
    AND Vt.Estado = 'EMITIDO'
    AND (
        (@Desde IS NULL OR Vt.FechaRegistro >= @Desde)
        AND (@Hasta IS NULL OR Vt.FechaRegistro <= @Hasta)
    )
    AND (
        @VendedorID IS NULL 
        OR V.Vendedor_ID = @VendedorID
    )
GROUP BY 
    V.Vendedor_ID,
    V.Nombre,
    CC.SaldoTotal
ORDER BY 
    V.Nombre;";

        private string GET_TOTAL_DEUDA_REVENDEDOR = @"
        SELECT
            V.Vendedor_ID,
            V.Nombre,
            V.Telefono,
            CC.Saldo AS SaldoALaFecha
        FROM Vendedores V
        CROSS APPLY (
            SELECT TOP 1
                CCR.Saldo
            FROM CuentaCorrienteRevendedor CCR
            WHERE 
                CCR.Vendedor_ID = V.Vendedor_ID
                AND CCR.Fecha <= @FechaHasta
            ORDER BY 
                CCR.Fecha DESC,
                CCR.Movimiento_ID DESC
        ) CC
        WHERE 
            V.Vendedor_ID <> 14
            AND (@VendedorID IS NULL OR V.Vendedor_ID = @VendedorID)
            AND CC.Saldo <> 0
            AND V.Tipo = 'R'
        ORDER BY 
            CC.Saldo DESC;";

        private string GET_PROD_PRES_HOY = @"
        SELECT 
            D.Deposito_ID,
            D.Nombre AS Deposito,
            P.Producto_ID,
            P.Nombre AS Producto,
            SUM(VD.Cantidad) AS Cantidad
        FROM Detalle_Venta VD
        INNER JOIN Venta V 
            ON V.Venta_ID = VD.Venta_ID
        INNER JOIN Productos P 
            ON P.Producto_ID = VD.Producto_ID
        INNER JOIN Stock ST 
            ON ST.Producto_ID = P.Producto_ID
        INNER JOIN Depositos D 
            ON D.Deposito_ID = ST.Deposito_ID
        WHERE 
            V.FechaRegistro >= @Fecha
            AND V.FechaRegistro < DATEADD(DAY, 1, @Fecha)
            AND V.Estado = 'EMITIDO'
            AND D.Deposito_ID = @Deposito_ID
        GROUP BY 
            D.Deposito_ID,
            D.Nombre,
            P.Producto_ID,
            P.Nombre
        ORDER BY 
            D.Nombre,
            P.Nombre;";

        /* Moradores: lista por cliente (el total se calcula en el front-end). */
        private string GET_MORADORES = @"
        SELECT
            C.Cliente_ID,
            C.CodigoCliente,
            CL.RazonSocial,
            SUM(C.Debe) AS TotalDebe,
            SUM(C.Haber) AS TotalHaber,
            SUM(C.Debe) - SUM(C.Haber) AS Saldo
        FROM CuentasCorrientes C
        INNER JOIN Cliente CL ON CL.Cliente_ID = C.Cliente_ID
        WHERE
            C.Cliente_ID <> 1
            AND (@FechaHasta IS NULL OR C.FechaRegistro <= @FechaHasta)
            AND (@ClienteID IS NULL OR C.Cliente_ID = @ClienteID)
        GROUP BY C.Cliente_ID, C.CodigoCliente, CL.RazonSocial
        HAVING SUM(C.Debe) - SUM(C.Haber) <> 0
        ORDER BY Saldo DESC;";

        private string GET_REPORTE_GANANCIAS = @"
        WITH SubtotalesVenta AS (
            SELECT 
                DV.Venta_ID,
                SUM(DV.Total) AS SubtotalLineas
            FROM Detalle_Venta DV
            GROUP BY DV.Venta_ID
        )
        SELECT 
            V.Venta_ID,
            V.NroComprobante,
            V.FechaRegistro,
            C.RazonSocial AS Cliente,
            DV.Producto_ID,
            P.Codigo,
            P.Nombre AS Producto,
            DV.Cantidad,
            ISNULL(DV.DescuentoLineaPorc, 0) AS DescuentoLineaPorc,
            ISNULL(V.DescuentoGeneralPorc, 0) AS DescuentoGeneralPorc,
            P.PrecioCosto AS CostoUnitario,
            CAST(DV.Total / NULLIF(DV.Cantidad, 0) AS DECIMAL(18,2)) AS PrecioUnitarioConDescLinea,
            (P.PrecioCosto * DV.Cantidad) AS CostoTotal,
            DV.Total AS TotalLineaAntesDescGeneral,
            CASE 
                WHEN ST.SubtotalLineas > 0 THEN (DV.Total * V.Total / ST.SubtotalLineas)
                ELSE 0 
            END AS IngresoRealLinea,
            CASE 
                WHEN ST.SubtotalLineas > 0 THEN (DV.Total * V.Total / ST.SubtotalLineas) / NULLIF(DV.Cantidad, 0)
                ELSE 0 
            END AS PrecioRealUnitario,
            CASE 
                WHEN ST.SubtotalLineas > 0 
                THEN (DV.Total * V.Total / ST.SubtotalLineas) - (P.PrecioCosto * DV.Cantidad)
                ELSE 0 
            END AS GananciaTotal,
            CASE 
                WHEN (P.PrecioCosto * DV.Cantidad) > 0 AND ST.SubtotalLineas > 0
                THEN ((((DV.Total * V.Total / ST.SubtotalLineas) - (P.PrecioCosto * DV.Cantidad)) / (P.PrecioCosto * DV.Cantidad)) * 100)
                ELSE 0 
            END AS PorcentajeGanancia
        FROM Venta V
        INNER JOIN Detalle_Venta DV ON V.Venta_ID = DV.Venta_ID
        INNER JOIN SubtotalesVenta ST ON ST.Venta_ID = V.Venta_ID
        INNER JOIN Productos P ON DV.Producto_ID = P.Producto_ID
        INNER JOIN Cliente C ON V.Cliente_ID = C.Cliente_ID
        WHERE 
            V.Estado = 'EMITIDO'
            AND V.Cliente_ID <> 1
            AND (@FechaDesde IS NULL OR V.FechaRegistro >= @FechaDesde)
            AND (@FechaHasta IS NULL OR V.FechaRegistro <= @FechaHasta)
            AND (@Producto_ID IS NULL OR P.Producto_ID = @Producto_ID)
            AND (@Cliente_ID IS NULL OR C.Cliente_ID = @Cliente_ID)
        ORDER BY 
            V.FechaRegistro DESC, V.Venta_ID DESC;";

        private string GET_RESUMEN_GANANCIAS = @"
        WITH SubtotalesVenta AS (
            SELECT DV.Venta_ID, SUM(DV.Total) AS SubtotalLineas
            FROM Detalle_Venta DV
            GROUP BY DV.Venta_ID
        ),
        LineasConIngresoReal AS (
            SELECT 
                V.Venta_ID,
                DV.Producto_ID,
                DV.Cantidad,
                P.PrecioCosto,
                CASE WHEN ST.SubtotalLineas > 0 
                    THEN (DV.Total * V.Total / ST.SubtotalLineas) 
                    ELSE 0 
                END AS IngresoRealLinea,
                (P.PrecioCosto * DV.Cantidad) AS CostoLinea
            FROM Venta V
            INNER JOIN Detalle_Venta DV ON V.Venta_ID = DV.Venta_ID
            INNER JOIN SubtotalesVenta ST ON ST.Venta_ID = V.Venta_ID
            INNER JOIN Productos P ON DV.Producto_ID = P.Producto_ID
            INNER JOIN Cliente C ON V.Cliente_ID = C.Cliente_ID
            WHERE 
                V.Estado = 'EMITIDO'
                AND V.Cliente_ID <> 1
                AND (@FechaDesde IS NULL OR V.FechaRegistro >= @FechaDesde)
                AND (@FechaHasta IS NULL OR V.FechaRegistro <= @FechaHasta)
                AND (@Producto_ID IS NULL OR P.Producto_ID = @Producto_ID)
                AND (@Cliente_ID IS NULL OR C.Cliente_ID = @Cliente_ID)
        )
        SELECT 
            COUNT(DISTINCT Venta_ID) AS TotalVentas,
            SUM(Cantidad) AS TotalUnidadesVendidas,
            SUM(CostoLinea) AS CostoTotalGeneral,
            SUM(IngresoRealLinea) AS VentaTotalGeneral,
            SUM(IngresoRealLinea - CostoLinea) AS GananciaTotalGeneral,
            CASE 
                WHEN SUM(CostoLinea) > 0 
                THEN ((SUM(IngresoRealLinea - CostoLinea) / SUM(CostoLinea)) * 100)
                ELSE 0 
            END AS PorcentajeGananciaPromedio
        FROM LineasConIngresoReal;";

        private string GET_VALOR_INVENTARIO = @"
        SELECT 
            P.Producto_ID,
            P.Codigo,
            P.Nombre AS Producto,
            P.Descripcion,
            D.Deposito_ID,
            D.Nombre AS Deposito,
            CAST(S.Cantidad AS INT) AS StockActual,
            P.PrecioCosto AS CostoUnitario,
            P.PrecioXUnidad AS PrecioVentaUnitario,
            (P.PrecioCosto * S.Cantidad) AS ValorStockCosto,
            (P.PrecioXUnidad * S.Cantidad) AS ValorStockPrecioVenta,
            ((P.PrecioXUnidad - P.PrecioCosto) * S.Cantidad) AS GananciaPotencial,
            CASE 
                WHEN P.PrecioCosto > 0 
                THEN (((P.PrecioXUnidad - P.PrecioCosto) / P.PrecioCosto) * 100)
                ELSE 0 
            END AS PorcentajeMargen
        FROM Stock S
        INNER JOIN Productos P ON S.Producto_ID = P.Producto_ID
        INNER JOIN Depositos D ON S.Deposito_ID = D.Deposito_ID
        WHERE 
            S.Cantidad > 0
            AND P.Activo = 1
            AND (@Deposito_ID IS NULL OR D.Deposito_ID = @Deposito_ID)
            AND (@Producto_ID IS NULL OR P.Producto_ID = @Producto_ID)
            AND (@Rubro_ID IS NULL OR P.Rubro_ID = @Rubro_ID)
        ORDER BY 
            D.Nombre, P.Nombre;";

        private string GET_RESUMEN_INVENTARIO = @"
        SELECT 
            COUNT(DISTINCT P.Producto_ID) AS TotalProductos,
            SUM(S.Cantidad) AS TotalUnidades,
            SUM(P.PrecioCosto * S.Cantidad) AS ValorTotalCosto,
            SUM(P.PrecioXUnidad * S.Cantidad) AS ValorTotalPrecioVenta,
            SUM((P.PrecioXUnidad - P.PrecioCosto) * S.Cantidad) AS GananciaPotencialTotal,
            CASE 
                WHEN SUM(P.PrecioCosto * S.Cantidad) > 0 
                THEN ((SUM((P.PrecioXUnidad - P.PrecioCosto) * S.Cantidad) / SUM(P.PrecioCosto * S.Cantidad)) * 100)
                ELSE 0 
            END AS PorcentajeMargenPromedio
        FROM Stock S
        INNER JOIN Productos P ON S.Producto_ID = P.Producto_ID
        INNER JOIN Depositos D ON S.Deposito_ID = D.Deposito_ID
        WHERE 
            S.Cantidad > 0
            AND P.Activo = 1
            AND (@Deposito_ID IS NULL OR D.Deposito_ID = @Deposito_ID)
            AND (@Producto_ID IS NULL OR P.Producto_ID = @Producto_ID)
            AND (@Rubro_ID IS NULL OR P.Rubro_ID = @Rubro_ID);";
        #endregion

        public DataTable ReporteComisionVendedorRecibo(DateTime? fechaDesde, DateTime? fechaHasta,decimal? porcentaje)
        {
            SqlParameter[] sp =
            {
                new SqlParameter("@Desde",(object)fechaDesde ?? DBNull.Value),
                new SqlParameter("@Hasta",(object)fechaHasta ?? DBNull.Value),
                new SqlParameter("@Porcentaje",(object)porcentaje ?? DBNull.Value)
            };

            return acc.LeerQuery(GET_COMISION_RECIBOS, sp);
        }

        public DataTable ReporteVentasGeneral(DateTime? fechaDesde, DateTime? fechaHasta, int? clienteId, int? productoId, string estado)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@FechaDesde",(object)fechaDesde ?? DBNull.Value),
                new SqlParameter("@FechaHasta",(object)fechaHasta ?? DBNull.Value),
                new SqlParameter("@Cliente_ID",(object)clienteId ?? DBNull.Value),
                new SqlParameter("@Producto_ID",(object)productoId ?? DBNull.Value),
                new SqlParameter("@Estado",(object)estado ?? DBNull.Value),
            };

            return acc.Leer("Reporte_VentasGeneral", sp);
        }
        public DataTable GetFacPend()
        {
            return acc.LeerQuery(GET_FAC_PENDIENTES);
        }

        public DataTable GetStockMinimo()
        {
            return acc.LeerQuery(GET_STOCK_MINIMO);
        }
        public DataTable ReporteComprasGeneral(DateTime? fechaDesde, DateTime? fechaHasta, int? proveedorId, int? productoId, string estado)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@FechaDesde",(object)fechaDesde ?? DBNull.Value),
                new SqlParameter("@FechaHasta",(object)fechaHasta ?? DBNull.Value),
                new SqlParameter("@Proveedor_ID",(object)proveedorId ?? DBNull.Value),
                new SqlParameter("@Producto_ID",(object)productoId ?? DBNull.Value),
                new SqlParameter("@Estado",(object)estado ?? DBNull.Value),
            };

            return acc.Leer("Reporte_ComprasGeneral", sp);
        }
        public DataTable ReporteGastos(DateTime? fechaDesde, DateTime? fechaHasta, int? proveedorId, int? productoId, string estado)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@FechaDesde",(object)fechaDesde ?? DBNull.Value),
                new SqlParameter("@FechaHasta",(object)fechaHasta ?? DBNull.Value),
                new SqlParameter("@Proveedor_ID",(object)proveedorId ?? DBNull.Value),
                new SqlParameter("@Producto_ID",(object)productoId ?? DBNull.Value),
                new SqlParameter("@Estado",(object)estado ?? DBNull.Value),
            };

            return acc.Leer("Reporte_Gastos", sp);
        }


        #region PROD VENTAS DEPOSITO

        public DataTable GetProdVentasDepo(DateTime? Fecha, int? DepositoID)
        {
            SqlParameter[] sp =
            {
                new SqlParameter("@Fecha",(object)Fecha ?? DBNull.Value),
                new SqlParameter("@Deposito_ID",(object)DepositoID ?? DBNull.Value)
            };

            return acc.LeerQuery(GET_PROD_PRES_HOY,sp);
        }

        #endregion

        #region Cobranza

        public DataTable GetMoradores(DateTime? fechaHasta, int? ClienteID)
        {
            SqlParameter[] sp =
            {

        new SqlParameter("@ClienteID", (object)ClienteID ?? DBNull.Value),
        new SqlParameter("@FechaHasta", (object)fechaHasta ?? DBNull.Value)
            };

            return acc.LeerQuery(GET_MORADORES, sp);

        }

        /// <summary>Suma TotalDebe, TotalHaber y Saldo de todos los moradores y devuelve una fila con el total.</summary>
        public DataTable GetTotalMoradores(DateTime? fechaHasta, int? ClienteID)
        {
            DataTable dt = GetMoradores(fechaHasta, ClienteID);
            DataTable result = dt.Clone();
            decimal totalDebe = 0, totalHaber = 0, saldo = 0;
            foreach (DataRow row in dt.Rows)
            {
                totalDebe += Convert.ToDecimal(row["TotalDebe"]);
                totalHaber += Convert.ToDecimal(row["TotalHaber"]);
                saldo += Convert.ToDecimal(row["Saldo"]);
            }
            var r = result.NewRow();
            r["Cliente_ID"] = DBNull.Value;
            r["CodigoCliente"] = DBNull.Value;
            r["RazonSocial"] = "TOTAL MOROSIDAD";
            r["TotalDebe"] = totalDebe;
            r["TotalHaber"] = totalHaber;
            r["Saldo"] = saldo;
            result.Rows.Add(r);
            return result;
        }
        #endregion

        #region Vendedores
        public DataTable GetComisionVendedor(DateTime? fechaDesde, DateTime? fechaHasta, int? vendedorID)
        {
            SqlParameter[] sp =
            {
                new SqlParameter("@Desde", (object)fechaDesde ?? DBNull.Value),
                new SqlParameter("@Hasta", (object)fechaHasta ?? DBNull.Value),
                new SqlParameter("@VendedorID", (object)vendedorID ?? DBNull.Value)
            };

            return acc.LeerQuery(GET_COMISION_VENDEDOR, sp);
        }

        public DataTable GetComisionReVendedor(DateTime? fechaDesde, DateTime? fechaHasta, int? vendedorID)
        {
            SqlParameter[] sp =
            {
               new SqlParameter("@Desde", (object)fechaDesde ?? DBNull.Value),
                new SqlParameter("@Hasta", (object)fechaHasta ?? DBNull.Value),
                new SqlParameter("@VendedorID", (object)vendedorID ?? DBNull.Value)
            };

            return acc.LeerQuery(GET_COMISION_REVENDEDOR, sp);
        }

        public DataTable GetTotalDeudaRevendedor( DateTime? fechaHasta, int? vendedorID)
        {
            SqlParameter[] sp =
            {
                new SqlParameter("@FechaHasta",(object)fechaHasta ?? DBNull.Value),
                new SqlParameter("@VendedorID",(object)vendedorID ?? DBNull.Value)
            };

            return acc.LeerQuery(GET_TOTAL_DEUDA_REVENDEDOR, sp);
        }
        #endregion

        #region Reporte Cajas
        public DataTable ReporteMovimientosCaja(DateTime? fechaDesde, DateTime? fechaHasta, int? usuarioID)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@FechaDesde",(object)fechaDesde ?? DBNull.Value),
                new SqlParameter("@FechaHasta",(object)fechaHasta ?? DBNull.Value),
                new SqlParameter("@UsuarioID",(object)usuarioID ?? DBNull.Value),
            };

            return acc.Leer("Reporte_MovimientosCaja", sp);
        }

        public DataTable GetPendientes()
        {
            return acc.LeerQuery(GET_FAC_PENDIENTES);
        }


        public DataTable ReporteArqueoCaja(int? cajaID)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Caja_ID",(object)cajaID ?? DBNull.Value)
            };

            return acc.Leer("Reporte_ArqueoCaja", sp);
        }

        public DataTable ReporteCajasPorUsuario(DateTime? fechaDesde, DateTime? fechaHasta)
        {
            SqlParameter[] sp = new SqlParameter[]
          {
                new SqlParameter("@FechaDesde",(object)fechaDesde ?? DBNull.Value),
                new SqlParameter("@FechaHasta",(object)fechaHasta ?? DBNull.Value)
          };

            return acc.Leer("Reporte_CajaPorUsuario", sp);
        }

        #endregion 

        #region Reportes Stock

        public DataTable ReporteStockActual()
        {
            return acc.Leer("Reporte_StockActual");
        }

        public DataTable ReporteMovimientoStock(DateTime? fechaDesde, DateTime? fechaHasta)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@FechaDesde",(object)fechaDesde ?? DBNull.Value),
                new SqlParameter("@FechaHasta",(object)fechaHasta ?? DBNull.Value)
            };

            return acc.Leer("Reporte_MovimientosStock", sp);
        }

        public DataTable GetReporteStockBajo(int minimo = 5, int? depositoId = null)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Minimo", minimo),
                new SqlParameter("@Deposito_ID", (object)depositoId ?? DBNull.Value)
            };

            return acc.Leer("Reporte_StockBajo", sp);
        }

        public DataTable GetReporteProdMasVendido(DateTime? fechaDesde, DateTime? fechaHasta)
        {
            SqlParameter[] sp = new SqlParameter[]
          {
                new SqlParameter("@FechaDesde",(object)fechaDesde ?? DBNull.Value),
                new SqlParameter("@FechaHasta",(object)fechaHasta ?? DBNull.Value)
          };

            return acc.Leer("Reporte_ProductosMasVendidos", sp);
        }
        #endregion

        #region Reportes Financieros
        public DataTable ReporteEstadoResultado(DateTime? fechaDesde, DateTime? fechaHasta)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@FechaDesde",(object)fechaDesde ?? DBNull.Value),
                new SqlParameter("@FechaHasta",(object)fechaHasta ?? DBNull.Value)
            };

            return acc.Leer("Reporte_EstadoResultados", sp);
        }

        public DataTable ReporteMargenPorProducto(DateTime? fechaDesde, DateTime? fechaHasta)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@FechaDesde",(object)fechaDesde ?? DBNull.Value),
                new SqlParameter("@FechaHasta",(object)fechaHasta ?? DBNull.Value)
            };

            return acc.Leer("Reporte_MargenPorProducto", sp);
        }

        public DataTable ReporteResumenDiario(DateTime? fecha)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Fecha",(object)fecha ?? DBNull.Value),
          
            };

            return acc.Leer("Reporte_ResumenDiario", sp);
        }

        public DataTable ReporteBalanceClienteProveedor()
        {
            return acc.Leer("Reporte_BalanceClientesProveedores");
        }

        #endregion

        #region Reportes Afip

        public DataTable ReporteLibroIVAVentas(DateTime? fechaDesde, DateTime? fechaHasta)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@FechaDesde",(object)fechaDesde ?? DBNull.Value),
                new SqlParameter("@FechaHasta",(object)fechaHasta ?? DBNull.Value)
            };

            return acc.Leer("Reporte_LibroIVAVentas", sp);
        }

        public DataTable ReporteLibroIVACompras(DateTime? fechaDesde, DateTime? fechaHasta)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@FechaDesde",(object)fechaDesde ?? DBNull.Value),
                new SqlParameter("@FechaHasta",(object)fechaHasta ?? DBNull.Value)
            };

            return acc.Leer("Reporte_LibroIVACompras", sp);
        }

        public DataTable ReporteResumenMensualAFIP(DateTime? anio, DateTime? mes)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Anio ",(object)anio ?? DBNull.Value),
                new SqlParameter("@Mes",(object)mes ?? DBNull.Value)
            };

            return acc.Leer("Reporte_ResumenMensualAFIP", sp);
        }
        #endregion

        #region Reportes de Ganancias

        /// <summary>
        /// Obtiene el reporte detallado de ganancias por producto vendido
        /// </summary>
        public DataTable ReporteGanancias(DateTime? fechaDesde, DateTime? fechaHasta, int? productoId, int? clienteId)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@FechaDesde", (object)fechaDesde ?? DBNull.Value),
                new SqlParameter("@FechaHasta", (object)fechaHasta ?? DBNull.Value),
                new SqlParameter("@Producto_ID", (object)productoId ?? DBNull.Value),
                new SqlParameter("@Cliente_ID", (object)clienteId ?? DBNull.Value)
            };

            return acc.LeerQuery(GET_REPORTE_GANANCIAS, sp);
        }

        /// <summary>
        /// Obtiene el resumen de ganancias totales
        /// </summary>
        public DataTable ReporteResumenGanancias(DateTime? fechaDesde, DateTime? fechaHasta, int? productoId, int? clienteId)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@FechaDesde", (object)fechaDesde ?? DBNull.Value),
                new SqlParameter("@FechaHasta", (object)fechaHasta ?? DBNull.Value),
                new SqlParameter("@Producto_ID", (object)productoId ?? DBNull.Value),
                new SqlParameter("@Cliente_ID", (object)clienteId ?? DBNull.Value)
            };

            return acc.LeerQuery(GET_RESUMEN_GANANCIAS, sp);
        }

        #endregion

        #region Reportes de Inventario

        /// <summary>
        /// Obtiene el valor del inventario actual con costo y precio de venta
        /// </summary>
        public DataTable ReporteValorInventario(int? depositoId, int? productoId, int? rubroId)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Deposito_ID", (object)depositoId ?? DBNull.Value),
                new SqlParameter("@Producto_ID", (object)productoId ?? DBNull.Value),
                new SqlParameter("@Rubro_ID", (object)rubroId ?? DBNull.Value)
            };

            return acc.LeerQuery(GET_VALOR_INVENTARIO, sp);
        }

        /// <summary>
        /// Obtiene el resumen del valor total del inventario
        /// </summary>
        public DataTable ReporteResumenInventario(int? depositoId, int? productoId, int? rubroId)
        {
            SqlParameter[] sp = new SqlParameter[]
            {
                new SqlParameter("@Deposito_ID", (object)depositoId ?? DBNull.Value),
                new SqlParameter("@Producto_ID", (object)productoId ?? DBNull.Value),
                new SqlParameter("@Rubro_ID", (object)rubroId ?? DBNull.Value)
            };

            return acc.LeerQuery(GET_RESUMEN_INVENTARIO, sp);
        }

        #endregion

    }
}
