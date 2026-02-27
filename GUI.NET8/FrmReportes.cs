using BLL.Compras;
using BLL.Contabilidad;
using BLL.Negocio;
using BLL.NET8.Negocio;
using BLL.Reportes;
using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VACC
{
    public partial class FrmReportes : Form
    {
        BLL_Reportes bllreporte = new BLL_Reportes();
        BLL_Productos bllproductos = new BLL_Productos();
        BLL_Clientes bllclientes = new BLL_Clientes();
        BLL_Proveedores bllproveedores = new BLL_Proveedores();
        BLL_Usuarios bllUsuarios = new BLL_Usuarios();
        BLL_Caja bllcaja = new BLL_Caja();
        BLL_Vendedor bllvendedor = new BLL_Vendedor();
        BLL_Depositos blldeposito = new BLL_Depositos();


        private bool filtrandoCombo = false;
        //LISTAS
        private bool cargando = false;

        private Dictionary<ComboBox, (DataTable original, string columna)> combosLive
        = new Dictionary<ComboBox, (DataTable, string)>();


        private string _tipo;
        private Dictionary<string, Action> _accionesReporte;


        public FrmReportes(string tipo)
        {
            InitializeComponent();

            _tipo = tipo;

            InicializarAcciones();
            ConfigurarSegunTipo();
        }

        #region Inicialización Combos

        void GetProductos()
        {
            var dtp = GetProductosData();
            AsignarCombo(cmbProductos, dtp, "Nombre", "Producto_ID");
        }

        void GetProveedores()
        {
            var dtpr = GetProveedoresData();
            AsignarCombo(cmbPersonas, dtpr, "Nombre", "Proveedor_ID");
        }

        void GetClientes()
        {
            var dtc = GetClientesData();
            AsignarCombo(cmbPersonas, dtc, "Nombre", "Cliente_ID");
        }

        void GetVendedores()
        {
            lblCliente.Text = "Vendedor";
            var dtv = GetVendedoresData();
            AsignarCombo(cmbPersonas, dtv, "Nombre", "Vendedor_ID");
        }

        void GetRevendendedores()
        {
            lblCliente.Text = "Revendedor";
            var dtv = GetRevendedoresData();
            AsignarCombo(cmbPersonas, dtv, "Nombre", "Vendedor_ID");
        }

        void GetCajas()
        {
            var dtca = GetCajasData();
            AsignarCombo(cmbPersonas, dtca, "Descripcion", "Caja_ID");
        }

        void GetUsuarios()
        {
            var dtu = GetUsuariosData();
            AsignarCombo(cmbPersonas, dtu, "Nombre", "UserID");
        }

        void GetDepositos()
        {
            var dtu = GetDepositosData();
            AsignarCombo(cmbDeposito, dtu, "Nombre", "Deposito_ID");
        }

        void AsignarCombo(ComboBox combo, DataTable dt, string displayMember, string valueMember)
        {
            combo.DataSource = dt;
            combo.DisplayMember = displayMember;
            combo.ValueMember = valueMember;
        }

        /// <summary>Devuelve solo datos (para carga async). No toca la UI.</summary>
        DataTable GetProductosData()
        {
            DataTable dtp = bllproductos.GetAllProductos();
            DataRow rowP = dtp.NewRow();
            rowP["Producto_ID"] = 0;
            rowP["Nombre"] = "Todos";
            dtp.Rows.InsertAt(rowP, 0);
            return dtp;
        }

        DataTable GetDepositosData()
        {
            DataTable dtu = blldeposito.GetDepositos();
            DataRow rowD = dtu.NewRow();
            rowD["Deposito_ID"] = 0;
            rowD["Nombre"] = "Todos";
            dtu.Rows.InsertAt(rowD, 0);
            return dtu;
        }

        DataTable GetClientesData()
        {
            DataTable dtc = bllclientes.GetAllClientes();
            DataRow rowC = dtc.NewRow();
            rowC["Cliente_ID"] = 0;
            rowC["Nombre"] = "Todos";
            dtc.Rows.InsertAt(rowC, 0);
            return dtc;
        }

        DataTable GetProveedoresData()
        {
            DataTable dtpr = bllproveedores.GetProveedores();
            DataRow rowPr = dtpr.NewRow();
            rowPr["Proveedor_ID"] = 0;
            rowPr["Nombre"] = "Todos";
            dtpr.Rows.InsertAt(rowPr, 0);
            return dtpr;
        }

        DataTable GetCajasData()
        {
            DataTable dtca = bllcaja.GET_Cajas();
            DataRow rowCa = dtca.NewRow();
            rowCa["Caja_ID"] = 0;
            rowCa["Descripcion"] = "Todas";
            dtca.Rows.InsertAt(rowCa, 0);
            return dtca;
        }

        DataTable GetUsuariosData()
        {
            DataTable dtu = bllUsuarios.GetUsuarios();
            DataRow rowU = dtu.NewRow();
            rowU["UserID"] = 0;
            rowU["Nombre"] = "Todos";
            dtu.Rows.InsertAt(rowU, 0);
            return dtu;
        }

        DataTable GetVendedoresData()
        {
            DataTable dtv = bllvendedor.GetVendedores();
            DataRow rowV = dtv.NewRow();
            rowV["Vendedor_ID"] = 0;
            rowV["Nombre"] = "Todos";
            dtv.Rows.InsertAt(rowV, 0);
            return dtv;
        }

        DataTable GetRevendedoresData()
        {
            DataTable dtv = bllvendedor.GetReVendedores();
            DataRow rowV = dtv.NewRow();
            rowV["Vendedor_ID"] = 0;
            rowV["Nombre"] = "Todos";
            dtv.Rows.InsertAt(rowV, 0);
            return dtv;
        }
        #endregion


        #region Configuración inicial
        private void ConfigurarSegunTipo()
        {
            switch (_tipo)
            {
                case "Vendedores":
                    lblProducto.Visible = false;
                    lblEstado.Visible = false;
                    cmbProductos.Visible = false;
                    cmbEstado.Visible = false;
                    cmbDeposito.Visible = false;


                    break;
                case "Revendedores":
                    lblProducto.Visible = false;
                    lblEstado.Visible = false;
                    cmbProductos.Visible = false;
                    cmbEstado.Visible = false;
                    cmbDeposito.Visible = false;



                    break;
                case "Moradores":
                    lblProducto.Visible = false;
                    lblEstado.Visible = false;
                    cmbProductos.Visible = false;
                    cmbEstado.Visible = false;

                    lblDesde.Visible = false;
                    dtpDesde.Visible = false;


                    break;
                case "DeudaRevendedor":
                    lblProducto.Visible = false;
                    lblEstado.Visible = false;
                    cmbProductos.Visible = false;
                    cmbEstado.Visible = false;
                    cmbDeposito.Visible = false;

                    lblDesde.Visible = false;
                    dtpDesde.Visible = false;



                    break;
                case "TotalMoradores":
                    lblProducto.Visible = false;
                    lblEstado.Visible = false;
                    cmbProductos.Visible = false;
                    cmbEstado.Visible = false;

                    lblDesde.Visible = false;
                    dtpDesde.Visible = false;



                    break;
                case "ProductosDeposito":
                    lblProducto.Visible = false;
                    lblEstado.Visible = false;
                    cmbProductos.Visible = false;
                    cmbEstado.Visible = false;

                    lblCliente.Visible = false;
                    cmbPersonas.Visible = false;

                    lblDeposito.Visible = true;
                    cmbDeposito.Visible = true;

                    lblDesde.Visible = false;
                    dtpDesde.Visible = false;


                    break;
                case "ComisionRecibos":
                    lblProducto.Visible = false;
                    lblEstado.Visible = false;
                    cmbProductos.Visible = false;
                    cmbEstado.Visible = false;
                    cmbDeposito.Visible = false;

                    txtStockMinimo.Visible = true;
                    lblStockMin.Visible = true;
                    lblStockMin.Text = "% Comision a calcular";
                    lblTotal.Visible = true;
                    lblTotal.Text = "Total Comision";

                    txtImportePago.Visible = true;

                    break;
                case "IvaVentas":
                    OcultarControlesBasicos();



                    break;
                case "IvaCompras":
                    OcultarControlesBasicos();



                    break;
                case "Mensual":
                    OcultarControlesBasicos();



                    break;
                case "EstadoRes":
                    OcultarControlesBasicos();



                    break;
                case "BrutoProd":
                    OcultarControlesBasicos();


                    break;
                case "Resumen":
                    OcultarControlesBasicos();
                    dtpDesde.Visible = false;
                    lblDesde.Visible = false;


                    break;
                case "Balance":
                    OcultarControlesFiltros();

                    break;
                case "MovCaja":
                    lblCliente.Text = "Usuarios";
                    OcultarControlesBasicos();



                    break;
                case "Caja":
                    lblCliente.Text = "Cajas";
                    OcultarControlesBasicos();
                    cmbPersonas.Visible = true;
                    lblCliente.Visible = true;


                    break;
                case "Compras":
                    lblCliente.Text = "Proveedores";

                    lblTotal.Visible = true;
                    txtImportePago.Visible = true;
                    lblTotal.Text = "TOTAL COMPRAS";



                    break;
                case "Gastos":
                    lblCliente.Text = "Proveedores";

                    lblProducto.Visible = false;
                    cmbProductos.Visible = false;
                    lblEstado.Visible = false;
                    cmbEstado.Visible = false;

                    lblTotal.Visible = true;
                    txtImportePago.Visible = true;
                    lblTotal.Text = "TOTAL GASTOS";

                    break;
                case "Ventas":
                    lblCliente.Text = "Clientes";
                    lblTotal.Visible = true;
                    txtImportePago.Visible = true;
                    lblTotal.Text = "TOTAL VENTAS";



                    break;
                case "Cajas":
                    lblCliente.Text = "Cajas";



                    break;
                case "StockActual":
                    OcultarControlesFiltros();



                    break;
                case "StockMin":
                    MostrarStockMinimo();


                    break;
                case "MovStock":
                case "StockMasVendido":
                    OcultarControlesBasicos();


                    break;
                case "Ganancias":
                    lblCliente.Text = "Clientes";
                    lblTotal.Visible = true;
                    txtImportePago.Visible = true;
                    lblTotal.Text = "GANANCIA TOTAL";
                    lblEstado.Visible = false;
                    cmbEstado.Visible = false;
                    break;
                case "ValorInventario":
                    lblCliente.Visible = false;
                    cmbPersonas.Visible = false;
                    lblEstado.Visible = false;
                    cmbEstado.Visible = false;
                    lblDeposito.Visible = true;
                    cmbDeposito.Visible = true;
                    lblDesde.Visible = false;
                    dtpDesde.Visible = false;
                    lblHasta.Visible = false;
                    dtpHasta.Visible = false;
                    lblProducto.Visible = true;
                    cmbProductos.Visible = true;
                    lblTotal.Visible = true;
                    txtImportePago.Visible = true;
                    lblTotal.Text = "Valor inventario (costo | venta)";
                    break;
            }
        }

        private void InicializarAcciones()
        {
            _accionesReporte = new Dictionary<string, Action>
            {
                { "Ventas", GetReportesVentas },
                { "Compras", GetReportesCompras },
                { "StockActual", GetStockActual },
                { "StockMin", GetStockMinimo },
                { "MovStock", GetMovStock },
                { "StockMasVendido", GetProdMasVendido },
                { "MovCaja", GetMovCaja },
                { "Caja", GetArqueoCaja},
                { "EstadoRes",GetEstadosResultado },
                { "BrutoProd", GetMargenPorProducto },
                { "Resumen", GetResumenDiario},
                { "Balance", GetBalanceClieProv },
                { "IvaCompras", GetIvaCompras },
                { "IvaVentas", GetIvaVentas },
                { "Mensual", GetMensual },
                { "Vendedores", GetReporteComisionVendedor },
                { "Revendedores", GetReporteComisionReVendedor },
                { "DeudaRevendedor", GetReporteTotalDeudaRevendedor},
                { "Moradores", GetReporteMoradores },
                { "TotalMoradores", GetReporteTotalMoradores},
                { "ProductosDeposito", GetReporteProdDeposito },
                { "ComisionRecibos", GetReporteComisionRecibo },
                { "Gastos", GetReportesGastos },
                { "Ganancias", GetReporteGanancias },
                { "ValorInventario", GetReporteValorInventario }
            };
        }


        private void OcultarControlesFiltros()
        {
            cmbPersonas.Visible = false;
            cmbProductos.Visible = false;
            cmbEstado.Visible = false;
            dtpDesde.Visible = false;
            dtpHasta.Visible = false;
            lblCliente.Visible = false;
            lblDesde.Visible = false;
            lblEstado.Visible = false;
            lblHasta.Visible = false;
            lblProducto.Visible = false;
        }

        private void MostrarStockMinimo()
        {
            txtStockMinimo.Visible = true;
            lblStockMin.Visible = true;
            lblDeposito.Visible = true;
            cmbDeposito.Visible = true;
            OcultarControlesFiltros();
        }

        private void OcultarControlesBasicos()
        {
            cmbPersonas.Visible = false;
            cmbProductos.Visible = false;
            cmbEstado.Visible = false;
            lblCliente.Visible = false;
            lblProducto.Visible = false;
            lblEstado.Visible = false;
        }
        #endregion

        #region Helpers
        private (DateTime? desde, DateTime? hasta) GetRangoFechas()
        {
            switch (cmbFechas.SelectedItem?.ToString())
            {
                case "Hoy":
                    return (DateTime.Today, DateTime.Today);
                case "Este mes":
                    return (new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1), DateTime.Today);
                case "Mes pasado":
                    var mesPasado = DateTime.Today.AddMonths(-1);
                    return (
                        new DateTime(mesPasado.Year, mesPasado.Month, 1),
                        new DateTime(mesPasado.Year, mesPasado.Month, DateTime.DaysInMonth(mesPasado.Year, mesPasado.Month))
                    );
                case "Personalizado":
                    return (dtpDesde.Value.Date, dtpHasta.Value.Date);
                case "Todos":
                default:
                    return (null, null);
            }
        }

        private (int? personaId, int? productoId, string estado) GetFiltros()
        {
            int? personaId = (cmbPersonas.SelectedIndex > 0) ? (int?)cmbPersonas.SelectedValue : null;
            int? productoId = (cmbProductos.SelectedIndex > 0) ? (int?)cmbProductos.SelectedValue : null;
            string estado = (cmbEstado.SelectedIndex > 0) ? cmbEstado.SelectedItem.ToString() : null;
            return (personaId, productoId, estado);
        }
        #endregion

        #region Reportes
        void GetIvaCompras()
        {
            var (desde, hasta) = GetRangoFechas();

            dgvReporte.DataSource = bllreporte.ReporteLibroIVACompras(desde, hasta);

            bindingSource.DataSource = bllreporte.ReporteLibroIVACompras(desde, hasta);
        }

        void GetIvaVentas()
        {
            var (desde, hasta) = GetRangoFechas();

            dgvReporte.DataSource = bllreporte.ReporteLibroIVAVentas(desde, hasta);

            bindingSource.DataSource = bllreporte.ReporteLibroIVAVentas(desde, hasta);
        }

        void GetMensual()
        {
            var (desde, hata) = GetRangoFechas();

            dgvReporte.DataSource = bllreporte.ReporteResumenMensualAFIP(desde, hata);

            bindingSource.DataSource = bllreporte.ReporteResumenMensualAFIP(desde, hata);
        }

        void GetEstadosResultado()
        {
            var (desde, hasta) = GetRangoFechas();

            dgvReporte.DataSource = bllreporte.ReporteEstadoResultado(desde, hasta);

            bindingSource.DataSource = bllreporte.ReporteEstadoResultado(desde, hasta);
        }

        void GetMargenPorProducto()
        {
            var (desde, hasta) = GetRangoFechas();

            dgvReporte.DataSource = bllreporte.ReporteMargenPorProducto(desde, hasta);
            bindingSource.DataSource = bllreporte.ReporteMargenPorProducto(desde, hasta);
        }

        void GetResumenDiario()
        {
            DateTime? hasta;

            hasta = dtpHasta.Value.Date;

            dgvReporte.DataSource = bllreporte.ReporteResumenDiario(hasta);
            bindingSource.DataSource = bllreporte.ReporteResumenDiario(hasta);
        }

        void GetBalanceClieProv()
        {
            dgvReporte.DataSource = bllreporte.ReporteBalanceClienteProveedor();
            bindingSource.DataSource = bllreporte.ReporteBalanceClienteProveedor();
        }

        void GetArqueoCaja()
        {
            int? CajaID = (cmbPersonas.SelectedIndex > 0) ? (int?)cmbPersonas.SelectedValue : null;

            dgvReporte.DataSource = bllreporte.ReporteArqueoCaja(CajaID);
            bindingSource.DataSource = bllreporte.ReporteArqueoCaja(CajaID);
        }

        void GetMovCaja()
        {
            var (desde, hasta) = GetRangoFechas();
            int? UserID = (cmbPersonas.SelectedIndex > 0) ? (int?)cmbPersonas.SelectedValue : null;

            dgvReporte.DataSource = bllreporte.ReporteMovimientosCaja(desde, hasta, UserID);
            bindingSource.DataSource = bllreporte.ReporteMovimientosCaja(desde, hasta, UserID);

        }

        void GetReportesVentas()
        {
            var (desde, hasta) = GetRangoFechas();
            var (clienteId, productoId, estado) = GetFiltros();

            dgvReporte.DataSource = bllreporte.GetReporteVentas(desde, hasta, clienteId, productoId, estado);
            bindingSource.DataSource = bllreporte.GetReporteVentas(desde, hasta, clienteId, productoId, estado);

            decimal totalVentas = 0;

            foreach (DataGridViewRow row in dgvReporte.Rows)
            {
                if (row.IsNewRow) continue;

                if (row.Cells["Total"].Value != null &&
                    decimal.TryParse(row.Cells["Total"].Value.ToString(), out decimal valor))
                {
                    totalVentas += valor;
                }
            }

            txtImportePago.Text = totalVentas.ToString("N2");
        }

        void GetReporteComisionVendedor()
        {
            var (desde, hasta) = GetRangoFechas();
            int? VendedorID = (cmbPersonas.SelectedIndex > 0) ? (int?)cmbPersonas.SelectedValue : null;

            dgvReporte.DataSource = bllreporte.GetComisionVendedor(desde, hasta, VendedorID);
            bindingSource.DataSource = bllreporte.GetComisionVendedor(desde, hasta, VendedorID);

            decimal totalComision = 0;

            foreach (DataGridViewRow row in dgvReporte.Rows)
            {
                if (row.IsNewRow) continue;

                if (row.Cells["Comision"].Value != null &&
                    decimal.TryParse(row.Cells["Comision"].Value.ToString(), out decimal valor))
                {
                    totalComision += valor;
                }
            }

            txtImportePago.Text = totalComision.ToString("N2");
        }

        void GetReporteComisionReVendedor()
        {
            var (desde, hasta) = GetRangoFechas();
            int? VendedorID = (cmbPersonas.SelectedIndex > 0) ? (int?)cmbPersonas.SelectedValue : null;

            dgvReporte.DataSource = bllreporte.GetComisionReVendedor(desde, hasta, VendedorID);
            bindingSource.DataSource = bllreporte.GetComisionReVendedor(desde, hasta, VendedorID);

            decimal totalComision = 0;

            foreach (DataGridViewRow row in dgvReporte.Rows)
            {
                if (row.IsNewRow) continue;

                if (row.Cells["Saldo"].Value != null &&
                    decimal.TryParse(row.Cells["Saldo"].Value.ToString(), out decimal valor))
                {
                    totalComision += valor;
                }
            }

            txtImportePago.Text = totalComision.ToString("N2");
        }

        void GetReporteTotalDeudaRevendedor()
        {
            var hasta = dtpHasta.Value;

            int? VendedorID = (cmbPersonas.SelectedIndex > 0) ? (int?)cmbPersonas.SelectedValue : null;

            dgvReporte.DataSource = bllreporte.GetTotalDeudaRevendedor(hasta, VendedorID);
            bindingSource.DataSource = bllreporte.GetTotalDeudaRevendedor(hasta, VendedorID);

            decimal totalVentas = 0;

            foreach (DataGridViewRow row in dgvReporte.Rows)
            {
                if (row.IsNewRow) continue;

                if (row.Cells["SaldoALaFecha"].Value != null &&
                    decimal.TryParse(row.Cells["SaldoALaFecha"].Value.ToString(), out decimal valor))
                {
                    totalVentas += valor;
                }
            }

            txtImportePago.Text = totalVentas.ToString("N2");
        }

        void GetReporteMoradores()
        {
            var hasta = dtpHasta.Value;

            int? clienteID = (cmbPersonas.SelectedIndex > 0) ? (int?)cmbPersonas.SelectedValue : null;

            dgvReporte.DataSource = bllreporte.GetMoradores(hasta, clienteID);
            bindingSource.DataSource = bllreporte.GetMoradores(hasta, clienteID);


            decimal totalVentas = 0;

            foreach (DataGridViewRow row in dgvReporte.Rows)
            {
                if (row.IsNewRow) continue;

                if (row.Cells["Saldo"].Value != null &&
                    decimal.TryParse(row.Cells["Saldo"].Value.ToString(), out decimal valor))
                {
                    totalVentas += valor;
                }
            }

            txtImportePago.Text = totalVentas.ToString("N2");
        }

        void GetReporteTotalMoradores()
        {

            var hasta = dtpHasta.Value;

            int? clienteID = (cmbPersonas.SelectedIndex > 0) ? (int?)cmbPersonas.SelectedValue : null;

            dgvReporte.DataSource = bllreporte.TotalMoradores(hasta, clienteID);
            bindingSource.DataSource = bllreporte.TotalMoradores(hasta, clienteID);
        }

        void GetReporteProdDeposito()
        {
            var desde = dtpHasta.Value;

            var deposito = (cmbDeposito.SelectedIndex > 0) ? (int?)cmbDeposito.SelectedValue : null;

            dgvReporte.DataSource = bllreporte.GetProdVentasDepo(desde, deposito);
            bindingSource.DataSource = bllreporte.GetProdVentasDepo(desde, deposito);
        }

        void GetReporteComisionRecibo()
        {
            var (desde, hasta) = GetRangoFechas();

            decimal porcentaje = decimal.TryParse(txtStockMinimo.Text, out porcentaje) ? porcentaje : 5;

            if (porcentaje < 0 || porcentaje > 100)
            {
                MessageBox.Show("El porcentaje debe estar entre 0 y 100",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var vendedorID = (cmbPersonas.SelectedIndex > 0) ? (int?)cmbPersonas.SelectedValue : null;

            dgvReporte.DataSource = bllreporte.GetReporteComisionRecibo(desde, hasta, porcentaje);
            bindingSource.DataSource = bllreporte.GetReporteComisionRecibo(desde, hasta, porcentaje);

            decimal totalComision = 0;

            foreach (DataGridViewRow row in dgvReporte.Rows)
            {
                if (row.IsNewRow) continue;

                if (row.Cells["TotalMiComision"].Value != null &&
                    decimal.TryParse(row.Cells["TotalMiComision"].Value.ToString(), out decimal valor))
                {
                    totalComision += valor;
                }
            }

            txtImportePago.Text = totalComision.ToString("N2");
        }
        void GetReportesCompras()
        {
            var (desde, hasta) = GetRangoFechas();
            var (proveedorId, productoId, estado) = GetFiltros();

            dgvReporte.DataSource = bllreporte.GetReporteCompras(desde, hasta, proveedorId, productoId, estado);
            bindingSource.DataSource = bllreporte.GetReporteCompras(desde, hasta, proveedorId, productoId, estado);


            decimal totalVentas = 0;

            foreach (DataGridViewRow row in dgvReporte.Rows)
            {
                if (row.IsNewRow) continue;

                if (row.Cells["Total"].Value != null &&
                    decimal.TryParse(row.Cells["Total"].Value.ToString(), out decimal valor))
                {
                    totalVentas += valor;
                }
            }


            txtImportePago.Text = totalVentas.ToString("N2");
        }
        void GetStockActual()
        {
            dgvReporte.DataSource = bllreporte.ReporteStockActual();
            bindingSource.DataSource = bllreporte.ReporteStockActual();

        }

        void GetReportesGastos()
        {
            var (desde, hasta) = GetRangoFechas();
            var (proveedorId, productoId, estado) = GetFiltros();

            bindingSource.DataSource = bllreporte.GetReportesGastos(desde, hasta, proveedorId, productoId, estado);

            dgvReporte.DataSource = bindingSource;


            decimal totalVentas = 0;

            foreach (DataGridViewRow row in dgvReporte.Rows)
            {
                if (row.IsNewRow) continue;

                if (row.Cells["Total"].Value != null &&
                    decimal.TryParse(row.Cells["Total"].Value.ToString(), out decimal valor))
                {
                    totalVentas += valor;
                }
            }


            txtImportePago.Text = totalVentas.ToString("N2");
        }

        void GetStockMinimo()
        {
            int? depositoId = (cmbDeposito.SelectedIndex > 0) ? (int?)cmbDeposito.SelectedValue : null;


            dgvReporte.DataSource = bllreporte.GetReporteStockBajo(Convert.ToInt32(txtStockMinimo.Text), depositoId);
            bindingSource.DataSource = bllreporte.GetReporteStockBajo(Convert.ToInt32(txtStockMinimo.Text), depositoId);
        }

        void GetProdMasVendido()
        {
            var (desde, hasta) = GetRangoFechas();
            dgvReporte.DataSource = bllreporte.GetReporteProdMasVendido(desde, hasta);
            bindingSource.DataSource = bllreporte.GetReporteProdMasVendido(desde, hasta);
        }

        void GetMovStock()
        {
            var (desde, hasta) = GetRangoFechas();
            dgvReporte.DataSource = bllreporte.ReporteMovimientoStock(desde, hasta);
            bindingSource.DataSource = bllreporte.ReporteMovimientoStock(desde, hasta);
        }

        void GetReporteGanancias()
        {
            var (desde, hasta) = GetRangoFechas();
            var (clienteId, productoId, _) = GetFiltros();

            DataTable dtDetalle = bllreporte.ReporteGanancias(desde, hasta, productoId, clienteId);
            dgvReporte.DataSource = dtDetalle;
            bindingSource.DataSource = dtDetalle;

            DataTable dtResumen = bllreporte.ReporteResumenGanancias(desde, hasta, productoId, clienteId);
            if (dtResumen.Rows.Count > 0)
            {
                decimal gananciaTotal = Convert.ToDecimal(dtResumen.Rows[0]["GananciaTotalGeneral"]);
                decimal porcentaje = Convert.ToDecimal(dtResumen.Rows[0]["PorcentajeGananciaPromedio"]);
                txtImportePago.Text = $"{gananciaTotal:N2} ({porcentaje:N1}% margen)";
            }
            else
            {
                txtImportePago.Text = "0,00";
            }
        }

        void GetReporteValorInventario()
        {
            int? depositoId = (cmbDeposito.SelectedIndex > 0) ? (int?)cmbDeposito.SelectedValue : null;
            int? productoId = (cmbProductos.SelectedIndex > 0) ? (int?)cmbProductos.SelectedValue : null;

            DataTable dtDetalle = bllreporte.ReporteValorInventario(depositoId, productoId, null);
            dgvReporte.DataSource = dtDetalle;
            bindingSource.DataSource = dtDetalle;

            DataTable dtResumen = bllreporte.ReporteResumenInventario(depositoId, productoId, null);
            if (dtResumen.Rows.Count > 0)
            {
                decimal valorCosto = Convert.ToDecimal(dtResumen.Rows[0]["ValorTotalCosto"]);
                decimal valorVenta = Convert.ToDecimal(dtResumen.Rows[0]["ValorTotalPrecioVenta"]);
                txtImportePago.Text = $"Costo: {valorCosto:N2} | Venta: {valorVenta:N2}";
            }
            else
            {
                txtImportePago.Text = "0,00";
            }
        }
        #endregion
        private bool cargandoFormulario = false;


        private void FrmReportes_Load(object sender, EventArgs e)
        {
            SuspendLayout();
            this.KeyPreview = true;
            this.ActiveControl = null;

            cmbFechas.Items.AddRange(new[] { "Todos", "Hoy", "Este mes", "Mes pasado", "Personalizado" });
            cmbFechas.SelectedIndex = 0;

            dtpDesde.Enabled = false;
            dtpHasta.Enabled = false;
            cmbEstado.SelectedIndex = 0;

            ResumeLayout(true);
            // Cargar solo los combos necesarios para este reporte, en segundo plano para que el form se vea al instante
            BeginInvoke(new Action(CargarCombosSegunTipo));
        }

        /// <summary>Carga en segundo plano solo los combos que usa este reporte (form visible al instante, sin bloquear UI).</summary>
        private async void CargarCombosSegunTipo()
        {
            if (IsDisposed) return;
            try
            {
                cargandoFormulario = true;
                switch (_tipo)
                {
                    case "Ventas":
                        {
                            var dtC = await Task.Run(GetClientesData);
                            var dtP = await Task.Run(GetProductosData);
                            Invoke(() => { AsignarCombo(cmbPersonas, dtC, "Nombre", "Cliente_ID"); AsignarCombo(cmbProductos, dtP, "Nombre", "Producto_ID"); });
                        }
                        break;
                    case "Compras":
                        {
                            var dtPr = await Task.Run(GetProveedoresData);
                            var dtP = await Task.Run(GetProductosData);
                            Invoke(() => { AsignarCombo(cmbPersonas, dtPr, "Nombre", "Proveedor_ID"); AsignarCombo(cmbProductos, dtP, "Nombre", "Producto_ID"); });
                        }
                        break;
                    case "Gastos":
                        {
                            var dt = await Task.Run(GetProveedoresData);
                            Invoke(() => AsignarCombo(cmbPersonas, dt, "Nombre", "Proveedor_ID"));
                        }
                        break;
                    case "Caja":
                        {
                            var dt = await Task.Run(GetCajasData);
                            Invoke(() => AsignarCombo(cmbPersonas, dt, "Descripcion", "Caja_ID"));
                        }
                        break;
                    case "MovCaja":
                        {
                            var dt = await Task.Run(GetUsuariosData);
                            Invoke(() => AsignarCombo(cmbPersonas, dt, "Nombre", "UserID"));
                        }
                        break;
                    case "Revendedores":
                        {
                            var dt = await Task.Run(GetRevendedoresData);
                            Invoke(() => { lblCliente.Text = "Revendedor"; AsignarCombo(cmbPersonas, dt, "Nombre", "Vendedor_ID"); });
                        }
                        break;
                    case "Vendedores":
                        {
                            var dt = await Task.Run(GetVendedoresData);
                            Invoke(() => { lblCliente.Text = "Vendedor"; AsignarCombo(cmbPersonas, dt, "Nombre", "Vendedor_ID"); });
                        }
                        break;
                    case "Moradores":
                    case "TotalMoradores":
                        {
                            var dt = await Task.Run(GetClientesData);
                            Invoke(() => AsignarCombo(cmbPersonas, dt, "Nombre", "Cliente_ID"));
                        }
                        break;
                    case "DeudaRevendedor":
                        {
                            var dt = await Task.Run(GetRevendedoresData);
                            Invoke(() => { lblCliente.Text = "Revendedor"; AsignarCombo(cmbPersonas, dt, "Nombre", "Vendedor_ID"); });
                        }
                        break;
                    case "ProductosDeposito":
                        {
                            var dt = await Task.Run(GetDepositosData);
                            Invoke(() => AsignarCombo(cmbDeposito, dt, "Nombre", "Deposito_ID"));
                        }
                        break;
                    case "ComisionRecibos":
                        {
                            var dt = await Task.Run(GetVendedoresData);
                            Invoke(() => { lblCliente.Text = "Vendedor"; AsignarCombo(cmbPersonas, dt, "Nombre", "Vendedor_ID"); });
                        }
                        break;
                    case "Ganancias":
                        {
                            var dtC = await Task.Run(GetClientesData);
                            var dtP = await Task.Run(GetProductosData);
                            Invoke(() => { AsignarCombo(cmbPersonas, dtC, "Nombre", "Cliente_ID"); AsignarCombo(cmbProductos, dtP, "Nombre", "Producto_ID"); });
                        }
                        break;
                    case "ValorInventario":
                        {
                            var dtD = await Task.Run(GetDepositosData);
                            var dtP = await Task.Run(GetProductosData);
                            Invoke(() => { AsignarCombo(cmbDeposito, dtD, "Nombre", "Deposito_ID"); AsignarCombo(cmbProductos, dtP, "Nombre", "Producto_ID"); });
                        }
                        break;
                    case "StockMin":
                        {
                            var dt = await Task.Run(GetDepositosData);
                            Invoke(() => AsignarCombo(cmbDeposito, dt, "Nombre", "Deposito_ID"));
                        }
                        break;
                    default:
                        break;
                }
            }
            catch (ObjectDisposedException) { }
            catch (InvalidOperationException) { }
            finally
            {
                cargandoFormulario = false;
            }
        }

        private void dtpDesde_ValueChanged(object sender, EventArgs e)
        {
            if (_accionesReporte.ContainsKey(_tipo))
                _accionesReporte[_tipo].Invoke();
        }

        private void dtpHasta_ValueChanged(object sender, EventArgs e)
        {
            if (_accionesReporte.ContainsKey(_tipo))
                _accionesReporte[_tipo].Invoke();
        }

        private void cmbPersonas_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_accionesReporte.ContainsKey(_tipo))
                _accionesReporte[_tipo].Invoke();
        }

        private void cmbProductos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_accionesReporte.ContainsKey(_tipo))
                _accionesReporte[_tipo].Invoke();
        }

        private void cmbEstado_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_accionesReporte.ContainsKey(_tipo))
                _accionesReporte[_tipo].Invoke();
        }

        private void txtStockMinimo_TextChanged(object sender, EventArgs e)
        {
            if (_accionesReporte.ContainsKey(_tipo))
                _accionesReporte[_tipo].Invoke();
        }

        private void cmbDeposito_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_accionesReporte.ContainsKey(_tipo))
                _accionesReporte[_tipo].Invoke();
        }

        private void txtBusquedaCliente_TextChanged(object sender, EventArgs e)
        {
            AplicarFiltroGlobal();
        }

        private BindingSource bindingSource = new BindingSource();
        private void AplicarFiltroGlobal()
        {
            string textoBusqueda = txtBusquedaCliente.Text.Trim();

            if (bindingSource.DataSource is System.Data.DataTable dt)
            {
                if (string.IsNullOrWhiteSpace(textoBusqueda))
                {
                    bindingSource.RemoveFilter();
                    return;
                }

                // Construir condición para cada columna
                List<string> condiciones = new List<string>();

                foreach (DataColumn col in dt.Columns)
                {
                    if (col.DataType == typeof(string))
                    {
                        condiciones.Add($"{col.ColumnName} LIKE '%{textoBusqueda}%'");
                    }
                    else if (col.DataType == typeof(int) || col.DataType == typeof(decimal) || col.DataType == typeof(double))
                    {
                        if (decimal.TryParse(textoBusqueda, out decimal numericValue))
                        {
                            condiciones.Add($"{col.ColumnName} = {numericValue}");
                        }
                    }
                }

                // Unir condiciones con OR
                if (condiciones.Count > 0)
                {
                    bindingSource.Filter = string.Join(" OR ", condiciones);
                }
                else
                {
                    bindingSource.RemoveFilter();
                }
            }
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {

            if (dgvReporte.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos para exportar.");
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog()
            {
                Filter = "Excel files (*.xlsx)|*.xlsx",
                FileName = "Reporte_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".xlsx"
            })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    ExportarConClosedXML(dgvReporte, sfd.FileName);
                    MessageBox.Show("Excel exportado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
        private void ExportarConClosedXML(DataGridView dgv, string ruta)
        {
            using (var wb = new XLWorkbook())
            {
                var ws = wb.Worksheets.Add("Reporte");

                int colIndex = 1;

                // Encabezados
                foreach (DataGridViewColumn col in dgv.Columns)
                {
                    ws.Cell(1, colIndex).Value = col.HeaderText;
                    ws.Cell(1, colIndex).Style.Font.Bold = true;
                    ws.Cell(1, colIndex).Style.Fill.BackgroundColor = XLColor.LightGray;
                    colIndex++;
                }

                // Filas
                int rowIndex = 2;
                foreach (DataGridViewRow row in dgv.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        colIndex = 1;
                        foreach (DataGridViewCell cell in row.Cells)
                        {
                            ws.Cell(rowIndex, colIndex).Value = cell.Value?.ToString() ?? "";
                            colIndex++;
                        }
                        rowIndex++;
                    }
                }

                // Autoajustar columnas
                ws.Columns().AdjustToContents();

                wb.SaveAs(ruta);
            }
        }
        private void cmbFechas_SelectedIndexChanged(object sender, EventArgs e)
        {
            dtpDesde.Enabled = false;
            dtpHasta.Enabled = false;

            switch (cmbFechas.SelectedItem.ToString())
            {
                case "Hoy":
                    dtpDesde.Value = DateTime.Today;
                    dtpHasta.Value = DateTime.Today;
                    break;
                case "Este mes":
                    dtpDesde.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                    dtpHasta.Value = DateTime.Today;
                    break;
                case "Mes pasado":
                    var mesPasado = DateTime.Today.AddMonths(-1);
                    dtpDesde.Value = new DateTime(mesPasado.Year, mesPasado.Month, 1);
                    dtpHasta.Value = new DateTime(mesPasado.Year, mesPasado.Month, DateTime.DaysInMonth(mesPasado.Year, mesPasado.Month));
                    break;
                case "Personalizado":
                    dtpDesde.Enabled = true;
                    dtpHasta.Enabled = true;
                    break;
                case "Todos":
                default:
                    var mesPasado1 = DateTime.Today.AddMonths(-1);
                    dtpDesde.Value = new DateTime(mesPasado1.Year, mesPasado1.Month, 1);
                    dtpHasta.Value = DateTime.Today;
                    break;
            }

            if (_accionesReporte.ContainsKey(_tipo))
                _accionesReporte[_tipo].Invoke();
        }
    }
}
