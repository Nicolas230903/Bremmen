using DAL.Reportes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Reportes
{
    public class BLL_Reportes
    {
        MP_Reportes dal = new MP_Reportes();

        public DataTable GetReporteVentas(DateTime? desde, DateTime? hasta, int? clienteId, int? productoId, string estado)
        {
            return dal.ReporteVentasGeneral(desde, hasta, clienteId, productoId, estado);
        }

        public DataTable GetReporteComisionRecibo(DateTime? desde, DateTime? hasta,decimal? Porcentaje)
        {
            return dal.ReporteComisionVendedorRecibo(desde, hasta, Porcentaje);
        }

        public DataTable GetFacPend()
        {
            return dal.GetFacPend();
        }

        public DataTable GetReporteCompras(DateTime? desde, DateTime? hasta, int? clienteId, int? productoId, string estado)
        {
            return dal.ReporteComprasGeneral(desde, hasta, clienteId, productoId, estado);
        }
        public DataTable GetReportesGastos(DateTime? desde, DateTime? hasta, int? clienteId, int? productoId, string estado)
        {
            return dal.ReporteGastos(desde, hasta, clienteId, productoId, estado);
        }

        public DataTable GetComisionVendedor(DateTime? desde, DateTime? hasta, int? vendedorID)
        {
            return dal.GetComisionVendedor(desde, hasta, vendedorID);
        }

        public DataTable GetComisionReVendedor(DateTime? desde, DateTime? hasta, int? vendedorID)
        {
            return dal.GetComisionReVendedor(desde, hasta, vendedorID);
        }

        public DataTable GetTotalDeudaRevendedor(DateTime? Hasta,int? vendedorID)
        {
            return dal.GetTotalDeudaRevendedor(Hasta,vendedorID);
        }

        public DataTable GetMoradores(DateTime? fechaHasta, int? ClienteID)
        {
            return dal.GetMoradores(fechaHasta, ClienteID);
        }

        public DataTable TotalMoradores(DateTime? fechaHasta, int? ClienteID)
        {
            return dal.GetTotalMoradores(fechaHasta,ClienteID);
        }

        public DataTable GetProdVentasDepo(DateTime? Fecha, int? DepostoID)
        {
            return dal.GetProdVentasDepo(Fecha,DepostoID);
        }
        #region Reporte Cajas
        public DataTable ReporteMovimientosCaja(DateTime? fechaDesde, DateTime? fechaHasta, int? usuarioID)
        {
           return dal.ReporteMovimientosCaja(fechaDesde,fechaHasta,usuarioID);
        }
        public DataTable ReporteArqueoCaja(int? cajaID)
        {
           return dal.ReporteArqueoCaja(cajaID);
        }
        public DataTable ReporteCajasPorUsuario(DateTime? fechaDesde, DateTime? fechaHasta)
        {
            return dal.ReporteCajasPorUsuario(fechaDesde, fechaHasta);
        }

        #endregion

        #region Reportes Stock
        public DataTable ReporteStockActual()
        {
            return dal.ReporteStockActual();
        }

        public DataTable GetStockMinimo()
        {
            return dal.GetStockMinimo();
        }

        public DataTable ReporteMovimientoStock(DateTime? fechaDesde, DateTime? fechaHasta)
        {
            return dal.ReporteMovimientoStock(fechaDesde, fechaHasta);
        }

        public DataTable GetReporteStockBajo(int minimo = 5, int? depositoId = null)
        {
            return dal.GetReporteStockBajo(minimo, depositoId);
        }

        public DataTable GetReporteProdMasVendido(DateTime? fechaDesde, DateTime? fechaHasta)
        {
            return dal.GetReporteProdMasVendido(fechaDesde,fechaHasta);
        }

        #endregion

        #region Reportes Financieros

        public DataTable ReporteEstadoResultado(DateTime? fechaDesde, DateTime? fechaHasta)
        {
            return dal.ReporteEstadoResultado(fechaDesde, fechaHasta);
        }

        public DataTable ReporteMargenPorProducto(DateTime? fechaDesde, DateTime? fechaHasta)
        {
            return dal.ReporteMargenPorProducto(fechaDesde,fechaHasta);
        }

        public DataTable ReporteResumenDiario(DateTime? fecha)
        {
            return dal.ReporteResumenDiario(fecha);
        }

        public DataTable ReporteBalanceClienteProveedor()
        {
            return dal.ReporteBalanceClienteProveedor();
        }
        #endregion

        #region Reportes Afip
        public DataTable ReporteLibroIVAVentas(DateTime? fechaDesde, DateTime? fechaHasta)
        {
            return dal.ReporteLibroIVAVentas(fechaDesde, fechaHasta);
        }

        public DataTable ReporteLibroIVACompras(DateTime? fechaDesde, DateTime? fechaHasta)
        {
            return dal.ReporteLibroIVACompras(fechaDesde, fechaHasta);
        }

        public DataTable ReporteResumenMensualAFIP(DateTime? anio, DateTime? mes)
        {
            return dal.ReporteResumenMensualAFIP(anio,mes);
        }

        #endregion

        #region Reportes de Ganancias

        /// <summary>
        /// Obtiene el reporte detallado de ganancias por producto vendido
        /// </summary>
        public DataTable ReporteGanancias(DateTime? fechaDesde, DateTime? fechaHasta, int? productoId = null, int? clienteId = null)
        {
            return dal.ReporteGanancias(fechaDesde, fechaHasta, productoId, clienteId);
        }

        /// <summary>
        /// Obtiene el resumen de ganancias totales
        /// </summary>
        public DataTable ReporteResumenGanancias(DateTime? fechaDesde, DateTime? fechaHasta, int? productoId = null, int? clienteId = null)
        {
            return dal.ReporteResumenGanancias(fechaDesde, fechaHasta, productoId, clienteId);
        }

        #endregion

        #region Reportes de Inventario

        /// <summary>
        /// Obtiene el valor del inventario actual con costo y precio de venta
        /// </summary>
        public DataTable ReporteValorInventario(int? depositoId = null, int? productoId = null, int? rubroId = null)
        {
            return dal.ReporteValorInventario(depositoId, productoId, rubroId);
        }

        /// <summary>
        /// Obtiene el resumen del valor total del inventario
        /// </summary>
        public DataTable ReporteResumenInventario(int? depositoId = null, int? productoId = null, int? rubroId = null)
        {
            return dal.ReporteResumenInventario(depositoId, productoId, rubroId);
        }

        #endregion
    }
}