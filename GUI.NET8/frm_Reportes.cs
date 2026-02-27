using BE;
using BE.Compras;
using BE.NET8.Entidades;
using BLL;
using BLL.Compras;
using BLL.Contabilidad;
using BLL.Negocio;
using BLL.NET8.Negocio;
using BLL.Reportes;
using ClosedXML.Excel;
using iTextSharp.text.pdf.codec.wmf;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

namespace Markbal
{
    public partial class frm_Reportes : Form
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

        public frm_Reportes(string tipo)
        {
            InitializeComponent();
            _tipo = tipo;

            InicializarAcciones();
            ConfigurarSegunTipo();
        }

        //private void RegistrarComboLiveSearch(
        //  ComboBox combo,
        //  DataTable data,
        //  string displayColumn)
        //{
        //    combosLive[combo] = (data.Copy(), displayColumn);

        //    combo.DropDownStyle = ComboBoxStyle.DropDown;
        //    combo.AutoCompleteMode = AutoCompleteMode.None; // Deshabilitar autocompletado nativo

        //    // Eventos para búsqueda/filtrado
        //    combo.KeyDown += ComboLive_KeyDown;
        //    combo.TextChanged += ComboLive_TextChanged;
        //    combo.SelectionChangeCommitted += Combo_SelectionChangeCommitted;
        //    combo.Leave += Combo_Leave;
        //}

        //private void ComboLive_KeyDown(object sender, KeyEventArgs e)
        //{
        //    ComboBox combo = sender as ComboBox;
        //    if (combo == null || !combosLive.ContainsKey(combo)) return;

        //    // Si es Enter, cerrar el dropdown
        //    if (e.KeyCode == Keys.Enter)
        //    {
        //        combo.DroppedDown = false;
        //        e.Handled = true;
        //        return;
        //    }

        //    // Si es Escape, limpiar y cerrar
        //    if (e.KeyCode == Keys.Escape)
        //    {
        //        combo.Text = "";
        //        combo.DroppedDown = false;
        //        e.Handled = true;
        //        return;
        //    }

        //    // Permitir que las flechas funcionen normalmente cuando el dropdown está abierto
        //    if (combo.DroppedDown && (e.KeyCode == Keys.Up || e.KeyCode == Keys.Down))
        //    {
        //        return; // Dejar que funcione normalmente
        //    }

        //    // Para otras teclas de texto, el TextChanged se encargará de abrir el dropdown
        //}

        //private string QuitarAcentos(string texto)
        //{
        //    if (string.IsNullOrEmpty(texto)) return texto;

        //    texto = texto.Normalize(NormalizationForm.FormD);

        //    StringBuilder sb = new StringBuilder();
        //    foreach (char c in texto)
        //    {
        //        if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
        //            sb.Append(c);
        //    }

        //    return sb.ToString().Normalize(NormalizationForm.FormC);
        //}

        //private void ComboLive_TextChanged(object sender, EventArgs e)
        //{
        //    if (filtrandoCombo) return;

        //    ComboBox combo = sender as ComboBox;
        //    if (combo == null || !combosLive.ContainsKey(combo)) return;

        //    var (tablaOriginal, columna) = combosLive[combo];

        //    // Verificar si el texto coincide con "Todos" o "Todas" (primer item del índice 0)
        //    string textoActual = combo.Text.Trim();
        //    if (tablaOriginal.Rows.Count > 0)
        //    {
        //        string textoPrimerItem = tablaOriginal.Rows[0][columna].ToString().Trim();
        //        string textoPrimerItemSinAcentos = QuitarAcentos(textoPrimerItem).ToLower();
        //        string textoActualSinAcentos = QuitarAcentos(textoActual).ToLower();

        //        // Si el texto coincide con el primer item (Todos/Todas) o si está seleccionado el índice 0
        //        if ((combo.SelectedIndex == 0 && !string.IsNullOrEmpty(textoActual)) || 
        //            textoActualSinAcentos == textoPrimerItemSinAcentos)
        //        {
        //            // Restaurar lista completa y seleccionar "Todos"
        //            filtrandoCombo = true;
        //            combo.BeginUpdate();
        //            combo.DataSource = null;
        //            combo.DataSource = tablaOriginal;
        //            combo.DisplayMember = columna;
        //            combo.EndUpdate();
        //            combo.SelectedIndex = 0;
        //            filtrandoCombo = false;
        //            return;
        //        }
        //    }

        //    // Si el usuario está escribiendo, abrir el dropdown automáticamente
        //    if (!combo.DroppedDown && !string.IsNullOrWhiteSpace(combo.Text))
        //    {
        //        combo.DroppedDown = true;
        //    }

        //    filtrandoCombo = true;

        //    string textoBuscado = QuitarAcentos(combo.Text).ToLower();
        //    string textoOriginal = combo.Text; // Guardar el texto original antes de cambiar el DataSource

        //    // Si el texto está vacío, mostrar todos
        //    DataTable filtrada = tablaOriginal.Clone();

        //    if (string.IsNullOrWhiteSpace(textoBuscado))
        //    {
        //        filtrada = tablaOriginal.Copy();
        //    }
        //    else
        //    {
        //        foreach (DataRow row in tablaOriginal.Rows)
        //        {
        //            string valor = QuitarAcentos(row[columna].ToString()).ToLower();

        //            if (valor.Contains(textoBuscado))
        //                filtrada.ImportRow(row);
        //        }
        //    }

        //    combo.BeginUpdate();
        //    combo.DataSource = null; // Limpiar primero para evitar problemas
        //    combo.DataSource = filtrada;
        //    combo.DisplayMember = columna;
        //    combo.EndUpdate();

        //    // Restaurar el texto que el usuario escribió
        //    combo.Text = textoOriginal;

        //    // Posicionar el cursor al final
        //    if (combo.Text.Length > 0)
        //    {
        //        combo.SelectionStart = combo.Text.Length;
        //        combo.SelectionLength = 0;
        //    }

        //    // Mantener el dropdown abierto
        //    if (!string.IsNullOrWhiteSpace(textoBuscado))
        //    {
        //        combo.DroppedDown = true;
        //    }

        //    filtrandoCombo = false;
        //}

        //private void Combo_SelectionChangeCommitted(object sender, EventArgs e)
        //{
        //    ComboBox combo = sender as ComboBox;
        //    if (combo == null || !combosLive.ContainsKey(combo)) return;

        //    filtrandoCombo = true;

        //    var (tablaOriginal, columna) = combosLive[combo];

        //    // Restaurar lista completa para la próxima búsqueda
        //    combo.BeginUpdate();
        //    combo.DataSource = null;
        //    combo.DataSource = tablaOriginal;
        //    combo.DisplayMember = columna;
        //    combo.EndUpdate();

        //    // Si se seleccionó el índice 0 (Todos), asegurar que el texto sea correcto
        //    if (combo.SelectedIndex == 0 && tablaOriginal.Rows.Count > 0)
        //    {
        //        combo.Text = tablaOriginal.Rows[0][columna].ToString();
        //    }

        //    filtrandoCombo = false;
        //}

        //private void Combo_Leave(object sender, EventArgs e)
        //{
        //    ComboBox combo = sender as ComboBox;
        //    if (combo == null || !combosLive.ContainsKey(combo)) return;

        //    filtrandoCombo = true;

        //    var (tablaOriginal, columna) = combosLive[combo];

        //    // Si está seleccionado el índice 0 (Todos), asegurar que esté correcto
        //    if (combo.SelectedIndex == 0)
        //    {
        //        combo.BeginUpdate();
        //        combo.DataSource = null;
        //        combo.DataSource = tablaOriginal;
        //        combo.DisplayMember = columna;
        //        combo.EndUpdate();
        //        combo.SelectedIndex = 0;
        //        if (tablaOriginal.Rows.Count > 0)
        //        {
        //            combo.Text = tablaOriginal.Rows[0][columna].ToString();
        //        }
        //        filtrandoCombo = false;
        //        return;
        //    }

        //    // Si no hay selección válida y hay texto, intentar encontrar una coincidencia
        //    if (combo.SelectedIndex == -1 && !string.IsNullOrWhiteSpace(combo.Text))
        //    {
        //        string textoBuscado = QuitarAcentos(combo.Text).ToLower();

        //        // Verificar si el texto es "Todos" o "Todas"
        //        if (tablaOriginal.Rows.Count > 0)
        //        {
        //            string textoPrimerItem = QuitarAcentos(tablaOriginal.Rows[0][columna].ToString()).ToLower();
        //            if (textoBuscado == textoPrimerItem)
        //            {
        //                combo.BeginUpdate();
        //                combo.DataSource = null;
        //                combo.DataSource = tablaOriginal;
        //                combo.DisplayMember = columna;
        //                combo.EndUpdate();
        //                combo.SelectedIndex = 0;
        //                filtrandoCombo = false;
        //                return;
        //            }
        //        }

        //        bool encontrado = false;
        //        foreach (DataRow row in tablaOriginal.Rows)
        //        {
        //            string valor = QuitarAcentos(row[columna].ToString()).ToLower();
        //            if (valor.Equals(textoBuscado) || valor.StartsWith(textoBuscado))
        //            {
        //                // Restaurar lista completa primero
        //                combo.BeginUpdate();
        //                combo.DataSource = null;
        //                combo.DataSource = tablaOriginal;
        //                combo.DisplayMember = columna;
        //                combo.EndUpdate();

        //                combo.SelectedValue = row[tablaOriginal.Columns[0].ColumnName];
        //                encontrado = true;
        //                break;
        //            }
        //        }

        //        // Si no se encontró coincidencia, restaurar lista completa y seleccionar "Todos"
        //        if (!encontrado)
        //        {
        //            combo.BeginUpdate();
        //            combo.DataSource = null;
        //            combo.DataSource = tablaOriginal;
        //            combo.DisplayMember = columna;
        //            combo.EndUpdate();
        //            combo.SelectedIndex = 0;
        //            if (tablaOriginal.Rows.Count > 0)
        //            {
        //                combo.Text = tablaOriginal.Rows[0][columna].ToString();
        //            }
        //        }
        //    }
        //    else
        //    {
        //        // Restaurar lista completa si hay selección válida
        //        combo.BeginUpdate();
        //        combo.DataSource = null;
        //        combo.DataSource = tablaOriginal;
        //        combo.DisplayMember = columna;
        //        combo.EndUpdate();
        //    }

        //    filtrandoCombo = false;
        //}


        #region Inicialización Combos

        void GetProductos()
        {
            DataTable dtp = bllproductos.GetAllProductos();

            DataRow rowP = dtp.NewRow();
            rowP["Producto_ID"] = 0;
            rowP["Nombre"] = "Todos";
            dtp.Rows.InsertAt(rowP, 0);

            cmbProductos.DataSource = dtp;
            cmbProductos.DisplayMember = "Nombre";
            cmbProductos.ValueMember = "Producto_ID";

            //RegistrarComboLiveSearch(cmbProductos, dtp, "Nombre");
        }

        void GetProveedores()
        {
            DataTable dtpr = bllproveedores.GetProveedores();
            DataRow rowPr = dtpr.NewRow();
            rowPr["Proveedor_ID"] = 0;
            rowPr["Nombre"] = "Todos";
            dtpr.Rows.InsertAt(rowPr, 0);

            cmbPersonas.DataSource = dtpr;
            cmbPersonas.DisplayMember = "Nombre";
            cmbPersonas.ValueMember = "Proveedor_ID";

            //RegistrarComboLiveSearch(cmbPersonas, dtpr, "Nombre");
        }

        void GetClientes()
        {
            DataTable dtc = bllclientes.GetAllClientes();
            DataRow rowC = dtc.NewRow();
            rowC["Cliente_ID"] = 0;
            rowC["Nombre"] = "Todos";
            dtc.Rows.InsertAt(rowC, 0);

            cmbPersonas.DataSource = dtc;
            cmbPersonas.DisplayMember = "Nombre";
            cmbPersonas.ValueMember = "Cliente_ID";

            //RegistrarComboLiveSearch(cmbPersonas, dtc, "Nombre");
        }

        void GetVendedores()
        {
            DataTable dtv = bllvendedor.GetVendedores();
            DataRow rowV = dtv.NewRow();
            rowV["Vendedor_ID"] = 0;
            rowV["Nombre"] = "Todos";

            dtv.Rows.InsertAt(rowV, 0);


            lblCliente.Text = "Vendedor";
            cmbPersonas.DataSource = dtv;
            cmbPersonas.DisplayMember = "Nombre";
            cmbPersonas.ValueMember = "Vendedor_ID";

            //RegistrarComboLiveSearch(cmbPersonas, dtv, "Nombre");
        }

        void GetRevendendedores()
        {
            DataTable dtv = bllvendedor.GetReVendedores();
            DataRow rowV = dtv.NewRow();
            rowV["Vendedor_ID"] = 0;
            rowV["Nombre"] = "Todos";

            dtv.Rows.InsertAt(rowV, 0);

            lblCliente.Text = "Revendedor";

            cmbPersonas.DataSource = dtv;
            cmbPersonas.DisplayMember = "Nombre";
            cmbPersonas.ValueMember = "Vendedor_ID";

            //RegistrarComboLiveSearch(cmbPersonas, dtv, "Nombre");
        }

        void GetCajas()
        {
            DataTable dtca = bllcaja.GET_Cajas();
            DataRow rowCa = dtca.NewRow();
            rowCa["Caja_ID"] = 0;
            rowCa["Descripcion"] = "Todas";
            dtca.Rows.InsertAt(rowCa, 0);

            cmbPersonas.DataSource = dtca;
            cmbPersonas.DisplayMember = "Descripcion";
            cmbPersonas.ValueMember = "Caja_ID";

            //RegistrarComboLiveSearch(cmbPersonas, dtca, "Descripcion");
        }

        void GetUsuarios()
        {
            DataTable dtu = bllUsuarios.GetUsuarios();
            DataRow rowU = dtu.NewRow();
            rowU["UserID"] = 0;
            rowU["Nombre"] = "Todos";
            dtu.Rows.InsertAt(rowU, 0);

            cmbPersonas.DataSource = dtu;
            cmbPersonas.DisplayMember = "Nombre";
            cmbPersonas.ValueMember = "UserID";

            //RegistrarComboLiveSearch(cmbPersonas, dtu, "Nombre");
        }

        void GetDepositos()
        {
            DataTable dtu = blldeposito.GetDepositos();
            DataRow rowD = dtu.NewRow();
            rowD["Deposito_ID"] = 0;
            rowD["Nombre"] = "Todos";
            dtu.Rows.InsertAt(rowD, 0);

            cmbDeposito.DataSource = dtu;
            cmbDeposito.DisplayMember = "Nombre";
            cmbDeposito.ValueMember = "Deposito_ID";

            //RegistrarComboLiveSearch(cmbDeposito, dtu, "Nombre");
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

                    groupBoxFiltros.Text = "Vendedor comision";
                    break;
                case "Revendedores":
                    lblProducto.Visible = false;
                    lblEstado.Visible = false;
                    cmbProductos.Visible = false;
                    cmbEstado.Visible = false;
                    cmbDeposito.Visible = false;

                    groupBoxFiltros.Text = "ReVendedor comision";

                    break;
                case "Moradores":
                    lblProducto.Visible = false;
                    lblEstado.Visible = false;
                    cmbProductos.Visible = false;
                    cmbEstado.Visible = false;

                    lblDesde.Visible = false;
                    dtpDesde.Visible = false;

                    groupBoxFiltros.Text = "Moradores";

                    break;
                case "DeudaRevendedor":
                    lblProducto.Visible = false;
                    lblEstado.Visible = false;
                    cmbProductos.Visible = false;
                    cmbEstado.Visible = false;
                    cmbDeposito.Visible = false;

                    lblDesde.Visible = false;
                    dtpDesde.Visible = false;

                    groupBoxFiltros.Text = "Deuda de Revendedores";

                    break;
                case "TotalMoradores":
                    lblProducto.Visible = false;
                    lblEstado.Visible = false;
                    cmbProductos.Visible = false;
                    cmbEstado.Visible = false;

                    lblDesde.Visible = false;
                    dtpDesde.Visible = false;

                    groupBoxFiltros.Text = "Total Moradores";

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

                    groupBoxFiltros.Text = "Depositos de productos de Venta";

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

                    txtTotalVentas.Visible = true;

                    groupBoxFiltros.Text = "Vendedor comision";
                    break;
                case "IvaVentas":
                    OcultarControlesBasicos();

                    groupBoxFiltros.Text = "Libro IVA Ventas";

                    break;
                case "IvaCompras":
                    OcultarControlesBasicos();

                    groupBoxFiltros.Text = "Libro IVA Compras";

                    break;
                case "Mensual":
                    OcultarControlesBasicos();

                    groupBoxFiltros.Text = "Reporte Mensual";

                    break;
                case "EstadoRes":
                    OcultarControlesBasicos();

                    groupBoxFiltros.Text = "Estado de resultado";

                    break;
                case "BrutoProd":
                    OcultarControlesBasicos();

                    groupBoxFiltros.Text = "Margen por producto";

                    break;
                case "Resumen":
                    OcultarControlesBasicos();
                    dtpDesde.Visible = false;
                    lblDesde.Visible = false;

                    groupBoxFiltros.Text = "Resumen diario";

                    break;
                case "Balance":
                    OcultarControlesFiltros();
                    groupBoxFiltros.Text = "Balance";

                    break;
                case "MovCaja":
                    lblCliente.Text = "Usuarios";
                    OcultarControlesBasicos();

                    groupBoxFiltros.Text = "Movimientos de Caja";

                    break;
                case "Caja":
                    lblCliente.Text = "Cajas";
                    OcultarControlesBasicos();
                    cmbPersonas.Visible = true;
                    lblCliente.Visible = true;

                    groupBoxFiltros.Text = "Arqueo de caja";

                    break;
                case "Compras":
                    lblCliente.Text = "Proveedores";

                    lblTotal.Visible = true;
                    txtTotalVentas.Visible = true;
                    lblTotal.Text = "TOTAL COMPRAS";


                    groupBoxFiltros.Text = "Reporte de compras";

                    break;
                case "Gastos":
                    lblCliente.Text = "Proveedores";

                    lblProducto.Visible = false;
                    cmbProductos.Visible = false;
                    lblEstado.Visible = false;
                    cmbEstado.Visible = false;

                    lblTotal.Visible = true;
                    txtTotalVentas.Visible = true;
                    lblTotal.Text = "TOTAL GASTOS";


                    groupBoxFiltros.Text = "Reporte de Gastos";

                    break;
                case "Ventas":
                    lblCliente.Text = "Clientes";
                    lblTotal.Visible = true;
                    txtTotalVentas.Visible = true;
                    lblTotal.Text = "TOTAL VENTAS";

                    groupBoxFiltros.Text = "Reporte de Ventas";

                    break;
                case "Cajas":
                    lblCliente.Text = "Cajas";

                    groupBoxFiltros.Text = "Arquei de caja ";

                    break;
                case "StockActual":
                    OcultarControlesFiltros();

                    groupBoxFiltros.Text = "Reporte Stock actual";

                    break;
                case "StockMin":
                    MostrarStockMinimo();

                    groupBoxFiltros.Text = "Reporte Stock Minimo";

                    break;
                case "MovStock":
                case "StockMasVendido":
                    OcultarControlesBasicos();

                    groupBoxFiltros.Text = "Reporte Producto mas vendido";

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
                { "Gastos", GetReportesGastos }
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

            txtTotalVentas.Text = totalVentas.ToString("N2");
        }

        void GetReporteComisionVendedor()
        {
            var (desde, hasta) = GetRangoFechas();
            int? VendedorID = (cmbPersonas.SelectedIndex > 0) ? (int?)cmbPersonas.SelectedValue : null;

            dgvReporte.DataSource = bllreporte.GetComisionVendedor(desde, hasta, VendedorID);
            bindingSource.DataSource = bllreporte.GetComisionVendedor(desde, hasta, VendedorID);
        }

        void GetReporteComisionReVendedor()
        {
            var (desde, hasta) = GetRangoFechas();
            int? VendedorID = (cmbPersonas.SelectedIndex > 0) ? (int?)cmbPersonas.SelectedValue : null;

            dgvReporte.DataSource = bllreporte.GetComisionReVendedor(desde, hasta, VendedorID);
            bindingSource.DataSource = bllreporte.GetComisionReVendedor(desde, hasta, VendedorID);
        }

        void GetReporteTotalDeudaRevendedor()
        {
            var hasta = dtpHasta.Value;

            int? VendedorID = (cmbPersonas.SelectedIndex > 0) ? (int?)cmbPersonas.SelectedValue : null;

            dgvReporte.DataSource = bllreporte.GetTotalDeudaRevendedor(hasta, VendedorID);
            bindingSource.DataSource = bllreporte.GetTotalDeudaRevendedor(hasta, VendedorID);
        }

        void GetReporteMoradores()
        {
            var hasta = dtpHasta.Value;

            int? clienteID = (cmbPersonas.SelectedIndex > 0) ? (int?)cmbPersonas.SelectedValue : null;

            dgvReporte.DataSource = bllreporte.GetMoradores(hasta, clienteID);
            bindingSource.DataSource = bllreporte.GetMoradores(hasta, clienteID);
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

                if (row.Cells["ComisionVendedor"].Value != null &&
                    decimal.TryParse(row.Cells["ComisionVendedor"].Value.ToString(), out decimal valor))
                {
                    totalComision += valor;
                }
            }

            txtTotalVentas.Text = totalComision.ToString("N2");
        }
        void GetReportesCompras()
        {
            var (desde, hasta) = GetRangoFechas();
            var (proveedorId, productoId, estado) = GetFiltros();

            bindingSource.DataSource = bllreporte.GetReporteCompras(desde, hasta, proveedorId, productoId, estado);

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


            txtTotalVentas.Text = totalVentas.ToString("N2");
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


            txtTotalVentas.Text = totalVentas.ToString("N2");
        }
        void GetStockActual()
        {
            dgvReporte.DataSource = bllreporte.ReporteStockActual();
            bindingSource.DataSource = bllreporte.ReporteStockActual();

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
        #endregion

        #region Eventos

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.End)
            {
                btnBuscar.PerformClick();
                return true;
            }
            else if (keyData == Keys.PrintScreen)
            {
                btnExportar.PerformClick();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void frm_Reportes_Shown(object sender, EventArgs e)
        {
            this.KeyPreview = true;
            this.ActiveControl = null;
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

        private void frm_Reportes_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true;
            this.ActiveControl = null;
            this.Shown += frm_Reportes_Shown;

            cmbFechas.Items.AddRange(new[] { "Todos", "Hoy", "Este mes", "Mes pasado", "Personalizado" });
            cmbFechas.SelectedIndex = 0;

            dtpDesde.Enabled = false;
            dtpHasta.Enabled = false;
            cmbEstado.SelectedIndex = 0;

            GetProductos();
            GetDepositos();

            if (_tipo == "Ventas") GetClientes();
            else if (_tipo == "Compras") GetProveedores();
            else if (_tipo == "Gastos") GetProveedores();
            else if (_tipo == "Caja") GetCajas();
            else if (_tipo == "MovCaja") GetUsuarios();
            else if (_tipo == "Revendedores") GetRevendendedores();
            else if (_tipo == "Vendedores") GetVendedores();
            else if (_tipo == "Moradores") GetClientes();
            else if (_tipo == "TotalMoradores") GetClientes();
            else if (_tipo == "DeudaRevendedor") GetRevendendedores();
            else if (_tipo == "ProductosDeposito") GetProductos();
            else if (_tipo == "ComisionRecibos") GetVendedores();

            if (_accionesReporte.ContainsKey(_tipo))
                _accionesReporte[_tipo].Invoke();
        }

        private void btnExportar_Click_1(object sender, EventArgs e)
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

        private void btnBuscar_Click_1(object sender, EventArgs e)
        {
            if (_accionesReporte.ContainsKey(_tipo))
                _accionesReporte[_tipo].Invoke();
        }

        private void cmbFechas_SelectedIndexChanged_1(object sender, EventArgs e)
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

        #endregion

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

        private void txtBusqueda_TextChanged(object sender, EventArgs e)
        {
            AplicarFiltroGlobal();
        }

        private BindingSource bindingSource = new BindingSource();
        private void AplicarFiltroGlobal()
        {
            string textoBusqueda = txtBusqueda.Text.Trim();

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
    }
}
